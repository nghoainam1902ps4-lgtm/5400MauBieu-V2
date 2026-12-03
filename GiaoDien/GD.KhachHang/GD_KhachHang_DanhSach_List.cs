using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Models.Interfaces.Client;
using Models.Models.Client;
using Models.ResourceFiles.Client;
using Models.ResourceFiles.Messages;
using Sunny.UI;
using Dpi = Controls.Helpers.DpiHelper;

namespace GD.KhachHang
{
    public class GD_KhachHang_DanhSach_List : BaseForm
    {
        private IClientService _clientservice;
        private List<ViewConditionItemModel> _conditions;
        private Guid _clientId;
        private const string _colName_Name = "_col_Name";
        private const string _colName_Value = "_col_Value";
        private Dictionary<Guid, List<ClientAssetAttributeModel>> _list;
        private bool _change;
        private IContainer components;
        private Button_5491 _btDelete;
        private Button_5491 _btViewList;
        private ComboBox_5491 _cbCategories;
        private UITabControlMenu _tabControl;
        private Button_5491 _bt_Close;

        public GD_KhachHang_DanhSach_List(IClientService clientservice)
        {
            InitializeComponent();
            _clientservice = clientservice;
        }

        private void F_Client_Asset_List_Load(object sender, EventArgs e)
        {
        }

        private void _btAdd_Click(object sender, EventArgs e)
        {
            int num = _tabControl.TabPages.Count + 1;
            ViewConditionItemModel selected = _cbCategories.GetSelected<ViewConditionItemModel>();
            if (selected == null)
            {
                //ShowMessage(Res_Messages.NoDataSelected);
                this.ShowErrorTip(Res_Messages.NoDataSelected);
                return;
            }
            if (!_list.ContainsKey(selected.Id))
            {
                List<ClientAssetAttributeModel> clientAssetAttribute = _clientservice.GetClientAssetAttribute(FormCore.User, selected.Id);
                _list.Add(selected.Id, clientAssetAttribute);
            }
            List<AttributeClientAssetPropertyModel> clientAttributes = new List<AttributeClientAssetPropertyModel>();
            TabPage value = CreateClientAssetTab(default(Guid), selected.Title + " " + num, clientAttributes, _list);
            _tabControl.TabPages.Add(value);
            _tabControl.SelectedIndex = num - 1;
            _change = true;
        }

        public void Init(Guid clientId)
        {
            _clientId = clientId;
            _conditions = _clientservice.GetViewConditions(FormCore.User, clientId);
            if (_conditions.Count != 0)
            {
                _cbCategories.SetItems(_conditions, "Title");
                _cbCategories.SelectedIndex = 0;
            }
        }

        private void _cbCategories_SelectedIndexChanged(object sender, EventArgs e)
        {
            ViewConditionItemModel selected = _cbCategories.GetSelected<ViewConditionItemModel>();
            _list = new Dictionary<Guid, List<ClientAssetAttributeModel>>();
            if (!_list.ContainsKey(selected.Id))
            {
                List<ClientAssetAttributeModel> clientAssetAttribute = _clientservice.GetClientAssetAttribute(FormCore.User, selected.Id);
                _list.Add(selected.Id, clientAssetAttribute);
            }
            List<ClientAssetItemListModel> clientAssets = _clientservice.GetClientAssets(FormCore.User, _clientId, selected.Id);
            if (clientAssets == null || clientAssets.Count <= 0)
            {
                return;
            }
            _tabControl.TabPages.Clear();
            int num = 1;
            foreach (ClientAssetItemListModel item in clientAssets)
            {
                TabPage value = CreateClientAssetTab(item.AssetId, selected.Title + " " + num, item.Attributes, _list);
                _tabControl.TabPages.Add(value);
                num++;
            }
        }

