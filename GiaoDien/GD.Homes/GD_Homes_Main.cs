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

public partial class GD_Homes_Main : FormCore, IMainForm
{
    private ILog _log;

    private IUserSetting _userSetting;

    private IMainStartupBusiness _mainStartupBusiness;

    private List<ToolStripMenuItem> SearchMenuItems = new List<ToolStripMenuItem>();

    private IProfileService profileService;

    private IContainer components;

    private UIStyleManager StyleManager;

    private Menu_MB _menuMb;

    private NotifyIcon _notifyIcon;

    private Timer _timer;

    private UIContextMenuStrip _menuRightClick;

    private ToolStripMenuItem _menuViewFormType;

    private ToolStripMenuItem _menuClose;

    private ToolStripMenuItem _menuOpenWindow;

    private Controls.Controls.TabControl_5491 _tab;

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
            // Đặt lại sau khi form đã scale theo DPI: title bar và Padding.Top cùng = 30 * tỉ lệ DPI (100% => 30)
            this.TitleHeight = S(30);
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
            MauBieuIoc.Kernel.Bind<Models.Interfaces.PhuongAn.IPhuongAnRepository>().To<Daos.PhuongAn.PhuongAnRepository>();
            MauBieuIoc.Kernel.Bind<Models.Interfaces.PhuongAn.IPhuongAnService>().To<MSel.PhuongAn.PhuongAnService>();
            MauBieuIoc.Kernel.Bind<Models.Interfaces.PhuongAn.IPhuongAnBusiness>().To<BUS.PhuongAn.PhuongAnBusiness>();
        }
        catch (Exception ex)
        {
            //MessageBox.Show(, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
            this.ShowErrorDialog(Res_Warning.ErrorTitle, $"Lỗi: {ex.Message} Vui lòng cập nhật lại!\r\n{ex.InnerException}", UIStyle.Red, true, 3000);
        }
    }

    public override void Init()
    {
        // Tạo sidebar trước
        InitializeSidebar();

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

        // Phiên bản ở đầu sidebar, ngày giao dịch ở chân sidebar
        if (_sidebar != null)
        {
            _sidebar.Title = lbVersion.Text;
            _sidebar.FooterText = "Ngày giao dịch: " + lbCurrentDate.Text;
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
        this._menuOpenWindow = new System.Windows.Forms.ToolStripMenuItem();
        this._tab = new Controls.Controls.TabControl_5491();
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
        this._menuRightClick.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
        this._menuRightClick.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this._menuOpenWindow,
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
        // _menuOpenWindow
        //
        this._menuOpenWindow.Name = "_menuOpenWindow";
        this._menuOpenWindow.Size = new System.Drawing.Size(205, 22);
        this._menuOpenWindow.Text = "Mở dạng cửa sổ";
        this._menuOpenWindow.Click += new System.EventHandler(this._menuOpenWindow_Click);
        // 
        // _tab
        // 
        this._tab.Dock = System.Windows.Forms.DockStyle.Fill;
        this._tab.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
        this._tab.Location = new System.Drawing.Point(0, 37);
        this._tab.Name = "_tab";
        this._tab.SelectedIndex = 0;
        this._tab.Size = new System.Drawing.Size(885, 373);
        this._tab.TabIndex = 4;
        this._tab.Visible = false;
        this._tab.MouseClick += new System.Windows.Forms.MouseEventHandler(this._tab_MouseClick);
        this._tab.TabCloseRequested += new System.EventHandler<Controls.Controls.TabCloseRequestedEventArgs>(this._tab_TabCloseRequested);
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
        this.StyleManager.GlobalFontName = "Microsoft Sans Serif"; // dùng chung 1 font cho toàn app (trước đây: Verdana)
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
        this.lbStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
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
        this.lbCurrentDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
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
        this.lbVersion.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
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
        this.lbreDays.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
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
        this.lbUserName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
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
        // Scale theo DPI màn hình (trước đây None: không scale). Ở 100% hệ số = 1, không đổi gì.
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
        this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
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