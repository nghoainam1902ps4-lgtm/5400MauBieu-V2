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
using GD.PhuongAn;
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

/// <summary>
/// Form chính - thanh menu bên trái (<see cref="SidebarMenu"/>): menu từ CSDL + các menu cố định của ứng dụng.
/// </summary>
public partial class GD_Homes_Main
{
    private SidebarMenu _sidebar;

    private static int S(int px) => global::Controls.Helpers.DpiHelper.Scale(px);

    private static T Get<T>() => MauBieuIoc.Kernel.Get<T>(new IParameter[0]);

    private void InitializeSidebar()
    {
        _sidebar = new SidebarMenu
        {
            Name = "Sidebar",
            Dock = DockStyle.Left,
            Title = "5491 - Mẫu Biểu",
            FooterText = "Ngày giao dịch: " + DateTime.Today.ToShortDateString(),
            ActionItem = new SidebarItem("Tìm kiếm mẫu biểu", Icons.ic_search, () => new gd_KhachHang_searchHS(this).Show()),
        };
        _sidebar.ItemFailed += Sidebar_ItemFailed;
        Controls.Add(_sidebar);
        AdjustMainContentForSidebar();
        ReloadSidebar();
    }

    /// <summary>Dựng lại danh sách mục (sau khi đăng nhập / tải lại menu).</summary>
    private void ReloadSidebar()
    {
        _sidebar?.SetItems(BuildSidebarItems());
    }

    /// <summary>Sidebar dock trái, vùng tab chiếm phần còn lại.</summary>
    private void AdjustMainContentForSidebar()
    {
        if (_sidebar == null || _tab == null)
        {
            return;
        }
        _tab.Dock = DockStyle.Fill;
        // Dock xếp theo thứ tự ngược z-order: sidebar phải nằm sau _tab để chiếm mép trái trước khi _tab lấp đầy.
        if (Controls.GetChildIndex(_sidebar) < Controls.GetChildIndex(_tab))
        {
            _sidebar.SendToBack();
        }
    }

    private void Sidebar_ItemFailed(object sender, System.Threading.ThreadExceptionEventArgs e)
    {
        _log?.Error("Lỗi khi chạy chức năng từ sidebar", e.Exception);
        this.ShowErrorDialog(Res_Warning.ErrorTitle, "Lỗi thực hiện chức năng: " + e.Exception.Message, UIStyle.Red, true, 3000);
    }

    #region Danh sách menu

    private List<SidebarItem> BuildSidebarItems()
    {
        List<SidebarItem> items = BuildDatabaseItems();
        items.Add(BuildDataMenu());
        items[items.Count - 1].SeparatorBefore = items.Count > 1;
        items.Add(BuildUtilityMenu());
        items.Add(BuildSettingsMenu());
        items.Add(BuildHelpMenu());
        return items;
    }

    /// <summary>Menu hồ sơ do người dùng cấu hình (bảng menu trong CSDL), tối đa 3 cấp.</summary>
    private List<SidebarItem> BuildDatabaseItems()
    {
        List<SidebarItem> items = new List<SidebarItem>();
        if (FormCore.User == null)
        {
            return items;
        }
        try
        {
            List<MenuModel> menus = Get<IMenuService>().GetMenus(FormCore.User);
            if (menus == null)
            {
                return items;
            }
            foreach (MenuModel menu in menus)
            {
                items.Add(BuildDatabaseItem(menu, IconsMenu.ic_work));
            }
        }
        catch (Exception ex)
        {
            _log?.Error("Không tải được menu từ CSDL cho sidebar", ex);
        }
        return items;
    }

    private SidebarItem BuildDatabaseItem(MenuModel menu, Bitmap defaultIcon)
    {
        SidebarItem item = new SidebarItem(menu.Title, MenuIcon(menu.ImgMenu) ?? defaultIcon)
        {
            SeparatorBefore = menu.ShowSeparatorBefore,
            Tag = menu,
        };
        if (menu.SubMenus != null && menu.SubMenus.Count > 0)
        {
            foreach (MenuModel sub in menu.SubMenus)
            {
                item.Add(BuildDatabaseItem(sub, IconsMenu.blank));
            }
        }
        else
        {
            item.Click = () => HandleDatabaseMenuClick(menu);
        }
        return item;
    }

    /// <summary>Icon theo tên thuộc tính trong IconsMenu (cột ImgMenu); null nếu không có.</summary>
    private static Bitmap MenuIcon(string name)
    {
        if (string.IsNullOrEmpty(name))
        {
            return null;
        }
        PropertyInfo property = typeof(IconsMenu).GetProperty(name, BindingFlags.Static | BindingFlags.Public);
        if (property == null || property.PropertyType != typeof(Bitmap))
        {
            return null;
        }
        return (Bitmap)property.GetValue(null, null);
    }

