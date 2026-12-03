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

/// <summary>
/// Form chính - phần tab: mở form trong tab, vẽ tab, menu chuột phải, đóng tab.
/// </summary>
public partial class GD_Homes_Main
{
    // Hai chế độ hiển thị form hồ sơ, lưu theo người dùng (FormCore.AppSetting.IsShowTab):
    // - Dạng tab: mỗi form một tab trong form chính.
    // - Dạng cửa sổ: mỗi form một cửa sổ riêng có thanh tiêu đề.
    // Menu chuột phải "Mở dạng cửa sổ" chuyển TẤT CẢ tab thành cửa sổ; phóng to MỘT cửa sổ (form hồ sơ tự gọi
    // ShowWithTab khi bị phóng to) đưa TẤT CẢ cửa sổ về lại tab.

    /// <summary>Form hồ sơ đang mở dạng cửa sổ.</summary>
    private readonly List<Form> _windowForms = new List<Form>();

    public void ShowWithTab(Form form)
    {
        if (form.Parent != null)
        {
            return;
        }
        if (!FormCore.AppSetting.IsShowTab)
        {
            // Đang ở dạng cửa sổ: form mở mới cũng là cửa sổ
            PrepareWindow(form);
            return;
        }
        AddToTab(form);
        // Phóng to một cửa sổ = chuyển cả app về dạng tab: đưa các cửa sổ hồ sơ còn lại vào tab luôn
        foreach (Form other in _windowForms.ToArray())
        {
            if (other != form && !other.IsDisposed)
            {
                AddToTab(other);
            }
        }
        _windowForms.Clear();
        _tab.SelectedTab = (TabPage)form.Parent;
        SaveShowType();
    }

    /// <summary>Form hồ sơ chọn "Hiển thị dạng Form": cũng chuyển cả app sang dạng cửa sổ, form đó nằm trên cùng.</summary>
    public void ShowWithoutTab(Form form)
    {
        if (form.Parent != null)
        {
            MoveAllToWindows(form);
        }
    }

    /// <summary>Menu chuột phải "Mở dạng cửa sổ".</summary>
    private void _menuOpenWindow_Click(object sender, EventArgs e)
    {
        MoveAllToWindows(_tab.SelectedTab?.Controls.OfType<BaseForm>().FirstOrDefault());
    }

    /// <summary>Chuyển tất cả tab thành cửa sổ, xếp so le giữa form chính; <paramref name="top"/> mở sau cùng để nằm trên cùng.</summary>
    private void MoveAllToWindows(Form top)
    {
        List<Form> forms = _tab.TabPages.Cast<TabPage>()
            .Select(page => (Form)page.Controls.OfType<BaseForm>().FirstOrDefault())
            .Where(f => f != null)
            .ToList();
        if (top != null && top.Parent is TabPage)
        {
            forms.Remove(top);
            forms.Add(top);
        }
        if (forms.Count == 0)
        {
            return;
        }
        FormCore.AppSetting.IsShowTab = false;
        for (int i = 0; i < forms.Count; i++)
        {
            MoveToWindow(forms[i], DefaultWindowBounds(i));
        }
        forms[forms.Count - 1].Activate();
        SaveShowType();
    }

    private void AddToTab(Form form)
    {
        if (!_tab.Visible)
        {
            _tab.Visible = true;
        }
        // Cửa sổ đang thu nhỏ: bỏ thu nhỏ trước, nếu không vào tab sẽ thành trang trắng
        if (form.TopLevel && form.WindowState == FormWindowState.Minimized)
        {
            form.WindowState = FormWindowState.Normal;
        }
        form.TopLevel = false;
        form.Dock = DockStyle.Fill;
        form.FormBorderStyle = FormBorderStyle.None;
        // Trong tab: tên form đã nằm trên tab, ẩn thanh tiêu đề của form
        if (form is UIForm2 uiForm)
        {
            uiForm.AllowShowTitle = false;
        }
        TabPage tabPage = new TabPage(form.Text + "   ");
        tabPage.Controls.Add(form);
        _tab.TabPages.Add(tabPage);
        _tab.SelectedIndex = _tab.TabPages.Count - 1;
        _windowForms.Remove(form);
    }

