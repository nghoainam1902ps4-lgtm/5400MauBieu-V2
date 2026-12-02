using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using BUS.KhachHang;
using BUS.QLTep;
using BUS.Info;
using BUS.Homes;
using BUS.HoSo;
using BUS.Template;
using BUS.CapNhat;
using BUS.User;
using BUS.Tienich;
using Controls.Controls;
using Controls.Forms;
using Controls.Interfaces;
using GD.KhachHang;
using GD.QLTep;
using GD.Homes;
using GD.Hoso;
using GD.Properties;
using GD.Template;
using GD.CapNhat;
using GD.Tienich;
using log4net;
using Ninject;
using Ninject.Activation;
using Ninject.Parameters;
using Daos.KhachHang;
using Daos.QLTep;
using Daos.Info;
using Daos.Homes;
using Daos.Menu;
using Daos.HoSo;
using Daos.Template;
using Daos.CapNhat;
using Daos.User;
using Daos.Tienich;
using MSel.KhachHang;
using MSel.QLTep;
using MSel.Info;
using MSel.Homes;
using MSel.Menu;
using MSel.HoSo;
using MSel.Template;
using MSel.CapNhat;
using MSel.User;
using MSel.Tienich;
using Models.Components;
using Models.Enums;
using Models.Helpers;
using Models.Interfaces.Client;
using Models.Interfaces.Core;
using Models.Interfaces.FileManager;
using Models.Interfaces.Info;
using Models.Interfaces.Main;
using Models.Interfaces.Menu;
using Models.Interfaces.Profile;
using Models.Interfaces.Server;
using Models.Interfaces.Template;
using Models.Interfaces.Update;
using Models.Interfaces.User;
using Models.Interfaces.Utility;
using Models.Models.Core;
using Models.Models.Main;
using Models.Models.Menu;
using Models.Models.Profile;
using Models.Models.Update;
using Models.ResourceFiles.Core;
using Models.ResourceFiles.Main;
using Models.ResourceFiles.Messages;
using Sunny.UI;


namespace GD.Homes;

public class GD_Homes_Main : FormCore, IMainForm
{
    private ILog _log;

    private IUserSetting _userSetting;

    private IMainStartupBusiness _mainStartupBusiness;

    private List<ToolStripMenuItem> SearchMenuItems = new List<ToolStripMenuItem>();

    private IProfileService profileService;

    private IContainer components;

    private UIStyleManager StyleManager;

    private Menu_MB _menuMb;

    private Panel _simpleSidebar;
    private Panel _subMenuPanel;
    private Panel _subSubMenuPanel;
    private Label _sidebarVersionLabel;
    private Label _sidebarCurrentDateLabel;
    private Panel _sidebarHeader;
    private Panel _sidebarFooter;

    #region Layout Constants

    // Sidebar menu spacing
    private const int SUBMENU_HORIZONTAL_OFFSET = -7;
    private const int SUBSUBMENU_HORIZONTAL_OFFSET = 3;

    // TabControl spacing
    private const int TABCONTROL_LEFT_SPACING = 3;
    private const int TABCONTROL_RIGHT_SPACING = 3;
    private const int TABCONTROL_TOP_SPACING = 3;
    private const int TABCONTROL_BOTTOM_SPACING = 3;

