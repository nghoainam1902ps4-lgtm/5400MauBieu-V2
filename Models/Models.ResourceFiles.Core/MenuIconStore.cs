using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Reflection;

namespace Models.ResourceFiles.Core;

/// <summary>
/// Đọc giá trị cột ImgMenu thành ảnh, có cache.
/// Giá trị là một trong hai dạng:
/// <list type="bullet">
/// <item>tên thuộc tính trong <see cref="IconsMenu"/> (vd "ic_work") — icon có sẵn trong gói build;</item>
/// <item><see cref="CustomPrefix"/> + PNG base64 — ảnh người dùng tự chọn, lưu thẳng trong CSDL
/// để đi theo dữ liệu khi xuất/nhập gói (không phụ thuộc file trên máy).</item>
/// </list>
/// Ảnh trả về là ảnh DÙNG CHUNG: không Dispose, không vẽ đè lên.
/// </summary>
public static class MenuIconStore
{
    public const string CustomPrefix = "b64:";

    /// <summary>Cạnh lớn nhất của ảnh tự chọn sau khi thu nhỏ (icon có sẵn 16–30px; 48 để nét khi DPI 150–200%).</summary>
    public const int CustomIconSize = 48;

    /// <summary>Giới hạn dung lượng file gốc được chọn.</summary>
    public const long MaxSourceFileBytes = 10L * 1024 * 1024;

    public const string CustomDisplayName = "Ảnh riêng";

    public const string OpenFileFilter = "Ảnh (*.png;*.jpg;*.jpeg;*.bmp;*.gif;*.ico)|*.png;*.jpg;*.jpeg;*.bmp;*.gif;*.ico";

    private static readonly object Sync = new object();

    // Giá trị null = đã tra mà không có (khỏi tra reflection/giải mã lại).
    private static readonly Dictionary<string, Bitmap> Originals = new Dictionary<string, Bitmap>(StringComparer.Ordinal);

    private static readonly Dictionary<string, Bitmap> Resized = new Dictionary<string, Bitmap>(StringComparer.Ordinal);

    // Ảnh riêng người dùng đã thêm trong phiên này (kể cả chưa lưu vào mục nào), theo thứ tự thêm.
    private static readonly List<string> AddedThisSession = new List<string>();

    /// <summary>Ảnh riêng đã thêm qua <see cref="CreateFromFile"/> trong phiên chạy app này.</summary>
    public static string[] GetAddedThisSession()
    {
        lock (Sync)
        {
            return AddedThisSession.ToArray();
        }
    }

    public static bool IsCustom(string key)
    {
        return key != null && key.StartsWith(CustomPrefix, StringComparison.Ordinal);
    }

    /// <summary>Chữ hiển thị cho người dùng (không lộ chuỗi base64 dài).</summary>
    public static string DisplayName(string key)
    {
        return IsCustom(key) ? CustomDisplayName : key;
    }

    /// <summary>Ảnh theo key; null nếu key rỗng hoặc không hợp lệ.</summary>
    public static Bitmap Get(string key)
    {
        if (string.IsNullOrEmpty(key))
        {
            return null;
        }
        lock (Sync)
        {
            if (!Originals.TryGetValue(key, out Bitmap bitmap))
            {
                bitmap = IsCustom(key) ? DecodeCustom(key) : LoadBuiltIn(key);
                Originals[key] = bitmap;
            }
            return bitmap;
        }
    }

    /// <summary>Ảnh theo key, không có thì lấy ảnh theo <paramref name="fallbackKey"/> (vd "blank", "ic_work").</summary>
    public static Bitmap Get(string key, string fallbackKey)
    {
        return Get(key) ?? Get(fallbackKey);
    }

    /// <summary>Như <see cref="Get(string, string)"/> nhưng thu về đúng <paramref name="size"/>×<paramref name="size"/> (cache theo kích thước).</summary>
    public static Bitmap Get(string key, string fallbackKey, int size)
    {
        string resolvedKey = Get(key) != null ? key : fallbackKey;
        Bitmap original = Get(resolvedKey);
        if (original == null)
        {
            return null;
        }
        string cacheKey = size.ToString() + "|" + resolvedKey;
        lock (Sync)
        {
            if (!Resized.TryGetValue(cacheKey, out Bitmap bitmap))
            {
                bitmap = Fit(original, size, size, true);
                Resized[cacheKey] = bitmap;
            }
            return bitmap;
        }
    }

