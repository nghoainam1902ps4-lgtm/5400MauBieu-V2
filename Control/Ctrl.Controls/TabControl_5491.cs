using System;
using System.Drawing;
using System.Windows.Forms;
using Sunny.UI;

namespace Controls.Controls
{
    public class TabControl_5491 : UserControl
    {
        private UITabControl tabControl;

        public TabControl_5491()
        {
            tabControl = new UITabControl
            {
                Dock = DockStyle.Fill,
                DrawMode = TabDrawMode.OwnerDrawFixed,
                SizeMode = TabSizeMode.Fixed,
                Appearance = TabAppearance.Normal
            };

            this.Controls.Add(tabControl);
        }

        // Phương thức để thêm tab mới
        public void AddTab(string tabName, System.Windows.Forms.Control content)
        {
            TabPage newTab = new TabPage(tabName);
            newTab.Controls.Add(content);
            tabControl.TabPages.Add(newTab); // Sử dụng tabControl.TabPages để thêm tab
            tabControl.SelectedTab = newTab; // Chọn tab mới
            AdjustTabSizes(); // Điều chỉnh kích thước tab
        }

        // Phương thức để điều chỉnh kích thước tab
        private void AdjustTabSizes()
        {
            foreach (TabPage tabPage in tabControl.TabPages)
            {
                Size textSize = TextRenderer.MeasureText(tabPage.Text, tabControl.Font);
                tabPage.Width = textSize.Width + 20; // Thêm khoảng trống
            }
            tabControl.Invalidate(); // Yêu cầu vẽ lại
        }

        // Phương thức để xóa tab
        public void RemoveTab(int index)
        {
            if (index >= 0 && index < tabControl.TabPages.Count)
            {
                tabControl.TabPages.RemoveAt(index); // Sử dụng tabControl.TabPages để xóa tab
                AdjustTabSizes(); // Điều chỉnh kích thước tab
            }
        }

        // Phương thức để xóa tất cả các tab
        public void RemoveAllTabs()
        {
            tabControl.TabPages.Clear(); // Sử dụng tabControl.TabPages để xóa tất cả tab
            AdjustTabSizes(); // Điều chỉnh kích thước tab
        }

        // Phương thức để lấy tab hiện tại
        public TabPage GetCurrentTab()
        {
            return tabControl.SelectedTab; // Trả về tab hiện tại
        }

        // Phương thức để lấy tất cả các tab
        public TabPage[] GetAllTabs()
        {
            TabPage[] tabs = new TabPage[tabControl.TabPages.Count];
            int index = 0;
            foreach (TabPage tabPage in tabControl.TabPages)
            {
                tabs[index++] = tabPage; // Thêm từng tab vào mảng
            }
            return tabs;
        }
    }
}