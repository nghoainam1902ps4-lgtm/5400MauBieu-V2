using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using AForge.Imaging.Filters;
using AForge.Video;
using AForge.Video.DirectShow;
using Controls.Controls;
using Controls.Forms;
using DocxLibrary;
using DocxLibrary.Documents;
using GD.Properties;
using Models.Extensions;
using Models.Helpers;
using Models.Models.Utility;
using Models.ResourceFiles.Utility;
using ZXing;
using ZXing.Common;
using ZXing.QrCode;
using Sunny.UI;
using Models.ResourceFiles.Messages;
using Models.ResourceFiles.Client;
using Dpi = Controls.Helpers.DpiHelper;

namespace GD.Tienich;

public class GD_Tienich_QRCodeScan : BaseForm
{
    private FilterInfoCollection infoCollection;

    private VideoCaptureDevice videoDevice;

    private WebCamSetupModel setupModel;

    private RotateNearestNeighbor rotateOption;

    private Size webcamSize;

    private Bitmap realFrame;

    private decimal baseHeight = 240m;

    private decimal baseWidth = 320m;

    private int rotateDefault = -90;

    private bool cropProcessing;

    private Rectangle cropRect;

    private System.Drawing.Image[] images = new System.Drawing.Image[4];

    private System.Drawing.Font printFont = new System.Drawing.Font("Times New Roman", 14f, FontStyle.Regular, GraphicsUnit.Point, 0);

    private System.Drawing.Font printFontBold = new System.Drawing.Font("Times New Roman", 14f, FontStyle.Bold, GraphicsUnit.Point, 0);

    private IContainer components;

    private PictureBox picWebcam;

    private ComboBox cbbCamera;

    private Label lbWebcam;

    private Button_5491 btnCameraConnect;

    private ComboBox cbbRate;

    private UITabControl tabClient;

    private TabPage tabClientAvatar;

    private TabPage tabClientQRCode;

    private Label lbCMND;

    private TextBox_MB txtIdentitySearch;

    private Button_5491 btnSearch;

    private Button_5491 btnOpenFolder;

    private UIButton btnCapture;

    private UIButton btnRotate;

    private UIButton btnCrop;

    private UIFlowLayoutPanel flowLayoutPanel1;

    private Label lbComment;

    private UIButton btnPrint;

    private UIButton btnWordExport;

    private UIButton btnSave;

    private Label lbWebcamProp;

    private PictureBox picQRCode;

    private Timer timerMain;

    private Label label1;

    private RichTextBox txtQRCodeDecode;

    private UIButton btnQRCodeImage;

    private OpenFileDialog openFileQRCode;

    private Label label3;

    private PictureBox picSign;

    private Label lbAvatar;

    private PictureBox picAvatar;

    private Label label5;

    private PictureBox picIdentityBack;

    private Label label4;

    private PictureBox picIdentityFront;

    private UIFlowLayoutPanel flowLayoutPanel2;

    private Label label6;

    private UIDatePicker dateCreateDate;

    private TextBox_MB txtDescription;

    private Button_5491 btnSaveAllPicture;

    private PictureBox picQRCodeCreate;

    private ContextMenuStrip contextMenuMain;

    private ToolStripMenuItem menuItemDelete;

    private ToolStripMenuItem menuItemCopyURL;

    private OpenFileDialog openFileImage;

    private PrintPreviewDialog printPreviewDialogMain;

    private PrintDocument printDocumentMain;

    private Button_5491 btnAddNew;

    private UIButton btnAddMoreImage;

    private Button_5491 btnEditDescription;

    private CheckBox_5491 cbShowDescription;

    private UIButton btnDelete;

    private Label label7;

    private CheckBox_5491 cbAutoConnect;

    private string Identity { get; set; }

    private bool AllowDefaultSave => true;

    private string IdentityDefault => "000000000";

    private string ImageFolder => "Images\\ScanDefault\\";

    public GD_Tienich_QRCodeScan()
    {
        InitializeComponent();
        // ItemSize (kích thước tiêu đề tab) không được WinForms scale theo DPI => chữ "QR Code" bị cắt ở 125%.
        tabClient.ItemSize = Dpi.Scale(110, 28);
        tabClientAvatar.Paint += TabClientAvatar_Paint;
        tabClientQRCode.Paint += TabClientQRCode_Paint;
    }
    private void TabClientAvatar_Paint(object sender, PaintEventArgs e)
    {
        using (Pen pen = new Pen(Color.FromArgb(80, 160, 255), 2)) // Đường viền màu
        {
            e.Graphics.DrawRectangle(pen, 0, 0, tabClientAvatar.Width - 2, tabClientAvatar.Height - 2); // Trừ 2 pixel
        }
    }

    private void TabClientQRCode_Paint(object sender, PaintEventArgs e)
    {
        using (Pen pen = new Pen(Color.FromArgb(80, 160, 255), 2)) // Đường viền màu
        {
            e.Graphics.DrawRectangle(pen, 0, 0, tabClientQRCode.Width - 2, tabClientQRCode.Height - 2); // Trừ 2 pixel
        }
    }
    private void F_Utility_QRCodeScan_Load(object sender, EventArgs e)
    {
        infoCollection = new FilterInfoCollection(FilterCategory.VideoInputDevice);
        List<WebcamItemModel> list = new List<WebcamItemModel>();
        foreach (FilterInfo item2 in infoCollection)
        {
            WebcamItemModel item = new WebcamItemModel
            {
                Name = item2.Name,
                MonikerString = item2.MonikerString
            };
            list.Add(item);
        }
        DoubleBuffered = true;
        cbbCamera.DataSource = list;
        videoDevice = new VideoCaptureDevice();
        setupModel = new WebCamSetupModel();
        rotateOption = (rotateOption = new RotateNearestNeighbor(setupModel.RotateValue, keepSize: true));
        picWebcam.AllowDrop = true;
        picAvatar.AllowDrop = true;
        picSign.AllowDrop = true;
        picIdentityFront.AllowDrop = true;
        picIdentityBack.AllowDrop = true;
        picAvatar.DragDrop += image_DragDrop;
        picAvatar.DragOver += image_DragOver;
        picSign.DragDrop += image_DragDrop;
        picSign.DragOver += image_DragOver;
        picIdentityFront.DragDrop += image_DragDrop;
        picIdentityFront.DragOver += image_DragOver;
        picIdentityBack.DragDrop += image_DragDrop;
        picIdentityBack.DragOver += image_DragOver;
        if (!Directory.Exists(ImageFolder))
        {
            Directory.CreateDirectory(ImageFolder);
        }
        Identity = IdentityDefault;
        try
        {
            if (File.Exists(ImageFolder + "\\Description"))
            {
                WebcamMoreInformation webcamMoreInformation = JsonHelper.Deserialize<WebcamMoreInformation>(File.ReadAllText(ImageFolder + "\\Description"));
                txtDescription.Text = webcamMoreInformation.Description;
                cbShowDescription.Checked = webcamMoreInformation.ShowDescription;
            }
            else
            {
                txtDescription.Text = "ĐÃ ĐỐI CHIẾU BẢN GỐC";
                cbShowDescription.Checked = true;
            }
        }
        catch
        {
            txtDescription.Text = "ĐÃ ĐỐI CHIẾU BẢN GỐC";
            cbShowDescription.Checked = true;
        }
        LoadAutoCompleted();
        txtIdentitySearch.Focus();
        cbAutoConnect.Checked = GD.Properties.Main.Default.AutoConnectWebcam;
        if (list.Count > 0 && GD.Properties.Main.Default.AutoConnectWebcam)
        {
            btnCameraConnect_Click(null, null);
        }
    }

    private void btnCameraConnect_Click(object sender, EventArgs e)
    {
        try
        {
            if (cbbCamera.SelectedItem == null)
            {
                
                this.ShowErrorTip("Vui lòng chọn camera");
                return;
            }
            cbbCamera.Enabled = false;
            setupModel.ImageLoaded = false;
            setupModel.QRCodeLoaded = false;
            videoDevice = new VideoCaptureDevice(cbbCamera.SelectedValue as string);
            videoDevice.NewFrame += videoDevice_NewFrame;
            videoDevice.SetCameraProperty(CameraControlProperty.Zoom, 1, CameraControlFlags.Auto);
            videoDevice.Start();
            timerMain.Start();
            btnCameraConnect.Enabled = false;
            rotateOption = new RotateNearestNeighbor(0.0, keepSize: true);
            setupModel.RotateValue = 0;
            tabClientAvatar.Tag = "Chụp";
            tabClientQRCode.Tag = "";
            btnCapture.Text = tabClient.SelectedTab.Tag.ToString();
            if (tabClient.SelectedTab != tabClientQRCode)
            {
                btnCapture.Enabled = true;
                btnRotate.Visible = true;
                btnCrop.Visible = true;
            }
            else
            {
                btnCapture.Enabled = setupModel.QRCodeLoaded;
                btnRotate.Visible = false;
                btnCrop.Visible = false;
            }
        }
        catch (Exception ex)
        {
            cbbCamera.Enabled = true;
            btnCameraConnect.Enabled = true;
            btnCapture.Enabled = false;
            ShowError(ex.Message);
        }
    }

    private void videoDevice_NewFrame(object sender, NewFrameEventArgs e)
    {
        // Sự kiện chạy trên luồng camera: trước đây gán thẳng PictureBox (cross-thread) và
        // không Dispose ảnh cũ (rò rỉ GDI ~30 ảnh/giây). Nay clone rồi chuyển sang UI thread.
        if (base.IsDisposed || !base.IsHandleCreated)
        {
            return;
        }
        // Bỏ frame khi frame trước chưa được UI hiển thị (UI bận giải mã QR) để hàng đợi không dồn.
        if (System.Threading.Interlocked.CompareExchange(ref _framePending, 1, 0) != 0)
        {
            return;
        }
        Bitmap frame;
        try
        {
            frame = (Bitmap)e.Frame.Clone();
        }
        catch
        {
            _framePending = 0;
            return;
        }
        try
        {
            BeginInvoke((MethodInvoker)delegate
            {
                try
                {
                    ShowCameraFrame(frame);
                }
                finally
                {
                    _framePending = 0;
                }
            });
        }
        catch (InvalidOperationException)
        {
            _framePending = 0;
            frame.Dispose();
        }
    }

    private int _framePending;