    // Menu font settings
    private static readonly Font MENU_FONT = new Font("Microsoft Sans Serif", 11F, FontStyle.Regular);
    private static readonly Font SUBMENU_FONT = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular);
    private static readonly Font SUBSUBMENU_FONT = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular);

    #endregion

    private Label _subMenuScrollUpIndicator;
    private Label _subMenuScrollDownIndicator;

    private NotifyIcon _notifyIcon;

    private Timer _timer;

    private UIContextMenuStrip _menuRightClick;

    private ToolStripMenuItem _menuViewFormType;

    private ToolStripMenuItem _menuClose;

    private TabControl _tab;
    //private TabControl_5491 _tab;

    private Timer _timerMain;

    private Panel pnBottom;

    private TableLayoutPanel tableBottom;

    private Label lbCurrentDate;

    private Panel panel1;

    private Label lbVersion;

    private Label lbreDays;

    private Label lbUserName;

    private Panel panel2;

    private UILabel label1;

    private UITextBox txtSearchFormCode;

    private ToolTip toolTipMain;

    private LinkLabel _ts_HasUpdate;

    private Label lbStatus;

    private IMainService _mainService { get; set; }

    private IUpdateService _updateService { get; set; }

    public Icon TrayIcon { get; set; }

    public List<ClipboardConfigModel> ClipboardConfigs { get; set; }

    public List<QRCodeConfigModel> QRCodeConfigs { get; set; }

    public GD_Tienich_QRCodeScan QRCodeScanForm { get; set; }

    private int timeMainCount { get; set; }

    public GD_Homes_Main(ILog log)
    {
        try
        {
            FormCore.MainForm = this;
            InitializeComponent();
            _timer.Interval = 3600000;
            _log = log;
            //MauBieuIoc.Kernel.Bind<ISearchClient>().To<gd_Hoso_search_KH>();
            MauBieuIoc.Kernel.Bind<ISearchClient>().To<gd_Hoso_TimKiem_KH_New>();
            MauBieuIoc.Kernel.Bind<IFormularHelpForm>().To<gd_Tienich_formular_help>();
            MauBieuIoc.Kernel.Bind<IDocumentStore>().To<DocumentStore>();
            MauBieuIoc.Kernel.Bind<IDocViewer>().To<GD_QLTep_Manager>();
            MauBieuIoc.Kernel.Bind<IFileManagerBusiness>().To<FileManagerBusiness>();
            MauBieuIoc.Kernel.Bind<IActiveForm>().To<GD_Homes_KichHoatUD>();
            MauBieuIoc.Kernel.Bind<IManageExportColumnForm>().To<gd_column_export_list>();
            MauBieuIoc.Kernel.Bind<IUserBusiness>().To<UserBusiness>();
            MauBieuIoc.Kernel.Bind<ILoginBusiness>().To<LoginBusiness>();
            MauBieuIoc.Kernel.Bind<IProfileExportBusiness>().To<ProfileExportBusiness>();
            MauBieuIoc.Kernel.Bind<IProfileBusiness>().To<ProfileBusiness>();
            MauBieuIoc.Kernel.Bind<IUtilityReplacementBusiness>().To<UtilityReplacementBusiness>();
            MauBieuIoc.Kernel.Bind<IInfoBranchBusiness>().To<InfoBranchBusiness>();
            MauBieuIoc.Kernel.Bind<IInfoGeneralBusiness>().To<InfoGeneralBusiness>();
            MauBieuIoc.Kernel.Bind<IInfoPersonalBusiness>().To<InfoPersonalBusiness>();
            MauBieuIoc.Kernel.Bind<IClientBusiness>().To<ClientBusiness>();
            MauBieuIoc.Kernel.Bind<IClientImportBusiness>().To<ClientImportBusiness>();
            MauBieuIoc.Kernel.Bind<ITemplateExportBusiness>().To<TemplateExportBusiness>();
            MauBieuIoc.Kernel.Bind<IClientExportBusiness>().To<ClientExportBusiness>();
            MauBieuIoc.Kernel.Bind<IFileTemplate>().To<FileTemplate>();
            MauBieuIoc.Kernel.Bind<IMainImportBusiness>().To<MainImportBusiness>();
            MauBieuIoc.Kernel.Bind<IMainStartupBusiness>().To<MainStartupBusiness>();
            MauBieuIoc.Kernel.Bind<IUtilityLetterBusiness>().To<UtilityLetterBusiness>();
            MauBieuIoc.Kernel.Bind<IUpdateEnterBusiness>().To<UpdateEnterBusiness>();
            MauBieuIoc.Kernel.Bind<IImportBusiness>().To<ImportBusiness>().WithConstructorArgument("folderPath", PathHelper.MapPath("Imports"));
            MauBieuIoc.Kernel.Bind<IFileStore>().To<ServerFileStore>().WithConstructorArgument("folderPath", PathHelper.MapPath("MauHoSo"));
            MauBieuIoc.Kernel.Bind<IConnection>().ToMethod((IContext config) => new ConnectionSetting());
            MauBieuIoc.Kernel.Bind<IUpdateConfig>().ToMethod((IContext config) => new UpdateConfig
            {
                FileUpdateVersion = PathHelper.MapPath("UpdateVersion.5491"),
                FileUpdateTime = PathHelper.MapPath("UpdateInternal.5491"),
                FileUpdateCustom = PathHelper.MapPath("UpdateCustom.5491")
            });
            _userSetting = UserSetting.Init();
            MauBieuIoc.Kernel.Bind<IUserSetting>().ToMethod((IContext config) => _userSetting);
            string text = InitFolderPath(_userSetting);
            MauBieuIoc.Kernel.Bind<gd_Homes_CaiDatChung>().ToSelf().WithConstructorArgument("docFolderPath", text);
            if (string.IsNullOrEmpty(text))
            {
                //text = PathHelper.MapPath("Documents");
                text = PathHelper.MapPath("HoSoKH");
                Directory.CreateDirectory(text);
            }
            string text2 = PathHelper.MapPath("Backup");
            if (!Directory.Exists(text2))
            {
                Directory.CreateDirectory(text2);
            }
            MauBieuIoc.Kernel.Bind<GD_Homes_Backup_DuLieu>().ToSelf().WithConstructorArgument("backupPath", text2);
            MauBieuIoc.Kernel.Bind<gd_HoSo_TaoHoSo>().ToSelf().WithConstructorArgument("docFolderPath", text);
            MauBieuIoc.Kernel.Bind<gd_Timkiem_Hoso_datao>().ToSelf().WithConstructorArgument("docFolderPath", text);
            MauBieuIoc.Kernel.Bind<gd_Template_FileMauBieu_check_invalid>().ToSelf().WithConstructorArgument("docFolderPath", text);
            MauBieuIoc.Kernel.Bind<IApcMode>().To<ApcModeBusiness>();
            MauBieuIoc.Kernel.Bind<IUserService>().To<UserService>();
            MauBieuIoc.Kernel.Bind<ILoginService>().To<LoginService>();
            MauBieuIoc.Kernel.Bind<IUserRepository>().To<UserRepository>();
            MauBieuIoc.Kernel.Bind<IMainService>().To<MainService>();
            MauBieuIoc.Kernel.Bind<IMainRepository>().To<MainRepository>();
            MauBieuIoc.Kernel.Bind<IMenuService>().To<MenuService>();
            MauBieuIoc.Kernel.Bind<IMenuRepository>().To<MenuRepository>();
            MauBieuIoc.Kernel.Bind<ITemplateAssetService>().To<TemplateAssetService>();
            MauBieuIoc.Kernel.Bind<ITemplateAssetRepository>().To<TemplateAssetRepository>();
            MauBieuIoc.Kernel.Bind<ITemplateDocumentService>().To<TemplateDocumentService>();
            MauBieuIoc.Kernel.Bind<ITemplateDocumentRepository>().To<TemplateDocumentRepository>();
            MauBieuIoc.Kernel.Bind<ITemplateAttributeService>().To<TemplateAttributeService>();
            MauBieuIoc.Kernel.Bind<ITemplateAttributeRepository>().To<TemplateAttributeRepository>();
            MauBieuIoc.Kernel.Bind<ITemplateCategoryService>().To<TemplateCategoryService>();
            MauBieuIoc.Kernel.Bind<ITemplateCategoryRepository>().To<TemplateCategoryRepository>();
            MauBieuIoc.Kernel.Bind<ITemplateFolderService>().To<TemplateFolderService>();
            MauBieuIoc.Kernel.Bind<ITemplateFolderRepository>().To<TemplateFolderRepository>();
            MauBieuIoc.Kernel.Bind<ITemplateModuleService>().To<TemplateModuleService>();
            MauBieuIoc.Kernel.Bind<ITemplateModuleRepository>().To<TemplateModuleRepository>();
            MauBieuIoc.Kernel.Bind<IInfoService>().To<InfoService>();
            MauBieuIoc.Kernel.Bind<IInfoRepository>().To<InfoRepository>();
            MauBieuIoc.Kernel.Bind<IProfileService>().To<ProfileService>();
            MauBieuIoc.Kernel.Bind<IProfileRepository>().To<ProfileRepository>();
            MauBieuIoc.Kernel.Bind<IUtilityMoneyBusiness>().To<UtilityMoneyBusiness>();
            MauBieuIoc.Kernel.Bind<IFileManagerService>().To<FileManagerService>();
            MauBieuIoc.Kernel.Bind<IFileManagerRepository>().To<FileManagerRepository>();
            MauBieuIoc.Kernel.Bind<IFileService>().To<FileService>();
            MauBieuIoc.Kernel.Bind<IClientService>().To<ClientService>();
            MauBieuIoc.Kernel.Bind<IClientRepository>().To<ClientRepository>();
            MauBieuIoc.Kernel.Bind<IUpdateService>().To<UpdateService>();
            MauBieuIoc.Kernel.Bind<IUpdateRepository>().To<UpdateRepository>();
            MauBieuIoc.Kernel.Bind<IClientSearchSetupRepo>().To<UpdateRepository>();
            MauBieuIoc.Kernel.Bind<IUpdateBusiness>().To<UpdateBusiness>();
            MauBieuIoc.Kernel.Bind<ILocalSetting>().ToMethod((IContext config) => LocalSettingBusiness.Instance);
            MauBieuIoc.Kernel.Bind<IUpdateApcService>().To<UpdateApcService>();
            MauBieuIoc.Kernel.Bind<IUpdateEnterRepository>().To<UpdateEnterRepository>();
            MauBieuIoc.Kernel.Bind<IUtilityService>().To<UtilityServices>();
            MauBieuIoc.Kernel.Bind<IUtilityRepository>().To<UtilityRepository>();
        }
        catch (Exception ex)
        {
            //MessageBox.Show(, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
            this.ShowErrorDialog(Res_Warning.ErrorTitle, $"Lỗi: {ex.Message} Vui lòng cập nhật lại!\r\n{ex.InnerException}", UIStyle.Red, true, 3000);
        }
    }

    public override void Init()
    {
        // Initialize SimpleSidebar first
        InitializeSimpleSidebar();

        // Ẩn menu cũ, chỉ hiển thị sidebar
        if (_menuMb != null)
        {
            _menuMb.Visible = false;
        }

        LoadUpdate();
        UpdateStatusBar();
        GD_Homes_KhoiDong f_Main_Load = MauBieuIoc.Kernel.Get<GD_Homes_KhoiDong>(new IParameter[0]);
        f_Main_Load.LoadInit = delegate (ResponseModel<AppInitInfoModel> response)
        {
            if (response.Status == Status.Success)
            {
                LoadMenu(response.Data.Menus);
                Text = response.Data.AppTitle;
                FormCore.AppSetting.LinkUpdate = response.Data.LinkUpdate;
                FormCore.AppSetting.ProfileFontSize = response.Data.ProfileFontSize;
                FormCore.AppSetting.IsShowTab = response.Data.IsShowTab;
                FormCore.AppSetting.CheckUpdateInternal = response.Data.CheckUpdateInternal;
                FormCore.AppSetting.IsDirectPrint = response.Data.IsAutoPrint;
                FormCore.AppSetting.PrinterConfig = response.Data.PrinterConfig;

                // Reload sidebar after menu data is loaded
                ReloadSidebar();
            }
            else
            {
                if (_mainStartupBusiness == null)
                {
                    _mainStartupBusiness = MauBieuIoc.Kernel.Get<IMainStartupBusiness>(new IParameter[0]);
                }
                ResponseModel responseModel = _mainStartupBusiness.CheckDatahealth(FormCore.User);
                if (responseModel.Status == Status.Fail)
                {
                    //MessageBox.Show();
                    this.ShowWarningDialog(Res_Warning.ConfirmTitle, responseModel.Message, UIStyle.Orange, true, 3000);
                }
            }
        };
        f_Main_Load.RemainDays = UpdateDays;
        if (_userSetting.ShowAgreementForm)
        {
            f_Main_Load.CheckAgreement = delegate
            {
                //MauBieuIoc.Kernel.Get<F_Main_Agreement>(new IParameter[0]).ShowWhenStartup(this); //Hien bang agreement
            };
        }
        f_Main_Load.Ready = delegate
        {
            _timer.Start();
            GD_Homes_Backup_DuLieu formBackup = MauBieuIoc.Kernel.Get<GD_Homes_Backup_DuLieu>(new IParameter[0]);
            formBackup.AutoBackup = true;
            if (formBackup.IsNeedBackup())
            {
                formBackup.Init(backup: false, clean: true);
                GD_Homes_Backup_DuLieu f_Main_Backup_Database = formBackup;
                f_Main_Backup_Database.BackupSuccessHanlder = (GD_Homes_Backup_DuLieu.BackupSuccess)Delegate.Combine(f_Main_Backup_Database.BackupSuccessHanlder, (GD_Homes_Backup_DuLieu.BackupSuccess)delegate
                {
                    formBackup.Close();
                    if (FormCore.AppSetting.CheckUpdateInternal)
                    {
                        CheckUpdate(FormCore.AppSetting.CheckUpdateInternal);
                    }
                    _timer.Interval = _userSetting.CheckUpdateTimer * 1000 * 60;
                });
                formBackup.Show();
            }
            else
            {
                if (FormCore.AppSetting.CheckUpdateInternal)
                {
                    CheckUpdate(FormCore.AppSetting.CheckUpdateInternal);
                }
                _timer.Interval = _userSetting.CheckUpdateTimer * 1000 * 60;
            }
        };
        _mainService = MauBieuIoc.Kernel.Get<IMainService>(new IParameter[0]);
        _updateService = MauBieuIoc.Kernel.Get<IUpdateService>(new IParameter[0]);
        SetDefaultConfig();
        foreach (string item in (from q in MainRes.APCOldFiles.Split('\n')
                                 select q.Trim()).ToList())
        {
            if (File.Exists(item))
            {
                File.Delete(item);
            }
        }
        f_Main_Load.Show();
    }

    public void ReloadMenu()
    {
        IMenuService menuService = MauBieuIoc.Kernel.Get<IMenuService>(new IParameter[0]);
        LoadMenu(menuService.GetMenus(FormCore.User));

        // Reload sidebar với custom menus mới
        ReloadSidebar();
    }

    private void ReloadSidebar()
    {
        try
        {


            // Xóa tất cả controls cũ trừ header, footer và action button
            var controlsToRemove = new List<Control>();
            foreach (Control control in _simpleSidebar.Controls)
            {
                if (control is Button || (control is Panel && control.Height <= 10 && control.Name != "Header")) // Button hoặc separator, nhưng không phải header
                {
                    // Không xóa action button
                    if (control.Name != "SidebarActionButton")
                    {
                        controlsToRemove.Add(control);
                    }
                }
            }



            foreach (Control control in controlsToRemove)
            {
                _simpleSidebar.Controls.Remove(control);
                control.Dispose();
            }

            // Tạo lại menu buttons
            CreateSimpleMenuButtons();

            // Tạo lại search button nếu chưa có
            var existingActionButton = _simpleSidebar.Controls.OfType<Control>().FirstOrDefault(c => c.Name == "SidebarActionButton");
            if (existingActionButton == null)
            {
                CreateSidebarActionButton();
            }

        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error reloading sidebar: {ex.Message}");
        }
    }

    private void InitializeSimpleSidebar()
    {
        try
        {
            // Create simple panel-based sidebar với đường viền
            _simpleSidebar = new Panel();
            _simpleSidebar.BackColor = Color.FromArgb(235, 243, 255);
            _simpleSidebar.Dock = DockStyle.Left;
            _simpleSidebar.Width = 50; // Bắt đầu ở trạng thái thu gọn
            _simpleSidebar.Name = "SimpleSidebar";

            // Thêm custom đường viền cho sidebar
            _simpleSidebar.BorderStyle = BorderStyle.None; // Tắt border mặc định
            _simpleSidebar.Paint += Sidebar_Paint; // Custom paint cho border
            _simpleSidebar.Resize += Sidebar_Resize; // Vẽ lại khi thay đổi kích thước


            // Add mouse leave event for entire sidebar to handle hiding submenu when moving to header area
            _simpleSidebar.MouseEnter += SimpleSidebar_MouseEnter; // Tự động mở rộng khi hover
            _simpleSidebar.MouseLeave += SimpleSidebar_MouseLeave; // Tự động thu gọn khi rời khỏi

            // Thêm sự kiện click cho sidebar để ẩn menu khi click vào vùng trống
            _simpleSidebar.MouseClick += SimpleSidebar_MouseClick;

            // Create header
            _sidebarHeader = new Panel();
            //header.BackColor = Color.FromArgb(80, 160, 255);
            _sidebarHeader.BackColor = Color.FromArgb(235, 243, 255);
            _sidebarHeader.Height = 40;
            _sidebarHeader.Dock = DockStyle.Top;
            _sidebarHeader.Name = "SidebarHeader";

            // Thêm Paint event cho header để vẽ border
            _sidebarHeader.Paint += Header_Paint;


            //var toggleBtn = new Button();
            var toggleBtn = new UIImageButton();
            toggleBtn.Text = "";
            toggleBtn.Image = new Bitmap(IconsMenu.ic_slidebarhover, new Size(30, 30)); // Sử dụng icon ic_delete từ IconsMenu
            toggleBtn.ImageHover = new Bitmap(IconsMenu.ic_slidebar, new Size(33, 33));
            toggleBtn.ImagePress = new Bitmap(IconsMenu.ic_slidebar, new Size(30, 30));
            //toggleBtn.ImageAlign = ContentAlignment.MiddleCenter;
            //toggleBtn.ForeColor = Color.White;
            toggleBtn.BackColor = Color.Transparent;
            toggleBtn.Size = new Size(30, 30); // Giảm kích thước từ 40x40 xuống 30x30
            toggleBtn.Location = new Point(10, 5); // Căn giữa trong header 40px: (40-30)/2 = 5
            toggleBtn.Click += (s, e) => {
                // Ẩn menu trước khi toggle sidebar
                HideSubMenu();
                // Sau đó toggle sidebar
                ToggleSimpleSidebar();
            };

            // Tạo label version cho header sidebar
            _sidebarVersionLabel = new Label();
            _sidebarVersionLabel.Text = "5491 - Mẫu Biểu";
            _sidebarVersionLabel.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular);
            _sidebarVersionLabel.ForeColor = Color.Black;
            _sidebarVersionLabel.BackColor = Color.Transparent;
            _sidebarVersionLabel.AutoSize = true;
            _sidebarVersionLabel.Location = new Point(50, 12); // Căn giữa với toggleBtn: (40-font_height)/2 ≈ 12
            _sidebarVersionLabel.Name = "sidebarVersionLabel";
            _sidebarVersionLabel.Visible = false; // Ẩn khi sidebar thu gọn
            _sidebarVersionLabel.Cursor = Cursors.Hand;
            _sidebarVersionLabel.Click += (s, e) => {
                HideSubMenu();
                ToggleSimpleSidebar();
            };
            _sidebarHeader.Controls.Add(toggleBtn);
            _sidebarHeader.Controls.Add(_sidebarVersionLabel);
            _simpleSidebar.Controls.Add(_sidebarHeader);

            // Create footer for current date
            _sidebarFooter = new Panel();
            _sidebarFooter.BackColor = Color.FromArgb(235, 243, 255);
            _sidebarFooter.Height = 35;
            _sidebarFooter.Dock = DockStyle.Bottom;
            _sidebarFooter.Name = "SidebarFooter";

            // Thêm Paint event cho footer để vẽ border
            _sidebarFooter.Paint += Footer_Paint;


            // Tạo label current date cho footer sidebar
            _sidebarCurrentDateLabel = new Label();
            _sidebarCurrentDateLabel.Text = "Ngày giao dịch: " + DateTime.Today.ToShortDateString(); // Hiển thị ngày hiện tại
            _sidebarCurrentDateLabel.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular);
            _sidebarCurrentDateLabel.ForeColor = Color.Black;
            _sidebarCurrentDateLabel.BackColor = Color.Transparent;
            _sidebarCurrentDateLabel.AutoSize = false; // Đặt false để có thể căn giữa
            _sidebarCurrentDateLabel.TextAlign = ContentAlignment.MiddleCenter; // Căn giữa text
            _sidebarCurrentDateLabel.Size = new Size(180, 20); // Kích thước cố định
            _sidebarCurrentDateLabel.Location = new Point(10, 8); // Vị trí trong footer 35px
            _sidebarCurrentDateLabel.Name = "lbCurrentDate";
            _sidebarCurrentDateLabel.Visible = false; // Ẩn khi sidebar thu gọn

            _sidebarFooter.Controls.Add(_sidebarCurrentDateLabel);
            _simpleSidebar.Controls.Add(_sidebarFooter);

            // Create menu buttons
            CreateSimpleMenuButtons();

            // Add to form - đặt sidebar trước để không che khuất main content
            this.Controls.Add(_simpleSidebar);
            // Không gọi BringToFront() để sidebar không che khuất TabControl
            // _simpleSidebar.BringToFront();

            // Điều chỉnh TabControl để không bị che khuất bởi sidebar
            AdjustMainContentForSidebar();

            // Thêm event handler cho form resize để điều chỉnh layout
            this.Resize += MainForm_Resize;

            // Add button above footer after sidebar is added to form
            CreateSidebarActionButton();

            // Debug: Liệt kê tất cả controls trong sidebar
            DebugSidebarControls();


        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error initializing SimpleSidebar: {ex.Message}");
            MessageBox.Show($"Error creating sidebar: {ex.Message}", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void CreateSimpleMenuButtons()
    {
        int yPosition = 50; // Start after header (giảm từ 60 xuống 50 để gần header hơn)

        // Load custom menus from database first
        LoadCustomMenusToSidebar(ref yPosition);

        // Q/L Dữ liệu button - sử dụng Icons.ic_contact
        var btnData = CreateSimpleMenuButtonWithIcon("Q/L Dữ liệu", "Data", yPosition, Icons.ic_contact);
        btnData.Tag = new { MenuId = "Data", OriginalText = "Q/L Dữ liệu" };
        yPosition += 40;

        // Tiện ích button - sử dụng Icons.ic_mood  
        var btnUtility = CreateSimpleMenuButtonWithIcon("Tiện ích", "Utility", yPosition, Icons.ic_mood);
        btnUtility.Tag = new { MenuId = "Utility", OriginalText = "Tiện ích" };
        yPosition += 40;

        // Cài đặt ứng dụng button - sử dụng Icons.ic_setting2
        var btnSettings = CreateSimpleMenuButtonWithIcon("Cài đặt ứng dụng", "Settings", yPosition, Icons.ic_setting2);
        btnSettings.Tag = new { MenuId = "Settings", OriginalText = "Cài đặt ứng dụng" };
        yPosition += 40;

        // Thông tin button - sử dụng Icons.ic_help
        var btnInfo = CreateSimpleMenuButtonWithIcon("Hướng dẫn", "Info", yPosition, Icons.ic_help);
        btnInfo.Tag = new { MenuId = "Info", OriginalText = "Hướng dẫn" };
        yPosition += 40;



        _simpleSidebar.Controls.AddRange(new Control[] { btnData, btnUtility, btnSettings, btnInfo });

        // Thêm sự kiện click cho form để ẩn menu khi click ra ngoài sidebar
        this.MouseClick += MainForm_MouseClick;


    }

    /// <summary>
    /// Tạo button search mẫu biểu phía trên footer của sidebar
    /// </summary>
    private void CreateSidebarActionButton()
    {
        try
        {
            // Đảm bảo sidebar đã được tạo
            if (_simpleSidebar == null || _sidebarFooter == null)
            {
                Console.WriteLine("Sidebar or footer not initialized yet");
                return;
            }

            // Tạo search button cho mẫu biểu
            var SearchMauBieubtn = new Button_5491();
            SearchMauBieubtn.Text = ""; // Không có text ban đầu, sẽ được cập nhật theo trạng thái sidebar
            SearchMauBieubtn.Name = "SidebarActionButton";
            SearchMauBieubtn.ButtonType = ButtonType.Search;
            SearchMauBieubtn.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular);
            SearchMauBieubtn.ForeColor = Color.Black;
            SearchMauBieubtn.BackColor = Color.FromArgb(200, 215, 235);
            // Size sẽ được cập nhật theo trạng thái sidebar
            SearchMauBieubtn.Size = _simpleSidebar.Width > 50 ? new Size(180, 30) : new Size(30, 30);




            // Vị trí: phía trên footer - tính toán từ sidebar client area
            int footerHeight = _sidebarFooter.Height; // 35px
            int spacing = 10; // khoảng cách
            int buttonFromBottom = footerHeight + spacing + SearchMauBieubtn.Height;

            // Position button sao cho nó nằm phía trên footer
            if (_simpleSidebar.Width > 50)
            {
                SearchMauBieubtn.Text = "Tìm kiếm mẫu biểu";
                SearchMauBieubtn.Location = new Point(10, _simpleSidebar.ClientSize.Height - buttonFromBottom);
            }
            else
            {
                SearchMauBieubtn.Text = ""; // Chỉ hiển thị icon khi thu gọn
                SearchMauBieubtn.Location = new Point(10, _simpleSidebar.ClientSize.Height - buttonFromBottom);
            }
            SearchMauBieubtn.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            // Luôn hiển thị button, chỉ thay đổi text và size
            SearchMauBieubtn.Visible = true;

            // Hover effects


            // Click event
            SearchMauBieubtn.Click += (s, e) => {
                try
                {
                    // Mở form tìm kiếm hồ sơ mẫu biểu (non-modal nhưng hiển thị ở giữa)
                    var searchForm = new GD.KhachHang.gd_KhachHang_searchHS(this);
                    searchForm.Show(); // Non-modal để có thể tương tác với UI phía sau
                }
                catch (Exception clickEx)
                {
                    MessageBox.Show($"Error in button click: {clickEx.Message}", "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            // Thêm search button vào sidebar (không thêm vào footer để tránh conflict với dock)
            _simpleSidebar.Controls.Add(SearchMauBieubtn);
            SearchMauBieubtn.BringToFront(); // Đảm bảo button hiển thị trên cùng

            Console.WriteLine($"Sidebar search button created successfully at position: {SearchMauBieubtn.Location}");
            Console.WriteLine($"Sidebar size: {_simpleSidebar.Size}, Footer height: {footerHeight}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error creating sidebar action button: {ex.Message}");
            MessageBox.Show($"Error creating action button: {ex.Message}", "Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>
    /// Debug method để kiểm tra controls trong sidebar
    /// </summary>
    private void DebugSidebarControls()
    {
        try
        {
            Console.WriteLine("=== SIDEBAR CONTROLS DEBUG ===");
            Console.WriteLine($"Sidebar size: {_simpleSidebar.Size}");
            Console.WriteLine($"Sidebar location: {_simpleSidebar.Location}");
            Console.WriteLine($"Controls count: {_simpleSidebar.Controls.Count}");

            foreach (Control control in _simpleSidebar.Controls)
            {
                Console.WriteLine($"- {control.GetType().Name}: '{control.Name}' | Text: '{control.Text}' | Location: {control.Location} | Size: {control.Size} | Visible: {control.Visible}");
            }
            Console.WriteLine("=== END DEBUG ===");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in debug: {ex.Message}");
        }
    }

    /// <summary>
    /// Điều chỉnh layout của TabControl và Menu để không bị che khuất bởi sidebar
    /// </summary>
    private void AdjustMainContentForSidebar()
    {
        try
        {
            AdjustTabControl();
            AdjustMenu();
        }
        catch (Exception ex)
        {
            // Log error but don't show to user
            System.Diagnostics.Debug.WriteLine($"Error adjusting layout: {ex.Message}");
        }
    }

    private void AdjustTabControl()
    {
        if (_tab == null) return;

        _tab.Dock = DockStyle.None;
        _tab.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

        int leftMargin = _simpleSidebar.Width + TABCONTROL_LEFT_SPACING;
        int topPosition = (_menuMb?.Visible == true) ?
            _menuMb.Bottom + TABCONTROL_TOP_SPACING :
            this.Padding.Top + TABCONTROL_TOP_SPACING;
        int bottomConstraint = (pnBottom?.Visible == true) ?
            pnBottom.Top - TABCONTROL_BOTTOM_SPACING :
            this.ClientSize.Height - TABCONTROL_BOTTOM_SPACING;

        _tab.Location = new Point(leftMargin, topPosition);
        _tab.Width = this.ClientSize.Width - leftMargin - TABCONTROL_RIGHT_SPACING;
        _tab.Height = bottomConstraint - topPosition;
    }

    private void AdjustMenu()
    {
        if (_menuMb?.Visible != true) return;

        _menuMb.Dock = DockStyle.None;
        _menuMb.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

        int leftMargin = _simpleSidebar.Width + 5;
        _menuMb.Location = new Point(leftMargin, _menuMb.Location.Y);
        _menuMb.Width = this.ClientSize.Width - leftMargin - 5;
    }

    /// <summary>
    /// Event handler cho form resize để điều chỉnh layout
    /// </summary>
    private void MainForm_Resize(object sender, EventArgs e)
    {
        // Điều chỉnh lại layout khi form thay đổi kích thước
        AdjustMainContentForSidebar();
    }

    private void Sidebar_Paint(object sender, PaintEventArgs e)
    {
        // Vẽ đường viền custom cho sidebar - bao quanh toàn bộ
        Panel sidebar = sender as Panel;
        if (sidebar == null) return;

        Graphics g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        // Lấy kích thước của sidebar
        int width = sidebar.Width;
        int height = sidebar.Height;

        // Tạo pen cho đường viền - màu xám đậm, độ dày 2px
        using (Pen borderPen = new Pen(Color.FromArgb(80, 160, 255), 1))
        {
            // Vẽ đường viền bao quanh toàn bộ sidebar
            Rectangle borderRect = new Rectangle(0, 0, width - 1, height - 1);
            g.DrawRectangle(borderPen, borderRect);


        }
    }

    private void Sidebar_Resize(object sender, EventArgs e)
    {
        // Vẽ lại sidebar khi thay đổi kích thước
        Panel sidebar = sender as Panel;
        sidebar?.Invalidate(); // Trigger Paint event

        // Cập nhật tất cả menu buttons khi resize
        foreach (Control control in _simpleSidebar.Controls)
        {
            if (control is Button btn && btn.Name != "SidebarActionButton")
            {
                if (_simpleSidebar.Width > 50)
                {
                    // Sidebar mở rộng - khôi phục text gốc và vị trí bình thường
                    var menuTag = btn.Tag;
                    string originalText = "";

                    // Khôi phục text gốc từ Tag
                    if (menuTag != null && menuTag.GetType().GetProperty("OriginalText") != null)
                    {
                        originalText = menuTag.GetType().GetProperty("OriginalText").GetValue(menuTag, null)?.ToString();
                    }
                    else if (menuTag != null && menuTag.GetType().GetProperty("MenuData") != null)
                    {
                        var menuData = menuTag.GetType().GetProperty("MenuData").GetValue(menuTag, null);
                        if (menuData != null)
                        {
                            var titleProperty = menuData.GetType().GetProperty("Title");
                            if (titleProperty != null)
                            {
                                originalText = titleProperty.GetValue(menuData, null)?.ToString();
                            }
                        }
                    }
                    else if (menuTag is string menuId)
                    {
                        // Fallback cho menu cố định
                        switch (menuId)
                        {
                            case "Data": originalText = "Q/L Dữ liệu"; break;
                            case "Utility": originalText = "Tiện ích"; break;
                            case "Settings": originalText = "Cài đặt ứng dụng"; break;
                            case "Info": originalText = "Hướng dẫn"; break;
                            case "Custom": originalText = "Custom Menu"; break;
                        }
                    }

                    if (!string.IsNullOrEmpty(originalText))
                    {
                        btn.Text = originalText;
                    }

                    btn.TextAlign = ContentAlignment.MiddleLeft;
                    btn.ImageAlign = ContentAlignment.MiddleLeft;
                    btn.Width = 180;
                    btn.Location = new Point(10, btn.Location.Y);
                }
                else
                {
                    // Sidebar thu gọn - chỉ hiển thị icon và căn giữa
                    btn.Text = "";
                    btn.TextAlign = ContentAlignment.MiddleCenter;
                    btn.ImageAlign = ContentAlignment.MiddleCenter;
                    btn.Width = 40;
                    btn.Location = new Point(5, btn.Location.Y); // Căn giữa
                }
            }
        }

        // Cập nhật SearchMauBieubtn khi resize
        var SearchMauBieubtn = _simpleSidebar.Controls.OfType<Control>().FirstOrDefault(c => c.Name == "SidebarActionButton");
        if (SearchMauBieubtn != null)
        {
            if (_simpleSidebar.Width > 50)
            {
                // Sidebar mở rộng - hiển thị text và icon
                SearchMauBieubtn.Text = "Tìm kiếm mẫu biểu";
                SearchMauBieubtn.Size = new Size(180, 30);
                SearchMauBieubtn.Location = new Point(10, SearchMauBieubtn.Location.Y);
            }
            else
            {
                // Sidebar thu gọn - chỉ hiển thị icon và căn giữa
                SearchMauBieubtn.Text = "";
                SearchMauBieubtn.Size = new Size(30, 30);
                SearchMauBieubtn.Location = new Point(10, SearchMauBieubtn.Location.Y); // Căn giữa
            }
            SearchMauBieubtn.Visible = true; // Luôn hiển thị
        }
    }

    private void Header_Paint(object sender, PaintEventArgs e)
    {
        // Vẽ đường viền cho header panel
        Panel header = sender as Panel;
        if (header == null) return;

        Graphics g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        int width = header.Width;
        int height = header.Height;

        // Tạo pen cho đường viền header - màu xám đậm, độ dày 2px
        using (Pen borderPen = new Pen(Color.FromArgb(80, 160, 255), 1))
        {
            // Vẽ border: top, left, right (không vẽ bottom vì sẽ nối với content)
            g.DrawLine(borderPen, 0, 0, width - 1, 0);           // Top
            g.DrawLine(borderPen, 0, 0, 0, height - 1);          // Left
            g.DrawLine(borderPen, width - 1, 0, width - 1, height - 1); // Right


        }
    }

    private void Footer_Paint(object sender, PaintEventArgs e)
    {
        // Vẽ đường viền cho footer panel
        Panel footer = sender as Panel;
        if (footer == null) return;

        Graphics g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        int width = footer.Width;
        int height = footer.Height;

        // Tạo pen cho đường viền footer - màu xám đậm, độ dày 2px
        using (Pen borderPen = new Pen(Color.FromArgb(80, 160, 255), 1))
        {
            // Vẽ border: bottom, left, right (không vẽ top vì sẽ nối với content)
            g.DrawLine(borderPen, 0, height - 1, width - 1, height - 1); // Bottom
            g.DrawLine(borderPen, 0, 0, 0, height - 1);                  // Left
            g.DrawLine(borderPen, width - 1, 0, width - 1, height - 1);  // Right


        }
    }

    private void SubMenu_Paint(object sender, PaintEventArgs e)
    {
        // Vẽ đường viền cho submenu panel
        Panel submenu = sender as Panel;
        if (submenu == null) return;

        Graphics g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        int width = submenu.Width;
        int height = submenu.Height;

        // Tạo pen cho đường viền submenu - màu xanh dương (80,160,255), độ dày 1px
        using (Pen borderPen = new Pen(Color.FromArgb(80, 160, 255), 1))
        {
            // Vẽ đường viền bao quanh toàn bộ submenu (bao gồm cả scroll indicators)
            Rectangle borderRect = new Rectangle(0, 0, width - 1, height - 1);
            g.DrawRectangle(borderPen, borderRect);




        }
    }

    private void SubSubMenu_Paint(object sender, PaintEventArgs e)
    {
        // Vẽ đường viền cho sub-submenu panel
        Panel subsubmenu = sender as Panel;
        if (subsubmenu == null) return;

        Graphics g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        int width = subsubmenu.Width;
        int height = subsubmenu.Height;

        // Tạo pen cho đường viền sub-submenu - màu xanh dương (80,160,255), độ dày 2px
        using (Pen borderPen = new Pen(Color.FromArgb(80, 160, 255), 1))
        {
            // Vẽ đường viền bao quanh toàn bộ sub-submenu
            Rectangle borderRect = new Rectangle(0, 0, width - 1, height - 1);
            g.DrawRectangle(borderPen, borderRect);


        }
    }

    private void LoadCustomMenusToSidebar(ref int yPosition)
    {
        try
        {


            // Kiểm tra FormCore.User
            if (FormCore.User == null)
            {

                return;
            }



            // Lấy danh sách menu từ database - tương tự như trong LoadMenu()
            IMenuService menuService = MauBieuIoc.Kernel.Get<IMenuService>(new IParameter[0]);


            List<MenuModel> menus = menuService.GetMenus(FormCore.User);




            if (menus != null && menus.Count > 0)
            {

                foreach (MenuModel menu in menus)
                {


                    // Kiểm tra và thêm separator trước menu nếu cần
                    if (menu.ShowSeparatorBefore)
                    {
                        AddSidebarSeparator(yPosition);
                        yPosition += 20;

                    }

                    // Lấy icon cho menu từ IconsMenu class
                    Bitmap menuIcon = null;
                    if (!string.IsNullOrEmpty(menu.ImgMenu))
                    {
                        var propertyInfo = typeof(IconsMenu).GetProperty(menu.ImgMenu, BindingFlags.Static | BindingFlags.Public);
                        if (propertyInfo != null && propertyInfo.PropertyType == typeof(Bitmap))
                        {
                            menuIcon = (Bitmap)propertyInfo.GetValue(null, null);
                        }
                    }
                    if (menuIcon == null)
                    {
                        menuIcon = IconsMenu.ic_work; // Default icon
                    }

                    // Tạo button cho menu trong sidebar
                    var customButton = CreateSimpleMenuButtonWithIcon(menu.Title, $"DB_{menu.Title}", yPosition, menuIcon);

                    // Store menu data trong Tag để sử dụng sau
                    customButton.Tag = new
                    {
                        MenuId = $"DB_{menu.Title}",
                        MenuData = menu
                    };

                    _simpleSidebar.Controls.Add(customButton);

                    yPosition += 40;  // Giảm từ 60 xuống 40
                }

                // Thêm separator sau custom menus
                if (menus.Count > 0)
                {
                    AddSidebarSeparator(yPosition);
                    yPosition += 20;

                }
            }
            else
            {


                // Thêm một menu test để kiểm tra
                var testButton = CreateSimpleMenuButtonWithIcon("Test Menu (No DB)", "TestMenu", yPosition, IconsMenu.ic_work);
                testButton.Tag = new
                {
                    MenuId = "TestMenu",
                    MenuData = (object)null
                };
                _simpleSidebar.Controls.Add(testButton);

                yPosition += 60;
            }


        }
        catch (Exception ex)
        {
            Console.WriteLine($"ERROR in LoadCustomMenusToSidebar: {ex.Message}");
            Console.WriteLine($"Stack trace: {ex.StackTrace}");

            // Thêm menu lỗi để debug
            try
            {
                var errorButton = CreateSimpleMenuButtonWithIcon($"Menu Error: {ex.Message}", "ErrorMenu", yPosition, IconsMenu.blank);
                _simpleSidebar.Controls.Add(errorButton);
                yPosition += 60;
            }
            catch (Exception)
            {
                // Ignore secondary errors
            }
        }
    }

    // Hàm tính toán chiều ngang cần thiết cho menu panel dựa trên text content
    private int CalculateMenuPanelWidth(Panel panel, int minWidth = 250, int maxWidth = 400)
    {
        int maxTextWidth = minWidth;

        // Tính toán chiều ngang cần thiết dựa trên text của các button
        foreach (Control control in panel.Controls)
        {
            if (control is Button button && !string.IsNullOrEmpty(button.Text))
            {
                // Tính toán kích thước text
                using (Graphics g = panel.CreateGraphics())
                {
                    SizeF textSize = g.MeasureString(button.Text, button.Font);
                    int requiredWidth = (int)textSize.Width + 60; // +60 cho icon và padding

                    if (requiredWidth > maxTextWidth)
                        maxTextWidth = requiredWidth;
                }
            }
        }

        // Giới hạn trong khoảng min-max
        if (maxTextWidth < minWidth) maxTextWidth = minWidth;
        if (maxTextWidth > maxWidth) maxTextWidth = maxWidth;

        return maxTextWidth;
    }

    // Hàm cập nhật chiều ngang của tất cả buttons trong panel
    private void UpdateButtonWidthsInPanel(Panel panel)
    {
        int buttonWidth = panel.Width - 10; // Trừ 10 cho padding

        foreach (Control control in panel.Controls)
        {
            if (control is Button button)
            {
                button.Size = new Size(buttonWidth, button.Height);
            }
        }
    }



    private void AddSidebarSeparator(int yPosition)
    {
        Panel separator = new Panel();
        separator.Height = 1;  // Giảm từ 2 xuống 1 như trong submenu
        separator.Width = 180;
        separator.BackColor = Color.FromArgb(80, 160, 255);
        separator.Location = new Point(10, yPosition + 10);
        _simpleSidebar.Controls.Add(separator);
    }

    private Button CreateSimpleMenuButtonWithIcon(string text, string menuId, int yPosition, System.Drawing.Image icon)
    {
        var button = new Button();
        button.Text = text;
        // Don't set Tag here - it will be set by the caller with menu data
        button.Font = MENU_FONT;
        button.ForeColor = Color.Black;  // Đổi màu chữ thành đen
        button.BackColor = Color.Transparent;
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.TextAlign = ContentAlignment.MiddleLeft;
        button.Image = icon;
        button.ImageAlign = ContentAlignment.MiddleLeft;
        button.TextImageRelation = TextImageRelation.ImageBeforeText;
        button.Size = new Size(180, 35);  // Giảm từ 50 xuống 35
        button.Location = new Point(10, yPosition);

        // Điều chỉnh icon size để vừa vặn
        if (icon != null)
        {
            // Resize icon to fit better
            var resizedIcon = new Bitmap(icon, new Size(20, 20));
            button.Image = resizedIcon;
        }

        // Nếu sidebar đang thu gọn thì chỉ hiển thị icon và căn giữa
        if (_simpleSidebar.Width <= 50)
        {
            button.Text = "";
            button.TextAlign = ContentAlignment.MiddleCenter;
            button.ImageAlign = ContentAlignment.MiddleCenter;
            button.Width = 40;
            // Căn giữa button trong sidebar (50px width, button 40px = margin 5px mỗi bên)
            button.Location = new Point(5, yPosition);
        }
        else
        {
            // Sidebar mở rộng - hiển thị text và icon bình thường
            button.Location = new Point(10, yPosition);
        }

        // Hover effects
        button.MouseEnter += (s, e) => {
            button.BackColor = Color.FromArgb(48, 152, 237);

            // Sử dụng dữ liệu menu từ Tag thay vì menuId string
            var btn = s as Button;
            if (btn?.Tag != null)
            {
                var tagData = btn.Tag;
                var tagType = tagData.GetType();

                if (tagType.GetProperty("MenuData") != null)
                {
                    // Tag chứa MenuData object - sử dụng ShowSubMenuWithData
                    var menuData = tagType.GetProperty("MenuData").GetValue(tagData, null);
                    var menuIdFromTag = tagType.GetProperty("MenuId")?.GetValue(tagData, null)?.ToString();

                    if (menuData != null && menuData is MenuModel)
                    {

                        ShowSubMenuWithData(btn, menuIdFromTag, (MenuModel)menuData);
                    }
                    else
                    {

                        ShowSubMenu(btn, menuId);
                    }
                }
                else
                {
                    // Tag chỉ chứa menuId string - fallback to old logic

                    ShowSubMenu(btn, menuId);
                }
            }
            else
            {
                // Fallback nếu Tag null

                ShowSubMenu(button, menuId);
            }
        };
        button.MouseLeave += (s, e) => button.BackColor = Color.Transparent;
        button.Click += SimpleMenuButton_Click;

        return button;
    }

    private void SimpleMenuButton_Click(object sender, EventArgs e)
    {
        var button = sender as Button;
        var menuId = button?.Tag?.ToString();

        if (!string.IsNullOrEmpty(menuId))
        {
            HandleSimpleMenuClick(menuId, button.Text);
        }
    }

    private void ToggleSimpleSidebar()
    {
        if (_simpleSidebar.Width > 50)
        {
            _simpleSidebar.Width = 50;
            // Update button texts to show only icons
            foreach (Control control in _simpleSidebar.Controls)
            {
                if (control is Button btn)
                {
                    var menuTag = btn.Tag;
                    string menuId = "";

                    // Xử lý cả menu cố định và menu từ database
                    if (menuTag != null && menuTag.GetType().GetProperty("MenuId") != null)
                    {
                        menuId = menuTag.GetType().GetProperty("MenuId").GetValue(menuTag, null)?.ToString();
                    }
                    else if (menuTag is string)
                    {
                        menuId = menuTag.ToString();
                    }

                    // Đảm bảo icon vẫn còn và hiển thị đúng


                    // Ẩn text cho tất cả menu và căn giữa icon
                    btn.Text = "";
                    btn.TextAlign = ContentAlignment.MiddleCenter;
                    btn.ImageAlign = ContentAlignment.MiddleCenter; // Đặt icon ở giữa
                    btn.Width = 40;
                    // Căn giữa button trong sidebar (50px width, button 40px = margin 5px mỗi bên)
                    btn.Location = new Point(5, btn.Location.Y);


                }
            }

            // Ẩn label version khi thu gọn
            if (_sidebarVersionLabel != null)
            {
                _sidebarVersionLabel.Visible = false;
            }

            // Ẩn label current date khi thu gọn
            if (_sidebarCurrentDateLabel != null)
            {
                _sidebarCurrentDateLabel.Visible = false;
            }

            // Cập nhật search button khi thu gọn - chỉ hiển thị icon và căn giữa
            var SearchMauBieubtn = _simpleSidebar.Controls.OfType<Control>().FirstOrDefault(c => c.Name == "SidebarActionButton");
            if (SearchMauBieubtn != null)
            {
                SearchMauBieubtn.Text = ""; // Không hiển thị text, chỉ icon
                SearchMauBieubtn.Size = new Size(30, 30); // Size nhỏ cho icon
                // Căn giữa search button (50px width, button 30px = margin 10px mỗi bên)
                SearchMauBieubtn.Location = new Point(10, SearchMauBieubtn.Location.Y);
                SearchMauBieubtn.Visible = true; // Vẫn hiển thị
            }
        }
        else
        {
            _simpleSidebar.Width = 210;
            // Update button texts to show full text
            foreach (Control control in _simpleSidebar.Controls)
            {
                if (control is Button btn)
                {
                    var menuTag = btn.Tag;
                    string menuId = "";
                    string originalText = "";

                    // Xử lý cả menu cố định và menu từ database
                    if (menuTag != null && menuTag.GetType().GetProperty("MenuId") != null)
                    {
                        menuId = menuTag.GetType().GetProperty("MenuId").GetValue(menuTag, null)?.ToString();

                        // Lấy text gốc từ OriginalText hoặc MenuData
                        var originalTextProperty = menuTag.GetType().GetProperty("OriginalText");
                        if (originalTextProperty != null)
                        {
                            originalText = originalTextProperty.GetValue(menuTag, null)?.ToString();
                        }
                        else
                        {
                            // Lấy text gốc từ MenuData nếu có
                            var menuDataProperty = menuTag.GetType().GetProperty("MenuData");
                            if (menuDataProperty != null)
                            {
                                var menuData = menuDataProperty.GetValue(menuTag, null);
                                if (menuData != null)
                                {
                                    var titleProperty = menuData.GetType().GetProperty("Title");
                                    if (titleProperty != null)
                                    {
                                        originalText = titleProperty.GetValue(menuData, null)?.ToString();
                                    }
                                }
                            }
                        }
                    }
                    else if (menuTag is string)
                    {
                        menuId = menuTag.ToString();
                        // Fallback cho menu cũ
                        switch (menuId)
                        {
                            case "Data": originalText = "Q/L Dữ liệu"; break;
                            case "Utility": originalText = "Tiện ích"; break;
                            case "Settings": originalText = "Cài đặt ứng dụng"; break;
                            case "Info": originalText = "Hướng dẫn"; break;
                            case "Custom": originalText = "Custom Menu"; break;
                        }
                    }

                    // Hiển thị text gốc
                    if (!string.IsNullOrEmpty(originalText))
                    {
                        btn.Text = originalText;
                    }

                    btn.TextAlign = ContentAlignment.MiddleLeft;
                    btn.ImageAlign = ContentAlignment.MiddleLeft; // Đặt icon về bên trái
                    btn.Width = 180;
                    // Khôi phục vị trí bình thường khi mở rộng
                    btn.Location = new Point(10, btn.Location.Y);
                }
            }

            // Hiển thị lại label version khi mở rộng
            if (_sidebarVersionLabel != null)
            {
                _sidebarVersionLabel.Visible = true;
            }

            // Hiển thị lại label current date khi mở rộng
            if (_sidebarCurrentDateLabel != null)
            {
                _sidebarCurrentDateLabel.Visible = true;
            }

            // Cập nhật search button khi mở rộng - hiển thị text và icon
            var SearchMauBieubtn = _simpleSidebar.Controls.OfType<Control>().FirstOrDefault(c => c.Name == "SidebarActionButton");
            if (SearchMauBieubtn != null)
            {
                SearchMauBieubtn.Text = "Tìm kiếm mẫu biểu"; // Hiển thị đầy đủ text
                SearchMauBieubtn.Size = new Size(180, 30); // Size đầy đủ
                SearchMauBieubtn.Location = new Point(10, SearchMauBieubtn.Location.Y); // Giữ nguyên Y, chỉ điều chỉnh X
                SearchMauBieubtn.Visible = true;
            }
        }

        // Vẽ lại border sau khi thay đổi kích thước sidebar
        _simpleSidebar.Invalidate();
        _sidebarHeader?.Invalidate();
        _sidebarFooter?.Invalidate();

        // Điều chỉnh lại main content sau khi thay đổi sidebar width
        AdjustMainContentForSidebar();
    }

    private void SimpleSidebar_MouseEnter(object sender, EventArgs e)
    {
        // Tự động mở rộng sidebar khi hover vào
        if (_simpleSidebar.Width <= 50)
        {

            ToggleSimpleSidebar();
        }
    }

    private void SimpleSidebar_MouseLeave(object sender, EventArgs e)
    {
        // Sử dụng timer để kiểm tra vị trí chuột sau khi rời khỏi sidebar
        System.Windows.Forms.Timer delayTimer = new System.Windows.Forms.Timer();
        delayTimer.Interval = 300; // 300ms delay để tránh flicker
        delayTimer.Tick += (s, args) => {
            delayTimer.Stop();
            delayTimer.Dispose();

            // Kiểm tra xem chuột có di chuyển vào submenu hoặc sub-submenu không
            Point mousePos = this.PointToClient(Cursor.Position);

            bool mouseOverMenus = false;

            // Kiểm tra vùng sidebar
            if (_simpleSidebar.Bounds.Contains(mousePos))
            {
                mouseOverMenus = true;
            }

            // Kiểm tra vùng submenu
            if (_subMenuPanel != null && _subMenuPanel.Bounds.Contains(mousePos))
            {
                mouseOverMenus = true;
            }

            // Kiểm tra vùng sub-submenu
            if (_subSubMenuPanel != null && _subSubMenuPanel.Bounds.Contains(mousePos))
            {
                mouseOverMenus = true;
            }

            // Nếu chuột không nằm trong vùng menu nào thì ẩn submenu và thu gọn sidebar
            if (!mouseOverMenus)
            {

                HideSubMenu();

                // Thu gọn sidebar nếu đang mở rộng
                if (_simpleSidebar.Width > 50)
                {
                    ToggleSimpleSidebar();
                }
            }
        };
        delayTimer.Start();
    }

    private void SimpleSidebar_MouseClick(object sender, MouseEventArgs e)
    {
        // Kiểm tra xem click có nằm trong button menu hoặc nút 3 gạch không
        Point clickPos = e.Location; // Vị trí click trong sidebar
        bool clickOnMenuButton = false;
        bool clickOnToggleButton = false;

        // Kiểm tra click vào button menu
        foreach (Control control in _simpleSidebar.Controls)
        {
            if (control is Button btn && btn.Tag != null) // Button menu có Tag
            {
                if (btn.Bounds.Contains(clickPos))
                {
                    clickOnMenuButton = true;
                    break;
                }
            }
        }

        // Kiểm tra click vào header (có chứa nút 3 gạch)
        foreach (Control control in _simpleSidebar.Controls)
        {
            if (control is Panel panel && panel.Controls.Count > 0) // Header panel
            {
                if (panel.Bounds.Contains(clickPos))
                {
                    // Kiểm tra click vào nút 3 gạch trong header
                    Point relativePos = new Point(clickPos.X - panel.Left, clickPos.Y - panel.Top);
                    foreach (Control headerControl in panel.Controls)
                    {
                        if (headerControl is Button toggleBtn && toggleBtn.Image != null)
                        {
                            if (toggleBtn.Bounds.Contains(relativePos))
                            {
                                clickOnToggleButton = true;
                                break;
                            }
                        }
                    }
                    break;
                }
            }
        }

        // Nếu click không phải vào button menu hoặc toggle button thì ẩn menu
        if (!clickOnMenuButton && !clickOnToggleButton)
        {
            HideSubMenu();
        }
    }

    private void MainForm_MouseClick(object sender, MouseEventArgs e)
    {
        // Kiểm tra xem click có nằm trong vùng sidebar không
        Point clickPos = e.Location;

        bool clickInSidebarArea = _simpleSidebar.Bounds.Contains(clickPos);

        // Kiểm tra xem click có nằm trong submenu không
        if (_subMenuPanel != null)
        {
            clickInSidebarArea = clickInSidebarArea || _subMenuPanel.Bounds.Contains(clickPos);
        }

        // Kiểm tra xem click có nằm trong sub-submenu không
        if (_subSubMenuPanel != null)
        {
            clickInSidebarArea = clickInSidebarArea || _subSubMenuPanel.Bounds.Contains(clickPos);
        }

        // Nếu click ra ngoài vùng sidebar và menu thì ẩn menu
        if (!clickInSidebarArea)
        {
            HideSubMenu();
        }
    }

    private void HandleSimpleMenuClick(string menuId, string menuText)
    {
        // Không làm gì khi click vào menu chính, chỉ hiển thị submenu khi hover
        // Submenu sẽ được hiển thị thông qua event MouseEnter của button
    }

    private void ShowSubMenu(Button parentButton, string menuId)
    {
        // Hide existing submenu first
        HideSubMenu();

        // Create submenu panel
        _subMenuPanel = new Panel();
        _subMenuPanel.BackColor = Color.FromArgb(235, 243, 255);  // M u n?n s ng
        _subMenuPanel.BorderStyle = BorderStyle.None; // Tắt border mặc định
        _subMenuPanel.Paint += SubMenu_Paint; // Custom paint cho border
        _subMenuPanel.AutoSize = false;
        _subMenuPanel.Width = 250;

        // Setup custom scrolling with arrow indicators
        SetupSubmenuCustomScrolling();

        // Position submenu to the right of sidebar, aligned with the parent button
        // Convert button position to form coordinates
        Point buttonLocationOnForm = _simpleSidebar.PointToScreen(parentButton.Location);
        Point formLocation = this.PointToScreen(Point.Empty);
        Point relativeLocation = new Point(
            buttonLocationOnForm.X - formLocation.X + _simpleSidebar.Width + SUBMENU_HORIZONTAL_OFFSET, // Custom spacing
            buttonLocationOnForm.Y - formLocation.Y
        );

        // Calculate available height based on sidebar and screen working area
        Point submenuScreenLocation = this.PointToScreen(relativeLocation);
        int availableHeight = CalculateAvailableMenuHeight(submenuScreenLocation);
        _subMenuPanel.MaximumSize = new Size(450, availableHeight);

        // Check if submenu would go off-screen horizontally and adjust if necessary
        if (relativeLocation.X + _subMenuPanel.Width > this.Width)
        {
            // Position to the left of sidebar instead
            relativeLocation.X = buttonLocationOnForm.X - formLocation.X - _subMenuPanel.Width;
        }

        // Check if submenu would go below working area (taskbar area) and adjust Y position
        Rectangle workingArea = Screen.FromControl(this).WorkingArea;
        int estimatedHeight = Math.Min(400, availableHeight);
        submenuScreenLocation = this.PointToScreen(relativeLocation);

        if (submenuScreenLocation.Y + estimatedHeight > workingArea.Bottom)
        {
            // Adjust Y position to keep it within working area bounds
            int newScreenY = Math.Max(workingArea.Top, workingArea.Bottom - estimatedHeight);
            relativeLocation.Y = this.PointToClient(new Point(submenuScreenLocation.X, newScreenY)).Y;
        }

        _subMenuPanel.Location = relativeLocation;

        // Create submenu items based on menuId
        CreateSubMenuItems(menuId);

        // Tính toán lại chiều ngang dựa trên nội dung
        int calculatedWidth = CalculateMenuPanelWidth(_subMenuPanel, 250, 400);
        _subMenuPanel.Width = calculatedWidth;

        // Cập nhật chiều ngang của tất cả buttons
        UpdateButtonWidthsInPanel(_subMenuPanel);

        // Kiểm tra lại vị trí sau khi thay đổi chiều ngang
        if (relativeLocation.X + _subMenuPanel.Width > this.Width)
        {
            // Hiển thị bên trái sidebar nếu không đủ chỗ bên phải
            relativeLocation.X = buttonLocationOnForm.X - formLocation.X - _subMenuPanel.Width;
            _subMenuPanel.Location = relativeLocation;
        }

        // Add to form and bring to front
        this.Controls.Add(_subMenuPanel);
        _subMenuPanel.BringToFront();

        // Update scroll indicators after content is added
        UpdateSubmenuScrollIndicators();

        // Thêm mouse leave để ẩn khi rời khỏi vùng menu
        _subMenuPanel.MouseLeave += SubMenuPanel_MouseLeave;
    }

    /// <summary>
    /// Create scroll indicator for submenu
    /// </summary>
    private Label CreateSubmenuScrollIndicator(string direction)
    {
        Label indicator = new Label();
        indicator.Text = direction == "up" ? "▲" : "▼";
        indicator.Font = new Font("Arial", 8, FontStyle.Bold);
        indicator.ForeColor = Color.FromArgb(80, 160, 255);
        indicator.BackColor = Color.FromArgb(235, 243, 255); // Match panel background
        indicator.TextAlign = ContentAlignment.MiddleCenter;
        indicator.Height = 15;
        indicator.Cursor = Cursors.Hand;
        indicator.Visible = false;
        indicator.BorderStyle = BorderStyle.None;
        indicator.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

        // Add click event for scrolling
        indicator.Click += (s, e) => ScrollSubmenuPanel(direction == "up" ? -30 : 30);

        // Add Paint event to draw border for scroll indicator
        indicator.Paint += (s, e) => {
            Label lbl = s as Label;
            if (lbl == null || !lbl.Visible) return;

            Graphics g = e.Graphics;
            using (Pen borderPen = new Pen(Color.FromArgb(80, 160, 255), 1))
            {
                // Vẽ border cho scroll indicator
                if (direction == "up")
                {
                    // Top indicator: vẽ top, left, right borders
                    g.DrawLine(borderPen, 0, 0, lbl.Width - 1, 0); // Top
                    g.DrawLine(borderPen, 0, 0, 0, lbl.Height - 1); // Left
                    g.DrawLine(borderPen, lbl.Width - 1, 0, lbl.Width - 1, lbl.Height - 1); // Right
                }
                else
                {
                    // Bottom indicator: vẽ bottom, left, right borders
                    g.DrawLine(borderPen, 0, lbl.Height - 1, lbl.Width - 1, lbl.Height - 1); // Bottom
                    g.DrawLine(borderPen, 0, 0, 0, lbl.Height - 1); // Left
                    g.DrawLine(borderPen, lbl.Width - 1, 0, lbl.Width - 1, lbl.Height - 1); // Right
                }
            }
        };

        return indicator;
    }

    /// <summary>
    /// Setup custom scrolling for submenu panel
    /// </summary>
    private void SetupSubmenuCustomScrolling()
    {
        if (_subMenuPanel == null) return;

        // Disable default scrollbars
        _subMenuPanel.AutoScroll = false;

        // Create scroll indicators
        _subMenuScrollUpIndicator = CreateSubmenuScrollIndicator("up");
        _subMenuScrollDownIndicator = CreateSubmenuScrollIndicator("down");

        // Set initial width to match panel
        _subMenuScrollUpIndicator.Width = _subMenuPanel.Width;
        _subMenuScrollDownIndicator.Width = _subMenuPanel.Width;

        // Position indicators
        _subMenuScrollUpIndicator.Location = new Point(0, 0);
        _subMenuScrollDownIndicator.Location = new Point(0, _subMenuPanel.Height - 15);

        // Add indicators to submenu panel
        _subMenuPanel.Controls.Add(_subMenuScrollUpIndicator);
        _subMenuPanel.Controls.Add(_subMenuScrollDownIndicator);
        _subMenuScrollUpIndicator.BringToFront();
        _subMenuScrollDownIndicator.BringToFront();

        // Add mouse wheel support
        _subMenuPanel.MouseWheel += SubmenuPanel_MouseWheel;

        // Update indicators after content is added
        UpdateSubmenuScrollIndicators();
    }

    /// <summary>
    /// Handle mouse wheel scrolling for submenu
    /// </summary>
    private void SubmenuPanel_MouseWheel(object sender, MouseEventArgs e)
    {
        ScrollSubmenuPanel(-e.Delta / 4); // Negative for natural scrolling
        UpdateSubmenuScrollIndicators();
    }

    /// <summary>
    /// Scroll submenu panel by specified amount
    /// </summary>
    private void ScrollSubmenuPanel(int scrollAmount)
    {
        if (_subMenuPanel == null || _subMenuPanel.Controls.Count == 0) return;

        // Calculate content dimensions (excluding indicators)
        int totalHeight = 0;
        int minY = int.MaxValue;
        foreach (Control control in _subMenuPanel.Controls)
        {
            if (control.Visible && control != _subMenuScrollUpIndicator && control != _subMenuScrollDownIndicator)
            {
                totalHeight = Math.Max(totalHeight, control.Bottom);
                minY = Math.Min(minY, control.Top);
            }
        }

        // Calculate scroll limits
        int currentScroll = -minY;
        int newScroll = currentScroll + scrollAmount;
        int maxScroll = Math.Max(0, totalHeight - _subMenuPanel.Height + 30); // 30px for indicators
        newScroll = Math.Max(0, Math.Min(newScroll, maxScroll));

        // Apply scroll by moving content controls
        int scrollDelta = newScroll - currentScroll;
        if (scrollDelta != 0)
        {
            foreach (Control control in _subMenuPanel.Controls)
            {
                if (control != _subMenuScrollUpIndicator && control != _subMenuScrollDownIndicator)
                {
                    control.Top -= scrollDelta;
                }
            }
        }
    }

    /// <summary>
    /// Update visibility of submenu scroll indicators
    /// </summary>
    private void UpdateSubmenuScrollIndicators()
    {
        if (_subMenuPanel == null || _subMenuScrollUpIndicator == null || _subMenuScrollDownIndicator == null) return;

        try
        {
            // Calculate content dimensions (excluding indicators)
            int totalHeight = 0;
            int minY = int.MaxValue;
            int visibleControls = 0;

            foreach (Control control in _subMenuPanel.Controls)
            {
                if (control.Visible && control != _subMenuScrollUpIndicator && control != _subMenuScrollDownIndicator)
                {
                    totalHeight = Math.Max(totalHeight, control.Bottom);
                    minY = Math.Min(minY, control.Top);
                    visibleControls++;
                }
            }

            if (visibleControls == 0)
            {
                _subMenuScrollUpIndicator.Visible = false;
                _subMenuScrollDownIndicator.Visible = false;
                return;
            }

            // Check if scrolling is needed
            bool needsScrolling = totalHeight > _subMenuPanel.Height;

            if (!needsScrolling)
            {
                _subMenuScrollUpIndicator.Visible = false;
                _subMenuScrollDownIndicator.Visible = false;
                return;
            }

            // Update indicator positions and sizes
            _subMenuScrollUpIndicator.Width = _subMenuPanel.Width;
            _subMenuScrollDownIndicator.Width = _subMenuPanel.Width;
            _subMenuScrollUpIndicator.Location = new Point(0, 0);
            _subMenuScrollDownIndicator.Location = new Point(0, _subMenuPanel.Height - 15);

            // Show/hide based on scroll position
            int currentScroll = -minY;
            int maxScroll = Math.Max(0, totalHeight - _subMenuPanel.Height + 30);

            _subMenuScrollUpIndicator.Visible = currentScroll > 0;
            _subMenuScrollDownIndicator.Visible = currentScroll < maxScroll;

            // Force repaint submenu to update border
            _subMenuPanel.Invalidate();
        }
        catch (Exception)
        {
            // Ignore errors during scroll indicator update
        }
    }

    /// <summary>
    /// Hide scrollbars for a panel while keeping scroll functionality
    /// </summary>
    private void HideScrollbars(Panel panel)
    {
        if (panel == null) return;

        // Use Windows API to hide scrollbars
        try
        {
            // Hide horizontal scrollbar
            ShowScrollBar(panel.Handle, SB_HORZ, false);
            // Hide vertical scrollbar  
            ShowScrollBar(panel.Handle, SB_VERT, false);
        }
        catch (Exception)
        {
            // Ignore errors during scrollbar hiding
        }
    }

    // Windows API constants
    private const int SB_HORZ = 0;
    private const int SB_VERT = 1;

    // Windows API import
    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern bool ShowScrollBar(IntPtr hWnd, int wBar, bool bShow);

    /// <summary>
    /// Calculate available height for menus based on sidebar bounds and screen working area
    /// </summary>
    private int CalculateAvailableMenuHeight(Point menuScreenLocation)
    {
        try
        {
            // Get screen working area (excludes taskbar)
            Rectangle workingArea = Screen.FromControl(this).WorkingArea;

            // Calculate available height from menu position to bottom of working area
            int availableHeight = workingArea.Bottom - menuScreenLocation.Y - 20; // 20px padding from bottom

            // Also consider sidebar height as a constraint
            int sidebarAvailableHeight = _simpleSidebar.Height - 80; // 80px for header/footer padding

            // Use the smaller of the two constraints, with minimum of 200px
            int finalHeight = Math.Max(200, Math.Min(availableHeight, sidebarAvailableHeight));


            return finalHeight;
        }
        catch (Exception)
        {
            return Math.Max(200, _simpleSidebar.Height - 80); // Fallback to sidebar-based calculation
        }
    }

    private void ShowSubMenuWithData(Button parentButton, string menuId, MenuModel menuData)
    {
        // Hide existing submenu first
        HideSubMenu();

        // Create submenu panel
        _subMenuPanel = new Panel();
        _subMenuPanel.BackColor = Color.FromArgb(235, 243, 255);  // M u n?n s ng
        _subMenuPanel.BorderStyle = BorderStyle.None; // Tắt border mặc định
        _subMenuPanel.Paint += SubMenu_Paint; // Custom paint cho border
        _subMenuPanel.AutoSize = false;
        _subMenuPanel.Width = 250;

        // Setup custom scrolling with arrow indicators
        SetupSubmenuCustomScrolling();

        // Position submenu to the right of sidebar, aligned with the parent button
        // Convert button position to form coordinates
        Point buttonLocationOnForm = _simpleSidebar.PointToScreen(parentButton.Location);
        Point formLocation = this.PointToScreen(Point.Empty);
        Point relativeLocation = new Point(
            buttonLocationOnForm.X - formLocation.X + _simpleSidebar.Width + SUBMENU_HORIZONTAL_OFFSET, // Custom spacing
            buttonLocationOnForm.Y - formLocation.Y
        );

        // Calculate available height based on sidebar and screen working area
        Point submenuScreenLocation = this.PointToScreen(relativeLocation);
        int availableHeight = CalculateAvailableMenuHeight(submenuScreenLocation);
        _subMenuPanel.MaximumSize = new Size(450, availableHeight);

        // Check if submenu would go off-screen horizontally and adjust if necessary
        if (relativeLocation.X + _subMenuPanel.Width > this.Width)
        {
            // Position to the left of sidebar instead
            relativeLocation.X = buttonLocationOnForm.X - formLocation.X - _subMenuPanel.Width;
        }

        // Check if submenu would go below working area (taskbar area) and adjust Y position
        Rectangle workingArea = Screen.FromControl(this).WorkingArea;
        int estimatedHeight = Math.Min(400, availableHeight);
        submenuScreenLocation = this.PointToScreen(relativeLocation);

        if (submenuScreenLocation.Y + estimatedHeight > workingArea.Bottom)
        {
            // Adjust Y position to keep it within working area bounds
            int newScreenY = Math.Max(workingArea.Top, workingArea.Bottom - estimatedHeight);
            relativeLocation.Y = this.PointToClient(new Point(submenuScreenLocation.X, newScreenY)).Y;
        }

        _subMenuPanel.Location = relativeLocation;

        // Debug: Log menu data before creating submenu items
        if (menuData != null)
        {

            if (menuData.SubMenus != null)
            {
                for (int i = 0; i < menuData.SubMenus.Count; i++)
                {

                }
            }
        }
        else
        {

        }

        // Create submenu items using the provided menu data
        CreateSubMenuItemsFromData(menuData);

        // Tính toán lại chiều ngang dựa trên nội dung
        int calculatedWidth = CalculateMenuPanelWidth(_subMenuPanel, 250, 400);
        _subMenuPanel.Width = calculatedWidth;

        // Cập nhật chiều ngang của tất cả buttons
        UpdateButtonWidthsInPanel(_subMenuPanel);

        // Kiểm tra lại vị trí sau khi thay đổi chiều ngang
        if (relativeLocation.X + _subMenuPanel.Width > this.Width)
        {
            // Hiển thị bên trái sidebar nếu không đủ chỗ bên phải
            relativeLocation.X = buttonLocationOnForm.X - formLocation.X - _subMenuPanel.Width;
            _subMenuPanel.Location = relativeLocation;
        }

        // Add to form and bring to front
        this.Controls.Add(_subMenuPanel);
        _subMenuPanel.BringToFront();

        // Update scroll indicators after content is added
        UpdateSubmenuScrollIndicators();

        // Thêm mouse leave để ẩn khi rời khỏi vùng menu
        _subMenuPanel.MouseLeave += SubMenuPanel_MouseLeave;
    }

    private void SubMenuPanel_MouseLeave(object sender, EventArgs e)
    {
        // Sử dụng timer nhỏ để tránh flicker khi di chuyển chuột nhanh
        System.Windows.Forms.Timer delayTimer = new System.Windows.Forms.Timer();
        delayTimer.Interval = 200; // Giảm xuống 200ms để phản hồi nhanh hơn
        delayTimer.Tick += (s, args) => {
            delayTimer.Stop();
            delayTimer.Dispose();

            // Kiểm tra xem chuột có còn trong vùng menu không
            Point mousePos = this.PointToClient(Cursor.Position);
            bool mouseOverMenus = false;

            // Kiểm tra vùng sidebar
            if (_simpleSidebar != null && _simpleSidebar.Bounds.Contains(mousePos))
            {
                mouseOverMenus = true;
            }

            // Kiểm tra vùng submenu
            if (_subMenuPanel != null && _subMenuPanel.Visible && _subMenuPanel.Bounds.Contains(mousePos))
            {
                mouseOverMenus = true;
            }

            // Kiểm tra vùng sub-submenu
            if (_subSubMenuPanel != null && _subSubMenuPanel.Visible && _subSubMenuPanel.Bounds.Contains(mousePos))
            {
                mouseOverMenus = true;
            }

            // Nếu chuột không còn trong bất kỳ vùng menu nào thì ẩn tất cả
            if (!mouseOverMenus)
            {

                HideSubMenu(); // Điều này sẽ gọi HideSubSubMenu() bên trong

                // Thu gọn sidebar nếu đang mở rộng
                if (_simpleSidebar.Width > 50)
                {
                    ToggleSimpleSidebar();
                }
            }
        };
        delayTimer.Start();
    }

    private void HideSubMenu()
    {
        if (_subMenuPanel != null && this.Controls.Contains(_subMenuPanel))
        {
            this.Controls.Remove(_subMenuPanel);
            _subMenuPanel.Dispose();
            _subMenuPanel = null;
        }

        // Clear scroll indicator references (they are disposed with the panel)
        _subMenuScrollUpIndicator = null;
        _subMenuScrollDownIndicator = null;

        HideSubSubMenu(); // Also hide sub-submenu
    }

    private void ShowSubSubMenu(string subMenuId, int parentYPos)
    {
        // Hide existing sub-submenu first
        HideSubSubMenu();

        // Create sub-submenu panel
        _subSubMenuPanel = new Panel();
        _subSubMenuPanel.BackColor = Color.FromArgb(235, 243, 255);  // M u n?n s ng
        _subSubMenuPanel.BorderStyle = BorderStyle.None; // Tắt border mặc định
        _subSubMenuPanel.Paint += SubSubMenu_Paint; // Custom paint cho border
        _subSubMenuPanel.AutoSize = false;
        _subSubMenuPanel.Width = 280;
        _subSubMenuPanel.AutoScroll = true;  // Enable scrolling for long sub-submenus

        // Position sub-submenu to the right of submenu, aligned with the hovered item (custom spacing)
        // Calculate absolute position correctly
        Point location = new Point(_subMenuPanel.Right + SUBSUBMENU_HORIZONTAL_OFFSET, _subMenuPanel.Top + parentYPos);

        // Calculate available height based on sidebar and screen working area for sub-submenu
        Point subSubMenuScreenLocation = this.PointToScreen(location);
        int availableHeight = CalculateAvailableMenuHeight(subSubMenuScreenLocation);
        _subSubMenuPanel.MaximumSize = new Size(500, availableHeight);

        // Check if sub-submenu would go off-screen horizontally and adjust if necessary
        if (location.X + _subSubMenuPanel.Width > this.Width)
        {
            // Position to the left of submenu instead (sát với submenu)
            location.X = _subMenuPanel.Left - _subSubMenuPanel.Width;
        }

        // Tạm thời tạo sub-submenu items để tính toán chiều cao thực tế
        CreateSubSubMenuItems(subMenuId);
        int actualHeight = CalculateActualSubSubMenuHeight();

        // Check if sub-submenu would go below working area (taskbar area) and adjust Y position
        Rectangle workingArea = Screen.FromControl(this).WorkingArea;
        subSubMenuScreenLocation = this.PointToScreen(location);

        if (subSubMenuScreenLocation.Y + actualHeight > workingArea.Bottom)
        {
            // Adjust Y position to keep it within working area bounds
            int newScreenY = Math.Max(workingArea.Top, workingArea.Bottom - actualHeight);
            location.Y = this.PointToClient(new Point(subSubMenuScreenLocation.X, newScreenY)).Y;
        }

        _subSubMenuPanel.Location = location;

        // Tính toán lại chiều ngang dựa trên nội dung (items đã được tạo)
        int calculatedWidth = CalculateMenuPanelWidth(_subSubMenuPanel, 280, 450);
        _subSubMenuPanel.Width = calculatedWidth;

        // Cập nhật chiều ngang của tất cả buttons
        UpdateButtonWidthsInPanel(_subSubMenuPanel);

        // Kiểm tra lại vị trí sau khi thay đổi chiều ngang
        if (location.X + _subSubMenuPanel.Width > this.Width)
        {
            // Position to the left of submenu instead (với khoảng cách 2px)
            location.X = _subMenuPanel.Left - _subSubMenuPanel.Width;
            _subSubMenuPanel.Location = location;
        }

        // Add to form and bring to front
        this.Controls.Add(_subSubMenuPanel);
        _subSubMenuPanel.BringToFront();

        // Hide scrollbars while keeping scroll functionality
        HideScrollbars(_subSubMenuPanel);

        // Thêm mouse leave để ẩn khi rời khỏi vùng menu
        _subSubMenuPanel.MouseLeave += SubSubMenuPanel_MouseLeave;
    }

    private void ShowSubSubMenuForDatabaseItem(MenuModel subMenu, int parentYPos)
    {
        // Hide existing sub-submenu first
        HideSubSubMenu();

        // Create sub-submenu panel
        _subSubMenuPanel = new Panel();
        _subSubMenuPanel.BackColor = Color.FromArgb(235, 243, 255);  // M u n?n s ng
        _subSubMenuPanel.BorderStyle = BorderStyle.None; // Tắt border mặc định
        _subSubMenuPanel.Paint += SubSubMenu_Paint; // Custom paint cho border
        _subSubMenuPanel.AutoSize = false;
        _subSubMenuPanel.Width = 280;
        _subSubMenuPanel.AutoScroll = true;  // Enable scrolling for long sub-submenus

        // Position sub-submenu to the right of submenu, aligned with the hovered item (custom spacing)
        Point location = new Point(_subMenuPanel.Right + SUBSUBMENU_HORIZONTAL_OFFSET, _subMenuPanel.Top + parentYPos);

        // Calculate available height based on sidebar and screen working area for sub-submenu
        Point subSubMenuScreenLocation = this.PointToScreen(location);
        int availableHeight = CalculateAvailableMenuHeight(subSubMenuScreenLocation);
        _subSubMenuPanel.MaximumSize = new Size(500, availableHeight);

        // Check if sub-submenu would go off-screen horizontally and adjust if necessary
        if (location.X + _subSubMenuPanel.Width > this.Width)
        {
            // Position to the left of submenu instead (với khoảng cách 2px)
            location.X = _subMenuPanel.Left - _subSubMenuPanel.Width;
        }

        // Tạm thời tạo sub-submenu items để tính toán chiều cao thực tế
        CreateSubSubMenuItemsFromMenuData(subMenu);
        int actualHeight = CalculateActualSubSubMenuHeight();

        // Check if sub-submenu would go below working area (taskbar area) and adjust Y position
        Rectangle workingArea = Screen.FromControl(this).WorkingArea;
        subSubMenuScreenLocation = this.PointToScreen(location);

        if (subSubMenuScreenLocation.Y + actualHeight > workingArea.Bottom)
        {
            // Adjust Y position to keep it within working area bounds
            int newScreenY = Math.Max(workingArea.Top, workingArea.Bottom - actualHeight);
            location.Y = this.PointToClient(new Point(subSubMenuScreenLocation.X, newScreenY)).Y;
        }

        _subSubMenuPanel.Location = location;

        // Tính toán lại chiều ngang dựa trên nội dung (items đã được tạo)
        int calculatedWidth = CalculateMenuPanelWidth(_subSubMenuPanel, 280, 450);
        _subSubMenuPanel.Width = calculatedWidth;

        // Cập nhật chiều ngang của tất cả buttons
        UpdateButtonWidthsInPanel(_subSubMenuPanel);

        // Kiểm tra lại vị trí sau khi thay đổi chiều ngang
        if (location.X + _subSubMenuPanel.Width > this.Width)
        {
            // Position to the left of submenu instead (với khoảng cách 2px)
            location.X = _subMenuPanel.Left - _subSubMenuPanel.Width;
            _subSubMenuPanel.Location = location;
        }

        // Add to form and bring to front
        this.Controls.Add(_subSubMenuPanel);
        _subSubMenuPanel.BringToFront();

        // Hide scrollbars while keeping scroll functionality
        HideScrollbars(_subSubMenuPanel);

        // Thêm mouse leave để ẩn khi rời khỏi vùng menu
        _subSubMenuPanel.MouseLeave += SubSubMenuPanel_MouseLeave;
    }

    private void CreateSubSubMenuItemsFromMenuData(MenuModel subMenu)
    {
        int yPos = 5;

        try
        {
            if (subMenu.SubMenus != null && subMenu.SubMenus.Count > 0)
            {


                foreach (MenuModel subSubMenu in subMenu.SubMenus)
                {


                    // Kiểm tra và thêm separator trước sub-submenu nếu cần
                    if (subSubMenu.ShowSeparatorBefore)
                    {
                        CreateSubSubMenuSeparator(yPos);
                        yPos += 10;

                    }

                    // Lấy icon cho sub-submenu
                    Bitmap subSubMenuIcon = null;
                    if (!string.IsNullOrEmpty(subSubMenu.ImgMenu))
                    {
                        var propertyInfo = typeof(IconsMenu).GetProperty(subSubMenu.ImgMenu, BindingFlags.Static | BindingFlags.Public);
                        if (propertyInfo != null && propertyInfo.PropertyType == typeof(Bitmap))
                        {
                            subSubMenuIcon = (Bitmap)propertyInfo.GetValue(null, null);
                        }
                    }
                    if (subSubMenuIcon == null)
                    {
                        subSubMenuIcon = IconsMenu.blank; // Default blank icon
                    }

                    // Tạo sub-submenu item
                    CreateSubSubMenuItem(subSubMenu.Title, subSubMenuIcon, yPos, () => {
                        HandleDatabaseMenuClick(subSubMenu);
                    });


                    yPos += 28;  // Đồng bộ với chiều cao sub-sub button
                }
            }
            else
            {
                // Nếu không có sub-submenu, hiển thị thông báo
                CreateSubSubMenuItem("Không có menu con", IconsMenu.blank, yPos, () => {
                    MessageBox.Show($"Submenu '{subMenu.Title}' không có menu con", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                });
                yPos += 28;  // Đồng bộ với chiều cao sub-sub button
            }
        }
        catch (Exception ex)
        {

            CreateSubSubMenuItem("Lỗi tải submenu", IconsMenu.blank, yPos, () => {
                MessageBox.Show($"Lỗi tải submenu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            });
            yPos += 28;  // Đồng bộ với chiều cao sub-sub button
        }

        // Set panel height based on content - giảm padding để loại bỏ khoảng trống thừa
        // Set panel height based on content, but respect MaximumSize
        int desiredHeight = yPos + 10;
        _subSubMenuPanel.Height = Math.Min(desiredHeight, _subSubMenuPanel.MaximumSize.Height);
    }

    private void SubSubMenuPanel_MouseLeave(object sender, EventArgs e)
    {
        // Sử dụng timer nhỏ để tránh flicker khi di chuyển chuột nhanh
        System.Windows.Forms.Timer delayTimer = new System.Windows.Forms.Timer();
        delayTimer.Interval = 150; // Giảm xuống 150ms để phản hồi nhanh hơn
        delayTimer.Tick += (s, args) => {
            delayTimer.Stop();
            delayTimer.Dispose();

            // Kiểm tra xem chuột có còn trong vùng menu không
            Point mousePos = this.PointToClient(Cursor.Position);
            bool mouseOverMenus = false;

            // Kiểm tra vùng sidebar
            if (_simpleSidebar != null && _simpleSidebar.Bounds.Contains(mousePos))
            {
                mouseOverMenus = true;
            }

            // Kiểm tra vùng submenu
            if (_subMenuPanel != null && _subMenuPanel.Visible && _subMenuPanel.Bounds.Contains(mousePos))
            {
                mouseOverMenus = true;
            }

            // Kiểm tra vùng sub-submenu và tất cả controls con của nó
            if (_subSubMenuPanel != null && _subSubMenuPanel.Visible)
            {
                Rectangle subSubBounds = _subSubMenuPanel.Bounds;
                if (subSubBounds.Contains(mousePos))
                {
                    mouseOverMenus = true;
                }
                else
                {
                    // Kiểm tra thêm các control con (buttons) của subsub menu
                    foreach (Control control in _subSubMenuPanel.Controls)
                    {
                        if (control.Visible)
                        {
                            Rectangle controlBounds = new Rectangle(
                                subSubBounds.X + control.Location.X,
                                subSubBounds.Y + control.Location.Y,
                                control.Width,
                                control.Height);
                            if (controlBounds.Contains(mousePos))
                            {
                                mouseOverMenus = true;
                                break;
                            }
                        }
                    }
                }
            }

            // Nếu chuột không còn trong bất kỳ vùng menu nào thì ẩn tất cả
            if (!mouseOverMenus)
            {

                HideSubMenu(); // Điều này sẽ gọi HideSubSubMenu() bên trong

                // Thu gọn sidebar nếu đang mở rộng
                if (_simpleSidebar.Width > 50)
                {
                    ToggleSimpleSidebar();
                }
            }
        };
        delayTimer.Start();
    }

    private void HideSubSubMenu()
    {
        if (_subSubMenuPanel != null && this.Controls.Contains(_subSubMenuPanel))
        {
            this.Controls.Remove(_subSubMenuPanel);
            _subSubMenuPanel.Dispose();
            _subSubMenuPanel = null;
        }
    }

    private int CalculateActualSubSubMenuHeight()
    {
        if (_subSubMenuPanel == null || _subSubMenuPanel.Controls.Count == 0)
            return 150; // Default height estimate

        int totalHeight = 10; // Top padding
        foreach (Control control in _subSubMenuPanel.Controls)
        {
            if (control is Button)
            {
                totalHeight += 28; // Item height
            }
        }
        totalHeight += 10; // Bottom padding

        return Math.Min(totalHeight, this.Height - 100); // Limit to screen height
    }

    private void CreateSubSubMenuItems(string subMenuId)
    {
        int yPos = 5;

        switch (subMenuId)
        {
            case "ThietLapUngDung":
                // Thiết lập ứng dụng submenu
                CreateSubSubMenuItem("Quản lý Menu", IconsMenu.ic_menu, yPos, () => {
                    MauBieuIoc.Kernel.Get<gd_Template_Menu_manage>(new IParameter[0]).Show();
                });
                yPos += 28;  // Đồng bộ với chiều cao sub-sub button

                CreateSubSubMenuItem("Nhóm hồ sơ", IconsMenu.ic_nhomhs, yPos, () => {
                    MauBieuIoc.Kernel.Get<gd_Template_NhomHoSo_manage>(new IParameter[0]).Show();
                });
                yPos += 28;  // Đồng bộ với chiều cao sub-sub button

                CreateSubSubMenuItem("Loại Hồ sơ", IconsMenu.ic_loaihoso, yPos, () => {
                    MauBieuIoc.Kernel.Get<gd_Template_LoaiHoSo_manage>(new IParameter[0]).Show();
                });
                yPos += 28;  // Đồng bộ với chiều cao sub-sub button

                CreateSubSubMenuItem("Tên dữ liệu", IconsMenu.ic_tendulieu, yPos, () => {
                    MauBieuIoc.Kernel.Get<gd_Template_TenDuLieu_manage>(new IParameter[0]).Show();
                });
                yPos += 28;  // Đồng bộ với chiều cao sub-sub button

                CreateSubSubMenuItem("Mẫu biểu", IconsMenu.ic_formhs, yPos, () => {
                    MauBieuIoc.Kernel.Get<gd_Template_FileMauBieu_manage>(new IParameter[0]).Show();
                });
                yPos += 28;  // Đồng bộ với chiều cao sub-sub button

                CreateSubSubMenuItem("Cấu hình loại danh sách", IconsMenu.ic_view_list, yPos, () => {
                    MauBieuIoc.Kernel.Get<gd_Template_DanhSach_LoaiDS_manage>(new IParameter[0]).Show();
                });
                yPos += 28;  // Đồng bộ với chiều cao sub-sub button

                CreateSubSubMenuItem("Quản lý danh sách", IconsMenu.ic_view_list, yPos, () => {
                    MauBieuIoc.Kernel.Get<gd_Template_DanhSach_TenDuLieu_manage>(new IParameter[0]).Show();
                });
                yPos += 28;  // Đồng bộ với chiều cao sub-sub button

                CreateSubSubMenuItem("Quản lý mẫu biểu chung", Icons.ic_description, yPos, () => {
                    GD_QLTep_Manager f_File_Manager = MauBieuIoc.Kernel.Get<GD_QLTep_Manager>(new IParameter[0]);
                    f_File_Manager.IsRootConnect = true;
                    f_File_Manager.Show();
                });
                yPos += 28;  // Đồng bộ với chiều cao sub-sub button

                // Separator
                CreateSubSubMenuSeparator(yPos);
                yPos += 10;

                CreateSubSubMenuItem("Cấu hình Clipboard", IconsMenu.ic_clipboard, yPos, () => {
                    GD_Tienich_ClipboardConfig f_Utility_ClipboardConfig = MauBieuIoc.Kernel.Get<GD_Tienich_ClipboardConfig>(new IParameter[0]);
                    f_Utility_ClipboardConfig.ShowDialog();
                    if (f_Utility_ClipboardConfig.ReloadClipboard)
                    {
                        ClipboardConfigs = _mainService.GetClipboardConfig(FormCore.User);
                        _ = ClipboardConfigs.Count;
                    }
                });
                yPos += 28;  // Đồng bộ với chiều cao sub-sub button

                CreateSubSubMenuItem("Cấu hình Scan QR CCCD", IconsMenu.ic_qrcode, yPos, () => {
                    GD_Tienich_QRCodeConfig f_Utility_QRCodeConfig = MauBieuIoc.Kernel.Get<GD_Tienich_QRCodeConfig>(new IParameter[0]);
                    f_Utility_QRCodeConfig.ShowDialog();
                    if (f_Utility_QRCodeConfig.ReloadQRCode)
                    {
                        QRCodeConfigs = _mainService.GetQRCodeConfig(FormCore.User);
                        _ = QRCodeConfigs.Count;
                    }
                });
                yPos += 28;  // Đồng bộ với chiều cao sub-sub button

                // Separator
                CreateSubSubMenuSeparator(yPos);
                yPos += 10;

                CreateSubSubMenuItem("Cập nhật Nhóm hồ sơ", IconsMenu.ic_18, yPos, () => {
                    MauBieuIoc.Kernel.Get<gd_Template_CapNhat_NhomHoSo>(new IParameter[0]).Show();
                });
                yPos += 28;  // Thêm yPos cho item cuối cùng
                break;

            case "ThongTinChiNhanh":
                // Thông tin chi nhánh submenu
                CreateSubSubMenuItem("Thông tin chi nhánh", IconsMenu.ic_delete, yPos, () => {
                    MauBieuIoc.Kernel.Get<GD_Template_Info_ThongtinCN>(new IParameter[0]).Show();
                });
                yPos += 28;  // Đồng bộ với chiều cao sub-sub button

                CreateSubSubMenuItem("Thông tin người dùng", Icons.ic_people, yPos, () => {
                    MauBieuIoc.Kernel.Get<GD_Template_Info_NguoiDung>(new IParameter[0]).Show();
                });
                yPos += 28;  // Đồng bộ với chiều cao sub-sub button

                CreateSubSubMenuItem("Thông tin thông dụng", IconsMenu.ic_visibility, yPos, () => {
                    MauBieuIoc.Kernel.Get<GD_Template_Info_TTThongDung>(new IParameter[0]).Show();
                });
                yPos += 28;  // Thêm yPos cho item cuối cùng
                break;

            case "XoaDuLieu":
                // Xóa dữ liệu submenu
                CreateSubSubMenuItem("Dọn dẹp file rác", Icons.ic_delete, yPos, () => {
                    MauBieuIoc.Kernel.Get<GD_Home_DonDep_FileRac>(new IParameter[0]).Show();
                });
                yPos += 28;  // Thêm yPos cho item cuối cùng
                CreateSubSubMenuItem("Xóa dữ liệu", Icons.ic_delete, yPos, () => {
                    MauBieuIoc.Kernel.Get<GD_Homes_Data_XoaDuLieu>(new IParameter[0]).Show();
                    //MauBieuIoc.Kernel.Get<F_Main_Delete_Data>(new IParameter[0]).Show();
                });
                yPos += 28;  // Thêm yPos cho item cuối cùng
                break;

            case "DongBoUngDung":
                // Đồng bộ ứng dụng submenu
                bool hideMenuSync = _mainService.GetHideMenuSync(FormCore.User);

                if (!hideMenuSync)
                {
                    CreateSubSubMenuItem("Tạo bản cập nhật", Icons.ic_updates, yPos, () => {
                        MauBieuIoc.Kernel.Get<GD_CapNhat_Create>(new IParameter[0]).ShowDialog();
                    });
                    yPos += 28;  // Đồng bộ với chiều cao sub-sub button
                }

                CreateSubSubMenuItem("Nhận bản cập nhật", Icons.ic_contact, yPos, () => {
                    _timer.Stop();
                    GD_CapNhat_Check f_Update_Check = MauBieuIoc.Kernel.Get<GD_CapNhat_Check>(new IParameter[0]);
                    f_Update_Check.CloseCallback = delegate { _timer.Start(); };
                    f_Update_Check.ShowAlert = true;
                    f_Update_Check.ShowDialog();
                });
                yPos += 28;  // Thêm yPos cho item cuối cùng
                break;

            default:
                // Xử lý submenu cấp 3 từ database (có prefix "DB_SUB_")
                if (subMenuId.StartsWith("DB_SUB_"))
                {
                    CreateDatabaseSubSubMenuItems(subMenuId, yPos);
                }
                break;
        }

        // Set panel height based on content - giảm padding để loại bỏ khoảng trống thừa
        // Set panel height based on content, but respect MaximumSize
        int desiredHeight = yPos + 15;  // Giảm padding từ 35 xuống 15
        _subSubMenuPanel.Height = Math.Min(desiredHeight, _subSubMenuPanel.MaximumSize.Height);
    }

    private void CreateDatabaseSubSubMenuItems(string subMenuId, int yPos)
    {
        try
        {
            // Lấy tên submenu từ ID (bỏ prefix "DB_SUB_")
            string subMenuTitle = subMenuId.Replace("DB_SUB_", "");

            // Debug: Log what we're looking for


            // Lấy lại danh sách menu từ database
            IMenuService menuService = MauBieuIoc.Kernel.Get<IMenuService>(new IParameter[0]);
            List<MenuModel> menus = menuService.GetMenus(FormCore.User);

            // Debug: Log menu structure
            if (menus != null)
            {

                foreach (var menu in menus)
                {

                    if (menu.SubMenus != null)
                    {
                        foreach (var sub in menu.SubMenus)
                        {

                        }
                    }
                }
            }

            // Tìm submenu có chứa subMenuTitle
            MenuModel targetSubMenu = null;
            foreach (MenuModel menu in menus)
            {
                if (menu.SubMenus != null)
                {
                    targetSubMenu = menu.SubMenus.FirstOrDefault(sm => sm.Title == subMenuTitle);
                    if (targetSubMenu != null)
                    {

                        break;
                    }
                }
            }

            if (targetSubMenu != null && targetSubMenu.SubMenus != null && targetSubMenu.SubMenus.Count > 0)
            {

                foreach (MenuModel subSubMenu in targetSubMenu.SubMenus)
                {
                    // Lấy icon cho sub-submenu
                    Bitmap subSubMenuIcon = null;
                    if (!string.IsNullOrEmpty(subSubMenu.ImgMenu))
                    {
                        var propertyInfo = typeof(IconsMenu).GetProperty(subSubMenu.ImgMenu, BindingFlags.Static | BindingFlags.Public);
                        if (propertyInfo != null && propertyInfo.PropertyType == typeof(Bitmap))
                        {
                            subSubMenuIcon = (Bitmap)propertyInfo.GetValue(null, null);
                        }
                    }
                    if (subSubMenuIcon == null)
                    {
                        subSubMenuIcon = IconsMenu.blank; // Default blank icon
                    }

                    // Tạo sub-submenu item
                    CreateSubSubMenuItem(subSubMenu.Title, subSubMenuIcon, yPos, () => {
                        HandleDatabaseMenuClick(subSubMenu);
                    });

                    yPos += 28;  // Đồng bộ với chiều cao sub-sub button
                }
            }
            else
            {
                // Nếu không có sub-submenu, hiển thị thông báo
                string message = targetSubMenu == null ?
                    $"Không tìm thấy submenu '{subMenuTitle}'" :
                    $"Submenu '{subMenuTitle}' không có menu con";

                CreateSubSubMenuItem(message, IconsMenu.blank, yPos, () => {
                    MessageBox.Show(message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                });
                yPos += 28;  // Đồng bộ với chiều cao sub-sub button
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error creating database sub-submenu items: {ex.Message}");
            CreateSubSubMenuItem("Lỗi tải submenu", IconsMenu.blank, yPos, () => {
                MessageBox.Show($"Lỗi tải submenu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            });
            yPos += 28;  // Đồng bộ với chiều cao sub-sub button
        }

        // Set panel height based on content - giảm padding để loại bỏ khoảng trống thừa
        // Set panel height based on content, but respect MaximumSize
        int desiredHeight = yPos + 10;
        _subSubMenuPanel.Height = Math.Min(desiredHeight, _subSubMenuPanel.MaximumSize.Height);
    }

    private void CreateSubSubMenuItem(string text, System.Drawing.Image icon, int yPos, Action onClick)
    {
        var button = new Button();
        button.Text = text;
        button.Font = SUBSUBMENU_FONT;
        button.ForeColor = Color.Black;  // Đổi màu chữ thành đen
        button.BackColor = Color.Transparent;
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.TextAlign = ContentAlignment.MiddleLeft;
        button.Size = new Size(270, 28); // Giảm chiều cao để gọn hơn
        button.Location = new Point(2, yPos);  // Giảm margin từ 5px xuống 2px

        if (icon != null)
        {
            // Resize icon to fit smaller button
            var resizedIcon = new Bitmap(icon, new Size(14, 14));
            button.Image = resizedIcon;
            button.ImageAlign = ContentAlignment.MiddleLeft;
            button.TextImageRelation = TextImageRelation.ImageBeforeText;
        }

        // Hover effects với màu sáng phù hợp nền mới
        button.MouseEnter += (s, e) => button.BackColor = Color.FromArgb(48, 152, 238);  // Màu hover sáng hơn
        button.MouseLeave += (s, e) => button.BackColor = Color.Transparent;

        // Click event
        button.Click += (s, e) => {
            HideSubMenu();
            HideSubSubMenu();
            try
            {
                onClick?.Invoke();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error executing action: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        };

        _subSubMenuPanel.Controls.Add(button);
    }

    private void CreateSubMenuSeparator(int yPos)
    {
        // Tạo separator giống như ToolStripSeparator
        Panel separator = new Panel();
        separator.Height = 1;
        separator.Width = 230;
        separator.BackColor = Color.FromArgb(80, 160, 255); // Màu xanh dương
        separator.Location = new Point(10, yPos + 5);

        _subMenuPanel.Controls.Add(separator);
    }

    private void CreateSubSubMenuSeparator(int yPos)
    {
        // Tạo separator cho sub-submenu
        Panel separator = new Panel();
        separator.Height = 1;
        separator.Width = 260;
        separator.BackColor = Color.FromArgb(80, 160, 255); // Màu xanh dương
        separator.Location = new Point(10, yPos + 5);

        _subSubMenuPanel.Controls.Add(separator);
    }

    private void CreateSubMenuItems(string menuId)
    {
        int yPos = 5;

        switch (menuId)
        {
            case "Data":
                // Q/L Dữ liệu submenu items
                CreateSubMenuItem("Hồ sơ đã tạo", IconsMenu.ic_work, yPos, () => {
                    MauBieuIoc.Kernel.Get<gd_Timkiem_Hoso_datao>(new IParameter[0]).Show();
                });
                yPos += 28;  // Khôi phục giá trị gốc

                // Separator
                CreateSubMenuSeparator(yPos);
                yPos += 10;

                CreateSubMenuItem("Thông tin khách hàng", Icons.ic_people, yPos, () => {
                    MauBieuIoc.Kernel.Get<GD_KhachHang_ThongTinKH_Search_New>(new IParameter[0]).Show();
                });
                yPos += 28;  // Khôi phục giá trị gốc

                CreateSubMenuItem("Nhập dữ liệu khách hàng", Icons.ic_file_upload, yPos, () => {
                    MauBieuIoc.Kernel.Get<GD_KhachHang_Import_DuLieuKH>(new IParameter[0]).Show();
                });
                yPos += 28;  // Khôi phục giá trị gốc

                CreateSubMenuItem("Xuất dữ liệu khách hàng", Icons.ic_file_download, yPos, () => {
                    MauBieuIoc.Kernel.Get<gd_KhachHang_XuatDuLieu_excel_new>(new IParameter[0]).Show();
                });
                break;

            case "Utility":
                // Tiện ích submenu items
                CreateSubMenuItem("Tính lãi", IconsMenu.ic_attach_file, yPos, () => {
                    MauBieuIoc.Kernel.Get<GD_Tienich_tinhlai>(new IParameter[0]).Show();
                });
                yPos += 28;  // Khôi phục giá trị gốc

                CreateSubMenuItem("Tạo mẫu biểu theo lô", IconsMenu.ic_word, yPos, () => {
                    MauBieuIoc.Kernel.Get<GD_Tienich_Letter>(new IParameter[0]).Show();
                });
                yPos += 28;  // Khôi phục giá trị gốc

                CreateSubMenuItem("Ghi chú", IconsMenu.ic_build, yPos, () => {
                    MauBieuIoc.Kernel.Get<GD_Tienich_note>(new IParameter[0]).Show();
                });
                yPos += 28;  // Khôi phục giá trị gốc

                CreateSubMenuItem("Lịch vạn niên", IconsMenu.ic_close, yPos, () => {
                    MauBieuIoc.Kernel.Get<GD_Tienich_LichVanNien>(new IParameter[0]).Show();
                });
                break;

            case "Settings":
                // Cài đặt ứng dụng submenu items - theo cấp như menu cũ

                CreateSubMenuItem("Thiết lập ứng dụng", Icons.ic_build, yPos, null, (buttonYPos) => {
                    ShowSubSubMenu("ThietLapUngDung", buttonYPos);
                });
                yPos += 28;  // Khôi phục giá trị gốc

                CreateSubMenuItem("Cập nhật thông tin", Icons.ic_info_outline, yPos, null, (buttonYPos) => {
                    ShowSubSubMenu("ThongTinChiNhanh", buttonYPos);
                });
                yPos += 28;  // Khôi phục giá trị gốc

                CreateSubMenuItem("Cài đặt chung", Icons.ic_setting2, yPos, () => {
                    MauBieuIoc.Kernel.Get<gd_Homes_CaiDatChung>(new IParameter[0]).Show();
                });
                yPos += 28;  // Khôi phục giá trị gốc

                CreateSubMenuItem("Xóa dữ liệu", Icons.ic_delete, yPos, null, (buttonYPos) => {
                    ShowSubSubMenu("XoaDuLieu", buttonYPos);
                });
                yPos += 28;  // Khôi phục giá trị gốc

                CreateSubMenuItem("Tải lại menu", Icons.ic_cached, yPos, () => {
                    ReloadMenu();
                    this.ShowSuccessDialog(Res_Messages.Complete, Res_Messages.LoadMenuSuccess, UIStyle.Green, true, 3000);
                });
                yPos += 28;  // Khôi phục giá trị gốc

                // Separator
                CreateSubMenuSeparator(yPos);
                yPos += 10;

                CreateSubMenuItem("Cập nhật phiên bản", Icons.ic_updates, yPos, () => {
                    MauBieuIoc.Kernel.Get<GD_CapNhat_Checking>(new IParameter[0]).ShowDialog();
                });
                yPos += 28;  // Khôi phục giá trị gốc

                CreateSubMenuItem("Cập nhật mẫu biểu", Icons.ic_add_box, yPos, null, (buttonYPos) => {
                    ShowSubSubMenu("DongBoUngDung", buttonYPos);
                });
                yPos += 28;  // Khôi phục giá trị gốc

                CreateSubMenuItem("Sao lưu dữ liệu", Icons.ic_backup, yPos, () => {
                    MauBieuIoc.Kernel.Get<GD_Homes_Backup_DuLieu>(new IParameter[0]).ShowDialog();
                });
                yPos += 28;  // Khôi phục giá trị gốc

                // Ẩn sub menu "Hướng dẫn sử dụng" và "Thông tin phiên bản" cùng với separator
                /*
                // Separator
                CreateSubMenuSeparator(yPos);
                yPos += 10;

                CreateSubMenuItem("Hướng dẫn sử dụng", Icons.ic_help, yPos, () => {
                    MauBieuIoc.Kernel.Get<F_Utility_Help>(new IParameter[0]).ShowDialog();
                });
                yPos += 28;  // Khôi phục giá trị gốc

                CreateSubMenuItem("Thông tin phiên bản", null, yPos, () => {
                    MauBieuIoc.Kernel.Get<F_Main_Information>(new IParameter[0]).ShowDialog();
                });
                */
                break;

            case "Info":
                // Thông tin submenu items
                CreateSubMenuItem("Hướng dẫn sử dụng", Icons.ic_help, yPos, () => {
                    MauBieuIoc.Kernel.Get<GD_Tienich_Help>(new IParameter[0]).ShowDialog(this);
                });
                yPos += 28;  // Khôi phục giá trị gốc

                CreateSubMenuItem("Thông tin phiên bản", Icons.ic_info_outline, yPos, () => {
                    MauBieuIoc.Kernel.Get<GD_Homes_ThongTinPhienBan>(new IParameter[0]).ShowDialog(this);
                });
                break;

            default:
                // Xử lý các menu từ database (có prefix "DB_")
                if (menuId.StartsWith("DB_"))
                {
                    CreateDatabaseMenuItems(menuId, yPos);
                }
                break;
        }

        // Set panel height based on content - tăng padding cho menu cố định
        // Set panel height based on content, but respect MaximumSize
        int padding = (menuId == "Settings") ? 10 : 35;  // Giảm padding chỉ cho menu Settings
        int desiredHeight = yPos + padding;
        _subMenuPanel.Height = Math.Min(desiredHeight, _subMenuPanel.MaximumSize.Height);
    }

    private void CreateSubMenuItemsFromData(MenuModel menuData)
    {
        int yPos = 5;

        try
        {
            if (menuData != null && menuData.SubMenus != null && menuData.SubMenus.Count > 0)
            {


                // Sử dụng logic tương tự như AddSubMenu - lặp qua TẤT CẢ submenus
                foreach (MenuModel subMenu in menuData.SubMenus)
                {


                    // Kiểm tra và thêm separator trước submenu nếu cần - GIỐNG NHƯ AddSubMenu
                    if (subMenu.ShowSeparatorBefore)
                    {
                        CreateSubMenuSeparator(yPos);
                        yPos += 10;

                    }

                    // Lấy icon cho submenu - GIỐNG NHƯ AddSubMenu  
                    Bitmap subMenuIcon = null;
                    if (!string.IsNullOrEmpty(subMenu.ImgMenu))
                    {
                        var propertyInfo = typeof(IconsMenu).GetProperty(subMenu.ImgMenu, BindingFlags.Static | BindingFlags.Public);
                        if (propertyInfo != null && propertyInfo.PropertyType == typeof(Bitmap))
                        {
                            subMenuIcon = (Bitmap)propertyInfo.GetValue(null, null);
                        }
                    }
                    if (subMenuIcon == null)
                    {
                        subMenuIcon = IconsMenu.blank; // Default blank icon
                    }

                    // Tạo submenu item - GIỐNG NHƯ AddSubMenu
                    if (subMenu.SubMenus != null && subMenu.SubMenus.Count > 0)
                    {
                        // Có submenu cấp 3 - tạo hover action với closure để capture submenu data
                        MenuModel capturedSubMenu = subMenu; // Capture the submenu for closure
                        CreateSubMenuItem(subMenu.Title, subMenuIcon, yPos, null, (buttonYPos) => {
                            ShowSubSubMenuForDatabaseItem(capturedSubMenu, buttonYPos);
                        });

                    }
                    else
                    {
                        // Không có submenu cấp 3 - tạo click action
                        CreateSubMenuItem(subMenu.Title, subMenuIcon, yPos, () => {
                            HandleDatabaseMenuClick(subMenu);
                        });

                    }

                    yPos += 28;  // Khôi phục giá trị gốc
                }


            }
            else
            {
                // Nếu không có submenu, hiển thị thông báo
                string message = menuData == null ? "Menu data is null" :
                                menuData.SubMenus == null ? "SubMenus is null" :
                                "No submenus found";
                ;

                CreateSubMenuItem("Không có menu con", IconsMenu.blank, yPos, () => {
                    MessageBox.Show($"Menu '{menuData?.Title ?? "unknown"}' không có submenu", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                });
                yPos += 28;  // Khôi phục giá trị gốc
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in CreateSubMenuItemsFromData: {ex.Message}");
            Console.WriteLine($"Stack trace: {ex.StackTrace}");
            CreateSubMenuItem("Lỗi tải menu", IconsMenu.blank, yPos, () => {
                MessageBox.Show($"Lỗi tải menu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            });
            yPos += 28;  // Khôi phục giá trị gốc
        }

        // Set panel height based on content - giảm padding để loại bỏ khoảng trống thừa
        // Set panel height based on content, but respect MaximumSize
        int desiredHeight = yPos + 10;
        _subMenuPanel.Height = Math.Min(desiredHeight, _subMenuPanel.MaximumSize.Height);

    }

    private void CreateDatabaseMenuItems(string menuId, int yPos)
    {
        try
        {
            // Tìm menu data từ database dựa trên menuId
            string menuTitle = menuId.Replace("DB_", "");

            // Lấy lại danh sách menu từ database
            IMenuService menuService = MauBieuIoc.Kernel.Get<IMenuService>(new IParameter[0]);
            List<MenuModel> menus = menuService.GetMenus(FormCore.User);

            MenuModel targetMenu = menus?.FirstOrDefault(m => m.Title == menuTitle);

            if (targetMenu != null && targetMenu.SubMenus != null && targetMenu.SubMenus.Count > 0)
            {


                foreach (MenuModel subMenu in targetMenu.SubMenus)
                {


                    // Kiểm tra và thêm separator trước submenu nếu cần
                    if (subMenu.ShowSeparatorBefore)
                    {
                        CreateSubMenuSeparator(yPos);
                        yPos += 10;

                    }

                    // Lấy icon cho submenu
                    Bitmap subMenuIcon = null;
                    if (!string.IsNullOrEmpty(subMenu.ImgMenu))
                    {
                        var propertyInfo = typeof(IconsMenu).GetProperty(subMenu.ImgMenu, BindingFlags.Static | BindingFlags.Public);
                        if (propertyInfo != null && propertyInfo.PropertyType == typeof(Bitmap))
                        {
                            subMenuIcon = (Bitmap)propertyInfo.GetValue(null, null);
                        }
                    }
                    if (subMenuIcon == null)
                    {
                        subMenuIcon = IconsMenu.blank; // Default blank icon
                    }

                    // Tạo submenu item
                    if (subMenu.SubMenus != null && subMenu.SubMenus.Count > 0)
                    {
                        // Có submenu cấp 3 - tạo hover action với closure để capture submenu data
                        MenuModel capturedSubMenu = subMenu; // Capture the submenu for closure
                        CreateSubMenuItem(subMenu.Title, subMenuIcon, yPos, null, (buttonYPos) => {
                            ShowSubSubMenuForDatabaseItem(capturedSubMenu, buttonYPos);
                        });

                    }
                    else
                    {
                        // Không có submenu cấp 3 - tạo click action
                        CreateSubMenuItem(subMenu.Title, subMenuIcon, yPos, () => {
                            HandleDatabaseMenuClick(subMenu);
                        });

                    }

                    yPos += 28;  // Khôi phục giá trị gốc
                }
            }
            else
            {
                // Nếu không có submenu, hiển thị thông báo
                CreateSubMenuItem("Không có menu con", IconsMenu.blank, yPos, () => {
                    MessageBox.Show($"Menu '{menuTitle}' không có submenu", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                });
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error creating database menu items: {ex.Message}");
            CreateSubMenuItem("Lỗi tải menu", IconsMenu.blank, yPos, () => {
                MessageBox.Show($"Lỗi tải menu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            });
        }
    }

    private void HandleDatabaseMenuClick(MenuModel menuModel)
    {
        try
        {
            // Xử lý click vào menu từ database
            if (menuModel.Tag is Guid)
            {
                // Kiểm tra và xử lý menu theo logic gốc trong AddSubMenu
                if (profileService == null)
                {
                    profileService = MauBieuIoc.Kernel.Get<IProfileService>(new IParameter[0]);
                }

                string assetShowingTitle = gd_HoSo_TaoHoSo.GetAssetShowingTitle();
                if (assetShowingTitle != null)
                {
                    this.ShowWarningDialog(Res_Warning.ConfirmTitle, "Vui lòng đóng màn hình " + assetShowingTitle + " trước khi thực hiện thao tác này", UIStyle.Orange, true, 3000);
                    return;
                }

                // Mở form tạo profile theo logic gốc
                Guid folderTemplateId = (Guid)menuModel.Tag;
                ProfileShowTypeModel profileShowTypeModel = profileService.IsTemplateCategoryType(FormCore.User, folderTemplateId);
                if (profileShowTypeModel.IsShowCategoryType)
                {
                    GD_QLTep_HoSo f_File_Profile = MauBieuIoc.Kernel.Get<GD_QLTep_HoSo>(new IParameter[0]);
                    f_File_Profile.Text = menuModel.Title;
                    f_File_Profile.Code = "000000";
                    f_File_Profile.SelectedFolderId = profileShowTypeModel.SelectedFolderId.GetValueOrDefault(Guid.Empty);
                    ShowWithTab(f_File_Profile);
                    f_File_Profile.Show();
                }
                else
                {
                    gd_HoSo_TaoHoSo f_profile_profile_create = MauBieuIoc.Kernel.Get<gd_HoSo_TaoHoSo>(new IParameter[0]);
                    if (f_profile_profile_create.CheckVersion != 10)
                    {
                        throw new Exception("Lỗi chưa xác định (E001)!"); //Loi ban quyen
                    }
                    f_profile_profile_create.Text = menuModel.Title;
                    f_profile_profile_create.FormCode = menuModel.ShortcutKeyString;
                    f_profile_profile_create.Init((Guid)menuModel.Tag, profileShowTypeModel?.SelectedFolderId,
                        ClipboardConfigs.Select((ClipboardConfigModel q) => q.Clone()).ToList(),
                        QRCodeConfigs.Select((QRCodeConfigModel q) => q.Clone()).ToList());
                    f_profile_profile_create.Show();
                    ShowWithTab(f_profile_profile_create);
                }
            }
            else
            {
                MessageBox.Show($"Chức năng cho menu '{menuModel.Title}' chưa được cài đặt", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi thực hiện chức năng: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void CreateSubMenuItem(string text, System.Drawing.Image icon, int yPos, Action onClick, Action<int> onHover = null)
    {
        var button = new Button();
        button.Text = text;
        button.Font = SUBMENU_FONT;
        button.ForeColor = Color.Black;  // Đổi màu chữ thành đen
        button.BackColor = Color.Transparent;
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.TextAlign = ContentAlignment.MiddleLeft;
        button.Size = new Size(240, 28);  // Kích thước tạm thời, sẽ được cập nhật sau
        button.Location = new Point(2, yPos);  // Giảm margin từ 5px xuống 2px

        if (icon != null)
        {
            // Resize icon để vừa vặn hơn
            var resizedIcon = new Bitmap(icon, new Size(16, 16));  // Resize icon to 16x16
            button.Image = resizedIcon;
            button.ImageAlign = ContentAlignment.MiddleLeft;
            button.TextImageRelation = TextImageRelation.ImageBeforeText;
        }

        // Add small arrow icon for items with submenu (thay thế mũi tên ►)
        if (onHover != null)
        {
            // Tạo một small arrow icon đẹp hơn
            button.Paint += (s, e) => {
                // Vẽ mũi tên nhỏ ở góc phải
                int arrowSize = 6;
                int arrowX = button.Width - 15;
                int arrowY = (button.Height - arrowSize) / 2;

                using (SolidBrush arrowBrush = new SolidBrush(Color.LightGray))
                {
                    Point[] arrowPoints = new Point[]
                    {
                        new Point(arrowX, arrowY),
                        new Point(arrowX + arrowSize, arrowY + arrowSize/2),
                        new Point(arrowX, arrowY + arrowSize)
                    };
                    e.Graphics.FillPolygon(arrowBrush, arrowPoints);
                }
            };
        }

        // Hover effects với màu sáng phù hợp nền mới
        button.MouseEnter += (s, e) => {
            button.BackColor = Color.FromArgb(48, 152, 237);  // Màu hover sáng hơn
            // Show sub-submenu if available
            if (onHover != null)
            {
                // Truyền vị trí thực tế của button trong submenu panel
                int buttonTopInPanel = button.Top;
                onHover.Invoke(buttonTopInPanel);
            }
            else
            {
                HideSubSubMenu(); // Hide sub-submenu if no hover action
            }
        };
        button.MouseLeave += (s, e) => button.BackColor = Color.Transparent;

        // Click event
        if (onClick != null)
        {
            button.Click += (s, e) => {
                HideSubMenu();
                HideSubSubMenu();
                try
                {
                    onClick.Invoke();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error executing action: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };
        }

        _subMenuPanel.Controls.Add(button);
    }

    public void UpdateDays(int days)
    {
        if (days <= 5)
        {
            lbreDays.ForeColor = Color.Red;
            if (!GD.Properties.Main.Default.HideRemainWarning)
            {
                GD_Homes_ReportDay_Key f_Main_RemainDay = new GD_Homes_ReportDay_Key();
                f_Main_RemainDay.txtReday.Text = string.Format(MainRes.RemainDaysPopup, days);
                f_Main_RemainDay.ShowDialog();
            }
        }
        else
        {
            lbreDays.ForeColor = Color.ForestGreen;
        }
        //lbreDays.Text = string.Format(MainRes.RemainDays, days);
        lbreDays.Text = string.Format("Còn lại: {0} ngày", days); // Hiển thị số ngày còn lại
    }

    public void ReloadAppName()
    {
        try
        {
            string branchName = _mainService.GetAppSetting(FormCore.User).BranchName;
            if (!string.IsNullOrWhiteSpace(branchName))
            {
                Text = branchName;
            }
        }
        catch (Exception ex)
        {
            //MessageBox.Show(, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
            this.ShowErrorDialog(Res_Warning.ErrorTitle, $"Lỗi: {ex.Message} Vui lòng cập nhật lại!\r\n{ex.InnerException}", UIStyle.Red, true, 3000);
        }
    }

    public void ShowWithTab(Form form)
    {
        if (form.Parent == null && FormCore.AppSetting.IsShowTab)
        {
            if (!_tab.Visible)
            {
                _tab.Visible = true;
            }
            form.TopLevel = false;
            form.Dock = DockStyle.Fill;
            form.FormBorderStyle = FormBorderStyle.None;
            //form.AllowShowTitle = false;
            TabPage tabPage = new TabPage(form.Text + "   ");
            tabPage.Controls.Add(form);
            _tab.TabPages.Add(tabPage);
            _tab.SelectedIndex = _tab.TabPages.Count - 1;
            if (_mainStartupBusiness == null)
            {
                _mainStartupBusiness = MauBieuIoc.Kernel.Get<IMainStartupBusiness>(new IParameter[0]);
            }
            _mainStartupBusiness.UpdateShowType(FormCore.User, FormCore.AppSetting.IsShowTab);
        }
    }

    public void ShowWithoutTab(Form form)
    {
        if (form.Parent != null)
        {
            TabPage value = form.Parent as TabPage;
            form.Parent = null;
            form.TopLevel = true;
            form.Owner = this;
            form.ShowInTaskbar = false;
            form.Dock = DockStyle.None;
            form.FormBorderStyle = FormBorderStyle.None;
            //form.AllowShowTitle = true;
            form.Show();
            _tab.TabPages.Remove(value);
            if (_tab.TabPages.Count == 0)
            {
                _tab.Visible = false;
            }
            if (_mainStartupBusiness == null)
            {
                _mainStartupBusiness = MauBieuIoc.Kernel.Get<IMainStartupBusiness>(new IParameter[0]);
            }
            _mainStartupBusiness.UpdateShowType(FormCore.User, FormCore.AppSetting.IsShowTab);
        }
    }

    private void F_Main_Main_Load(object sender, EventArgs e)
    {
        // Đảm bảo TabControl được positioned đúng sau khi form load hoàn toàn
        AdjustMainContentForSidebar();
    }

    private void LoadMenu(List<MenuModel> menus)
    {
        try
        {
            _menuMb.Items.Clear();
            SearchMenuItems.Clear();
            _menuMb.CanOverflow = true;
            if (menus == null)
            {
                _menuMb.Items.Add(new ToolStripMenuItem("Phục hồi dữ liệu", null, delegate
                {
                    MauBieuIoc.Kernel.Get<GD_Homes_PhucHoiDuLieu>(new IParameter[0]).ShowDialog(this);
                }));
                return;
            }
            //Them doan nay
            foreach (MenuModel menu in menus)
            {
                Bitmap menuIcon = null;
                if (!string.IsNullOrEmpty(menu.ImgMenu))
                {
                    var propertyInfo = typeof(IconsMenu).GetProperty(menu.ImgMenu, BindingFlags.Static | BindingFlags.Public);
                    if (propertyInfo != null && propertyInfo.PropertyType == typeof(Bitmap))
                    {
                        menuIcon = (Bitmap)propertyInfo.GetValue(null, null);
                    }
                    else
                    {

                    }
                }
                if (menuIcon == null)
                {
                    menuIcon = IconsMenu.ic_work;
                }
                ToolStripMenuItem toolStripMenuItem = new ToolStripMenuItem(menu.Title, menuIcon);
                if (menu.ShowSeparatorBefore)
                {
                    _menuMb.Items.Add(new ToolStripSeparator());
                }
                _menuMb.Items.Add(toolStripMenuItem);
                if (menu.SubMenus != null && menu.SubMenus.Count > 0)
                {
                    AddSubMenu(toolStripMenuItem, menu.SubMenus);
                }
            }
            //het them
            _menuMb.Items.Add(new ToolStripMenuItem("&Q/L Dữ liệu", Icons.ic_contact, new ToolStripMenuItem("Hồ sơ đã tạo", IconsMenu.ic_work, delegate
            {
                MauBieuIoc.Kernel.Get<gd_Timkiem_Hoso_datao>(new IParameter[0]).Show();
            }), new ToolStripSeparator(), new ToolStripMenuItem("Thông tin khách hàng", Icons.ic_people, delegate
            {
                MauBieuIoc.Kernel.Get<GD_KhachHang_ThongTinKH_Search>(new IParameter[0]).Show();
            }), new ToolStripMenuItem("Nhập dữ liệu khách hàng", Icons.ic_file_upload, delegate
            {
                MauBieuIoc.Kernel.Get<GD_KhachHang_Import_DuLieuKH>(new IParameter[0]).Show();
            }), new ToolStripMenuItem("Xuất dữ liệu khách hàng", Icons.ic_file_download, delegate
            {
                MauBieuIoc.Kernel.Get<gd_KhachHang_XuatDuLieu_excel>(new IParameter[0]).Show();
            })));
            _menuMb.Items.Add(new ToolStripMenuItem("&Tiện ích", Icons.ic_mood, new ToolStripMenuItem("Tính lãi", IconsMenu.ic_attach_file, delegate
            {
                MauBieuIoc.Kernel.Get<GD_Tienich_tinhlai>(new IParameter[0]).Show();
            }), new ToolStripMenuItem("Ghi chú", IconsMenu.ic_build, delegate
            {
                MauBieuIoc.Kernel.Get<GD_Tienich_note>(new IParameter[0]).Show();
            }), new ToolStripMenuItem("Lịch vạn niên", IconsMenu.ic_close, delegate
            {
                MauBieuIoc.Kernel.Get<GD_Tienich_LichVanNien>(new IParameter[0]).Show();
            })));
            //Doan code menu thon tin
            // Doan code menu Cai dat
            bool hideMenuSync = _mainService.GetHideMenuSync(FormCore.User);
            _menuMb.Items.Add(new ToolStripMenuItem("Cài đặt ứng dụng", Icons.ic_setting2,
                new ToolStripMenuItem("Thiết lập ứng dụng", Icons.ic_build, new ToolStripMenuItem("Quản lý Menu", IconsMenu.ic_menu, delegate
                {
                    MauBieuIoc.Kernel.Get<gd_Template_Menu_manage>(new IParameter[0]).Show();
                }), new ToolStripMenuItem("Nhóm hồ sơ", IconsMenu.ic_nhomhs, delegate
                {
                    MauBieuIoc.Kernel.Get<gd_Template_NhomHoSo_manage>(new IParameter[0]).Show();
                }), new ToolStripMenuItem("Loại Hồ sơ", IconsMenu.ic_loaihoso, delegate
                {
                    MauBieuIoc.Kernel.Get<gd_Template_LoaiHoSo_manage>(new IParameter[0]).Show();
                }), new ToolStripMenuItem("Tên dữ liệu", IconsMenu.ic_tendulieu, delegate
                {
                    MauBieuIoc.Kernel.Get<gd_Template_TenDuLieu_manage>(new IParameter[0]).Show();
                }), new ToolStripMenuItem("Mẫu biểu", IconsMenu.ic_formhs, delegate
                {
                    MauBieuIoc.Kernel.Get<gd_Template_FileMauBieu_manage>(new IParameter[0]).Show();
                }), new ToolStripMenuItem("Danh sách", IconsMenu.ic_view_list, new ToolStripMenuItem("Cấu hình loại danh sách", null, delegate
                {
                    MauBieuIoc.Kernel.Get<gd_Template_DanhSach_LoaiDS_manage>(new IParameter[0]).Show();
                }), new ToolStripMenuItem("Quản lý danh sách", null, delegate
                {
                    MauBieuIoc.Kernel.Get<gd_Template_DanhSach_TenDuLieu_manage>(new IParameter[0]).Show();
                })), new ToolStripMenuItem("Quản lý mẫu biểu chung", null, delegate
                {
                    GD_QLTep_Manager f_File_Manager = MauBieuIoc.Kernel.Get<GD_QLTep_Manager>(new IParameter[0]);
                    f_File_Manager.IsRootConnect = true;
                    f_File_Manager.Show();
                }), new ToolStripSeparator(), new ToolStripMenuItem("Cấu hình Clipboard", IconsMenu.ic_clipboard, delegate
                {
                    GD_Tienich_ClipboardConfig f_Utility_ClipboardConfig = MauBieuIoc.Kernel.Get<GD_Tienich_ClipboardConfig>(new IParameter[0]);
                    f_Utility_ClipboardConfig.ShowDialog();
                    if (f_Utility_ClipboardConfig.ReloadClipboard)
                    {
                        ClipboardConfigs = _mainService.GetClipboardConfig(FormCore.User);
                        _ = ClipboardConfigs.Count;
                    }
                }), new ToolStripMenuItem("Cấu hình Scan QR CCCD", IconsMenu.ic_qrcode, delegate
                {
                    GD_Tienich_QRCodeConfig f_Utility_QRCodeConfig = MauBieuIoc.Kernel.Get<GD_Tienich_QRCodeConfig>(new IParameter[0]);
                    f_Utility_QRCodeConfig.ShowDialog();
                    if (f_Utility_QRCodeConfig.ReloadQRCode)
                    {
                        QRCodeConfigs = _mainService.GetQRCodeConfig(FormCore.User);
                        _ = QRCodeConfigs.Count;
                    }
                }), new ToolStripSeparator(), new ToolStripMenuItem("Cập nhật Nhóm hồ sơ", null, delegate
                {
                    MauBieuIoc.Kernel.Get<gd_Template_CapNhat_NhomHoSo>(new IParameter[0]).Show();
                })),
                    new ToolStripMenuItem("Thông tin người dùng", Icons.ic_info_outline, new ToolStripMenuItem("Thông tin chi nhánh", IconsMenu.ic_delete, delegate
                    {
                        MauBieuIoc.Kernel.Get<GD_Template_Info_ThongtinCN>(new IParameter[0]).Show();
                    }), new ToolStripMenuItem("Thông tin người dùng", Icons.ic_people, delegate
                    {
                        MauBieuIoc.Kernel.Get<GD_Template_Info_NguoiDung>(new IParameter[0]).Show();
                    }), new ToolStripMenuItem("Thông tin thông dụng", null, delegate
                    {
                        MauBieuIoc.Kernel.Get<GD_Template_Info_TTThongDung>(new IParameter[0]).Show();
                    })),
                    //new ToolStripMenuItem("Sửa tên chương trình", Icons.ic_edit, delegate
                    //{
                    //MauBieuIoc.Kernel.Get<f_main_AppName>(new IParameter[0]).ShowDialog(this);
                    //}), 
                    new ToolStripMenuItem("Cài đặt chung", Icons.ic_setting2, delegate
                    {
                        MauBieuIoc.Kernel.Get<gd_Homes_CaiDatChung>(new IParameter[0]).Show(this);
                    }), new ToolStripMenuItem("Xóa dữ liệu", Icons.ic_delete, new ToolStripMenuItem("Dọn dẹp file rác", Icons.ic_delete, delegate
                    {
                        MauBieuIoc.Kernel.Get<GD_Home_DonDep_FileRac>(new IParameter[0]).Show(this);
                    })),
                    //new ToolStripMenuItem("Làm sạch dữ liệu", null, delegate
                    //{
                    //MauBieuIoc.Kernel.Get<F_Main_Delete_Data>(new IParameter[0]).Show();
                    //})), 
                    new ToolStripMenuItem("Tải lại menu", Icons.ic_cached, delegate
                    {
                        ReloadMenu();
                        //MessageBox.Show();
                        this.ShowSuccessDialog(Res_Messages.Complete, Res_Messages.LoadMenuSuccess, UIStyle.Green, true, 3000);
                    }), //new ToolStripMenuItem("Điều khoản sử dụng", null, delegate
                        //{
                        //MauBieuIoc.Kernel.Get<F_Main_Agreement>(new IParameter[0]).ShowDialog(this);
                        //}),
                        //new ToolStripMenuItem("Sao chép APC", null, new ToolStripMenuItem("Sao chép từ APC Free sang APC Pro", null, delegate
                        //{
                        //	MauBieuIoc.Kernel.Get<F_Main_Import_Free>(new IParameter[0]).Show();
                        //}), new ToolStripMenuItem("Sao chép từ APC Enter sang APC Pro", null, delegate
                        //{
                        //	MauBieuIoc.Kernel.Get<F_Update_Enter>(new IParameter[0]).Show(this);
                        //}), new ToolStripMenuItem("Sao chép từ APC Pro sang APC Enter", null, delegate
                        //{
                        //	MauBieuIoc.Kernel.Get<F_Update_ToEnter>(new IParameter[0]).Show(this);
                        //})), 
            new ToolStripSeparator(), new ToolStripMenuItem("Cập nhật phiên bản", Icons.ic_updates, delegate
            {
                MauBieuIoc.Kernel.Get<GD_CapNhat_Checking>(new IParameter[0]).ShowDialog(this);
            }), new ToolStripMenuItem("Cập nhật mẫu biểu", Icons.ic_add_box, new ToolStripMenuItem("Tạo bản cập nhật", Icons.ic_updates, delegate
            {
                MauBieuIoc.Kernel.Get<GD_CapNhat_Create>(new IParameter[0]).ShowDialog(this);
            })
            {
                Visible = !hideMenuSync
            }, new ToolStripMenuItem("Nhận bản cập nhật", Icons.ic_contact, delegate
            {
                _timer.Stop();
                GD_CapNhat_Check f_Update_Check = MauBieuIoc.Kernel.Get<GD_CapNhat_Check>(new IParameter[0]);
                f_Update_Check.CloseCallback = delegate
                {
                    _timer.Start();
                };
                f_Update_Check.ShowAlert = true;
                f_Update_Check.ShowDialog(this);
            })),
                //new ToolStripMenuItem("Thực thi lệnh", null, delegate
                // {
                // MauBieuIoc.Kernel.Get<f_main_ExecureQuery>(new IParameter[0]).ShowDialog(this);
                //}), 
                new ToolStripMenuItem("Sao lưu dữ liệu", Icons.ic_backup, delegate
                {
                    MauBieuIoc.Kernel.Get<GD_Homes_Backup_DuLieu>(new IParameter[0]).ShowDialog(this);
                }), new ToolStripSeparator(), new ToolStripMenuItem("Hướng dẫn sử dụng", Icons.ic_help, delegate
                {
                    MauBieuIoc.Kernel.Get<GD_Tienich_Help>(new IParameter[0]).ShowDialog(this);
                }),
                //new ToolStripMenuItem("Danh sách các hàm", null, delegate
                //{
                // MauBieuIoc.Kernel.Get<f_utility_formular_help>(new IParameter[0]).ShowDialog(this);
                //}), 
                new ToolStripSeparator(), new ToolStripMenuItem("Thông tin phiên bản", null, delegate
                {
                    MauBieuIoc.Kernel.Get<GD_Homes_ThongTinPhienBan>(new IParameter[0]).ShowDialog(this);
                })));

            //_menuMb.Items.Add(new ToolStripMenuItem("&Trợ giúp", Icons.ic_help, new ToolStripMenuItem("Hướng dẫn", null, delegate
            //{
            //	MauBieuIoc.Kernel.Get<F_Utility_Help>(new IParameter[0]).ShowDialog(this);
            //}), new ToolStripMenuItem("Thông tin phiên bản", null, delegate
            //{
            //	MauBieuIoc.Kernel.Get<F_Main_Information>(new IParameter[0]).ShowDialog(this);
            //}), new ToolStripMenuItem("Danh sách các hàm", null, delegate
            //{
            //	MauBieuIoc.Kernel.Get<f_utility_formular_help>(new IParameter[0]).ShowDialog(this);
            //})));
            foreach (ToolStripMenuItem item in _menuMb.Items)
            {
                item.Overflow = ToolStripItemOverflow.AsNeeded;
            }
        }
        catch (Exception ex)
        {
            //MessageBox.Show(, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
            this.ShowErrorDialog(Res_Warning.ErrorTitle, $"Lỗi: {ex.Message} Vui lòng cập nhật lại!\r\n{ex.InnerException}", UIStyle.Red, true, 3000);
        }
    }

    private void AddSubMenu(ToolStripMenuItem menuStripItem, List<MenuModel> menus)
    {
        if (profileService == null)
        {
            profileService = MauBieuIoc.Kernel.Get<IProfileService>(new IParameter[0]);
        }
        foreach (MenuModel menu in menus)
        {
            //lay icon menu
            Bitmap menuIcon = null;
            if (!string.IsNullOrEmpty(menu.ImgMenu))
            {
                var propertyInfo = typeof(IconsMenu).GetProperty(menu.ImgMenu, BindingFlags.Static | BindingFlags.Public);
                if (propertyInfo != null && propertyInfo.PropertyType == typeof(Bitmap))
                {
                    menuIcon = (Bitmap)propertyInfo.GetValue(null, null);
                }
                else
                {
                }
            }
            if (menuIcon == null)
            {
                menuIcon = IconsMenu.blank;
            }
            //end
            ToolStripMenuItem toolStripMenuItem = new ToolStripMenuItem(menu.Title, menuIcon, delegate
            {
                if (menu.Tag is Guid)
                {
                    string assetShowingTitle = gd_HoSo_TaoHoSo.GetAssetShowingTitle();
                    if (assetShowingTitle != null)
                    {
                        //MessageBox.Show();
                        this.ShowWarningDialog(Res_Warning.ConfirmTitle, "Vui lòng đóng màn hình " + assetShowingTitle + " trước khi thực hiện thao tác này", UIStyle.Orange, true, 3000);
                    }
                    else
                    {
                        Guid folderTemplateId = (Guid)menu.Tag;
                        ProfileShowTypeModel profileShowTypeModel = profileService.IsTemplateCategoryType(FormCore.User, folderTemplateId);
                        if (profileShowTypeModel.IsShowCategoryType)
                        {
                            GD_QLTep_HoSo f_File_Profile = MauBieuIoc.Kernel.Get<GD_QLTep_HoSo>(new IParameter[0]);
                            //f_File_Profile.Text = "(" + menu.ShortcutKeyString + ") " + menu.Title;
                            f_File_Profile.Text = menu.Title;
                            f_File_Profile.Code = "000000";
                            f_File_Profile.SelectedFolderId = profileShowTypeModel.SelectedFolderId.GetValueOrDefault(Guid.Empty);
                            ShowWithTab(f_File_Profile);
                            f_File_Profile.Show();
                        }
                        else
                        {
                            gd_HoSo_TaoHoSo f_profile_profile_create = MauBieuIoc.Kernel.Get<gd_HoSo_TaoHoSo>(new IParameter[0]);
                            if (f_profile_profile_create.CheckVersion != 10)
                            {
                                throw new Exception("Lỗi chưa xác định (E001)!"); //Loi ban quyen
                            }
                            //f_profile_profile_create.Text = "(" + menu.ShortcutKeyString + ") " + menu.Title;
                            f_profile_profile_create.Text = menu.Title;
                            f_profile_profile_create.FormCode = menu.ShortcutKeyString;
                            f_profile_profile_create.Init((Guid)menu.Tag, profileShowTypeModel?.SelectedFolderId, ClipboardConfigs.Select((ClipboardConfigModel q) => q.Clone()).ToList(), QRCodeConfigs.Select((QRCodeConfigModel q) => q.Clone()).ToList());
                            f_profile_profile_create.Show();
                            ShowWithTab(f_profile_profile_create);
                        }
                    }
                }
            });
            if (!string.IsNullOrWhiteSpace(menu.ShortcutKeyString) && (menu.SubMenus == null || menu.SubMenus.Count == 0))
            {
                Bitmap menuIcon2 = null;
                if (!string.IsNullOrEmpty(menu.ImgMenu))
                {
                    var propertyInfo = typeof(IconsMenu).GetProperty(menu.ImgMenu, BindingFlags.Static | BindingFlags.Public);
                    if (propertyInfo != null && propertyInfo.PropertyType == typeof(Bitmap))
                    {
                        menuIcon2 = (Bitmap)propertyInfo.GetValue(null, null);
                    }
                    else
                    {
                    }
                }
                if (menuIcon2 == null)
                {
                    menuIcon2 = IconsMenu.blank;
                }
                //toolStripMenuItem.Text = "(" + menu.ShortcutKeyString + ") " + toolStripMenuItem.Text;
                toolStripMenuItem.Text = toolStripMenuItem.Text;
                toolStripMenuItem.Image = menuIcon2;
                toolStripMenuItem.ShortcutKeyDisplayString = menu.ShortcutKeyString;
                toolStripMenuItem.ShowShortcutKeys = false;
                SearchMenuItems.Add(toolStripMenuItem);
            }
            if (menu.ShowSeparatorBefore)
            {
                menuStripItem.DropDownItems.Add(new ToolStripSeparator());
            }
            menuStripItem.DropDownItems.Add(toolStripMenuItem);
            if (menu.SubMenus != null && menu.SubMenus.Count > 0)
            {
                AddSubMenu(toolStripMenuItem, menu.SubMenus);
            }
        }
    }

    private void UpdateStatusBar()
    {
        // Ẩn taskbar - Comment để ẩn taskbar, uncomment để hiển thị lại
        // pnBottom.Visible = true;
        pnBottom.Visible = false; // Ẩn taskbar

        lbCurrentDate.Text = DateTime.Today.ToShortDateString();
        lbVersion.Text = string.Format(MainRes.MauBieuVersion, FormCore.AppSetting.AppVersion);

        // Cập nhật label version trong sidebar header
        if (_sidebarVersionLabel != null)
        {
            _sidebarVersionLabel.Text = string.Format(MainRes.MauBieuVersion, FormCore.AppSetting.AppVersion);
        }

        // Cập nhật label current date trong sidebar footer
        if (_sidebarCurrentDateLabel != null)
        {
            // Nếu lbCurrentDate có text thì sử dụng, nếu không thì dùng text mặc định
            if (!string.IsNullOrEmpty(lbCurrentDate.Text))
            {
                _sidebarCurrentDateLabel.Text = "Ngày giao dịch: " + lbCurrentDate.Text;
            }
            else
            {
                _sidebarCurrentDateLabel.Text = "Ngày giao dịch: " + DateTime.Today.ToShortDateString();
            }
        }
    }

    private void _timer_Tick(object sender, EventArgs e)
    {
        CheckUpdate(FormCore.AppSetting.CheckUpdateInternal);
    }

    private void _ts_HasUpdate_Click(object sender, EventArgs e)
    {
        MauBieuIoc.Kernel.Get<GD_CapNhat_Checking>(new IParameter[0]).Show(this);
    }

    private void F_Main_Main_FormClosing(object sender, FormClosingEventArgs e)
    {
        if (_mainStartupBusiness == null)
        {
            _mainStartupBusiness = MauBieuIoc.Kernel.Get<IMainStartupBusiness>(new IParameter[0]);
        }
        _mainStartupBusiness.UpdateLastAccess(FormCore.User);
    }

    private void _menuViewFormType_Click(object sender, EventArgs e)
    {
        // Mở form danh sách tab thay vì mở dạng cửa sổ
        gd_Homes_list_HoSo tabListForm = new gd_Homes_list_HoSo(_tab, this);
        tabListForm.ShowDialog();
    }

    private void _tab_DrawItem(object sender, DrawItemEventArgs e)
    {
        ChangeTabColor(e);
    }

    private void _tab_MouseDown(object sender, MouseEventArgs e)
    {
        for (int i = 0; i < _tab.TabCount; i++)
        {
            if (!_tab.GetTabRect(i).Contains(e.Location))
            {
                continue;
            }
            _tab.SelectedIndex = i;
            TabPage tabPage = _tab.TabPages[i];
            Rectangle tabRect = _tab.GetTabRect(i);
            if (!new Rectangle(tabRect.Right - 20, tabRect.Top + 3, 25, 21).Contains(e.Location))
            {
                continue;
            }
            BaseForm baseForm = tabPage.Controls.OfType<BaseForm>().FirstOrDefault();
            if (baseForm == null)
            {
                _tab.TabPages.Remove(tabPage);
                if (_tab.TabPages.Count == 0)
                {
                    _tab.Visible = false;
                }
                break;
            }
            baseForm.Close();
            if (baseForm.IsClosed && tabPage != null)
            {
                _tab.TabPages.Remove(tabPage);
                if (_tab.TabPages.Count == 0)
                {
                    _tab.Visible = false;
                }
            }
        }
    }

    private void _menuClose_Click(object sender, EventArgs e)
    {
        TabPage selectedTab = _tab.SelectedTab;
        BaseForm baseForm = selectedTab?.Controls.OfType<BaseForm>().FirstOrDefault();
        if (baseForm == null)
        {
            return;
        }
        baseForm.Close();
        if (baseForm.IsClosed && selectedTab != null)
        {
            _tab.TabPages.Remove(selectedTab);
            if (_tab.TabPages.Count == 0)
            {
                _tab.Visible = false;
            }
        }
    }

    private void _tab_MouseClick(object sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Right)
        {
            return;
        }
        for (int i = 0; i < _tab.TabCount; i++)
        {
            if (_tab.GetTabRect(i).Contains(e.Location))
            {
                _tab.SelectedIndex = i;
                _menuRightClick.Show(Control.MousePosition.X, Control.MousePosition.Y + 3);
            }
        }
    }

    private void CheckUpdate(bool isAutoPopup)
    {
        MauBieuIoc.Kernel.Get<IUpdateBusiness>(new IParameter[0]).CheckInternalUpdate(this, FormCore.User, FormCore.AppSetting.AppVersion, FormCore.AppSetting.LinkUpdate, delegate (ResponseModel<ContentUpdateVersion> rep)
        {
            if (rep.Status == Status.Success)
            {
                if (isAutoPopup)
                {
                    _timer.Stop();
                    GD_CapNhat_Check f_Update_Check = MauBieuIoc.Kernel.Get<GD_CapNhat_Check>(new IParameter[0]);
                    f_Update_Check.CloseCallback = delegate
                    {
                        _timer.Start();
                    };
                    f_Update_Check.ShowDialog();
                }
            }
            else
            {
                _ts_HasUpdate.Visible = false;
            }
        });
    }

    private string InitFolderPath(IUserSetting userSetting)
    {
        string result = string.Empty;
        if (!string.IsNullOrEmpty(userSetting.DocsPath) && new DirectoryInfo(userSetting.DocsPath).Exists)
        {
            result = userSetting.DocsPath;
        }
        return result;
    }

    private void ChangeTabColor(DrawItemEventArgs e)
    {
        Brush brush = new SolidBrush(Color.FromArgb(255, 171, 171, 171));
        Brush brush2 = new SolidBrush(Color.FromArgb(18, 90, 176));
        Brush brush3 = new SolidBrush(Color.FromArgb(255, 171, 171, 171));

        Font font;
        if (e.Index == _tab.SelectedIndex)
        {
            font = new Font(e.Font, FontStyle.Regular);
            //brush = new SolidBrush(Color.FromArgb(255, 240, 240, 240));
            brush = new SolidBrush(Color.FromArgb(243, 249, 255));
        }
        else
        {
            font = e.Font;
            brush2 = new SolidBrush(Color.Black);
        }
        Rectangle tabRect = _tab.GetTabRect(_tab.TabPages.Count - 1);
        Rectangle rect = new Rectangle(tabRect.Right, 2, _tab.Right - tabRect.Width + 1, tabRect.Height + 2);
        string s = _tab.TabPages[e.Index].Text;
        StringFormat stringFormat = new StringFormat
        {
            Alignment = StringAlignment.Center
        };
        Rectangle bounds = e.Bounds;
        bounds = new Rectangle(bounds.X, bounds.Y + 3, bounds.Width, bounds.Height);
        Rectangle rect2 = new Rectangle(e.Bounds.X, e.Bounds.Y + 2, e.Bounds.Width, e.Bounds.Height + 1);
        Rectangle rect3 = new Rectangle(bounds.X + bounds.Width - 23, bounds.Y, 20, 20);
        e.Graphics.FillRectangle(brush3, rect);
        e.Graphics.FillRectangle(brush, rect2);
        e.Graphics.DrawString(s, font, brush2, bounds, stringFormat);
        e.Graphics.DrawImage(Icons.ic_close, rect3);
        stringFormat.Dispose();
        if (e.Index == _tab.SelectedIndex)
        {
            font.Dispose();
            brush.Dispose();
        }
        else
        {
            brush.Dispose();
            brush2.Dispose();
        }
    }

    private void LoadUpdate()
    {
    }

    private void LoadUpdate(string[] args)
    {
        if (args != null && args.Length != 0 && args.FirstOrDefault((string q) => q.ToLower() == "-update" || q.ToLower() == "/update") != null)
        {
            MauBieuIoc.Kernel.Get<IUpdateRepository>(new IParameter[0]).ScriptUpdate(FormCore.AppSetting.AppVersion);
        }
    }

    private void BackupTemp()
    {
        try
        {
            MauBieuIoc.Kernel.Get<ILocalSetting>(new IParameter[0]);
            if (_mainStartupBusiness == null)
            {
                _mainStartupBusiness = MauBieuIoc.Kernel.Get<IMainStartupBusiness>(new IParameter[0]);
            }
            _mainStartupBusiness.BackupDataTemp(FormCore.User, delegate (ResponseModel res)
            {
                if (!res.IsSuccess)
                {
                    //MessageBox.Show(, );
                    this.ShowWarningDialog(Text, res.Message, UIStyle.Orange, true, 3000);
                }
            });
        }
        catch
        {
        }
    }

    private void CheckDataInterrupt()
    {
        if (_mainStartupBusiness == null)
        {
            _mainStartupBusiness = MauBieuIoc.Kernel.Get<IMainStartupBusiness>(new IParameter[0]);
        }
        Loading loading = new Loading();
        loading.DoWork += delegate (object s1, DoWorkEventArgs e1)
        {
            ResponseModel result = _mainStartupBusiness.CheckDatahealth(FormCore.User);
            e1.Result = result;
        };
        loading.RunWorkerCompleted += delegate (object s1, RunWorkerCompletedEventArgs e1)
        {
            if (e1.Error != null)
            {
                //ShowError();
                this.ShowErrorDialog(Res_Warning.ErrorTitle, e1.Error.Message, UIStyle.Red, true, 3000);
            }
            //else if (((ResponseModel)e1.Result).Status == Status.Fail && MessageBox.Show("Dữ liệu đã bị hỏng, bạn có muốn thử cập nhật lại dữ liệu dự phòng?", "Thông báo", MessageBoxButtons.YesNo) == DialogResult.Yes)
            else if (((ResponseModel)e1.Result).Status == Status.Fail && this.ShowAskDialog(Res_Warning.ConfirmTitle, "Dữ liệu đã bị hỏng, bạn có muốn thử cập nhật lại dữ liệu dự phòng?", UIStyle.Orange, false))
            {
                MauBieuIoc.Kernel.Get<GD_Homes_PhucHoiDuLieu>(new IParameter[0]).ShowDialog();
            }
        };
        loading.RunWorkerAsync();
    }

    private void SetDefaultConfig()
    {
        bool readTextSpecial = _mainService.GetReadTextSpecial(FormCore.User);
        bool readTextSpecial2 = _mainService.GetReadTextSpecial1(FormCore.User);
        NumberHelper.SetReadTextSpecial(readTextSpecial);
        NumberHelper.SetReadTextSpecial1(readTextSpecial2);
        ClipboardConfigs = _mainService.GetClipboardConfig(FormCore.User);
        QRCodeConfigs = _mainService.GetQRCodeConfig(FormCore.User);
        _ = ClipboardConfigs.Count;
        _ = QRCodeConfigs.Count;
        FormCore.User.BranchSiteId = _mainService.GetSiteIdSelected(FormCore.User);
    }

    private void _timerMain_Tick(object sender, EventArgs e)
    {
        timeMainCount++;
        if (timeMainCount % 19 == 0 && GD.Properties.Main.Default.AutoBackupTemp)
        {
            CheckDataInterrupt();
        }
        if (timeMainCount % 29 == 0 && GD.Properties.Main.Default.AutoBackupTemp)
        {
            BackupTemp();
        }
    }

    private void F_Main_Main_Shown(object sender, EventArgs e)
    {
        try
        {
            if (_mainStartupBusiness == null)
            {
                _mainStartupBusiness = MauBieuIoc.Kernel.Get<IMainStartupBusiness>(new IParameter[0]);
            }
            if (_mainStartupBusiness.CheckDatahealth(FormCore.User).Status == Status.Fail)
            {
                _menuMb.Items.Clear();
                _menuMb.Items.Add(new ToolStripMenuItem("Phục hồi dữ liệu", null, delegate
                {
                    MauBieuIoc.Kernel.Get<GD_Homes_PhucHoiDuLieu>(new IParameter[0]).ShowDialog(this);
                }));
            }
            ResponseModel<CheckingUpdateModel> responseModel = _updateService.CheckUpdate(FormCore.User);
            if (responseModel.IsSuccess && !(responseModel.Data.Version.Trim() == FormCore.AppSetting.AppVersion.Trim()))
            {
                MauBieuIoc.Kernel.Get<IUpdateRepository>(new IParameter[0]).ScriptUpdate(FormCore.AppSetting.AppVersion);
            }

            // Đảm bảo TabControl được positioned đúng sau khi form shown hoàn toàn
            AdjustMainContentForSidebar();
        }
        catch
        {
        }
    }

    public void CloseSelectedTab()
    {
        if (_tab.SelectedTab == null)
        {
            return;
        }
        BaseForm baseForm = _tab.SelectedTab.Controls.OfType<BaseForm>().FirstOrDefault();
        if (baseForm == null)
        {
            return;
        }
        baseForm.Close();
        if (baseForm.IsClosed && _tab.SelectedTab != null)
        {
            _tab.TabPages.Remove(_tab.SelectedTab);
            if (_tab.TabPages.Count == 0)
            {
                _tab.Visible = false;
            }
        }
    }

    private void txtSearchFormCode_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Return)
        {
            return;
        }
        e.Handled = true;
        e.SuppressKeyPress = true;
        if (string.IsNullOrEmpty(txtSearchFormCode.Text.Trim()))
        {
            return;
        }
        string assetShowingTitle = gd_HoSo_TaoHoSo.GetAssetShowingTitle();
        if (assetShowingTitle != null)
        {
            //MessageBox.Show();
            this.ShowWarningDialog(Res_Warning.ConfirmTitle, "Vui lòng đóng màn hình " + assetShowingTitle + " trước khi thực hiện thao tác này", UIStyle.Orange, true, 3000);
            return;
        }
        ToolStripMenuItem toolStripMenuItem = SearchMenuItems.Where((ToolStripMenuItem q) => q.ShortcutKeyDisplayString == txtSearchFormCode.Text.Trim()).FirstOrDefault();
        if (toolStripMenuItem != null)
        {
            toolStripMenuItem.PerformClick();
            txtSearchFormCode.Text = string.Empty;
            lbStatus.Text = string.Empty;
        }
        else
        {
            lbStatus.Text = "Không tồn tại hồ sơ có mã: " + txtSearchFormCode.Text.Trim();
        }
    }

    private void lbreDays_Click(object sender, EventArgs e)
    {
        //MauBieuIoc.Kernel.Get<F_Main_Setup>(new IParameter[0]).Show(this);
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
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD_Homes_Main));
        this._notifyIcon = new System.Windows.Forms.NotifyIcon(this.components);
        this._timer = new System.Windows.Forms.Timer(this.components);
        this._menuRightClick = new Sunny.UI.UIContextMenuStrip();
        this._menuViewFormType = new System.Windows.Forms.ToolStripMenuItem();
        this._menuClose = new System.Windows.Forms.ToolStripMenuItem();
        this._tab = new System.Windows.Forms.TabControl();
        this._menuMb = new Controls.Controls.Menu_MB();
        this.StyleManager = new Sunny.UI.UIStyleManager(this.components);
        this._timerMain = new System.Windows.Forms.Timer(this.components);
        this.pnBottom = new System.Windows.Forms.Panel();
        this.tableBottom = new System.Windows.Forms.TableLayoutPanel();
        this.lbStatus = new System.Windows.Forms.Label();
        this.lbCurrentDate = new System.Windows.Forms.Label();
        this.panel1 = new System.Windows.Forms.Panel();
        this.lbVersion = new System.Windows.Forms.Label();
        this.lbreDays = new System.Windows.Forms.Label();
        this.lbUserName = new System.Windows.Forms.Label();
        this.panel2 = new System.Windows.Forms.Panel();
        this.label1 = new Sunny.UI.UILabel();
        this.txtSearchFormCode = new Sunny.UI.UITextBox();
        this._ts_HasUpdate = new System.Windows.Forms.LinkLabel();
        this.toolTipMain = new System.Windows.Forms.ToolTip(this.components);
        this._menuRightClick.SuspendLayout();
        this.pnBottom.SuspendLayout();
        this.tableBottom.SuspendLayout();
        this.panel1.SuspendLayout();
        this.panel2.SuspendLayout();
        this.SuspendLayout();
        // 
        // _notifyIcon
        // 
        this._notifyIcon.Text = "5491 - Mẫu biểu";
        // 
        // _timer
        // 
        this._timer.Tick += new System.EventHandler(this._timer_Tick);
        // 
        // _menuRightClick
        // 
        this._menuRightClick.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
        this._menuRightClick.Font = new System.Drawing.Font("Verdana", 12F);
        this._menuRightClick.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this._menuViewFormType,
            this._menuClose});
        this._menuRightClick.Name = "_menuRightClick";
        this._menuRightClick.Size = new System.Drawing.Size(206, 48);
        // 
        // _menuViewFormType
        // 
        //this._menuViewFormType.Enabled = false;
        this._menuViewFormType.Name = "_menuViewFormType";
        this._menuViewFormType.Size = new System.Drawing.Size(205, 22);
        this._menuViewFormType.Text = "Danh sách hồ sơ";
        this._menuViewFormType.Click += new System.EventHandler(this._menuViewFormType_Click);
        // 
        // _menuClose
        // 
        this._menuClose.Name = "_menuClose";
        this._menuClose.Size = new System.Drawing.Size(205, 22);
        this._menuClose.Text = "Đóng";
        this._menuClose.Click += new System.EventHandler(this._menuClose_Click);
        // 
        // _tab
        // 
        this._tab.Dock = System.Windows.Forms.DockStyle.Fill;
        this._tab.DrawMode = System.Windows.Forms.TabDrawMode.OwnerDrawFixed;
        this._tab.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
        this._tab.Location = new System.Drawing.Point(0, 37);
        this._tab.Name = "_tab";
        this._tab.Padding = new System.Drawing.Point(20, 3);
        this._tab.SelectedIndex = 0;
        this._tab.Size = new System.Drawing.Size(885, 373);
        this._tab.TabIndex = 4;
        this._tab.Visible = false;
        this._tab.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this._tab_DrawItem);
        this._tab.MouseClick += new System.Windows.Forms.MouseEventHandler(this._tab_MouseClick);
        this._tab.MouseDown += new System.Windows.Forms.MouseEventHandler(this._tab_MouseDown);
        // 
        // _menuMb
        // 
        this._menuMb.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
        this._menuMb.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.Flow;
        this._menuMb.Location = new System.Drawing.Point(0, 30);
        this._menuMb.Name = "_menuMb";
        this._menuMb.Padding = new System.Windows.Forms.Padding(6, 2, 0, 5);
        this._menuMb.Size = new System.Drawing.Size(885, 7);
        this._menuMb.TabIndex = 1;
        // 
        // StyleManager
        // 
        this.StyleManager.DPIScale = true;
        this.StyleManager.GlobalFont = true;
        this.StyleManager.GlobalFontName = "Verdana";
        this.StyleManager.MultiLanguageSupport = true;
        // 
        // _timerMain
        // 
        this._timerMain.Enabled = true;
        this._timerMain.Interval = 60000;
        this._timerMain.Tick += new System.EventHandler(this._timerMain_Tick);
        // 
        // pnBottom
        // 
        this.pnBottom.BackColor = System.Drawing.SystemColors.ButtonHighlight;
        this.pnBottom.Controls.Add(this.tableBottom);
        this.pnBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.pnBottom.Location = new System.Drawing.Point(0, 410);
        this.pnBottom.Name = "pnBottom";
        this.pnBottom.Size = new System.Drawing.Size(885, 24);
        this.pnBottom.TabIndex = 7;
        // 
        // tableBottom
        // 
        this.tableBottom.ColumnCount = 6;
        this.tableBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80F));
        this.tableBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 300F));
        this.tableBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 140F));
        this.tableBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tableBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
        this.tableBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 9F));
        this.tableBottom.Controls.Add(this.lbStatus, 3, 0);
        this.tableBottom.Controls.Add(this.lbCurrentDate, 0, 0);
        this.tableBottom.Controls.Add(this.panel1, 1, 0);
        this.tableBottom.Controls.Add(this.lbUserName, 4, 0);
        this.tableBottom.Controls.Add(this.panel2, 2, 0);
        this.tableBottom.Controls.Add(this._ts_HasUpdate, 4, 0);
        this.tableBottom.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tableBottom.Location = new System.Drawing.Point(0, 0);
        this.tableBottom.Name = "tableBottom";
        this.tableBottom.RowCount = 1;
        this.tableBottom.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tableBottom.Size = new System.Drawing.Size(885, 24);
        this.tableBottom.TabIndex = 0;
        // 
        // lbStatus
        // 
        this.lbStatus.AutoSize = true;
        this.lbStatus.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lbStatus.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
        this.lbStatus.ForeColor = System.Drawing.Color.Blue;
        this.lbStatus.Location = new System.Drawing.Point(523, 0);
        this.lbStatus.Name = "lbStatus";
        this.lbStatus.Size = new System.Drawing.Size(154, 24);
        this.lbStatus.TabIndex = 8;
        this.lbStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // lbCurrentDate
        // 
        this.lbCurrentDate.AutoSize = true;
        this.lbCurrentDate.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lbCurrentDate.Font = new System.Drawing.Font("Tahoma", 9F);
        this.lbCurrentDate.Location = new System.Drawing.Point(3, 0);
        this.lbCurrentDate.Name = "lbCurrentDate";
        this.lbCurrentDate.Size = new System.Drawing.Size(74, 24);
        this.lbCurrentDate.TabIndex = 0;
        this.lbCurrentDate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // panel1
        // 
        this.panel1.Controls.Add(this.lbVersion);
        this.panel1.Controls.Add(this.lbreDays);
        this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
        this.panel1.Location = new System.Drawing.Point(80, 0);
        this.panel1.Margin = new System.Windows.Forms.Padding(0);
        this.panel1.Name = "panel1";
        this.panel1.Size = new System.Drawing.Size(300, 24);
        this.panel1.TabIndex = 4;
        // 
        // lbVersion
        // 
        this.lbVersion.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lbVersion.AutoSize = true;
        this.lbVersion.Font = new System.Drawing.Font("Tahoma", 9F);
        this.lbVersion.Location = new System.Drawing.Point(3, 5);
        this.lbVersion.Name = "lbVersion";
        this.lbVersion.Size = new System.Drawing.Size(121, 14);
        this.lbVersion.TabIndex = 2;
        this.lbVersion.Text = "5491 - Tạo Mẫu Biểu";
        this.lbVersion.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // lbreDays
        // 
        this.lbreDays.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lbreDays.AutoSize = true;
        this.lbreDays.Font = new System.Drawing.Font("Tahoma", 9F);
        this.lbreDays.Location = new System.Drawing.Point(158, 5);
        this.lbreDays.Margin = new System.Windows.Forms.Padding(3, 3, 3, 0);
        this.lbreDays.Name = "lbreDays";
        this.lbreDays.Size = new System.Drawing.Size(0, 14);
        this.lbreDays.TabIndex = 3;
        this.lbreDays.Click += new System.EventHandler(this.lbreDays_Click);
        // 
        // lbUserName
        // 
        this.lbUserName.AutoSize = true;
        this.lbUserName.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lbUserName.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
        this.lbUserName.Location = new System.Drawing.Point(879, 0);
        this.lbUserName.Name = "lbUserName";
        this.lbUserName.Size = new System.Drawing.Size(3, 24);
        this.lbUserName.TabIndex = 5;
        this.lbUserName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // panel2
        // 
        this.panel2.Controls.Add(this.label1);
        this.panel2.Controls.Add(this.txtSearchFormCode);
        this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
        this.panel2.Location = new System.Drawing.Point(380, 0);
        this.panel2.Margin = new System.Windows.Forms.Padding(0);
        this.panel2.Name = "panel2";
        this.panel2.Size = new System.Drawing.Size(140, 24);
        this.panel2.TabIndex = 6;
        // 
        // label1
        // 
        this.label1.AutoSize = true;
        this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
        this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
        this.label1.Location = new System.Drawing.Point(3, 5);
        this.label1.Name = "label1";
        this.label1.Size = new System.Drawing.Size(62, 17);
        this.label1.TabIndex = 8;
        this.label1.Text = "Mã mẫu:";
        this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        this.toolTipMain.SetToolTip(this.label1, "Nhập mã mẫu biểu (là 6 số nằm trước tên hồ sơ) vào đây rồi bấm Enter để mở nhanh " +
    "hồ sơ");
        this.label1.Visible = false;
        // 
        // txtSearchFormCode
        // 
        this.txtSearchFormCode.Cursor = System.Windows.Forms.Cursors.IBeam;
        this.txtSearchFormCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
        this.txtSearchFormCode.Location = new System.Drawing.Point(65, 2);
        this.txtSearchFormCode.Margin = new System.Windows.Forms.Padding(3, 3, 3, 0);
        this.txtSearchFormCode.MinimumSize = new System.Drawing.Size(1, 16);
        this.txtSearchFormCode.Name = "txtSearchFormCode";
        this.txtSearchFormCode.Padding = new System.Windows.Forms.Padding(5);
        this.txtSearchFormCode.ShowText = false;
        this.txtSearchFormCode.Size = new System.Drawing.Size(70, 18);
        this.txtSearchFormCode.TabIndex = 7;
        this.txtSearchFormCode.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
        this.toolTipMain.SetToolTip(this.txtSearchFormCode, "Nhập mã form (là 6 số nằm trước tên hồ sơ) vào đây rồi bấm Enter để mở nhanh hồ s" +
    "ơ");
        this.txtSearchFormCode.Visible = false;
        this.txtSearchFormCode.Watermark = "";
        this.txtSearchFormCode.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSearchFormCode_KeyDown);
        // 
        // _ts_HasUpdate
        // 
        this._ts_HasUpdate.Dock = System.Windows.Forms.DockStyle.Right;
        this._ts_HasUpdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
        this._ts_HasUpdate.LinkColor = System.Drawing.Color.Red;
        this._ts_HasUpdate.Location = new System.Drawing.Point(683, 0);
        this._ts_HasUpdate.Name = "_ts_HasUpdate";
        this._ts_HasUpdate.Size = new System.Drawing.Size(190, 24);
        this._ts_HasUpdate.TabIndex = 7;
        this._ts_HasUpdate.TabStop = true;
        this._ts_HasUpdate.Text = "Có phiên bản cập nhật mới";
        this._ts_HasUpdate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this._ts_HasUpdate.Visible = false;
        this._ts_HasUpdate.Click += new System.EventHandler(this._ts_HasUpdate_Click);
        // 
        // toolTipMain
        // 
        this.toolTipMain.AutoPopDelay = 5000;
        this.toolTipMain.InitialDelay = 100;
        this.toolTipMain.ReshowDelay = 100;
        this.toolTipMain.ShowAlways = true;
        // 
        // F_Main_Main
        // 
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
        this.BackColor = System.Drawing.SystemColors.AppWorkspace;
        this.ClientSize = new System.Drawing.Size(885, 434);
        this.Controls.Add(this._tab);
        this.Controls.Add(this.pnBottom);
        this.Controls.Add(this._menuMb);
        this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
        this.KeyPreview = true;
        this.Name = "F_Main_Main";
        this.Padding = new System.Windows.Forms.Padding(0, 30, 0, 0);
        this.Text = "5491 - Mẫu biểu";
        this.TitleHeight = 30;
        this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
        this.ZoomScaleRect = new System.Drawing.Rectangle(15, 15, 885, 434);
        this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.F_Main_Main_FormClosing);
        this.Load += new System.EventHandler(this.F_Main_Main_Load);
        this.Shown += new System.EventHandler(this.F_Main_Main_Shown);
        this._menuRightClick.ResumeLayout(false);
        this.pnBottom.ResumeLayout(false);
        this.tableBottom.ResumeLayout(false);
        this.tableBottom.PerformLayout();
        this.panel1.ResumeLayout(false);
        this.panel1.PerformLayout();
        this.panel2.ResumeLayout(false);
        this.panel2.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();

    }

    void IMainForm.Close()
    {
        Close();
    }
}