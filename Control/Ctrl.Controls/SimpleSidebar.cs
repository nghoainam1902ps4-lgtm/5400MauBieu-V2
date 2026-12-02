using System;
using System.Drawing;
using System.Windows.Forms;

namespace Controls.Controls
{
    // Custom EventArgs for menu clicks
    public class SimpleMenuClickEventArgs : EventArgs
    {
        public string MenuId { get; }
        public string MenuText { get; }
        
        public SimpleMenuClickEventArgs(string menuId, string menuText = "")
        {
            MenuId = menuId;
            MenuText = menuText;
        }
    }

    public class SimpleSidebar : UserControl
    {
        private Panel headerPanel;
        private Panel menuPanel;
        private Button btnHome;
        private Button btnSettings;
        private Button btnAbout;
        private Button btnToggle;
        
        private bool isExpanded = true;
        private const int EXPANDED_WIDTH = 200;
        private const int COLLAPSED_WIDTH = 50;
        
        public event EventHandler<SimpleMenuClickEventArgs> MenuClicked;
        
        public SimpleSidebar()
        {
            InitializeComponents();
            SetupSidebar();
        }
        
        private void InitializeComponents()
        {
            this.SuspendLayout();
            
            // Main sidebar properties
            this.Size = new Size(EXPANDED_WIDTH, 600);
            this.BackColor = Color.FromArgb(45, 52, 54);
            this.Dock = DockStyle.Left;
            this.Name = "SimpleSidebar";
            
            // Header panel
            headerPanel = new Panel();
            headerPanel.Size = new Size(EXPANDED_WIDTH, 60);
            headerPanel.BackColor = Color.FromArgb(35, 42, 44);
            headerPanel.Dock = DockStyle.Top;
            
            // Toggle button
            btnToggle = new Button();
            btnToggle.Text = "☰";
            btnToggle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnToggle.ForeColor = Color.White;
            btnToggle.BackColor = Color.Transparent;
            btnToggle.FlatStyle = FlatStyle.Flat;
            btnToggle.FlatAppearance.BorderSize = 0;
            btnToggle.Size = new Size(40, 40);
            btnToggle.Location = new Point(10, 10);
            btnToggle.Click += BtnToggle_Click;
            
            // Menu panel
            menuPanel = new Panel();
            menuPanel.BackColor = Color.FromArgb(45, 52, 54);
            menuPanel.Dock = DockStyle.Fill;
            
            // Add controls
            headerPanel.Controls.Add(btnToggle);
            this.Controls.Add(menuPanel);
            this.Controls.Add(headerPanel);
            
            this.ResumeLayout(false);
        }
        
        private void SetupSidebar()
        {
            CreateMenuButtons();
        }
        
        private void CreateMenuButtons()
        {
            int yPosition = 20;
            const int buttonHeight = 50;
            const int spacing = 10;
            
            // Home button
            btnHome = CreateMenuButton("🏠 Home", "Home", yPosition);
            yPosition += buttonHeight + spacing;
            
            // Settings button
            btnSettings = CreateMenuButton("⚙️ Settings", "Settings", yPosition);
            yPosition += buttonHeight + spacing;
            
            // About button
            btnAbout = CreateMenuButton("ℹ️ About", "About", yPosition);
            
            menuPanel.Controls.AddRange(new Control[] { btnHome, btnSettings, btnAbout });
        }
        
        private Button CreateMenuButton(string text, string menuId, int yPosition)
        {
            var button = new Button();
            button.Text = text;
            button.Tag = menuId;
            button.Font = new Font("Segoe UI", 10F);
            button.ForeColor = Color.White;
            button.BackColor = Color.Transparent;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.TextAlign = ContentAlignment.MiddleLeft;
            button.Size = new Size(EXPANDED_WIDTH - 20, 50);
            button.Location = new Point(10, yPosition);
            button.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            
            // Hover effects
            button.MouseEnter += (s, e) => button.BackColor = Color.FromArgb(99, 110, 114);
            button.MouseLeave += (s, e) => button.BackColor = Color.Transparent;
            button.Click += MenuButton_Click;
            
            return button;
        }
        
        private void MenuButton_Click(object sender, EventArgs e)
        {
            var button = sender as Button;
            var menuId = button?.Tag?.ToString();
            
            if (!string.IsNullOrEmpty(menuId))
            {
                MenuClicked?.Invoke(this, new SimpleMenuClickEventArgs(menuId, button.Text));
            }
        }
        
        private void BtnToggle_Click(object sender, EventArgs e)
        {
            ToggleSidebar();
        }
        
        public void ToggleSidebar()
        {
            isExpanded = !isExpanded;
            
            if (isExpanded)
            {
                this.Width = EXPANDED_WIDTH;
                btnHome.Text = "🏠 Home";
                btnSettings.Text = "⚙️ Settings";
                btnAbout.Text = "ℹ️ About";
                SetButtonTextAlign(ContentAlignment.MiddleLeft);
            }
            else
            {
                this.Width = COLLAPSED_WIDTH;
                btnHome.Text = "🏠";
                btnSettings.Text = "⚙️";
                btnAbout.Text = "ℹ️";
                SetButtonTextAlign(ContentAlignment.MiddleCenter);
            }
            
            UpdateButtonWidths();
        }
        
        private void SetButtonTextAlign(ContentAlignment alignment)
        {
            btnHome.TextAlign = alignment;
            btnSettings.TextAlign = alignment;
            btnAbout.TextAlign = alignment;
        }
        
        private void UpdateButtonWidths()
        {
            int buttonWidth = this.Width - 20;
            btnHome.Width = buttonWidth;
            btnSettings.Width = buttonWidth;
            btnAbout.Width = buttonWidth;
        }
    }
}