    private void ShowCameraFrame(Bitmap frame)
    {
        bool kept = false;
        try
        {
            if (base.IsDisposed || base.WindowState == FormWindowState.Minimized)
            {
                return;
            }
            webcamSize = frame.Size;
            if (!setupModel.ImageLoaded)
            {
                System.Drawing.Image oldWebcam = picWebcam.Image;
                picWebcam.Image = rotateOption.Apply(frame);
                oldWebcam?.Dispose();
            }
            if (!setupModel.QRCodeLoaded)
            {
                Bitmap oldFrame = realFrame;
                realFrame = frame;
                picQRCode.Image = frame;
                kept = true;
                if (oldFrame != null && oldFrame != frame)
                {
                    oldFrame.Dispose();
                }
            }
        }
        catch
        {
        }
        finally
        {
            if (!kept)
            {
                frame.Dispose();
            }
        }
    }

    private void F_Utility_QRCodeScan_FormClosing(object sender, FormClosingEventArgs e)
    {
        timerMain.Stop();
        // videoDevice = null nếu Load lỗi/không có camera (NullReference trong log).
        if (videoDevice != null)
        {
            videoDevice.NewFrame -= videoDevice_NewFrame;
            if (videoDevice.IsRunning)
            {
                videoDevice.SignalToStop();
                videoDevice.WaitForStop();
            }
        }
    }

    private void timerMain_Tick(object sender, EventArgs e)
    {
        _ = webcamSize;
        if (tabClient.SelectedTab != tabClientQRCode)
        {
            if (webcamSize.Width == 0)
            {
                return;
            }
            decimal num = (decimal)webcamSize.Height / (decimal)webcamSize.Width;
            string text = string.Empty;
            for (int i = 2; i < webcamSize.Height / 2; i++)
            {
                if (num * (decimal)i % 1m == 0m)
                {
                    text = i + "x" + (num * (decimal)i).ToString("N0");
                    lbWebcamProp.Text = "Tỷ lệ Webcam: " + text;
                    if (string.IsNullOrWhiteSpace(cbbRate.Text))
                    {
                        cbbRate.SelectedIndex = cbbRate.Items.IndexOf(text);
                    }
                    break;
                }
            }
            if (string.IsNullOrEmpty(text))
            {
                lbWebcamProp.Text = "Tỷ lệ Webcam: " + webcamSize.Width + "x" + webcamSize.Height;
            }
        }
        if (tabClient.SelectedTab == tabClientQRCode && !setupModel.QRCodeLoaded)
        {
            LoadQRCodeText(realFrame, loadOnly: false);
        }
    }

    private bool LoadQRCodeText(System.Drawing.Image image, bool loadOnly)
    {
        try
        {
            if (image == null)
            {
                return false;
            }
            Result result;
            using (Bitmap barcodeBitmap = new Bitmap(image))
            {
                result = new BarcodeReader
                {
                    Options = new DecodingOptions
                    {
                        PossibleFormats = new List<BarcodeFormat> { BarcodeFormat.QR_CODE },
                        TryHarder = true,
                        TryInverted = true
                    },
                    AutoRotate = true
                }.Decode(barcodeBitmap);
            }
            if (result == null)
            {
                return false;
            }
            string decoded = result.ToString().Trim();
            if (!string.IsNullOrEmpty(decoded))
            {
                if (loadOnly)
                {
                    Invoke((MethodInvoker)delegate
                    {
                        txtQRCodeDecode.Text = decoded;
                    });
                }
                else
                {
                    setupModel.QRCodeLoaded = true;
                    Invoke((MethodInvoker)delegate
                    {
                        txtQRCodeDecode.Text = decoded;
                        tabClientQRCode.Tag = "Quét lại";
                        btnCapture.Enabled = setupModel.QRCodeLoaded;
                        BarcodeWriter obj = new BarcodeWriter
                        {
                            Format = BarcodeFormat.QR_CODE
                        };
                        QrCodeEncodingOptions options = new QrCodeEncodingOptions
                        {
                            DisableECI = true,
                            CharacterSet = "UTF-8",
                            Width = picQRCodeCreate.Width,
                            Height = picQRCodeCreate.Height
                        };
                        ((IBarcodeWriter)obj).Options = options;
                        Bitmap image2 = ((IBarcodeWriter)obj).Write(decoded);
                        picQRCode.Image = image;
                        picQRCode.ImageLocation = null;
                        picQRCodeCreate.Image = image2;
                        picQRCodeCreate.ImageLocation = null;
                        btnCapture.Text = tabClient.SelectedTab.Tag.ToString();
                    });
                }
                return true;
            }
            return false;
        }
        catch
        {
            return false;
        }
    }