    private SidebarItem BuildDataMenu()
    {
        return new SidebarItem("Q/L Dữ liệu", Icons.ic_contact)
            .Add(new SidebarItem("Hồ sơ đã tạo", IconsMenu.ic_work, () => Get<gd_Timkiem_Hoso_datao>().Show()))
            .Add(new SidebarItem("Thông tin khách hàng", Icons.ic_people, () => Get<GD_KhachHang_ThongTinKH_Search_New>().Show()) { SeparatorBefore = true })
            .Add(new SidebarItem("Nhập dữ liệu khách hàng", Icons.ic_file_upload, () => Get<GD_KhachHang_Import_DuLieuKH>().Show()))
            .Add(new SidebarItem("Xuất dữ liệu khách hàng", Icons.ic_file_download, () => Get<gd_KhachHang_XuatDuLieu_excel_new>().Show()));
    }

    private SidebarItem BuildUtilityMenu()
    {
        return new SidebarItem("Tiện ích", Icons.ic_mood)
            .Add(new SidebarItem("Tính lãi", IconsMenu.ic_attach_file, () => Get<GD_Tienich_tinhlai>().Show()))
            .Add(new SidebarItem("Tạo mẫu biểu theo lô", IconsMenu.ic_word, () => Get<GD_Tienich_Letter>().Show()))
            .Add(new SidebarItem("Scan QR CCCD", IconsMenu.ic_qrcode, () => Get<GD_Tienich_QRCodeScan>().Show()))
            .Add(new SidebarItem("Ghi chú", IconsMenu.ic_build, () => Get<GD_Tienich_note>().Show()))
            .Add(new SidebarItem("Lịch vạn niên", IconsMenu.ic_close, () => Get<GD_Tienich_LichVanNien>().Show()));
    }