    private void MoveToWindow(Form form, Rectangle bounds)
    {
        TabPage page = form.Parent as TabPage;
        form.Parent = null;
        form.TopLevel = true;
        form.Owner = this;
        form.ShowInTaskbar = false;
        form.Dock = DockStyle.None;
        PrepareWindow(form);
        form.WindowState = FormWindowState.Normal;
        form.StartPosition = FormStartPosition.Manual;
        form.Bounds = bounds;
        form.Show();
        // SunnyUI tự đổi lại kích thước khi cửa sổ hiện lần nữa: đặt lại sau khi hiện
        form.Bounds = bounds;
        if (page != null)
        {
            _tab.TabPages.Remove(page);
        }
        if (_tab.TabPages.Count == 0)
        {
            _tab.Visible = false;
        }
    }

    /// <summary>Khung cửa sổ riêng: thanh tiêu đề (kéo, đóng, phóng to) và viền Windows; ghi nhận form đang ở dạng cửa sổ.</summary>
    private void PrepareWindow(Form form)
    {
        if (form is UIForm2 uiForm)
        {
            // UIForm2 (SunnyUI) dùng viền cửa sổ thật của Windows: có bóng đổ, kéo giãn được, bo góc trên Win 11.
            // Để None thì cửa sổ mất viền và bóng, lẫn vào nền phía sau.
            uiForm.FormBorderStyle = FormBorderStyle.Sizable;
            uiForm.AllowShowTitle = true;
            // Thu nhỏ thành mẩu thanh ở góc màn hình: vẽ đúng nút Khôi phục / Phóng to / Đóng
            MinimizedTitleBar.Attach(uiForm);
        }
        else
        {
            form.FormBorderStyle = FormBorderStyle.None;
        }
        if (!_windowForms.Contains(form))
        {
            _windowForms.Add(form);
            form.FormClosed -= WindowForm_FormClosed;
            form.FormClosed += WindowForm_FormClosed;
        }
    }

    private void WindowForm_FormClosed(object sender, FormClosedEventArgs e)
    {
        _windowForms.Remove((Form)sender);
    }

    /// <summary>Cửa sổ thứ <paramref name="index"/>: 70% form chính, đặt giữa, các cửa sổ sau lệch xuống-phải để thấy được nhau.</summary>
    private Rectangle DefaultWindowBounds(int index)
    {
        Rectangle area = RectangleToScreen(ClientRectangle);
        Size size = new Size(area.Width * 70 / 100, area.Height * 70 / 100);
        int step = S(30);
        int room = Math.Max(1, Math.Min(area.Width - size.Width, area.Height - size.Height) / step);
        int offset = (index % room) * step;
        int x = area.X + (area.Width - size.Width) / 2 - (room - 1) * step / 2 + offset;
        int y = area.Y + (area.Height - size.Height) / 2 - (room - 1) * step / 2 + offset;
        return new Rectangle(Math.Max(area.X, x), Math.Max(area.Y, y), size.Width, size.Height);
    }

    private void SaveShowType()
    {
        if (_mainStartupBusiness == null)
        {
            _mainStartupBusiness = MauBieuIoc.Kernel.Get<IMainStartupBusiness>(new IParameter[0]);
        }
        _mainStartupBusiness.UpdateShowType(FormCore.User, FormCore.AppSetting.IsShowTab);
    }

    /// <summary>Bấm × hoặc chuột giữa lên tab: đóng form trong tab (form có thể hỏi lưu và huỷ đóng) rồi bỏ tab.</summary>
    private void _tab_TabCloseRequested(object sender, TabCloseRequestedEventArgs e)
    {
        TabPage tabPage = e.Page;
        BaseForm baseForm = tabPage.Controls.OfType<BaseForm>().FirstOrDefault();
        if (baseForm != null)
        {
            baseForm.Close();
            if (!baseForm.IsClosed)
            {
                return;
            }
        }
        _tab.TabPages.Remove(tabPage);
        if (_tab.TabPages.Count == 0)
        {
            _tab.Visible = false;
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
}
