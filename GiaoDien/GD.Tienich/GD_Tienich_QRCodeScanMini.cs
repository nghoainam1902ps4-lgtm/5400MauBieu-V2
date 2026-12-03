using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using AForge.Video;
using AForge.Video.DirectShow;
using Controls.Controls;
using Controls.Forms;
using GD.Properties;
using Ninject;
using Ninject.Parameters;
using Models.Extensions;
using Models.Helpers;
using Models.Interfaces.Core;
using Models.Models.Core;
using Models.Models.Utility;
using Models.ResourceFiles.Messages;
using Sunny.UI;
using ZXing;
using ZXing.Common;
using Dpi = Controls.Helpers.DpiHelper;

namespace GD.Tienich;

public class GD_Tienich_QRCodeScanMini : BaseForm
{
    private FilterInfoCollection infoCollection;

    private VideoCaptureDevice videoDevice;

    private WebCamSetupModel setupModel;

    private Bitmap realFrame;

    private const int QrLeverMax = 1;

    private List<QRCodeConfigModel> _qRCodeConfigs;

    private List<QRCodeImageModel> _webcamImageModels = new List<QRCodeImageModel>();

    private IContainer components;

    private ComboBox_5491 cbbCamera;

    private LabelMB lbWebcam;

    private Button_5491 btnCameraConnect;

    private PictureBox picQRCode;

    private Timer timerMain;

    private Button_5491 btnQRCodeImage;

    private OpenFileDialog openFileQRCode;

    private Button_5491 btnSaveAllPicture;

    private Label label7;

    private Button_5491 btnConfirm;

    private GroupBox grbQRCode;

    private Button_5491 btnContinue;

    private Btn_Switch cbAutoConnect;

    private Button_5491 btnStop;

    private FlowLayoutPanel pnQrCodes;

    private Grid5491 grid;

    private LabelMB lbQrCodeScanFor;

    private DataGridViewTextBoxColumn colOutsiteCode;

    private DataGridViewTextBoxColumn colInsiteCode;

    private DataGridViewTextBoxColumn colValue;

    private Label label1;

    public Action<Dictionary<int, Dictionary<string, string>>> ConfirmFunc { get; set; }

    private bool _buildingPanels;

    public GD_Tienich_QRCodeScanMini()
    {
        InitializeComponent();
        // Công tắc "Tự động kết nối webcam" tự co giãn theo chữ (AutoSize, neo phải) nên có thể lấn sang trái
        // (nhất là khi phóng to 125%): luôn xếp nút Kết nối ngay bên trái công tắc, ô chọn webcam co lại cho vừa.
        LayoutTopBar();
        cbAutoConnect.SizeChanged += (s, e) => LayoutTopBar();
    }

    private void LayoutTopBar()
    {
        int gap = Dpi.Scale(8);
        btnCameraConnect.Left = cbAutoConnect.Left - gap - btnCameraConnect.Width;
        cbbCamera.Width = Math.Max(Dpi.Scale(150), btnCameraConnect.Left - gap - cbbCamera.Left);
    }