    private SidebarItem BuildSettingsMenu()
    {
        SidebarItem setup = new SidebarItem("Thiết lập ứng dụng", Icons.ic_build)
            .Add(new SidebarItem("Quản lý Menu", IconsMenu.ic_menu, () => Get<gd_Template_Menu_manage>().Show()))
            .Add(new SidebarItem("Nhóm hồ sơ", IconsMenu.ic_nhomhs, () => Get<gd_Template_NhomHoSo_manage>().Show()))
            .Add(new SidebarItem("Loại Hồ sơ", IconsMenu.ic_loaihoso, () => Get<gd_Template_LoaiHoSo_manage>().Show()))
            .Add(new SidebarItem("Tên dữ liệu", IconsMenu.ic_tendulieu, () => Get<gd_Template_TenDuLieu_manage>().Show()))
            .Add(new SidebarItem("Mẫu biểu", IconsMenu.ic_formhs, () => Get<gd_Template_FileMauBieu_manage>().Show()))
            .Add(new SidebarItem("Cấu hình loại danh sách", IconsMenu.ic_view_list, () => Get<gd_Template_DanhSach_LoaiDS_manage>().Show()))
            .Add(new SidebarItem("Quản lý danh sách", IconsMenu.ic_view_list, () => Get<gd_Template_DanhSach_TenDuLieu_manage>().Show()))
            .Add(new SidebarItem("Quản lý mẫu biểu chung", Icons.ic_description, () =>
            {
                GD_QLTep_Manager fileManager = Get<GD_QLTep_Manager>();
                fileManager.IsRootConnect = true;
                fileManager.Show();
            }))
            .Add(new SidebarItem("Mẫu phương án / dự án", IconsMenu.ic_view_list, () => Get<GD_PhuongAn_QuanLyMau>().Show()))
            .Add(new SidebarItem("Cấu hình Clipboard", IconsMenu.ic_clipboard, () =>
            {
                GD_Tienich_ClipboardConfig form = Get<GD_Tienich_ClipboardConfig>();
                form.ShowDialog();
                if (form.ReloadClipboard)
                {
                    ClipboardConfigs = _mainService.GetClipboardConfig(FormCore.User);
                }
            }) { SeparatorBefore = true })
            .Add(new SidebarItem("Cấu hình Scan QR CCCD", IconsMenu.ic_qrcode, () =>
            {
                GD_Tienich_QRCodeConfig form = Get<GD_Tienich_QRCodeConfig>();
                form.ShowDialog();
                if (form.ReloadQRCode)
                {
                    QRCodeConfigs = _mainService.GetQRCodeConfig(FormCore.User);
                }
            }))
            .Add(new SidebarItem("Cập nhật Nhóm hồ sơ", IconsMenu.ic_18, () => Get<gd_Template_CapNhat_NhomHoSo>().Show()) { SeparatorBefore = true });

        SidebarItem info = new SidebarItem("Cập nhật thông tin", Icons.ic_info_outline)
            .Add(new SidebarItem("Thông tin chi nhánh", IconsMenu.ic_delete, () => Get<GD_Template_Info_ThongtinCN>().Show()))
            .Add(new SidebarItem("Thông tin người dùng", Icons.ic_people, () => Get<GD_Template_Info_NguoiDung>().Show()))
            .Add(new SidebarItem("Thông tin thông dụng", IconsMenu.ic_visibility, () => Get<GD_Template_Info_TTThongDung>().Show()));

        SidebarItem deleteData = new SidebarItem("Xóa dữ liệu", Icons.ic_delete)
            .Add(new SidebarItem("Dọn dẹp file rác", Icons.ic_delete, () => Get<GD_Home_DonDep_FileRac>().Show()))
            .Add(new SidebarItem("Xóa dữ liệu", Icons.ic_delete, () => Get<GD_Homes_Data_XoaDuLieu>().Show()));

        // "Tạo bản cập nhật" ẩn/hiện theo cấu hình lúc mở menu (_mainService chưa có khi dựng sidebar lần đầu).
        SidebarItem sync = new SidebarItem("Cập nhật mẫu biểu", Icons.ic_add_box)
        {
            LoadChildren = () =>
            {
                List<SidebarItem> children = new List<SidebarItem>();
                if (_mainService != null && !_mainService.GetHideMenuSync(FormCore.User))
                {
                    children.Add(new SidebarItem("Tạo bản cập nhật", Icons.ic_updates, () => Get<GD_CapNhat_Create>().ShowDialog()));
                }
                children.Add(new SidebarItem("Nhận bản cập nhật", Icons.ic_contact, ReceiveUpdate));
                return children;
            },
        };

        return new SidebarItem("Cài đặt ứng dụng", Icons.ic_setting2)
            .Add(setup)
            .Add(info)
            .Add(new SidebarItem("Cài đặt chung", Icons.ic_setting2, () => Get<gd_Homes_CaiDatChung>().Show()))
            .Add(deleteData)
            .Add(new SidebarItem("Tải lại menu", Icons.ic_cached, () =>
            {
                ReloadMenu();
                this.ShowSuccessDialog(Res_Messages.Complete, Res_Messages.LoadMenuSuccess, UIStyle.Green, true, 3000);
            }))
            .Add(new SidebarItem("Cập nhật phiên bản", Icons.ic_updates, () => Get<GD_CapNhat_Checking>().ShowDialog()) { SeparatorBefore = true })
            .Add(sync)
            .Add(new SidebarItem("Sao lưu dữ liệu", Icons.ic_backup, () => Get<GD_Homes_Backup_DuLieu>().ShowDialog()))
            .Add(new SidebarItem("Phục hồi dữ liệu", Icons.ic_assignment_return, () => Get<GD_Homes_PhucHoiDuLieu>().ShowDialog(this)));
    }

    private void ReceiveUpdate()
    {
        _timer.Stop();
        GD_CapNhat_Check form = Get<GD_CapNhat_Check>();
        form.CloseCallback = delegate { _timer.Start(); };
        form.ShowAlert = true;
        form.ShowDialog();
    }

    private SidebarItem BuildHelpMenu()
    {
        return new SidebarItem("Hướng dẫn", Icons.ic_help)
            .Add(new SidebarItem("Hướng dẫn sử dụng", Icons.ic_help, () => Get<GD_Tienich_Help>().ShowDialog(this)))
            .Add(new SidebarItem("Danh sách các hàm", Icons.ic_description, () => Get<IFormularHelpForm>().ShowDialog()))
            .Add(new SidebarItem("Thông tin phiên bản", Icons.ic_info_outline, () => Get<GD_Homes_ThongTinPhienBan>().ShowDialog(this)));
    }

    #endregion

    /// <summary>Mở chức năng của một menu hồ sơ lấy từ CSDL (Tag = Id thư mục mẫu).</summary>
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
                this.ShowInfoDialog("Thông báo", $"Chức năng cho menu '{menuModel.Title}' chưa được cài đặt", UIStyle.Blue);
            }
        }
        catch (Exception ex)
        {
            _log?.Error("Lỗi khi mở hồ sơ từ menu", ex);
            this.ShowErrorDialog(Res_Warning.ErrorTitle, "Lỗi thực hiện chức năng: " + ex.Message, UIStyle.Red);
        }
    }
}