    /// <summary>
    /// Đọc file ảnh người dùng chọn, thu nhỏ còn tối đa <see cref="CustomIconSize"/>px (giữ tỉ lệ, nền trong suốt)
    /// và trả về key dạng <see cref="CustomPrefix"/>+base64 để lưu vào ImgMenu.
    /// </summary>
    /// <exception cref="InvalidOperationException">File quá lớn hoặc không phải ảnh hợp lệ (Message dùng hiển thị được).</exception>
    public static string CreateFromFile(string path)
    {
        FileInfo fileInfo = new FileInfo(path);
        if (!fileInfo.Exists)
        {
            throw new InvalidOperationException("Không tìm thấy file ảnh.");
        }
        if (fileInfo.Length > MaxSourceFileBytes)
        {
            throw new InvalidOperationException("File ảnh quá lớn (tối đa " + MaxSourceFileBytes / 1024 / 1024 + " MB).");
        }

        // Đọc hết vào bộ nhớ để không giữ khoá file.
        byte[] data = File.ReadAllBytes(path);
        Bitmap source;
        try
        {
            source = ReadImage(data, string.Equals(fileInfo.Extension, ".ico", StringComparison.OrdinalIgnoreCase));
        }
        catch (Exception ex) when (ex is ArgumentException || ex is OutOfMemoryException || ex is System.Runtime.InteropServices.ExternalException)
        {
            throw new InvalidOperationException("File không phải ảnh hợp lệ hoặc định dạng không hỗ trợ.", ex);
        }

        using (source)
        {
            int edge = Math.Min(CustomIconSize, Math.Max(source.Width, source.Height));
            using (Bitmap icon = Fit(source, edge, edge, false))
            using (MemoryStream output = new MemoryStream())
            {
                icon.Save(output, ImageFormat.Png);
                string key = CustomPrefix + Convert.ToBase64String(output.ToArray());
                lock (Sync)
                {
                    if (!Originals.ContainsKey(key))
                    {
                        Originals[key] = new Bitmap(icon);
                    }
                    if (!AddedThisSession.Contains(key))
                    {
                        AddedThisSession.Add(key);
                    }
                }
                return key;
            }
        }
    }

    private static Bitmap LoadBuiltIn(string name)
    {
        PropertyInfo property = typeof(IconsMenu).GetProperty(name, BindingFlags.Static | BindingFlags.Public);
        if (property == null || property.PropertyType != typeof(Bitmap))
        {
            return null;
        }
        return property.GetValue(null, null) as Bitmap;
    }

    private static Bitmap DecodeCustom(string key)
    {
        try
        {
            byte[] data = Convert.FromBase64String(key.Substring(CustomPrefix.Length));
            using (MemoryStream stream = new MemoryStream(data))
            using (Image image = Image.FromStream(stream, false, true))
            {
                // Chép ra Bitmap độc lập: ảnh GDI+ đọc từ stream cần stream sống suốt đời ảnh.
                return new Bitmap(image);
            }
        }
        catch (Exception ex) when (ex is FormatException || ex is ArgumentException || ex is OutOfMemoryException || ex is System.Runtime.InteropServices.ExternalException)
        {
            return null;
        }
    }

    private static Bitmap ReadImage(byte[] data, bool isIcon)
    {
        if (isIcon)
        {
            try
            {
                using (MemoryStream stream = new MemoryStream(data))
                using (Icon icon = new Icon(stream, 256, 256))
                {
                    return icon.ToBitmap();
                }
            }
            catch (Exception ex) when (ex is ArgumentException || ex is System.Runtime.InteropServices.ExternalException)
            {
                // Một số .ico (khung PNG nén) GDI+ đọc được qua Image.FromStream; thử tiếp bên dưới.
            }
        }
        using (MemoryStream stream = new MemoryStream(data))
        using (Image image = Image.FromStream(stream, false, true))
        {
            Bitmap bitmap = new Bitmap(image);
            ApplyExifOrientation(image, bitmap);
            return bitmap;
        }
    }

    /// <summary>Ảnh chụp điện thoại lưu hướng xoay trong EXIF; xoay lại để icon không bị nghiêng.</summary>
    private static void ApplyExifOrientation(Image source, Bitmap target)
    {
        const int orientationId = 0x0112;
        if (Array.IndexOf(source.PropertyIdList, orientationId) < 0)
        {
            return;
        }
        byte[] value = source.GetPropertyItem(orientationId).Value;
        int orientation = value != null && value.Length > 0 ? value[0] : 1;
        RotateFlipType flip = orientation switch
        {
            2 => RotateFlipType.RotateNoneFlipX,
            3 => RotateFlipType.Rotate180FlipNone,
            4 => RotateFlipType.Rotate180FlipX,
            5 => RotateFlipType.Rotate90FlipX,
            6 => RotateFlipType.Rotate90FlipNone,
            7 => RotateFlipType.Rotate270FlipX,
            8 => RotateFlipType.Rotate270FlipNone,
            _ => RotateFlipType.RotateNoneFlipNone,
        };
        if (flip != RotateFlipType.RotateNoneFlipNone)
        {
            target.RotateFlip(flip);
        }
    }

    /// <summary>
    /// Vẽ <paramref name="source"/> vào khung width×height.
    /// stretch=true: kéo đầy khung (giữ cách các grid cũ đang hiển thị); false: giữ tỉ lệ, căn giữa, nền trong suốt.
    /// </summary>
    private static Bitmap Fit(Image source, int width, int height, bool stretch)
    {
        Rectangle dest = new Rectangle(0, 0, width, height);
        if (!stretch)
        {
            double scale = Math.Min(width / (double)source.Width, height / (double)source.Height);
            int w = Math.Max(1, (int)Math.Round(source.Width * scale));
            int h = Math.Max(1, (int)Math.Round(source.Height * scale));
            dest = new Rectangle((width - w) / 2, (height - h) / 2, w, h);
        }
        Bitmap result = new Bitmap(width, height, PixelFormat.Format32bppArgb);
        using (Graphics g = Graphics.FromImage(result))
        using (ImageAttributes attributes = new ImageAttributes())
        {
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.SmoothingMode = SmoothingMode.HighQuality;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.CompositingQuality = CompositingQuality.HighQuality;
            // Tránh viền mờ/nhoè ở mép khi thu nhỏ.
            attributes.SetWrapMode(WrapMode.TileFlipXY);
            g.DrawImage(source, dest, 0, 0, source.Width, source.Height, GraphicsUnit.Pixel, attributes);
        }
        return result;
    }
}