        private TabPage CreateClientAssetTab(Guid assetId, string title, List<AttributeClientAssetPropertyModel> clientAttributes, Dictionary<Guid, List<ClientAssetAttributeModel>> lists)
        {
            TabPage tabPage = new TabPage
            {
                BackColor = Color.White,
                Text = title,
                Name = title,
                Tag = assetId
            };

            Sunny.UI.UIDataGridView uiDataGridView = new Sunny.UI.UIDataGridView
            {
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Dock = DockStyle.Fill,
                Location = new Point(0, Dpi.Scale(5)),
                Name = "uiDataGridView",
                RowTemplate = { Height = 22 },
                Size = new Size(Dpi.Scale(924), Dpi.Scale(471)),
                TabIndex = 0,
                AllowUserToOrderColumns = false,
                AllowUserToDeleteRows = false,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ScrollBars = ScrollBars.Vertical,
                AllowUserToResizeRows = true,

            };

            // Cấu hình cột
            uiDataGridView.AddColumn("Tên dữ liệu", "_col_Name", 100, DataGridViewContentAlignment.MiddleLeft, true);
            uiDataGridView.AddColumn("Dữ liệu", "_col_Value", 200, DataGridViewContentAlignment.MiddleLeft, false); 

            // Thiết lập wrap text cho cột "Dữ liệu"
            uiDataGridView.Columns[1].DefaultCellStyle.WrapMode = DataGridViewTriState.True;


            uiDataGridView.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(235, 243, 255);
            uiDataGridView.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            uiDataGridView.RowsDefaultCellStyle.BackColor = Color.White;
            uiDataGridView.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(235, 243, 255);
            // Thêm dữ liệu vào UIDataGridView
            foreach (List<ClientAssetAttributeModel> value in lists.Values)
            {
                foreach (ClientAssetAttributeModel assetattribute in value)
                {
                    int rowIndex = uiDataGridView.AddRow(assetattribute.Title, null);
                    AttributeClientAssetPropertyModel attributeClientAssetPropertyModel = clientAttributes.FirstOrDefault((AttributeClientAssetPropertyModel m) => m.ClientAssetAttributeId == assetattribute.Id);
                    if (attributeClientAssetPropertyModel != null)
                    {
                        uiDataGridView.Rows[rowIndex].Cells[1].Value = attributeClientAssetPropertyModel.Value;

                        // Tính toán chiều cao hàng
                        string cellValue = attributeClientAssetPropertyModel.Value.ToString();
                        Size preferredSize = TextRenderer.MeasureText(cellValue, uiDataGridView.Font, new Size(uiDataGridView.Columns[1].Width, int.MaxValue), TextFormatFlags.WordBreak);
                        uiDataGridView.Rows[rowIndex].Height = preferredSize.Height + 10; // Cộng thêm khoảng cách
                    }
                }
            }

            tabPage.Controls.Add(uiDataGridView);
            return tabPage;
        }

        private void DataGridView_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            _change = true;
        }

        private void _btDelete_Click(object sender, EventArgs e)
        {
            if (_tabControl.TabPages.Count == 0)
            {
                //ShowMessage(Res_Messages.NoDataSelected);
                this.ShowWarningTip(Res_Messages.NoDataSelected);
                return;
            }
            TabPage tabPage = _tabControl.TabPages[_tabControl.SelectedIndex];
            Guid guid = (Guid)tabPage.Tag;
            //if (ShowDeleteConfirm(tabPage.Name) == DialogResult.Yes)
            if (this.ShowAskDialog(Res_Warning.ConfirmTitle, string.Format(Res_Warning.DeleteMessageTheField, tabPage.Name), UIStyle.Orange, false))
            {
                _tabControl.TabPages.RemoveAt(_tabControl.SelectedIndex);
                _clientservice.DeleteAssetAttributeValue(FormCore.User, guid);
                for (int i = 0; i < _tabControl.TabPages.Count; i++)
                {
                    _tabControl.TabPages[i].Text = $"{_cbCategories.Text} {i + 1}";
                }
                if (_tabControl.TabPages.Count < 1)
                {
                    _cbCategories.ClearItems();
                    Init(_clientId);
                }
            }
        }

        private void _btFinish_Click(object sender, EventArgs e)
        {
            Close();
            if (_cbCategories.GetSelected<ViewConditionItemModel>() == null)
            {
                return;
            }
            List<AssetProfileUpdateModel> list = new List<AssetProfileUpdateModel>();
            int num = 0;
            foreach (TabPage tabPage in _tabControl.TabPages)
            {
                AssetProfileUpdateModel assetProfileUpdateModel = new AssetProfileUpdateModel
                {
                    AssetId = ((tabPage.Tag != null) ? ((Guid)tabPage.Tag) : Guid.Empty),
                    Property = new List<AssetAttributeValueUpdateModel>(),
                    Position = num
                };
                foreach (DataGridViewRow item2 in (IEnumerable)((DataGridView)tabPage.Controls["uiDataGridView"]).Rows)
                {
                    if (item2.Cells["_col_Value"].Value != null)
                    {
                        AssetAttributeValueUpdateModel item = new AssetAttributeValueUpdateModel
                        {
                            AttributeId = ((item2.Tag != null) ? ((Guid)item2.Tag) : Guid.Empty),
                            Key = (item2.Cells["_col_Name"].Value as string),
                            Value = (item2.Cells["_col_Value"].Value as string)
                        };
                        assetProfileUpdateModel.Property.Add(item);
                    }
                }
                list.Add(assetProfileUpdateModel);
                num++;
            }
            Guid categoryId = default(Guid);
            foreach (KeyValuePair<Guid, List<ClientAssetAttributeModel>> item3 in _list)
            {
                categoryId = item3.Key;
            }
            if (ShowConfirm(ClientRes.ConfirmSaveChange) == DialogResult.Yes)
            {
                MessageBox.Show(_clientservice.UpadteAssetAttributeValue(FormCore.User, _clientId, list, categoryId).Message);
            }
            _change = false;
        }

