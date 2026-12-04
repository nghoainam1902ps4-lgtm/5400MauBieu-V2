using System.Drawing;
using Models.ResourceFiles.Core;
using Sunny.UI;

namespace Controls.Controls;

/// <summary>
/// Nút ảnh chọn icon menu: key thật (tên icon có sẵn hoặc "b64:..." ảnh riêng) giữ ở Tag,
/// Text chỉ để hiển thị — tránh in chuỗi base64 dài dưới nút.
/// </summary>
public static class MenuIconButtonExtensions
{
    public static string GetMenuIconKey(this UIImageButton button)
    {
        return button.Tag as string ?? button.Text;
    }

    /// <summary>Gán icon theo key; key không hợp lệ thì dùng <paramref name="fallbackKey"/>.</summary>
    public static void SetMenuIcon(this UIImageButton button, string key, string fallbackKey)
    {
        Bitmap image = MenuIconStore.Get(key);
        if (image == null)
        {
            key = fallbackKey;
            image = MenuIconStore.Get(fallbackKey);
        }
        button.Tag = key;
        button.Text = MenuIconStore.DisplayName(key);
        button.Image = image;
    }
}