    private void cbbRate_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (!string.IsNullOrWhiteSpace(cbbRate.Text))
        {
            string[] array = cbbRate.Text.Split('x');
            decimal num = decimal.Parse(array[0]);
            decimal num2 = decimal.Parse(array[1]);
            decimal num3 = num / num2;
            if (!setupModel.ImageLoaded)
            {
                picWebcam.Size = new Size((int)Math.Round(baseHeight * num3, 0, MidpointRounding.AwayFromZero), (int)baseHeight);
                picWebcam.Location = new Point((int)(baseWidth - (decimal)picWebcam.Width) / 2 + Dpi.Scale(28), picWebcam.Location.Y);
            }
            _ = setupModel.QRCodeLoaded;
        }
    }

    private void btnCapture_Click(object sender, EventArgs e)
    {
        if (tabClient.SelectedTab == null)
        {
            return;
        }
        if (tabClient.SelectedTab == tabClientAvatar)
        {
            if (picWebcam.Image == null)
            {
                //ShowMessage();
                this.ShowWarningDialog(Res_Warning.ConfirmTitle, "Vui lòng kết nối webcam trước khi chụp!", UIStyle.Orange, true, 3000);
                return;
            }
            setupModel.RotateValue = 0;
            rotateOption = new RotateNearestNeighbor(setupModel.RotateValue, keepSize: false);
            setupModel.ImageLoaded = !setupModel.ImageLoaded;
            tabClientAvatar.Tag = (setupModel.ImageLoaded ? "Chụp lại" : "Chụp");
            UIButton apcButton = btnRotate;
            bool enabled = (btnCrop.Enabled = setupModel.ImageLoaded);
            apcButton.Enabled = enabled;
            if (!setupModel.ImageLoaded)
            {
                picWebcam.Image = null;
            }
        }
        else if (tabClient.SelectedTab == tabClientQRCode)
        {
            if (picWebcam.Image == null)
            {
                //ShowMessage();
                this.ShowWarningDialog(Res_Warning.ConfirmTitle, "Vui lòng kết nối webcam trước khi quét mã!", UIStyle.Orange, true, 3000);
                return;
            }
            setupModel.QRCodeLoaded = !setupModel.QRCodeLoaded;
            tabClientQRCode.Tag = (setupModel.QRCodeLoaded ? "Quét lại" : "");
            btnCapture.Enabled = setupModel.QRCodeLoaded;
        }
        btnCapture.Text = tabClient.SelectedTab.Tag.ToString();
    }

    private decimal GetImageRate(System.Drawing.Image image, bool isGetMax, bool isQRCode = false)
    {
        decimal val = (decimal)image.Width / (decimal)(isQRCode ? 180 : picWebcam.Width);
        decimal val2 = (decimal)image.Height / (decimal)(isQRCode ? 180 : picWebcam.Height);
        if (isGetMax)
        {
            return Math.Max(val, val2);
        }
        return Math.Min(val, val2);
    }

    private void btnQRCodeImage_Click(object sender, EventArgs e)
    {
        openFileQRCode.ShowDialog();
    }

    private void openFileQRCode_FileOk(object sender, CancelEventArgs e)
    {
        if (!LoadQRCodeText(GetImage(openFileQRCode.FileName), loadOnly: false))
        {
            //ShowMessage();
            this.ShowWarningDialog(Res_Warning.ConfirmTitle, "Không thể đọc mã QR từ ảnh đã chọn!", UIStyle.Orange, true, 3000);
        }
    }

    private void tabClient_SelectedIndexChanged(object sender, EventArgs e)
    {
        btnCapture.Text = tabClient.SelectedTab.Tag.ToString();
        if (tabClient.SelectedTab != tabClientQRCode)
        {
            btnCapture.Enabled = true;
            btnRotate.Visible = true;
            btnCrop.Visible = true;
        }
        else
        {
            btnCapture.Enabled = setupModel.QRCodeLoaded;
            btnRotate.Visible = false;
            btnCrop.Visible = false;
        }
    }

    private void picWebcam_MouseDown(object sender, MouseEventArgs e)
    {
        if (picWebcam.Image != null && setupModel.ImageLoaded)
        {
            if (cropProcessing)
            {
                cropRect = new Rectangle(e.X, e.Y, 0, 0);
                Invalidate();
            }
            else
            {
                DoDragDrop(picWebcam.Image, DragDropEffects.Copy);
            }
        }
    }

    private void image_DragOver(object sender, DragEventArgs e)
    {
        if (!cropProcessing)
        {
            e.Effect = DragDropEffects.Copy;
        }
    }

    private void image_DragDrop(object sender, DragEventArgs e)
    {
        if (!cropProcessing)
        {
            Bitmap image = (Bitmap)picWebcam.Image.Clone();
            ((PictureBox)sender).Image = image;
            ((PictureBox)sender).ImageLocation = null;
        }
    }

    private void btnRotate_Click(object sender, EventArgs e)
    {
        if (setupModel.ImageLoaded)
        {
            setupModel.RotateValue = rotateDefault;
            rotateOption = new RotateNearestNeighbor(setupModel.RotateValue, keepSize: true);
            if (picWebcam.Image != null && setupModel.ImageLoaded)
            {
                Bitmap image = rotateOption.Apply((Bitmap)picWebcam.Image);
                picWebcam.Image = image;
            }
        }
    }

    private void btnCrop_Click(object sender, EventArgs e)
    {
        if (setupModel.ImageLoaded && picWebcam.Image != null)
        {
            cropProcessing = !cropProcessing;
            btnCrop.Text = (cropProcessing ? "Xác nhận cắt" : "Cắt");
            if (!cropProcessing)
            {
                _ = cropRect;
                if (cropRect.Width != 0 && cropRect.Height != 0)
                {
                    decimal imageRate = GetImageRate(picWebcam.Image, isGetMax: false);
                    Bitmap image = new Crop(new Rectangle((int)((decimal)cropRect.X * imageRate), (int)((decimal)cropRect.Y * imageRate), (int)((decimal)cropRect.Width * imageRate), (int)((decimal)cropRect.Height * imageRate))).Apply((Bitmap)picWebcam.Image);
                    picWebcam.Image = image;
                    picWebcam.ImageLocation = null;
                }
            }
            else
            {
                cropRect = default(Rectangle);
            }
        }
        else
        {
            this.ShowWarningDialog(Res_Warning.ConfirmTitle, "Vui lòng chụp hoặc chọn ảnh trước khi cắt", UIStyle.Orange, true, 3000);
        }
    }

    private void picWebcam_MouseMove(object sender, MouseEventArgs e)
    {
        if (!cropProcessing || e.Button != MouseButtons.Left)
        {
            return;
        }
        int num = ((cropRect.X < e.X) ? cropRect.X : e.X);
        int num2 = ((cropRect.Y < e.Y) ? cropRect.Y : e.Y);
        int num3 = Math.Abs(e.X - cropRect.Left);
        int num4 = Math.Abs(e.Y - cropRect.Top);
        cropRect = new Rectangle(num, num2, num3, num4);
        Invalidate();
        picWebcam.Refresh();
        using Graphics graphics = picWebcam.CreateGraphics();
        using Pen pen = new Pen(Color.Red, 1f);
        graphics.DrawRectangle(pen, cropRect);
    }

    private void btnAddMoreImage_Click(object sender, EventArgs e)
    {
        openFileImage.ShowDialog();
    }

    private void openFileImage_FileOk(object sender, CancelEventArgs e)
    {
        setupModel.ImageLoaded = true;
        setupModel.RotateValue = 0;
        System.Drawing.Image image = GetImage(openFileImage.FileName);
        picWebcam.Image = image;
        decimal num = (decimal)image.Width / (decimal)image.Height;
        decimal num2 = baseWidth / baseHeight;
        decimal num3 = image.Width;
        decimal num4 = image.Height;
        if (num >= num2)
        {
            num3 = baseWidth;
            num4 = baseWidth / num;
        }
        else
        {
            num3 = num * baseHeight;
            num4 = baseHeight;
        }
        picWebcam.Width = (int)num3;
        picWebcam.Height = (int)num4;
        UIButton apcButton = btnRotate;
        bool enabled = (btnCrop.Enabled = true);
        apcButton.Enabled = enabled;
    }

    private void btnWordExport_Click(object sender, EventArgs e)
    {
        if (picAvatar.Image == null && picIdentityFront.Image == null && picIdentityBack.Image == null && picSign.Image == null && picQRCodeCreate.Image == null)
        {
            this.ShowWarningDialog(Res_Warning.ConfirmTitle, "Không có hình ảnh nào được chọn, không thể xuất file!", UIStyle.Orange, true, 3000);
            return;
        }
        if (AllowDefaultSave && Identity == IdentityDefault)
        {
            btnSave_Click(null, null);
        }
        else if (string.IsNullOrWhiteSpace(picIdentityFront.ImageLocation) || string.IsNullOrWhiteSpace(picIdentityBack.ImageLocation) || string.IsNullOrWhiteSpace(picQRCode.ImageLocation) || string.IsNullOrWhiteSpace(picQRCodeCreate.ImageLocation))
        {
            this.ShowWarningDialog(Res_Warning.ConfirmTitle, "Vui lòng lưu lại thông tin trước khi xuất file word!", UIStyle.Orange, true, 3000);
            return;
        }
        if (Models.Extensions.StringExtension.IsNullOrWhiteSpace(picIdentityFront.ImageLocation))
        {
            this.ShowWarningDialog(Res_Warning.ConfirmTitle, "Chưa có thông tin CMND mặt trước", UIStyle.Orange, true, 3000);
            return;
        }
        if (Models.Extensions.StringExtension.IsNullOrWhiteSpace(picIdentityBack.ImageLocation))
        {
            this.ShowWarningDialog(Res_Warning.ConfirmTitle, "Chưa có thông tin CMND mặt sau", UIStyle.Orange, true, 3000);
            return;
        }
        if (picIdentityFront.ImageLocation.IsNotNullAndWhiteSpace() && picIdentityFront.Image == null)
        {
            picIdentityFront.Image = GetImage(picIdentityFront.ImageLocation);
        }
        if (picIdentityBack.ImageLocation.IsNotNullAndWhiteSpace() && picIdentityBack.Image == null)
        {
            picIdentityBack.Image = GetImage(picIdentityBack.ImageLocation);
        }
        if (picQRCode.ImageLocation.IsNotNullAndWhiteSpace() && picQRCode.Image == null)
        {
            picQRCode.Image = GetImage(picQRCode.ImageLocation);
        }
        if (picQRCodeCreate.ImageLocation.IsNotNullAndWhiteSpace() && picQRCodeCreate.Image == null)
        {
            picQRCodeCreate.Image = GetImage(picQRCodeCreate.ImageLocation);
            LoadQRCodeText(picQRCodeCreate.Image, loadOnly: true);
        }
        if (string.IsNullOrWhiteSpace(Identity))
        {
            Identity = IdentityDefault;
        }
        int num = 0;
        string text = PathHelper.MapPath("Temp") + "\\" + Identity + ".docx";
        while (File.Exists(text))
        {
            num++;
            text = PathHelper.MapPath("Temp") + $"\\{Identity}_({num}).docx";
        }
        using (Docx docx = Docx.Create(text))
        {
            docx.MarginTop = 30f;
            docx.MarginRight = 80f;
            docx.MarginBottom = 30f;
            docx.MarginLeft = 80f;
            Picture p = docx.AddImage(ImageFolder + Identity + "_CMND1.jpg").CreatePicture();
            Paragraph paragraph = docx.InsertParagraph();
            paragraph.Alignment = Alignment.center;
            paragraph.Append("BẢN SAO CHỤP GIẤY TỜ:").Bold();
            Paragraph paragraph2 = paragraph.Font(printFont.FontFamily.Name).FontSize(printFont.Size);
            paragraph2.AppendLine("________________________________________________________________________");
            paragraph2.AppendLine();
            paragraph2.AppendLine();
            paragraph2.AppendPicture(p);
            paragraph2.AppendLine();
            Picture p2 = docx.AddImage(ImageFolder + Identity + "_CMND2.jpg").CreatePicture();
            Paragraph paragraph3 = docx.InsertParagraph();
            paragraph3.Alignment = Alignment.center;
            paragraph3.AppendPicture(p2);
            if (txtQRCodeDecode.Text.IsNotNullAndWhiteSpace())
            {
                Picture p3 = docx.AddImage(ImageFolder + Identity + "_QRCode.jpg").CreatePicture();
                Paragraph paragraph4 = docx.InsertParagraph();
                paragraph4.Alignment = Alignment.center;
                AppendText(paragraph4, "Thông tin mã QR Code:", printFont);
                paragraph4.AppendLine();
                paragraph4.AppendLine();
                paragraph4.AppendPicture(p3);
                paragraph4.Append("    ");
                Picture p4 = docx.AddImage(ImageFolder + Identity + "_QRCodeCreate.jpg").CreatePicture();
                paragraph4.AppendPicture(p4);
                paragraph4.AppendLine();
                AppendText(paragraph4, txtQRCodeDecode.Text, printFont);
                paragraph4.AppendLine();
                if (cbShowDescription.Checked)
                {
                    AppendText(paragraph4, txtDescription.Text.Trim() ?? "", printFont);
                    AppendText(paragraph4, dateCreateDate.Value.ToString("dd/MM/yyyy") ?? "", printFont);
                }
            }
            else if (cbShowDescription.Checked)
            {
                Paragraph paragraph5 = docx.InsertParagraph();
                paragraph5.Alignment = Alignment.center;
                AppendText(paragraph5, txtDescription.Text.Trim() ?? "", printFont);
                AppendText(paragraph5, dateCreateDate.Value.ToString("dd/MM/yyyy") ?? "", printFont);
            }
            docx.Save();
        }
        if (File.Exists(text))
        {
            Process.Start(text);
        }
        else
        {
            //ShowMessage(UtilityRes.NotFoundFile);
            this.ShowErrorDialog(Res_Warning.ErrorTitle, UtilityRes.NotFoundFile, UIStyle.Red, true, 3000);
        }
    }

    private Paragraph AppendText(Paragraph para, string txt, System.Drawing.Font font = null)
    {
        para.AppendLine();
        para.Append(txt);
        if (font != null)
        {
            para = para.Font(printFont.FontFamily.Name);
            para = para.FontSize(printFont.Size);
        }
        return para;
    }

    private void ResetImage(PictureBox pic)
    {
        pic.Image = null;
        pic.ImageLocation = null;
        pic.Refresh();
    }

    private void menuItemDelete_Click(object sender, EventArgs e)
    {
        if (sender is ToolStripMenuItem toolStripMenuItem)
        {
            Control sourceControl = ((ContextMenuStrip)toolStripMenuItem.GetCurrentParent()).SourceControl;
            if (sourceControl is PictureBox)
            {
                PictureBox pic = (PictureBox)sourceControl;
                ResetImage(pic);
            }
        }
    }

    private void menuItemCopyURL_Click(object sender, EventArgs e)
    {
        if (!(sender is ToolStripMenuItem toolStripMenuItem))
        {
            return;
        }
        Control sourceControl = ((ContextMenuStrip)toolStripMenuItem.GetCurrentParent()).SourceControl;
        if (!(sourceControl is PictureBox))
        {
            return;
        }
        PictureBox pictureBox = (PictureBox)sourceControl;
        if (string.IsNullOrWhiteSpace(pictureBox.ImageLocation))
        {
            if (pictureBox.Image != null)
            {
                if (AllowDefaultSave)
                {
                    btnSave_Click(null, null);
                    Clipboard.SetText(PathHelper.MapPath(pictureBox.ImageLocation).Replace("\\\\", "\\"));
                }
                else
                {
                    this.ShowWarningDialog(Res_Warning.ConfirmTitle, "Chưa có đường dẫn để sao chép, hãy bấm Lưu trước!", UIStyle.Orange, true, 3000);
                }
            }
            else
            {
                this.ShowWarningDialog(Res_Warning.ConfirmTitle, "Chưa có hình ảnh đếp sao chép!", UIStyle.Orange, true, 3000);
            }
        }
        else
        {
            Clipboard.SetText(PathHelper.MapPath(pictureBox.ImageLocation).Replace("\\\\", "\\"));
        }
    }

    private void SaveImage(PictureBox picture, string fileName, bool isQRCode = false)
    {
        System.Drawing.Image image = new Bitmap((int)baseWidth, (int)baseHeight);
        if (picture.Image != null)
        {
            decimal imageRate = GetImageRate(picture.Image, isGetMax: true, isQRCode);
            image = new Bitmap(picture.Image, new Size((int)((decimal)picture.Image.Width / imageRate), (int)((decimal)picture.Image.Height / imageRate)));
        }
        else
        {
            using Graphics graphics = Graphics.FromImage(image);
            using SolidBrush brush = new SolidBrush(Color.White);
            graphics.FillRectangle(brush, 0, 0, image.Width, image.Height);
        }
        image.Save(ImageFolder + fileName, ImageFormat.Jpeg);
    }

    private void btnSave_Click(object sender, EventArgs e)
    {
        if (picAvatar.Image == null && picIdentityFront.Image == null && picIdentityBack.Image == null && picSign.Image == null && picQRCodeCreate.Image == null)
        {
            if (sender != null)
            {
                this.ShowWarningDialog(Res_Warning.ConfirmTitle, "Không có hình ảnh nào được chọn, không thể lưu!", UIStyle.Orange, true, 3000);
            }
            return;
        }
        bool flag = false;
        if (Identity == IdentityDefault && sender != null)
        {
            if (string.IsNullOrWhiteSpace(txtIdentitySearch.Text))
            {
                GD_Tienich_IdentityConfirm f_Utility_IdentityConfirm = new GD_Tienich_IdentityConfirm();
                f_Utility_IdentityConfirm.Text = "Xác nhận CMND để lưu";
                f_Utility_IdentityConfirm.ErrorMessage = "Số CMND không được để trống!";
                f_Utility_IdentityConfirm.BtnConfirm.Text = "Xác nhận";
                f_Utility_IdentityConfirm.ShowDialog();
                if (!f_Utility_IdentityConfirm.IsConfirm)
                {
                    return;
                }
                Identity = f_Utility_IdentityConfirm.Result;
                flag = true;
            }
            else
            {
                if (txtIdentitySearch.Text.Trim().IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
                {
                    this.ShowWarningDialog(Res_Warning.ConfirmTitle, "Số CMND không đúng, Không thể lưu!", UIStyle.Orange, true, 3000);
                    return;
                }
                if (Identity != txtIdentitySearch.Text.Trim())
                {
                    Identity = txtIdentitySearch.Text.Trim();
                    flag = true;
                }
            }
        }
        if (Models.Extensions.StringExtension.IsNullOrWhiteSpace(picAvatar.ImageLocation) || flag)
        {
            SaveImage(picAvatar, Identity + "_Anh.jpg");
        }
        if (Models.Extensions.StringExtension.IsNullOrWhiteSpace(picSign.ImageLocation) || flag)
        {
            SaveImage(picSign, Identity + "_ChuKy.jpg");
        }
        if (Models.Extensions.StringExtension.IsNullOrWhiteSpace(picIdentityFront.ImageLocation) || flag)
        {
            SaveImage(picIdentityFront, Identity + "_CMND1.jpg");
        }
        if (Models.Extensions.StringExtension.IsNullOrWhiteSpace(picIdentityBack.ImageLocation) || flag)
        {
            SaveImage(picIdentityBack, Identity + "_CMND2.jpg");
        }
        if (Models.Extensions.StringExtension.IsNullOrWhiteSpace(picQRCode.ImageLocation) || flag)
        {
            if (setupModel.QRCodeLoaded)
            {
                SaveImage(picQRCode, Identity + "_QRCode.jpg", isQRCode: true);
            }
            else
            {
                SaveImage(new PictureBox
                {
                    Height = picQRCode.Height,
                    Width = picQRCode.Width
                }, Identity + "_QRCode.jpg", isQRCode: true);
            }
        }
        if (Models.Extensions.StringExtension.IsNullOrWhiteSpace(picQRCodeCreate.ImageLocation) || flag)
        {
            SaveImage(picQRCodeCreate, Identity + "_QRCodeCreate.jpg", isQRCode: true);
        }
        string contents = JsonHelper.Serialize(new WebcamMoreInformation
        {
            Description = txtDescription.Text.Trim(),
            CreateDate = dateCreateDate.Value
        });
        File.WriteAllText(ImageFolder + "\\" + Identity + "_MoreInformation", contents);
        if (sender != null)
        {
            if (Identity == IdentityDefault)
            {
                this.ShowSuccessDialog(Res_Warning.ConfirmTitle, "Lưu tạm dữ liệu thành công!", UIStyle.Orange, true, 3000);
            }
            else
            {
                this.ShowSuccessDialog(Res_Warning.ConfirmTitle, ClientRes.ExportClient_Success, UIStyle.Orange, true, 3000);
            }
        }
        else if (txtIdentitySearch.Text.Trim() != Identity)
        {
            txtIdentitySearch.Text = string.Empty;
        }
        if (Identity != IdentityDefault)
        {
            txtIdentitySearch.Text = Identity;
        }
        setupModel.ImageLoaded = true;
        setupModel.QRCodeLoaded = true;
        LoadAutoCompleted();
        btnSearch_Click(null, null);
    }

    private void btnOpenFolder_Click(object sender, EventArgs e)
    {
        Process.Start(ImageFolder);
    }

    private void LoadAutoCompleted()
    {
        txtIdentitySearch.AutoCompleteSource = AutoCompleteSource.CustomSource;
        string[] value = (from q in new DirectoryInfo(ImageFolder).GetFiles("*_MoreInformation")
                          select Regex.Replace(q.Name, "_MoreInformation$", "")).ToArray();
        txtIdentitySearch.AutoCompleteCustomSource.Clear();
        txtIdentitySearch.AutoCompleteCustomSource.AddRange(value);
    }

    private void btnSearch_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtIdentitySearch.Text) && sender != null)
        {
            //ShowMessage();
            this.ShowWarningDialog(Res_Warning.ConfirmTitle, "Vui lòng nhập số CMND để tìm kiếm!", UIStyle.Orange, true, 3000);
            return;
        }
        if (string.IsNullOrWhiteSpace(Identity))
        {
            Identity = IdentityDefault;
        }
        txtQRCodeDecode.Text = string.Empty;
        FileInfo[] files = new DirectoryInfo(ImageFolder).GetFiles(txtIdentitySearch.Text.Trim() + "*");
        string identity = txtIdentitySearch.Text;
        if (AllowDefaultSave && Models.Extensions.StringExtension.IsNullOrWhiteSpace(identity))
        {
            identity = Identity;
        }
        bool flag = false;
        FileInfo[] array = files;
        foreach (FileInfo obj in array)
        {
            if (obj.Name == identity + "_Anh.jpg")
            {
                picAvatar.ImageLocation = ImageFolder + identity + "_Anh.jpg";
                flag = true;
                picAvatar.Image = GetImage(picAvatar.ImageLocation);
            }
            if (obj.Name == identity + "_ChuKy.jpg")
            {
                picSign.ImageLocation = ImageFolder + identity + "_ChuKy.jpg";
                flag = true;
                picSign.Image = GetImage(picSign.ImageLocation);
            }
            if (obj.Name == identity + "_CMND1.jpg")
            {
                picIdentityFront.ImageLocation = ImageFolder + identity + "_CMND1.jpg";
                flag = true;
                picIdentityFront.Image = GetImage(picIdentityFront.ImageLocation);
            }
            if (obj.Name == identity + "_CMND2.jpg")
            {
                picIdentityBack.ImageLocation = ImageFolder + identity + "_CMND2.jpg";
                flag = true;
                picIdentityBack.Image = GetImage(picIdentityBack.ImageLocation);
            }
            if (obj.Name == identity + "_QRCode.jpg")
            {
                picQRCode.ImageLocation = ImageFolder + identity + "_QRCode.jpg";
                flag = true;
                picQRCode.Image = GetImage(picQRCode.ImageLocation);
            }
            if (obj.Name == identity + "_QRCodeCreate.jpg")
            {
                picQRCodeCreate.ImageLocation = ImageFolder + identity + "_QRCodeCreate.jpg";
                flag = true;
                picQRCodeCreate.Image = GetImage(picQRCodeCreate.ImageLocation);
                LoadQRCodeText(picQRCodeCreate.Image, loadOnly: true);
            }
            if (obj.Name == identity + "_MoreInformation")
            {
                string json = File.ReadAllText(ImageFolder + identity + "_MoreInformation");
                try
                {
                    WebcamMoreInformation webcamMoreInformation = JsonHelper.Deserialize<WebcamMoreInformation>(json);
                    dateCreateDate.Value = webcamMoreInformation.CreateDate;
                }
                catch
                {
                    dateCreateDate.Value = DateTime.Now;
                }
                flag = true;
            }
        }
        if (flag)
        {
            Identity = identity;
            setupModel.ImageLoaded = true;
            setupModel.QRCodeLoaded = true;
            tabClientAvatar.Tag = "Chụp lại";
            tabClientQRCode.Tag = "Quét lại";
            btnCapture.Text = tabClient.SelectedTab.Tag.ToString();
        }
        else if (sender != null)
        {
            this.ShowWarningDialog(Res_Warning.ConfirmTitle, "Không tìm thấy số CMND: " + identity, UIStyle.Orange, true, 3000);
        }
    }

    private void btnPrint_Click(object sender, EventArgs e)
    {
        if (picAvatar.Image == null && picIdentityFront.Image == null && picIdentityBack.Image == null && picSign.Image == null && picQRCodeCreate.Image == null)
        {
            this.ShowWarningDialog(Res_Warning.ConfirmTitle, "Không có hình ảnh nào được chọn, không thể in!", UIStyle.Orange, true, 3000);
            return;
        }
        if (AllowDefaultSave)
        {
            btnSave_Click(null, null);
        }
        else if (string.IsNullOrWhiteSpace(picIdentityFront.ImageLocation) || string.IsNullOrWhiteSpace(picIdentityBack.ImageLocation) || string.IsNullOrWhiteSpace(picQRCode.ImageLocation) || string.IsNullOrWhiteSpace(picQRCodeCreate.ImageLocation))
        {
            this.ShowWarningDialog(Res_Warning.ConfirmTitle, "Vui lòng lưu lại thông tin trước khi in", UIStyle.Orange, true, 3000);
            return;
        }
        if (Models.Extensions.StringExtension.IsNullOrWhiteSpace(picIdentityFront.ImageLocation))
        {
            this.ShowWarningDialog(Res_Warning.ConfirmTitle, "Chưa có thông tin CMND mặt trước", UIStyle.Orange, true, 3000);
            return;
        }
        if (Models.Extensions.StringExtension.IsNullOrWhiteSpace(picIdentityBack.ImageLocation))
        {
            this.ShowWarningDialog(Res_Warning.ConfirmTitle, "Chưa có thông tin CMND mặt sau", UIStyle.Orange, true, 3000);
            return;
        }
        if (picIdentityFront.ImageLocation.IsNotNullAndWhiteSpace() && picIdentityFront.Image == null)
        {
            picIdentityFront.Image = GetImage(picIdentityFront.ImageLocation);
        }
        if (picIdentityBack.ImageLocation.IsNotNullAndWhiteSpace() && picIdentityBack.Image == null)
        {
            picIdentityBack.Image = GetImage(picIdentityBack.ImageLocation);
        }
        if (picQRCode.ImageLocation.IsNotNullAndWhiteSpace() && picQRCode.Image == null)
        {
            picQRCode.Image = GetImage(picQRCode.ImageLocation);
        }
        if (picQRCodeCreate.ImageLocation.IsNotNullAndWhiteSpace() && picQRCodeCreate.Image == null)
        {
            picQRCodeCreate.Image = GetImage(picQRCodeCreate.ImageLocation);
            LoadQRCodeText(picQRCodeCreate.Image, loadOnly: true);
        }
        images[0] = picIdentityFront.Image;
        images[1] = picIdentityBack.Image;
        images[2] = picQRCode.Image;
        images[3] = picQRCodeCreate.Image;
        for (int i = 0; i < images.Length; i++)
        {
            if (images[i] == null)
            {
                images[i] = new Bitmap(picWebcam.Width, picWebcam.Height);
            }
        }
        printDocumentMain.DocumentName = Identity;
        printDocumentMain.Print();
    }

    private void printDocumentMain_PrintPage(object sender, PrintPageEventArgs e)
    {
        StringFormat stringFormat = new StringFormat();
        stringFormat.LineAlignment = StringAlignment.Center;
        stringFormat.Alignment = StringAlignment.Center;
        int num = 650;
        int num2 = e.PageSettings.PaperSize.Width;
        e.Graphics.DrawString("BẢN SAO CHỤP GIẤY TỜ:", printFontBold, Brushes.Black, num2 / 2, 30f, stringFormat);
        e.Graphics.DrawString("________________________________________________________________________", printFontBold, Brushes.Black, num2 / 2, 45f, stringFormat);
        e.Graphics.DrawImage(images[0], getx(num2, images[0].Width), 70);
        e.Graphics.DrawImage(images[1], getx(num2, images[1].Width), images[0].Height + 100);
        if (txtQRCodeDecode.Text.IsNotNullAndWhiteSpace())
        {
            e.Graphics.DrawString("Thông tin mã QRCode:", printFont, Brushes.Black, 330f, images[0].Height + images[1].Height + 130);
            SizeF sizeF = e.Graphics.MeasureString(txtQRCodeDecode.Text, printFont, num);
            int num3 = (int)Math.Round(sizeF.Height / 20f, 0, MidpointRounding.AwayFromZero);
            e.Graphics.DrawImage(images[2], getx(num2, images[2].Width + images[3].Width + 10), images[0].Height + images[1].Height + 158);
            e.Graphics.DrawImage(images[3], images[2].Width + getx(num2, images[2].Width + images[3].Width + 10) + 20, images[0].Height + images[1].Height + 168);
            int num4 = Math.Max(images[2].Height, images[3].Height);
            if (num3 > 1)
            {
                int num5 = txtQRCodeDecode.Text.IndexOf(' ', txtQRCodeDecode.Text.Length / 2);
                if (num5 < 0)
                {
                    num5 = txtQRCodeDecode.Text.Length / 2;
                }
                string s = txtQRCodeDecode.Text.Substring(0, num5);
                string s2 = txtQRCodeDecode.Text.Substring(num5);
                e.Graphics.DrawString(s, printFont, Brushes.Black, num2 / 2, (float)(images[0].Height + images[1].Height + num4) + sizeF.Height + 170f, stringFormat);
                e.Graphics.DrawString(s2, printFont, Brushes.Black, num2 / 2, (float)(images[0].Height + images[1].Height + num4) + sizeF.Height + 190f, stringFormat);
            }
            else
            {
                e.Graphics.DrawString(txtQRCodeDecode.Text, printFont, Brushes.Black, num2 / 2, images[0].Height + images[1].Height + num4 + 170, stringFormat);
            }
            if (cbShowDescription.Checked)
            {
                SizeF sizeF2 = e.Graphics.MeasureString(txtDescription.Text, printFont, num2 / 2);
                e.Graphics.DrawString(txtDescription.Text, printFont, Brushes.Black, num2 / 2, (float)(images[0].Height + images[1].Height + num4) + sizeF.Height + sizeF.Height + 180f, stringFormat);
                e.Graphics.DrawString(dateCreateDate.Value.ToString("dd/MM/yyyy"), printFont, Brushes.Black, num2 / 2, (float)(images[0].Height + images[1].Height + num4) + sizeF.Height + sizeF.Height + sizeF2.Height + 190f, stringFormat);
            }
        }
        else if (cbShowDescription.Checked)
        {
            SizeF sizeF3 = e.Graphics.MeasureString(txtDescription.Text, printFont, e.PageSettings.PaperSize.Width);
            e.Graphics.DrawString(txtDescription.Text, printFont, Brushes.Black, num2 / 2, images[0].Height + images[1].Height + 158, stringFormat);
            e.Graphics.DrawString(dateCreateDate.Value.ToString("dd/MM/yyyy"), printFont, Brushes.Black, num2 / 2, (float)(images[0].Height + images[1].Height) + sizeF3.Height + 168f, stringFormat);
        }
    }

    private int getx(int pageWith, int objWith)
    {
        return pageWith / 2 - objWith / 2;
    }

    private System.Drawing.Image GetImage(string url)
    {
        if (!File.Exists(url))
        {
            return null;
        }
        using FileStream stream = new FileStream(url, FileMode.Open);
        return System.Drawing.Image.FromStream(stream);
    }

    private void btnAddNew_Click(object sender, EventArgs e)
    {
        ResetImage(picAvatar);
        ResetImage(picSign);
        ResetImage(picIdentityFront);
        ResetImage(picIdentityBack);
        ResetImage(picQRCode);
        ResetImage(picQRCodeCreate);
        Identity = IdentityDefault;
        setupModel.ImageLoaded = false;
        setupModel.QRCodeLoaded = false;
        tabClientAvatar.Tag = "Chụp";
        tabClientQRCode.Tag = "";
        btnCapture.Text = tabClient.SelectedTab.Tag.ToString();
        dateCreateDate.Value = DateTime.Now;
        txtIdentitySearch.Text = string.Empty;
        txtQRCodeDecode.Text = string.Empty;
        btnDelete_Click(null, null);
    }

    private void txtIdentitySearch_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Return)
        {
            btnSearch_Click(null, null);
            e.Handled = true;
        }
    }

    private void btnEditDescription_Click(object sender, EventArgs e)
    {
        GD_Tienich_IdentityConfirm f_Utility_IdentityConfirm = new GD_Tienich_IdentityConfirm();
        f_Utility_IdentityConfirm.Text = "Nhập nội dung bổ sung";
        f_Utility_IdentityConfirm.BtnConfirm.Text = "Lưu";
        f_Utility_IdentityConfirm.BtnConfirm.Width = Dpi.Scale(80);
        f_Utility_IdentityConfirm.Result = txtDescription.Text;
        f_Utility_IdentityConfirm.BtnConfirm.Location = new Point(f_Utility_IdentityConfirm.BtnConfirm.Location.X + Dpi.Scale(30), f_Utility_IdentityConfirm.BtnConfirm.Location.Y);
        f_Utility_IdentityConfirm.ShowDialog();
        if (f_Utility_IdentityConfirm.IsConfirm)
        {
            txtDescription.Text = f_Utility_IdentityConfirm.Result;
            string contents = JsonHelper.Serialize(new WebcamMoreInformation
            {
                Description = txtDescription.Text.Trim(),
                CreateDate = DateTime.Now,
                ShowDescription = cbShowDescription.Checked
            });
            File.WriteAllText(ImageFolder + "\\Description", contents);
        }
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        if (!(Identity == IdentityDefault) && ShowDeleteConfirm("thông tin số CMND: " + Identity) != DialogResult.Yes)
        {
            return;
        }
        FileInfo[] files = new DirectoryInfo(ImageFolder).GetFiles(txtIdentitySearch.Text.Trim() + "*");
        foreach (FileInfo fileInfo in files)
        {
            if (fileInfo.Name == Identity + "_Anh.jpg")
            {
                fileInfo.Delete();
            }
            if (fileInfo.Name == Identity + "_ChuKy.jpg")
            {
                fileInfo.Delete();
            }
            if (fileInfo.Name == Identity + "_CMND1.jpg")
            {
                fileInfo.Delete();
            }
            if (fileInfo.Name == Identity + "_CMND2.jpg")
            {
                fileInfo.Delete();
            }
            if (fileInfo.Name == Identity + "_QRCode.jpg")
            {
                fileInfo.Delete();
            }
            if (fileInfo.Name == Identity + "_QRCodeCreate.jpg")
            {
                fileInfo.Delete();
            }
            if (fileInfo.Name == Identity + "_MoreInformation")
            {
                fileInfo.Delete();
            }
        }
        if (sender != null)
        {
            btnAddNew_Click(null, null);
        }
    }

    private void cbShowDescription_CheckedChanged(object sender, EventArgs e)
    {
        string contents = JsonHelper.Serialize(new WebcamMoreInformation
        {
            Description = txtDescription.Text.Trim(),
            CreateDate = DateTime.Now,
            ShowDescription = cbShowDescription.Checked
        });
        File.WriteAllText(ImageFolder + "\\Description", contents);
    }

    private void cbAutoConnect_CheckedChanged(object sender, EventArgs e)
    {
        if (GD.Properties.Main.Default.AutoConnectWebcam != cbAutoConnect.Checked)
        {
            GD.Properties.Main.Default.AutoConnectWebcam = cbAutoConnect.Checked;
            GD.Properties.Main.Default.Save();
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.Tienich.GD_Tienich_QRCodeScan));
        this.picWebcam = new System.Windows.Forms.PictureBox();
        this.cbbCamera = new System.Windows.Forms.ComboBox();
        this.lbWebcam = new System.Windows.Forms.Label();
        this.btnCameraConnect = new Controls.Controls.Button_5491();
        this.cbbRate = new System.Windows.Forms.ComboBox();
        this.tabClient = new Sunny.UI.UITabControl();
        this.tabClientAvatar = new System.Windows.Forms.TabPage();
        this.btnAddMoreImage = new Sunny.UI.UIButton();
        this.label5 = new System.Windows.Forms.Label();
        this.lbWebcamProp = new System.Windows.Forms.Label();
        this.picIdentityBack = new System.Windows.Forms.PictureBox();
        this.contextMenuMain = new System.Windows.Forms.ContextMenuStrip(this.components);
        this.menuItemDelete = new System.Windows.Forms.ToolStripMenuItem();
        this.menuItemCopyURL = new System.Windows.Forms.ToolStripMenuItem();
        this.label4 = new System.Windows.Forms.Label();
        this.picIdentityFront = new System.Windows.Forms.PictureBox();
        this.label3 = new System.Windows.Forms.Label();
        this.picSign = new System.Windows.Forms.PictureBox();
        this.lbAvatar = new System.Windows.Forms.Label();
        this.picAvatar = new System.Windows.Forms.PictureBox();
        this.tabClientQRCode = new System.Windows.Forms.TabPage();
        this.label7 = new System.Windows.Forms.Label();
        this.picQRCodeCreate = new System.Windows.Forms.PictureBox();
        this.btnQRCodeImage = new Sunny.UI.UIButton();
        this.txtQRCodeDecode = new System.Windows.Forms.RichTextBox();
        this.label1 = new System.Windows.Forms.Label();
        this.picQRCode = new System.Windows.Forms.PictureBox();
        this.lbCMND = new System.Windows.Forms.Label();
        this.txtIdentitySearch = new Controls.Controls.TextBox_MB();
        this.btnSearch = new Controls.Controls.Button_5491();
        this.btnOpenFolder = new Controls.Controls.Button_5491();
        this.btnCapture = new Sunny.UI.UIButton();
        this.btnRotate = new Sunny.UI.UIButton();
        this.btnCrop = new Sunny.UI.UIButton();
        this.flowLayoutPanel1 = new Sunny.UI.UIFlowLayoutPanel();
        this.btnSave = new Sunny.UI.UIButton();
        this.lbComment = new System.Windows.Forms.Label();
        this.btnPrint = new Sunny.UI.UIButton();
        this.btnWordExport = new Sunny.UI.UIButton();
        this.timerMain = new System.Windows.Forms.Timer(this.components);
        this.openFileQRCode = new System.Windows.Forms.OpenFileDialog();
        this.flowLayoutPanel2 = new Sunny.UI.UIFlowLayoutPanel();
        this.btnDelete = new Sunny.UI.UIButton();
        this.label6 = new System.Windows.Forms.Label();
        this.dateCreateDate = new Sunny.UI.UIDatePicker();
        this.txtDescription = new Controls.Controls.TextBox_MB();
        this.btnSaveAllPicture = new Controls.Controls.Button_5491();
        this.openFileImage = new System.Windows.Forms.OpenFileDialog();
        this.printPreviewDialogMain = new System.Windows.Forms.PrintPreviewDialog();
        this.printDocumentMain = new System.Drawing.Printing.PrintDocument();
        this.btnAddNew = new Controls.Controls.Button_5491();
        this.btnEditDescription = new Controls.Controls.Button_5491();
        //this.cbShowDescription = new System.Windows.Forms.CheckBox();
        this.cbShowDescription = new Controls.Controls.CheckBox_5491();
        this.cbAutoConnect = new Controls.Controls.CheckBox_5491();
        ((System.ComponentModel.ISupportInitialize)this.picWebcam).BeginInit();
        this.tabClient.SuspendLayout();
        this.tabClientAvatar.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)this.picIdentityBack).BeginInit();
        this.contextMenuMain.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)this.picIdentityFront).BeginInit();
        ((System.ComponentModel.ISupportInitialize)this.picSign).BeginInit();
        ((System.ComponentModel.ISupportInitialize)this.picAvatar).BeginInit();
        this.tabClientQRCode.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)this.picQRCodeCreate).BeginInit();
        ((System.ComponentModel.ISupportInitialize)this.picQRCode).BeginInit();
        this.flowLayoutPanel1.SuspendLayout();
        this.flowLayoutPanel2.SuspendLayout();
        base.SuspendLayout();
        this.picWebcam.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.picWebcam.BackColor = System.Drawing.Color.LightGray;
        this.picWebcam.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.picWebcam.Location = new System.Drawing.Point(28, 49);
        this.picWebcam.Name = "picWebcam";
        this.picWebcam.Size = new System.Drawing.Size(320, 240);
        this.picWebcam.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        this.picWebcam.TabIndex = 0;
        this.picWebcam.TabStop = false;
        this.picWebcam.MouseDown += new System.Windows.Forms.MouseEventHandler(picWebcam_MouseDown);
        this.picWebcam.MouseMove += new System.Windows.Forms.MouseEventHandler(picWebcam_MouseMove);
        this.cbbCamera.DisplayMember = "Name";
        this.cbbCamera.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cbbCamera.FormattingEnabled = true;
        this.cbbCamera.Location = new System.Drawing.Point(97, 35);
        this.cbbCamera.Margin = new System.Windows.Forms.Padding(4);
        this.cbbCamera.Name = "cbbCamera";
        this.cbbCamera.Size = new System.Drawing.Size(330, 26);
        this.cbbCamera.TabIndex = 1;
        this.cbbCamera.ValueMember = "MonikerString";
        this.lbWebcam.AutoSize = true;
        this.lbWebcam.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f);
        this.lbWebcam.Location = new System.Drawing.Point(9, 16);
        this.lbWebcam.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
        this.lbWebcam.Name = "lbWebcam";
        this.lbWebcam.Size = new System.Drawing.Size(65, 16);
        this.lbWebcam.TabIndex = 2;
        this.lbWebcam.Text = "Webcam:";
        this.btnCameraConnect.ButtonType = global::Controls.Controls.ButtonType.Play;
        this.btnCameraConnect.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this.btnCameraConnect.Location = new System.Drawing.Point(430, 12);
        this.btnCameraConnect.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
        this.btnCameraConnect.Name = "btnCameraConnect";
        this.btnCameraConnect.Size = new System.Drawing.Size(150, 24);
        this.btnCameraConnect.TabIndex = 3;
        this.btnCameraConnect.Text = "Kết nối Webcam";
        this.btnCameraConnect.Click += new System.EventHandler(btnCameraConnect_Click);
        this.cbbRate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cbbRate.FormattingEnabled = true;
        this.cbbRate.Items.AddRange(new object[3] { "1x1", "3x2", "4x3" });
        this.cbbRate.Location = new System.Drawing.Point(262, 6);
        this.cbbRate.Margin = new System.Windows.Forms.Padding(4, 6, 4, 4);
        this.cbbRate.Name = "cbbRate";
        this.cbbRate.Size = new System.Drawing.Size(85, 26);
        this.cbbRate.TabIndex = 4;
        this.cbbRate.SelectedIndexChanged += new System.EventHandler(cbbRate_SelectedIndexChanged);
        this.tabClient.TabPageTextAlignment = HorizontalAlignment.Center;
        this.tabClient.TabBackColor = Color.FromArgb(235, 243, 255);
        this.tabClient.TabSelectedColor = Color.FromArgb(80, 160, 255);
        this.tabClient.TabSelectedForeColor = Color.FromArgb(8, 8, 8);
        this.tabClient.TabSelectedHighColor = Color.FromArgb(51, 153, 51);
        this.tabClient.TabUnSelectedColor = Color.FromArgb(235,243,255);
        this.tabClient.TabUnSelectedForeColor = Color.FromArgb(209, 192, 192);
        this.tabClient.Controls.Add(this.tabClientAvatar);
        this.tabClient.Controls.Add(this.tabClientQRCode);
        this.tabClient.Location = new System.Drawing.Point(12, 105);
        this.tabClient.Name = "tabClient";
        this.tabClient.SelectedIndex = 0;
        this.tabClient.Size = new System.Drawing.Size(784, 332);
        this.tabClient.ItemSize = new System.Drawing.Size(110, 28);
        this.tabClient.TabIndex = 6;
        
        this.tabClient.SelectedIndexChanged += new System.EventHandler(tabClient_SelectedIndexChanged);
        this.tabClientAvatar.Controls.Add(this.btnAddMoreImage);
        this.tabClientAvatar.Controls.Add(this.label5);
        this.tabClientAvatar.Controls.Add(this.lbWebcamProp);
        this.tabClientAvatar.Controls.Add(this.picIdentityBack);
        this.tabClientAvatar.Controls.Add(this.label4);
        this.tabClientAvatar.Controls.Add(this.picIdentityFront);
        this.tabClientAvatar.Controls.Add(this.label3);
        this.tabClientAvatar.Controls.Add(this.picSign);
        this.tabClientAvatar.Controls.Add(this.lbAvatar);
        this.tabClientAvatar.Controls.Add(this.picAvatar);
        this.tabClientAvatar.Controls.Add(this.picWebcam);
        this.tabClientAvatar.BackColor = Color.FromArgb(235, 243, 255);
        this.tabClientAvatar.Location = new System.Drawing.Point(4, 27);
        this.tabClientAvatar.Name = "tabClientAvatar";
        this.tabClientAvatar.Padding = new System.Windows.Forms.Padding(3);
        this.tabClientAvatar.Size = new System.Drawing.Size(776, 301);
        this.tabClientAvatar.TabIndex = 0;
        this.tabClientAvatar.Tag = "Chụp";
        this.tabClientAvatar.Text = "Ảnh";
        this.tabClientAvatar.UseVisualStyleBackColor = false;
        this.btnAddMoreImage.Location = new System.Drawing.Point(213, 12);
        this.btnAddMoreImage.Name = "btnAddMoreImage";
        this.btnAddMoreImage.Size = new System.Drawing.Size(133, 32);
        this.btnAddMoreImage.TabIndex = 21;
        this.btnAddMoreImage.Text = "Chọn ảnh khác";
        this.btnAddMoreImage.Radius = 10;
        this.btnAddMoreImage.Click += new System.EventHandler(btnAddMoreImage_Click);
        this.label5.AutoSize = true;
        this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this.label5.Location = new System.Drawing.Point(576, 151);
        this.label5.Name = "label5";
        this.label5.Size = new System.Drawing.Size(91, 15);
        this.label5.TabIndex = 8;
        this.label5.Text = "CMND mặt sau";
        this.lbWebcamProp.AutoSize = true;
        this.lbWebcamProp.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
        this.lbWebcamProp.Location = new System.Drawing.Point(28, 23);
        this.lbWebcamProp.Name = "lbWebcamProp";
        this.lbWebcamProp.Size = new System.Drawing.Size(107, 18);
        this.lbWebcamProp.TabIndex = 20;
        this.lbWebcamProp.Text = "Tỷ lệ Webcam:";
        this.picIdentityBack.BackColor = System.Drawing.Color.LightGray;
        this.picIdentityBack.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
        this.picIdentityBack.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.picIdentityBack.ContextMenuStrip = this.contextMenuMain;
        this.picIdentityBack.Location = new System.Drawing.Point(579, 169);
        this.picIdentityBack.Name = "picIdentityBack";
        this.picIdentityBack.Size = new System.Drawing.Size(184, 120);
        this.picIdentityBack.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        this.picIdentityBack.TabIndex = 7;
        this.picIdentityBack.TabStop = false;
        this.contextMenuMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.menuItemDelete, this.menuItemCopyURL });
        this.contextMenuMain.Name = "contextMenuMain";
        this.contextMenuMain.Size = new System.Drawing.Size(184, 48);
        this.menuItemDelete.Name = "menuItemDelete";
        this.menuItemDelete.Size = new System.Drawing.Size(183, 22);
        this.menuItemDelete.Text = "Xóa ảnh";
        this.menuItemDelete.Click += new System.EventHandler(menuItemDelete_Click);
        this.menuItemCopyURL.Name = "menuItemCopyURL";
        this.menuItemCopyURL.Size = new System.Drawing.Size(183, 22);
        this.menuItemCopyURL.Text = "Sao chép đường dẫn";
        this.menuItemCopyURL.Click += new System.EventHandler(menuItemCopyURL_Click);
        this.label4.AutoSize = true;
        this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this.label4.Location = new System.Drawing.Point(379, 151);
        this.label4.Name = "label4";
        this.label4.Size = new System.Drawing.Size(98, 15);
        this.label4.TabIndex = 6;
        this.label4.Text = "CMND mặt trước";
        this.picIdentityFront.BackColor = System.Drawing.Color.LightGray;
        this.picIdentityFront.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
        this.picIdentityFront.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.picIdentityFront.ContextMenuStrip = this.contextMenuMain;
        this.picIdentityFront.Location = new System.Drawing.Point(382, 169);
        this.picIdentityFront.Name = "picIdentityFront";
        this.picIdentityFront.Size = new System.Drawing.Size(184, 120);
        this.picIdentityFront.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        this.picIdentityFront.TabIndex = 5;
        this.picIdentityFront.TabStop = false;
        this.label3.AutoSize = true;
        this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this.label3.Location = new System.Drawing.Point(576, 5);
        this.label3.Name = "label3";
        this.label3.Size = new System.Drawing.Size(43, 15);
        this.label3.TabIndex = 4;
        this.label3.Text = "Chữ ký";
        this.picSign.BackColor = System.Drawing.Color.LightGray;
        this.picSign.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
        this.picSign.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.picSign.ContextMenuStrip = this.contextMenuMain;
        this.picSign.Location = new System.Drawing.Point(579, 23);
        this.picSign.Name = "picSign";
        this.picSign.Size = new System.Drawing.Size(184, 120);
        this.picSign.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        this.picSign.TabIndex = 3;
        this.picSign.TabStop = false;
        this.lbAvatar.AutoSize = true;
        this.lbAvatar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this.lbAvatar.Location = new System.Drawing.Point(379, 5);
        this.lbAvatar.Name = "lbAvatar";
        this.lbAvatar.Size = new System.Drawing.Size(58, 15);
        this.lbAvatar.TabIndex = 2;
        this.lbAvatar.Text = "Ảnh chụp";
        this.picAvatar.BackColor = System.Drawing.Color.LightGray;
        this.picAvatar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.picAvatar.ContextMenuStrip = this.contextMenuMain;
        this.picAvatar.Location = new System.Drawing.Point(382, 23);
        this.picAvatar.Name = "picAvatar";
        this.picAvatar.Size = new System.Drawing.Size(184, 120);
        this.picAvatar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        this.picAvatar.TabIndex = 1;
        this.picAvatar.TabStop = false;
        this.tabClientQRCode.Controls.Add(this.label7);
        this.tabClientQRCode.Controls.Add(this.picQRCodeCreate);
        this.tabClientQRCode.Controls.Add(this.btnQRCodeImage);
        this.tabClientQRCode.Controls.Add(this.txtQRCodeDecode);
        this.tabClientQRCode.Controls.Add(this.label1);
        this.tabClientQRCode.Controls.Add(this.picQRCode);
        this.tabClientQRCode.Location = new System.Drawing.Point(4, 27);
        this.tabClientQRCode.BackColor = Color.FromArgb(235, 243, 255);
        this.tabClientQRCode.Name = "tabClientQRCode";
        this.tabClientQRCode.Padding = new System.Windows.Forms.Padding(3);
        this.tabClientQRCode.Size = new System.Drawing.Size(776, 301);
        this.tabClientQRCode.TabIndex = 4;
        this.tabClientQRCode.Tag = "";
        this.tabClientQRCode.Text = "   QR Code   ";
        this.tabClientQRCode.UseVisualStyleBackColor = false;
        this.label7.AutoSize = true;
        this.label7.ForeColor = System.Drawing.Color.Red;
        this.label7.Location = new System.Drawing.Point(11, 8);
        this.label7.Name = "label7";
        this.label7.Size = new System.Drawing.Size(265, 18);
        this.label7.TabIndex = 28;
        this.label7.Text = "Di chuyển WC để quét QR Code...";
        this.picQRCodeCreate.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.picQRCodeCreate.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
        this.picQRCodeCreate.BackColor = Color.FromArgb(235, 243, 255);
        this.picQRCodeCreate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.picQRCodeCreate.ContextMenuStrip = this.contextMenuMain;
        this.picQRCodeCreate.Location = new System.Drawing.Point(301, 115);
        this.picQRCodeCreate.Name = "picQRCodeCreate";
        this.picQRCodeCreate.Size = new System.Drawing.Size(180, 180);
        this.picQRCodeCreate.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        this.picQRCodeCreate.TabIndex = 5;
        this.picQRCodeCreate.TabStop = false;
        this.btnQRCodeImage.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
        this.btnQRCodeImage.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this.btnQRCodeImage.Location = new System.Drawing.Point(488, 116);
        this.btnQRCodeImage.Margin = new System.Windows.Forms.Padding(4);
        this.btnQRCodeImage.Name = "btnQRCodeImage";
        this.btnQRCodeImage.Size = new System.Drawing.Size(144, 28);
        this.btnQRCodeImage.TabIndex = 4;
        this.btnQRCodeImage.Text = "Chọn ảnh QRCode";
        this.btnQRCodeImage.Radius = 10;
        this.btnQRCodeImage.Click += new System.EventHandler(btnQRCodeImage_Click);
        this.txtQRCodeDecode.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
        this.txtQRCodeDecode.BackColor = Color.FromArgb(235, 243, 255);//System.Drawing.SystemColors.ControlLightLight;
        this.txtQRCodeDecode.Location = new System.Drawing.Point(301, 24);
        this.txtQRCodeDecode.Name = "txtQRCodeDecode";
        this.txtQRCodeDecode.ReadOnly = true;
        this.txtQRCodeDecode.ShortcutsEnabled = false;
        this.txtQRCodeDecode.Size = new System.Drawing.Size(469, 85);
        this.txtQRCodeDecode.TabIndex = 3;
        this.txtQRCodeDecode.Text = "";
        this.label1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
        this.label1.AutoSize = true;
        this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this.label1.Location = new System.Drawing.Point(305, 5);
        this.label1.Name = "label1";
        this.label1.Size = new System.Drawing.Size(137, 16);
        this.label1.TabIndex = 2;
        this.label1.Text = "Kết quả đọc QR Code";
        this.picQRCode.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.picQRCode.BackColor = Color.FromArgb(235, 243, 255);
        this.picQRCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.picQRCode.Location = new System.Drawing.Point(5, 5);
        this.picQRCode.Name = "picQRCode";
        this.picQRCode.Size = new System.Drawing.Size(290, 290);
        this.picQRCode.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        this.picQRCode.TabIndex = 1;
        this.picQRCode.TabStop = false;
        this.lbCMND.AutoSize = true;
        this.lbCMND.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f);
        this.lbCMND.Location = new System.Drawing.Point(9, 75);
        this.lbCMND.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
        this.lbCMND.Name = "lbCMND";
        this.lbCMND.Size = new System.Drawing.Size(70, 16);
        this.lbCMND.TabIndex = 7;
        this.lbCMND.Text = "Số CMND:";
        this.txtIdentitySearch.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
        this.txtIdentitySearch.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
        this.txtIdentitySearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this.txtIdentitySearch.Label = null;
        this.txtIdentitySearch.Location = new System.Drawing.Point(98, 68);
        this.txtIdentitySearch.Name = "txtIdentitySearch";
        this.txtIdentitySearch.Size = new System.Drawing.Size(329, 26);
        this.txtIdentitySearch.TabIndex = 8;
        this.txtIdentitySearch.KeyDown += new System.Windows.Forms.KeyEventHandler(txtIdentitySearch_KeyDown);
        this.btnSearch.ButtonType = global::Controls.Controls.ButtonType.Search;
        this.btnSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this.btnSearch.Location = new System.Drawing.Point(432, 67);
        this.btnSearch.Name = "btnSearch";
        this.btnSearch.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
        this.btnSearch.Size = new System.Drawing.Size(117, 28);
        this.btnSearch.TabIndex = 9;
        this.btnSearch.Text = "Tìm kiếm";
        this.btnSearch.Click += new System.EventHandler(btnSearch_Click);
        this.btnOpenFolder.ButtonType = global::Controls.Controls.ButtonType.OpenFolder;
        this.btnOpenFolder.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this.btnOpenFolder.Location = new System.Drawing.Point(668, 67);
        this.btnOpenFolder.Name = "btnOpenFolder";
        this.btnOpenFolder.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
        this.btnOpenFolder.Size = new System.Drawing.Size(124, 28);
        this.btnOpenFolder.TabIndex = 10;
        this.btnOpenFolder.Text = "Mở thư mục";
        this.btnOpenFolder.Click += new System.EventHandler(btnOpenFolder_Click);
        this.btnCapture.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this.btnCapture.Location = new System.Drawing.Point(3, 3);
        this.btnCapture.Name = "btnCapture";
        this.btnCapture.Size = new System.Drawing.Size(80, 32);
        this.btnCapture.TabIndex = 11;
        this.btnCapture.Text = "Chụp";
        this.btnCapture.Radius = 10;
        this.btnCapture.Click += new System.EventHandler(btnCapture_Click);
        this.btnRotate.Enabled = false;
        this.btnRotate.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this.btnRotate.Location = new System.Drawing.Point(89, 3);
        this.btnRotate.Name = "btnRotate";
        this.btnRotate.Size = new System.Drawing.Size(80, 32);
        this.btnRotate.TabIndex = 12;
        this.btnRotate.Text = "Xoay";
        this.btnRotate.Radius = 10;
        this.btnRotate.Click += new System.EventHandler(btnRotate_Click);
        this.btnCrop.Enabled = false;
        this.btnCrop.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this.btnCrop.Location = new System.Drawing.Point(175, 3);
        this.btnCrop.Name = "btnCrop";
        this.btnCrop.Size = new System.Drawing.Size(80, 32);
        this.btnCrop.TabIndex = 13;
        this.btnCrop.Text = "Cắt";
        this.btnCrop.Radius = 10;
        this.btnCrop.Click += new System.EventHandler(btnCrop_Click);
        this.flowLayoutPanel1.Controls.Add(this.btnCapture);
        this.flowLayoutPanel1.Controls.Add(this.btnRotate);
        this.flowLayoutPanel1.Controls.Add(this.btnCrop);
        this.flowLayoutPanel1.Controls.Add(this.cbbRate);
        this.flowLayoutPanel1.Location = new System.Drawing.Point(14, 440);
        this.flowLayoutPanel1.Name = "flowLayoutPanel1";
        this.flowLayoutPanel1.Size = new System.Drawing.Size(360, 42);
        this.flowLayoutPanel1.TabIndex = 15;
        this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this.btnSave.Location = new System.Drawing.Point(3, 3);
        this.btnSave.Name = "btnSave";
        this.btnSave.Size = new System.Drawing.Size(55, 32);
        this.btnSave.TabIndex = 15;
        this.btnSave.Text = "Lưu";
        this.btnSave.Radius = 10;
        this.btnSave.Click += new System.EventHandler(btnSave_Click);
        this.lbComment.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f);
        this.lbComment.Location = new System.Drawing.Point(13, 491);
        this.lbComment.Name = "lbComment";
        this.lbComment.Size = new System.Drawing.Size(755, 68);
        this.lbComment.TabIndex = 16;
        this.lbComment.Text = resources.GetString("lbComment.Text");
        this.lbComment.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.btnPrint.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
        this.btnPrint.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this.btnPrint.Location = new System.Drawing.Point(64, 3);
        this.btnPrint.Name = "btnPrint";
        this.btnPrint.Size = new System.Drawing.Size(150, 32);
        this.btnPrint.TabIndex = 17;
        this.btnPrint.Text = "In CMND, QR code";
        this.btnPrint.Radius = 10;
        this.btnPrint.Click += new System.EventHandler(btnPrint_Click);
        this.btnWordExport.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
        this.btnWordExport.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this.btnWordExport.Location = new System.Drawing.Point(220, 3);
        this.btnWordExport.Name = "btnWordExport";
        this.btnWordExport.Size = new System.Drawing.Size(106, 32);
        this.btnWordExport.TabIndex = 18;
        this.btnWordExport.Text = "Xuất file word";
        this.btnWordExport.Radius = 10;
        this.btnWordExport.Click += new System.EventHandler(btnWordExport_Click);
        this.timerMain.Interval = 400;
        this.timerMain.Tick += new System.EventHandler(timerMain_Tick);
        this.openFileQRCode.Filter = "|*.png;*.jpg";
        this.openFileQRCode.FileOk += new System.ComponentModel.CancelEventHandler(openFileQRCode_FileOk);
        this.flowLayoutPanel2.Controls.Add(this.btnSave);
        this.flowLayoutPanel2.Controls.Add(this.btnPrint);
        this.flowLayoutPanel2.Controls.Add(this.btnWordExport);
        this.flowLayoutPanel2.Controls.Add(this.btnDelete);
        this.flowLayoutPanel2.Location = new System.Drawing.Point(395, 440);
        this.flowLayoutPanel2.Name = "flowLayoutPanel2";
        this.flowLayoutPanel2.Size = new System.Drawing.Size(400, 42);
        this.flowLayoutPanel2.TabIndex = 20;
        this.btnDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this.btnDelete.Location = new System.Drawing.Point(332, 3);
        this.btnDelete.Name = "btnDelete";
        this.btnDelete.Size = new System.Drawing.Size(52, 32);
        this.btnDelete.TabIndex = 19;
        this.btnDelete.Text = "Xóa";
        this.btnDelete.Radius = 10;
        this.btnDelete.Click += new System.EventHandler(btnDelete_Click);
        this.label6.AutoSize = true;
        this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f);
        this.label6.Location = new System.Drawing.Point(369, 110);
        this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
        this.label6.Name = "label6";
        this.label6.Size = new System.Drawing.Size(43, 16);
        this.label6.TabIndex = 21;
        this.label6.Text = "Ngày:";
        this.label6.Visible = false;
        this.dateCreateDate.DateFormat = "dd/MM/yyyy";
        //this.dateCreateDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
        this.dateCreateDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this.dateCreateDate.Location = new System.Drawing.Point(417, 106);
        this.dateCreateDate.Name = "dateCreateDate";
        this.dateCreateDate.Size = new System.Drawing.Size(112, 24);
        this.dateCreateDate.TabIndex = 22;
        this.txtDescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this.txtDescription.Label = null;
        this.txtDescription.Location = new System.Drawing.Point(532, 106);
        this.txtDescription.Name = "txtDescription";
        this.txtDescription.ReadOnly = true;
        this.txtDescription.Size = new System.Drawing.Size(214, 25);
        this.txtDescription.TabIndex = 24;
        this.txtDescription.Text = "ĐÃ ĐỐI CHIẾU BẢN GỐC";
        this.btnSaveAllPicture.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
        this.btnSaveAllPicture.ButtonType = global::Controls.Controls.ButtonType.None;
        this.btnSaveAllPicture.Symbol = 0;
        this.btnSaveAllPicture.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this.btnSaveAllPicture.Location = new System.Drawing.Point(1124, 714);
        this.btnSaveAllPicture.Margin = new System.Windows.Forms.Padding(6);
        this.btnSaveAllPicture.Name = "btnSaveAllPicture";
        this.btnSaveAllPicture.Size = new System.Drawing.Size(176, 44);
        this.btnSaveAllPicture.TabIndex = 19;
        this.btnSaveAllPicture.Text = "Lưu tất cả ảnh";
        this.openFileImage.Filter = "|*.png;*.jpg";
        this.openFileImage.FileOk += new System.ComponentModel.CancelEventHandler(openFileImage_FileOk);
        this.printPreviewDialogMain.AutoScrollMargin = new System.Drawing.Size(0, 0);
        this.printPreviewDialogMain.AutoScrollMinSize = new System.Drawing.Size(0, 0);
        this.printPreviewDialogMain.ClientSize = new System.Drawing.Size(400, 300);
        this.printPreviewDialogMain.Document = this.printDocumentMain;
        this.printPreviewDialogMain.Enabled = true;
        this.printPreviewDialogMain.Icon = (System.Drawing.Icon)resources.GetObject("printPreviewDialogMain.Icon");
        this.printPreviewDialogMain.Name = "printPreviewDialogMain";
        this.printPreviewDialogMain.ShowIcon = false;
        this.printPreviewDialogMain.Visible = false;
        this.printDocumentMain.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(printDocumentMain_PrintPage);
        this.btnAddNew.ButtonType = global::Controls.Controls.ButtonType.Add;
        this.btnAddNew.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this.btnAddNew.Location = new System.Drawing.Point(554, 67);
        this.btnAddNew.Name = "btnAddNew";
        this.btnAddNew.Size = new System.Drawing.Size(109, 28);
        this.btnAddNew.TabIndex = 26;
        this.btnAddNew.Text = "Tạo mới";
        this.btnAddNew.Click += new System.EventHandler(btnAddNew_Click);
        this.btnEditDescription.ButtonType = global::Controls.Controls.ButtonType.Setting;
        this.btnEditDescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this.btnEditDescription.Location = new System.Drawing.Point(749, 104);
        this.btnEditDescription.Name = "btnEditDescription";
        this.btnEditDescription.Size = new System.Drawing.Size(45, 26);
        this.btnEditDescription.TabIndex = 27;
        this.btnEditDescription.Click += new System.EventHandler(btnEditDescription_Click);
        this.cbShowDescription.AutoSize = true;
        this.cbShowDescription.Checked = true;
        //this.cbShowDescription.CheckState = System.Windows.Forms.CheckState.Checked;
        this.cbShowDescription.Checked = true;
        this.cbShowDescription.ForeColor = System.Drawing.Color.Blue;
        this.cbShowDescription.Location = new System.Drawing.Point(243, 108);
        this.cbShowDescription.Name = "cbShowDescription";
        this.cbShowDescription.Size = new System.Drawing.Size(167, 22);
        this.cbShowDescription.TabIndex = 22;
        this.cbShowDescription.Label = "Bổ sung thêm ngày:";
        //this.cbShowDescription.UseVisualStyleBackColor = true;
        this.cbShowDescription.CheckedChanged += new System.EventHandler(cbShowDescription_CheckedChanged);
        this.cbAutoConnect.AutoSize = true;
        this.cbAutoConnect.Location = new System.Drawing.Point(590, 35);
        this.cbAutoConnect.Name = "cbAutoConnect";
        this.cbAutoConnect.Size = new System.Drawing.Size(200, 22);
        this.cbAutoConnect.TabIndex = 28;
        this.cbAutoConnect.Label = "Tự động kết nối webcam";
        this.cbAutoConnect.CheckedChanged += new System.EventHandler(cbAutoConnect_CheckedChanged);
        base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
        base.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
        base.ClientSize = new System.Drawing.Size(808, 534);
        base.Controls.Add(this.cbAutoConnect);
        base.Controls.Add(this.label6);
        base.Controls.Add(this.cbShowDescription);
        base.Controls.Add(this.btnEditDescription);
        base.Controls.Add(this.btnAddNew);
        base.Controls.Add(this.txtDescription);
        base.Controls.Add(this.dateCreateDate);
        base.Controls.Add(this.flowLayoutPanel2);
        base.Controls.Add(this.btnCameraConnect);
        base.Controls.Add(this.btnSaveAllPicture);
        base.Controls.Add(this.lbComment);
        base.Controls.Add(this.flowLayoutPanel1);
        base.Controls.Add(this.btnOpenFolder);
        base.Controls.Add(this.btnSearch);
        base.Controls.Add(this.txtIdentitySearch);
        base.Controls.Add(this.lbCMND);
        base.Controls.Add(this.tabClient);
        base.Controls.Add(this.lbWebcam);
        base.Controls.Add(this.cbbCamera);
        this.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f);
        base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        base.Margin = new System.Windows.Forms.Padding(4);
        base.MaximizeBox = false;
        base.Name = "F_Utility_QRCodeScan";
        this.Text = "Chụp ảnh, chữ ký, CMND/CCCD, scan QR Code";
        base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(F_Utility_QRCodeScan_FormClosing);
        base.Load += new System.EventHandler(F_Utility_QRCodeScan_Load);
        ((System.ComponentModel.ISupportInitialize)this.picWebcam).EndInit();
        this.tabClient.ResumeLayout(false);
        this.tabClientAvatar.ResumeLayout(false);
        this.tabClientAvatar.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)this.picIdentityBack).EndInit();
        this.contextMenuMain.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)this.picIdentityFront).EndInit();
        ((System.ComponentModel.ISupportInitialize)this.picSign).EndInit();
        ((System.ComponentModel.ISupportInitialize)this.picAvatar).EndInit();
        this.tabClientQRCode.ResumeLayout(false);
        this.tabClientQRCode.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)this.picQRCodeCreate).EndInit();
        ((System.ComponentModel.ISupportInitialize)this.picQRCode).EndInit();
        this.flowLayoutPanel1.ResumeLayout(false);
        this.flowLayoutPanel2.ResumeLayout(false);
        base.ResumeLayout(false);
        base.PerformLayout();
    }
}