        private void _cbCategories_DropDown(object sender, EventArgs e)
        {
            if (_change)
            {
                if (ShowConfirm(ClientRes.ConfirmSaveChange) != DialogResult.Yes)
                {
                    SendKeys.Send("{esc}");
                    _change = false;
                    return;
                }
                _btFinish_Click(sender, e);
            }
            _change = false;
        }

        private void _bt_Close_Click(object sender, EventArgs e)
        {
            Close();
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.KhachHang.GD_KhachHang_DanhSach_List));
            this._btDelete = new Controls.Controls.Button_5491();
            this._btViewList = new Controls.Controls.Button_5491();
            this._cbCategories = new Controls.Controls.ComboBox_5491();
            this._tabControl = new Sunny.UI.UITabControlMenu();
            this._bt_Close = new Controls.Controls.Button_5491();
            base.SuspendLayout();
            this._btDelete.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this._btDelete.ButtonType = global::Controls.Controls.ButtonType.Delete;
            this._btDelete.DialogResult = System.Windows.Forms.DialogResult.None;
            this._btDelete.Text = "&Xóa";
            this._btDelete.Location = new System.Drawing.Point(11, 562);
            this._btDelete.Name = "_btDelete";
            this._btDelete.Size = new System.Drawing.Size(81, 32);
            this._btDelete.TabIndex = 2;
            this._btDelete.Click += new System.EventHandler(_btDelete_Click);
            this._btViewList.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this._btViewList.ButtonType = global::Controls.Controls.ButtonType.List;
            this._btViewList.DialogResult = System.Windows.Forms.DialogResult.None;
            //this._btViewList.Image = (System.Drawing.Image)resources.GetObject("_btViewList.Image");
            this._btViewList.Text = "&Danh sách tổng cộng";
            this._btViewList.Location = new System.Drawing.Point(108, 562);
            this._btViewList.Name = "_btViewList";
            this._btViewList.Size = new System.Drawing.Size(200, 32);
            this._btViewList.TabIndex = 3;
            //this._btViewList.UseVisualStyleBackColor = true;
            this._btViewList.Visible = false;
            this._cbCategories.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            //this._cbCategories.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cbCategories.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            //this._cbCategories.FormattingEnabled = true;
            this._cbCategories.IsUserChange = false;
            this._cbCategories.Location = new System.Drawing.Point(12, 38);
            this._cbCategories.Name = "_cbCategories";
            this._cbCategories.Optional = null;
            this._cbCategories.Size = new System.Drawing.Size(935, 28);
            this._cbCategories.TabIndex = 5;
            this._cbCategories.DropDown += new System.EventHandler(_cbCategories_DropDown);
            this._cbCategories.SelectedIndexChanged += new System.EventHandler(_cbCategories_SelectedIndexChanged);
            this._tabControl.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this._tabControl.TabBackColor = Color.FromArgb(243, 249, 255); // Màu nền tab
            this._tabControl.TabSelectedColor = Color.FromArgb(80, 160, 255); // Màu nền của tab được chọn
            this._tabControl.TabSelectedForeColor = Color.FromArgb(250, 62, 62); // Màu chữ của tab được chọn
            this._tabControl.TabUnSelectedForeColor = Color.FromArgb(3, 3, 3); // Màu chữ của tab không được chọn
            this._tabControl.TabSelectedHighColor = Color.FromArgb(51, 153, 51); // Màu thanh chọn tab được chọn
            this._tabControl.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            this._tabControl.Location = new System.Drawing.Point(12, 80);
            this._tabControl.Name = "_tabControl";
            this._tabControl.SelectedIndex = 0;
            this._tabControl.Size = new System.Drawing.Size(935, 470);
            this._tabControl.TabIndex = 6;
            this._bt_Close.ButtonType = global::Controls.Controls.ButtonType.Close;
            this._bt_Close.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this._bt_Close.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this._bt_Close.Text = "Đón&g";
            this._bt_Close.Location = new System.Drawing.Point(852, 562);
            this._bt_Close.Name = "_bt_Close";
            this._bt_Close.Size = new System.Drawing.Size(93, 32);
            this._bt_Close.TabIndex = 4;
            this._bt_Close.Click += new System.EventHandler(_bt_Close_Click);
            base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            base.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            base.CancelButton = this._bt_Close;
            base.ClientSize = new System.Drawing.Size(959, 604);
            base.Controls.Add(this._tabControl);
            base.Controls.Add(this._cbCategories);
            base.Controls.Add(this._bt_Close);
            base.Controls.Add(this._btViewList);
            base.Controls.Add(this._btDelete);
            base.Name = "F_Client_Asset_List";
            this.Text = "Danh sách";
            base.Load += new System.EventHandler(F_Client_Asset_List_Load);
            base.ResumeLayout(false);
        }
    }
}