    public void Init(List<QRCodeConfigModel> qRCodeConfigs)
    {
        _qRCodeConfigs = qRCodeConfigs;
        _buildingPanels = true;
        foreach (var item in (from q in _qRCodeConfigs
                              group q by new { q.GroupId, q.GroupName }).ToList())
        {
            Panel panelQR = getPanelQR(item.ToList());
            pnQrCodes.Controls.Add(panelQR);
        }
        if (pnQrCodes.Controls.Count > 0)
        {
            var firstPanel = pnQrCodes.Controls[0] as Panel;
            var sw = firstPanel?.Controls["cb"] as Btn_Switch;
            if (sw != null)
            {
                sw.Checked = true;
            }
        }
        _buildingPanels = false;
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
                //ShowError("Vui lòng chọn camera");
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
            setupModel.RotateValue = 0;
            btnStop.Enabled = true;
        }
        catch (Exception ex)
        {
            cbbCamera.Enabled = true;
            btnCameraConnect.Enabled = true;
            ShowError(ex.Message);
        }
    }

    private void videoDevice_NewFrame(object sender, NewFrameEventArgs e)
    {
        // Sự kiện chạy trên luồng camera: trước đây gán thẳng PictureBox (cross-thread) và
        // không Dispose ảnh cũ (rò rỉ GDI). Nay clone rồi chuyển sang UI thread.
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
            if (!base.IsDisposed && base.WindowState != FormWindowState.Minimized && !setupModel.QRCodeLoaded)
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
        if (setupModel.QRCodeLoaded)
        {
            return;
        }
        string text = LoadQRCodeText(realFrame, fromCamera: true);
        if (!text.IsNotNullAndWhiteSpace())
        {
            return;
        }
        QRCodeImageModel item = new QRCodeImageModel
        {
            ImageName = "Webcam-" + DateTime.Now.ToString("yyyyMMdd-HHmmss"),
            QrCodeText = text
        };
        _webcamImageModels.Add(item);
        foreach (Panel item2 in pnQrCodes.Controls.OfType<Panel>().ToList())
        {
            var comboBox = item2.Controls["cbb"] as ComboBox_5491;
            if (comboBox == null) continue;
            int selectedIndex = comboBox.SelectedIndex;
            comboBox.DataSource = _webcamImageModels.Select((QRCodeImageModel q) => new QRCodeImageModel
            {
                ImageName = q.ImageName,
                QrCodeText = q.QrCodeText
            }).ToList();
            if (selectedIndex < _webcamImageModels.Count)
            {
                comboBox.SelectedIndex = selectedIndex;
            }
        }
        setupModel.QRCodeLoaded = true;
        Invoke((MethodInvoker)delegate
        {
            btnContinue.Enabled = setupModel.QRCodeLoaded;
        });
    }

    private Bitmap ImagePreprocessing(Image image, int level, bool fromCamera)
    {
        Bitmap bitmap = new Bitmap(image);
        if (fromCamera)
        {
            return bitmap;
        }
        int num = 1;
        int num2 = 160;
        Bitmap bitmap2 = new Bitmap(image.Width * num, image.Height * num);
        for (int i = 0; i < image.Width; i++)
        {
            for (int j = 0; j < image.Height; j++)
            {
                Color pixel = bitmap.GetPixel(i, j);
                int num3 = (int)(0.21 * (double)(int)pixel.R + 0.71 * (double)(int)pixel.G + 0.08 * (double)(int)pixel.B);
                float brightness = pixel.GetBrightness();
                if (level <= 0)
                {
                    if ((double)brightness < 0.25)
                    {
                        num3 = 0;
                    }
                    else if ((double)brightness > 0.56)
                    {
                        num3 = num2;
                    }
                }
                else if (level <= 1)
                {
                    if ((double)brightness < 0.35)
                    {
                        num3 = 0;
                    }
                    else if ((double)brightness > 0.56)
                    {
                        num3 = num2;
                    }
                }
                Color color = Color.FromArgb(255, num3, num3, num3);
                for (int k = 0; k < num; k++)
                {
                    for (int l = 0; l < num; l++)
                    {
                        bitmap2.SetPixel(i * num + k, j * num + l, color);
                    }
                }
            }
        }
        return bitmap2;
    }

    private string LoadQRCodeText(Image image, bool fromCamera)
    {
        try
        {
            string text = "";
            if (image == null)
            {
                return "";
            }
            int i = 0;
            Result result = null;
            for (; i <= 1; i++)
            {
                using (Bitmap barcodeBitmap = ImagePreprocessing(image, i, fromCamera))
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
                if (fromCamera || result != null || i > 1)
                {
                    break;
                }
            }
            if (result == null)
            {
                return "";
            }
            string text2 = result.ToString().Trim();
            return string.IsNullOrEmpty(text2) ? "" : text2;
        }
        catch
        {
            return "";
        }
    }

    private void LoadGridQrCode()
    {
        if (_buildingPanels) return;
        List<Panel> list = pnQrCodes.Controls
            .OfType<Panel>()
            .Where(p => p.Controls["cb"] is Btn_Switch s && s.Checked)
            .ToList();
        grid.ClearRows();
        pnQrCodes.Tag = null;
        if (list == null || list.Count <= 0)
        {
            return;
        }
        Dictionary<int, Dictionary<string, string>> dictionary = new Dictionary<int, Dictionary<string, string>>();
        int num = 0;
        foreach (Panel item in list)
        {
            QRCodeImageModel qRCodeImageModel = (item.Controls["cbb"] as ComboBox_5491)?.SelectedItem as QRCodeImageModel;
            string text = "";
            if (qRCodeImageModel != null && qRCodeImageModel.QrCodeText?.Length > 0)
            {
                text = qRCodeImageModel.QrCodeText;
            }
            List<QRCodeConfigModel> source = item.Tag as List<QRCodeConfigModel>;
            Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
            string[] array = text.Trim().Split('|');
            if (source == null || source.Count == 0) continue;
            source = source.OrderBy((QRCodeConfigModel q) => q.Index).ToList();
            foreach (QRCodeConfigModel item2 in source)
            {
                try
                {
                    dictionary2[item2.InsiteCode] = ((array.Length > item2.Index) ? array[item2.Index] : "");
                    DataGridViewRow dataGridViewRow = grid.AddRow();
                    dataGridViewRow.HeaderCell.Value = $"[{item2.GroupId}]";
                    dataGridViewRow.Cells[0].Value = item2.OutSiteCode;
                    dataGridViewRow.Cells[1].Value = item2.InsiteCode;
                    dataGridViewRow.Cells[2].Value = dictionary2[item2.InsiteCode];
                    if (num % 2 != 0)
                    {
                        dataGridViewRow.DefaultCellStyle.BackColor = Color.LightGray;
                    }
                }
                catch
                {
                }
            }
            if (source.Count > 0)
                dictionary[source[0].GroupId] = dictionary2;
            num++;
        }
        pnQrCodes.Tag = dictionary;
    }

    private void btnQRCodeImage_Click(object sender, EventArgs e)
    {
        openFileQRCode.ShowDialog();
    }

    private void openFileQRCode_FileOk(object sender, CancelEventArgs e)
    {
        string[] fileNames = openFileQRCode.FileNames;
        ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(this);
        loading.DoWork += delegate (object loadingSender, DoWorkEventArgs eLoading)
        {
            List<QRCodeImageModel> result = fileNames.Select((string q) => new QRCodeImageModel
            {
                ImageName = Path.GetFileName(q),
                QrCodeText = LoadQRCodeText(GetImage(q), fromCamera: false)
            }).ToList();
            eLoading.Result = result;
        };
        loading.RunWorkerCompleted += delegate (object loadingSender, RunWorkerCompletedEventArgs eLoading)
        {
            if (eLoading.Result is List<QRCodeImageModel> source)
            {
                List<Panel> list = pnQrCodes.Controls.OfType<Panel>().ToList();
                foreach (Panel item in list)
                {
                    if (item.Controls["cb"] is Btn_Switch sw)
                        sw.Checked = false;
                    List<QRCodeImageModel> list2 = source.Select((QRCodeImageModel q) => new QRCodeImageModel
                    {
                        ImageName = q.ImageName,
                        QrCodeText = q.QrCodeText
                    }).ToList();
                    list2.Insert(0, new QRCodeImageModel
                    {
                        ImageName = "-- Chọn để điền vào form hồ sơ --",
                        QrCodeText = ""
                    });
                    var cbb = item.Controls["cbb"] as ComboBox_5491;
                    if (cbb != null) cbb.DataSource = list2;
                }
                if (list.Count > 0)
                {
                    var firstPanel = pnQrCodes.Controls[0] as Panel;
                    var swFirst = firstPanel?.Controls["cb"] as Btn_Switch;
                    if (swFirst != null) swFirst.Checked = true;
                }
            }
        };
        loading.RunWorkerAsync();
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

    private Image GetImage(string path)
    {
        if (!File.Exists(path))
        {
            return null;
        }
        if (path.ToLower().EndsWith(".pdf"))
        {
            using (MemoryStream stream = new MemoryStream(PdfHelper.GetImage(path, 0, 3f)))
            {
                Bitmap bitmap = (Bitmap)Image.FromStream(stream);
                return bitmap.Clone(new Rectangle(1300, 570, 330, 330), bitmap.PixelFormat);
            }
        }
        using FileStream stream2 = new FileStream(path, FileMode.Open);
        return Image.FromStream(stream2);
    }

    private void btnContinue_Click(object sender, EventArgs e)
    {
        if (picQRCode.Image == null)
        {
            //ShowMessage();
            this.ShowWarningTip("Vui lòng kết nối webcam trước khi quét mã!");
            return;
        }
        setupModel.QRCodeLoaded = !setupModel.QRCodeLoaded;
        btnContinue.Enabled = setupModel.QRCodeLoaded;
    }

    private void btnConfirm_Click(object sender, EventArgs e)
    {
        if (!(pnQrCodes.Tag is Dictionary<int, Dictionary<string, string>> obj))
        {
            //ShowMessage();
            this.ShowWarningDialog(Res_Warning.ConfirmTitle, "Chưa có kết quả đọc QR Code", UIStyle.Orange, true, 3000);
            return;
        }
        ConfirmFunc?.Invoke(obj);
        Close();
    }

    private void cbAutoConnect_CheckedChanged(object sender, EventArgs e)
    {
        if (GD.Properties.Main.Default.AutoConnectWebcam != cbAutoConnect.Checked)
        {
            GD.Properties.Main.Default.AutoConnectWebcam = cbAutoConnect.Checked;
            GD.Properties.Main.Default.Save();
        }
    }

    private void btnStop_Click(object sender, EventArgs e)
    {
        cbbCamera.Enabled = true;
        setupModel.ImageLoaded = true;
        setupModel.QRCodeLoaded = true;
        videoDevice.Stop();
        timerMain.Stop();
        btnCameraConnect.Enabled = true;
        setupModel.RotateValue = 0;
        btnStop.Enabled = false;
    }

    private Panel getPanelQR(List<QRCodeConfigModel> groupConfig)
    {
        Panel panel = new Panel();
        Btn_Switch checkBox = new Btn_Switch();
        ComboBox_5491 comboBox = new ComboBox_5491();
        checkBox.AutoSize = true;
        checkBox.Dock = DockStyle.Top;
        checkBox.Location = new Point(0, 0);
        checkBox.Name = "cb";
        checkBox.Size = new Size(Dpi.Scale(250), Dpi.Scale(22));
        checkBox.TabIndex = 0;
        checkBox.Label = $"[{groupConfig.First().GroupId}] {groupConfig.First().GroupName}";
        //checkBox.UseVisualStyleBackColor = true;
        checkBox.CheckedChanged += cb_CheckedChanged;
        comboBox.Dock = DockStyle.Top;
        //comboBox.FormattingEnabled = true;
        comboBox.Location = new Point(0, Dpi.Scale(22));
        comboBox.Name = "cbb";
        comboBox.Size = new Size(Dpi.Scale(250), Dpi.Scale(26));
        comboBox.DisplayMember = "ImageName";
        comboBox.ValueMember = "ImageData";
        //comboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        comboBox.TabIndex = 1;
        comboBox.Enabled = false;
        comboBox.SelectedIndexChanged += cbb_SelectedIndexChanged;
        List<QRCodeImageModel> dataSource = new List<QRCodeImageModel>
        {
            new QRCodeImageModel
            {
                ImageName = "-- Chọn để điền vào form hồ sơ --",
                QrCodeText = ""
            }
        };
        comboBox.DataSource = dataSource;
        panel.Controls.Add(comboBox);
        panel.Controls.Add(checkBox);
        panel.Location = new Point(Dpi.Scale(3), Dpi.Scale(3));
        panel.Name = "pn";
        panel.Size = new Size(Dpi.Scale(250), Dpi.Scale(50));
        panel.TabIndex = 0;
        panel.Tag = groupConfig;
        return panel;
    }

    private void cb_CheckedChanged(object sender, EventArgs e)
    {
        if (_buildingPanels) return;
        LoadGridQrCode();
        Btn_Switch checkBox = (Btn_Switch)sender;
        ((ComboBox_5491)checkBox.Parent.Controls["cbb"]).Enabled = checkBox.Checked;
    }

    private void cbb_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (_buildingPanels) return;
        if (((Btn_Switch)((ComboBox_5491)sender).Parent.Controls["cb"]).Checked)
        {
            LoadGridQrCode();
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
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.Tienich.GD_Tienich_QRCodeScanMini));
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
        //this.cbbCamera = new System.Windows.Forms.ComboBox();
        this.cbbCamera = new Controls.Controls.ComboBox_5491();
        this.lbWebcam = new Controls.Controls.LabelMB();
        this.btnCameraConnect = new Controls.Controls.Button_5491();
        this.label7 = new System.Windows.Forms.Label();
        this.btnQRCodeImage = new Controls.Controls.Button_5491();
        this.picQRCode = new System.Windows.Forms.PictureBox();
        this.timerMain = new System.Windows.Forms.Timer(this.components);
        this.openFileQRCode = new System.Windows.Forms.OpenFileDialog();
        this.btnSaveAllPicture = new Controls.Controls.Button_5491();
        this.btnConfirm = new Controls.Controls.Button_5491();
        this.grbQRCode = new System.Windows.Forms.GroupBox();
        this.lbQrCodeScanFor = new Controls.Controls.LabelMB();
        this.grid = new Controls.Controls.Grid5491();
        this.colOutsiteCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colInsiteCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.pnQrCodes = new System.Windows.Forms.FlowLayoutPanel();
        this.btnContinue = new Controls.Controls.Button_5491();
        this.cbAutoConnect = new Controls.Controls.Btn_Switch();
        this.btnStop = new Controls.Controls.Button_5491();
        this.label1 = new System.Windows.Forms.Label();
        ((System.ComponentModel.ISupportInitialize)this.picQRCode).BeginInit();
        this.grbQRCode.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)this.grid).BeginInit();
        base.SuspendLayout();
        this.cbbCamera.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.cbbCamera.DisplayMember = "Name";
        //this.cbbCamera.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        //this.cbbCamera.FormattingEnabled = true;
        this.cbbCamera.Location = new System.Drawing.Point(82, 36);
        this.cbbCamera.Margin = new System.Windows.Forms.Padding(4);
        this.cbbCamera.Name = "cbbCamera";
        this.cbbCamera.Size = new System.Drawing.Size(420, 26);
        this.cbbCamera.TabIndex = 1;
        this.cbbCamera.ValueMember = "MonikerString";
        this.lbWebcam.AutoSize = true;
        this.lbWebcam.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f);
        this.lbWebcam.Location = new System.Drawing.Point(16, 39);
        this.lbWebcam.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
        this.lbWebcam.Name = "lbWebcam";
        this.lbWebcam.Size = new System.Drawing.Size(65, 16);
        this.lbWebcam.TabIndex = 2;
        this.lbWebcam.Text = "Webcam:";
        this.btnCameraConnect.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
        this.btnCameraConnect.ButtonType = global::Controls.Controls.ButtonType.Play;
        this.btnCameraConnect.Symbol = 361473;
        this.btnCameraConnect.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this.btnCameraConnect.Location = new System.Drawing.Point(508, 35);
        this.btnCameraConnect.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
        this.btnCameraConnect.Name = "btnCameraConnect";
        this.btnCameraConnect.Size = new System.Drawing.Size(146, 28);
        this.btnCameraConnect.TabIndex = 3;
        this.btnCameraConnect.Text = "Kết nối Webcam";
        this.btnCameraConnect.Click += new System.EventHandler(btnCameraConnect_Click);
        this.label7.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.label7.AutoSize = true;
        this.label7.ForeColor = System.Drawing.Color.Red;
        this.label7.Location = new System.Drawing.Point(24, 82);
        this.label7.Name = "label7";
        this.label7.Size = new System.Drawing.Size(268, 18);
        this.label7.TabIndex = 28;
        this.label7.Text = "Di chuyển webcam để scan QR Code...";
        this.btnQRCodeImage.ButtonType = global::Controls.Controls.ButtonType.Attach_File;
        this.btnQRCodeImage.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this.btnQRCodeImage.Location = new System.Drawing.Point(108, 24);
        this.btnQRCodeImage.Margin = new System.Windows.Forms.Padding(4);
        this.btnQRCodeImage.Name = "btnQRCodeImage";
        this.btnQRCodeImage.Size = new System.Drawing.Size(195, 28);
        this.btnQRCodeImage.TabIndex = 4;
        this.btnQRCodeImage.Text = "Chọn ảnh hoặc file PDF";
        this.btnQRCodeImage.Click += new System.EventHandler(btnQRCodeImage_Click);
        this.picQRCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.picQRCode.Location = new System.Drawing.Point(16, 78);
        this.picQRCode.Name = "picQRCode";
        this.picQRCode.Size = new System.Drawing.Size(290, 290);
        this.picQRCode.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        this.picQRCode.TabIndex = 1;
        this.picQRCode.TabStop = false;
        this.timerMain.Interval = 400;
        this.timerMain.Tick += new System.EventHandler(timerMain_Tick);
        this.openFileQRCode.Filter = "|*.pdf;*.png;*.jpg";
        this.openFileQRCode.Multiselect = true;
        this.openFileQRCode.FileOk += new System.ComponentModel.CancelEventHandler(openFileQRCode_FileOk);
        this.btnSaveAllPicture.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
        this.btnSaveAllPicture.ButtonType = global::Controls.Controls.ButtonType.None;
        this.btnSaveAllPicture.Symbol = 0;
        this.btnSaveAllPicture.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this.btnSaveAllPicture.Location = new System.Drawing.Point(1200, 714);
        this.btnSaveAllPicture.Margin = new System.Windows.Forms.Padding(6);
        this.btnSaveAllPicture.Name = "btnSaveAllPicture";
        this.btnSaveAllPicture.Size = new System.Drawing.Size(176, 44);
        this.btnSaveAllPicture.TabIndex = 19;
        this.btnSaveAllPicture.Text = "Lưu tất cả ảnh";
        this.btnConfirm.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
        this.btnConfirm.ButtonType = global::Controls.Controls.ButtonType.Done;
        this.btnConfirm.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this.btnConfirm.Location = new System.Drawing.Point(774, 470);
        this.btnConfirm.Name = "btnConfirm";
        this.btnConfirm.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
        this.btnConfirm.Size = new System.Drawing.Size(96, 32);
        this.btnConfirm.TabIndex = 0;
        this.btnConfirm.Text = "Đồng ý";
        this.btnConfirm.Click += new System.EventHandler(btnConfirm_Click);
        this.grbQRCode.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.grbQRCode.Controls.Add(this.label1);
        this.grbQRCode.Controls.Add(this.lbQrCodeScanFor);
        this.grbQRCode.Controls.Add(this.grid);
        this.grbQRCode.Controls.Add(this.pnQrCodes);
        this.grbQRCode.Controls.Add(this.label7);
        this.grbQRCode.Controls.Add(this.picQRCode);
        this.grbQRCode.Controls.Add(this.btnQRCodeImage);
        this.grbQRCode.Location = new System.Drawing.Point(12, 66);
        this.grbQRCode.Name = "grbQRCode";
        this.grbQRCode.Size = new System.Drawing.Size(858, 400);
        this.grbQRCode.TabIndex = 20;
        this.grbQRCode.TabStop = false;
        this.grbQRCode.Text = "QR Code";
        this.lbQrCodeScanFor.AutoSize = true;
        this.lbQrCodeScanFor.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this.lbQrCodeScanFor.Location = new System.Drawing.Point(312, 12);
        this.lbQrCodeScanFor.Name = "lbQrCodeScanFor";
        this.lbQrCodeScanFor.Size = new System.Drawing.Size(140, 18);
        this.lbQrCodeScanFor.TabIndex = 32;
        this.lbQrCodeScanFor.Text = "Quét QR Code cho:";
        this.grid.AllowUserToAddRows = false;
        this.grid.AllowUserToDeleteRows = false;
        this.grid.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
        this.grid.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
        this.grid.BackgroundColor = System.Drawing.Color.White;
        this.grid.ColumnHeadersHeight = 28;
        this.grid.Columns.AddRange(this.colOutsiteCode, this.colInsiteCode, this.colValue);
        this.grid.Location = new System.Drawing.Point(313, 170);
        this.grid.Name = "grid";
        this.grid.RowHeadersWidth = 60;
        dataGridViewCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        dataGridViewCellStyle.BackColor = System.Drawing.Color.White;
        this.grid.RowsDefaultCellStyle = dataGridViewCellStyle;
        this.grid.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(235, 243, 255);
        this.grid.RowTemplate.Height = 25;
        this.grid.Size = new System.Drawing.Size(538, 222);
        this.grid.TabIndex = 31;
        this.colOutsiteCode.HeaderText = "OutsiteCode";
        this.colOutsiteCode.Name = "colOutsiteCode";
        this.colOutsiteCode.Visible = false;
        this.colOutsiteCode.Width = 111;
        this.colInsiteCode.HeaderText = "Dữ liệu cấu hình";
        this.colInsiteCode.Name = "colInsiteCode";
        this.colInsiteCode.Width = 137;
        this.colValue.HeaderText = "Giá trị";
        this.colValue.Name = "colValue";
        this.colValue.Width = 72;
        this.pnQrCodes.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.pnQrCodes.AutoScroll = true;
        this.pnQrCodes.Location = new System.Drawing.Point(313, 33);
        this.pnQrCodes.Name = "pnQrCodes";
        this.pnQrCodes.Size = new System.Drawing.Size(539, 131);
        this.pnQrCodes.TabIndex = 30;
        this.btnContinue.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        this.btnContinue.ButtonType = global::Controls.Controls.ButtonType.Play;
        this.btnContinue.Enabled = false;
        this.btnContinue.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this.btnContinue.Location = new System.Drawing.Point(19, 470);
        this.btnContinue.Name = "btnContinue";
        this.btnContinue.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
        this.btnContinue.Size = new System.Drawing.Size(130, 32);
        this.btnContinue.TabIndex = 21;
        this.btnContinue.Text = "Tiếp tục quét";
        this.btnContinue.Click += new System.EventHandler(btnContinue_Click);
        this.cbAutoConnect.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
        this.cbAutoConnect.AutoSize = true;
        this.cbAutoConnect.Location = new System.Drawing.Point(663, 38);
        this.cbAutoConnect.Name = "cbAutoConnect";
        this.cbAutoConnect.Size = new System.Drawing.Size(205, 22);
        this.cbAutoConnect.TabIndex = 22;
        this.cbAutoConnect.Label = "Tự động kết nối webcam";
        this.cbAutoConnect.CheckedChanged += new System.EventHandler(cbAutoConnect_CheckedChanged);
        this.btnStop.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        this.btnStop.ButtonType = global::Controls.Controls.ButtonType.Stop;
        this.btnStop.Enabled = false;
        this.btnStop.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this.btnStop.Location = new System.Drawing.Point(155, 470);
        this.btnStop.Name = "btnStop";
        this.btnStop.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
        this.btnStop.Size = new System.Drawing.Size(193, 32);
        this.btnStop.TabIndex = 23;
        this.btnStop.Text = "Dừng kết nối Webcam";
        this.btnStop.Click += new System.EventHandler(btnStop_Click);
        this.label1.AutoSize = true;
        this.label1.ForeColor = System.Drawing.Color.Blue;
        this.label1.Location = new System.Drawing.Point(16, 57); // thẳng mép trái khung ảnh, tránh tràn sang lưới khi phóng to
        this.label1.Name = "label1";
        this.label1.Size = new System.Drawing.Size(275, 18);
        this.label1.TabIndex = 33;
        this.label1.Text = "(Có thể chọn cùng lúc nhiều ảnh, file pdf)";
        base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
        base.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
        base.ClientSize = new System.Drawing.Size(884, 511);
        base.Controls.Add(this.btnStop);
        base.Controls.Add(this.cbAutoConnect);
        base.Controls.Add(this.btnContinue);
        base.Controls.Add(this.grbQRCode);
        base.Controls.Add(this.btnConfirm);
        base.Controls.Add(this.btnCameraConnect);
        base.Controls.Add(this.btnSaveAllPicture);
        base.Controls.Add(this.lbWebcam);
        base.Controls.Add(this.cbbCamera);
        this.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f);
        base.Margin = new System.Windows.Forms.Padding(4);
        base.MaximizeBox = false;
        base.MinimizeBox = false;
        this.MinimumSize = new System.Drawing.Size(760, 450);
        base.Name = "F_Utility_QRCodeScanMini";
        this.Text = "Scan QR Code";
        base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(F_Utility_QRCodeScan_FormClosing);
        base.Load += new System.EventHandler(F_Utility_QRCodeScan_Load);
        ((System.ComponentModel.ISupportInitialize)this.picQRCode).EndInit();
        this.grbQRCode.ResumeLayout(false);
        this.grbQRCode.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)this.grid).EndInit();
        base.ResumeLayout(false);
        base.PerformLayout();
    }
}
