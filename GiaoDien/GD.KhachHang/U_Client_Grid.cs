using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using Controls.Controls;
using Ninject;
using Ninject.Parameters;
using Models.Helpers;
using Models.Interfaces.Client;
using Models.Models.Client;
using Models.Models.Core;
using Models.ResourceFiles.Messages;
using Sunny.UI;

namespace GD.KhachHang
{
    public class U_Client_Grid : UserControl
    {
        private bool _loaded;
        private bool _rePaging;
        private UserModel _user;
        private List<SearchResultModel> _data;
        private IClientBusiness _clientBusiness;
        private IEnumerable<Guid> _conditionIds;
        public List<SearchConditionItemModel> _conditions;
        public SearchModel searchItem;
        private int _countTotal;
        private int _pageTotal;
        private int _pageSize = 50;
        private int _pageIndex = 1;
        public Func<List<ConditionItemModel>> GetConditionsFunc;
        private bool searching;
        private IContainer components;

        private UIPanel panel1;
        private UIComboBox _cbb_PageSize;
        private LabelMB clientTotal;
        private UIComboBox _cbb_Pazing;
        private UICheckBox _cbx_SelectAll;
        private LabelMB _lblClientTotal;
        private UISymbolButton _bt_Back;
        private UISymbolButton _bt_Next;
        private Grid5491 _grid;
        private UISymbolButton _btSetting;
        private UISymbolButton _btSearch;
        private UITextBox _txtSearch; // Sử dụng UITextBox từ SunnyUI
        private UIComboBox _cbSearchConditions;
        private LabelMB lbStatus;
        private DataGridViewCheckBoxColumn _col_Checkbox;
        private DataGridViewTextBoxColumn _col_Time_Edit;
        private DataGridViewTextBoxColumn colCount;

        public Action<SearchResultModel> CellDoubleClick { get; set; }
        private bool _SearchDoubleClient { get; set; }

        public bool ShowCheckBox
        {
            get => _col_Checkbox.Visible;
            set
            {
                if (_col_Checkbox.Visible != value)
                {
                    if (!value)
                    {
                        _cbSearchConditions.Location = new Point(0, 0);
                        _cbSearchConditions.Width -= 24;
                        _txtSearch.Width += 58;
                        _txtSearch.Location = new Point(194, 0);
                    }
                    else
                    {
                        _cbSearchConditions.Location = new Point(30, 0);
                        _cbSearchConditions.Width += 24;
                        _txtSearch.Width -= 58;
                        _txtSearch.Location = new Point(248, 0);
                    }
                }
                _col_Checkbox.Visible = value;
                _cbx_SelectAll.Visible = value;
                _btSetting.Visible = value;
            }
        }

        public UITextBox SeachBox => _txtSearch; // Cập nhật kiểu trả về

        public int RowCount => _grid.RowCount;

        public U_Client_Grid()
        {
            InitializeComponent();
        }

        public void Init(IClientBusiness clientBusiness, UserModel user, bool searchDoubleClients = false)
        {
            _user = user;
            _clientBusiness = clientBusiness;
            _SearchDoubleClient = searchDoubleClients;
            _cbb_PageSize.DataSource = GetPageSizes();
            if (_SearchDoubleClient)
            {
                _btSetting.Visible = false;
                _txtSearch.Visible = false;
                _cbSearchConditions.Visible = false;
                _col_Checkbox.Visible = false;
                _cbx_SelectAll.Visible = false;
                lbStatus.Visible = true;
            }
            if (_SearchDoubleClient)
            {
                List<SearchConditionItemModel> list = (from q in GetConditionsFunc()
                                                       select new SearchConditionItemModel
                                                       {
                                                           Id = q.Id,
                                                           Checked = q.Checked,
                                                           UsedCount = q.UsedCount,
                                                           Title = q.Title
                                                       }).ToList();
                LoadConditions(list);
            }
            else if (ShowCheckBox)
            {
                _clientBusiness.LoadConditions(LoadConditions);
            }
            else
            {
                LoadConditions(_conditions);
            }
        }

        public void Reload(bool rePaging)
        {
            Search(_pageSize, _pageIndex, rePaging);
        }

        public SearchResultModel GetSelectedClient()
        {
            if (_grid.SelectedCells.Count > 0)
            {
                return _grid.Rows[_grid.SelectedCells[0].RowIndex].Tag as SearchResultModel;
            }
            return null;
        }

        public Guid GetCurrentClient()
        {
            if (_grid.CurrentRow != null && _grid.CurrentRow.Index >= 0)
            {
                return (_grid.CurrentRow.Tag as SearchResultModel).ClientId;
            }
            return Guid.Empty;
        }

        public List<Guid> GetSelectedClients()
        {
            _grid.EndEdit();
            List<Guid> result = new List<Guid>();
            if (_data != null)
            {
                result = (from m in _data
                          where m.Selected
                          select m.ClientId).ToList();
            }
            return result;
        }

        public List<T> GetSelectedClients<T>() where T : class, new()
        {
            _grid.EndEdit();
            List<T> list = new List<T>();
            PropertyInfo[] properties = typeof(T).GetProperties();
            if (_data != null)
            {
                foreach (SearchResultModel item in _data.Where(m => m.Selected).ToList())
                {
                    T val = new T();
                    Type type = val.GetType();
                    foreach (PropertyInfo propertyInfo in properties)
                    {
                        type.GetProperty(propertyInfo.Name).SetValue(val, propertyInfo.GetValue(item, null), null);
                    }
                    list.Add(val);
                }
                return list;
            }
            return list;
        }

        private void _btSetting_Click(object sender, EventArgs e)
        {
            var f_Client_Attribute_Search_Manage = MauBieuIoc.Kernel.Get<GD_KhachHang_TenDuLieu_Search_Manage>(new IParameter[0]);
            f_Client_Attribute_Search_Manage.CallBack = () =>
            {
                if (ShowCheckBox)
                {
                    _clientBusiness.LoadConditions(LoadConditions);
                }
            };
            f_Client_Attribute_Search_Manage.ShowDialog();
        }

        private void _btSearch_Click(object sender, EventArgs e)
        {
            Search(_pageSize, _pageIndex, rePaging: true);
        }

        private void _grid_CellValueNeeded(object sender, DataGridViewCellValueEventArgs e)
        {
            if (_data.Count == 0)
            {
                _grid.Rows.Clear();
            }
            else
            {
                if (e.RowIndex >= _data.Count)
                {
                    return;
                }
                SearchResultModel searchResultModel = _data[e.RowIndex];
                if (e.ColumnIndex == _col_Checkbox.Index && _col_Checkbox.Visible)
                {
                    e.Value = searchResultModel.Selected;
                    _grid.Rows[e.RowIndex].Tag = searchResultModel;
                    return;
                }
                if (e.ColumnIndex == _col_Time_Edit.Index)
                {
                    if (!_col_Checkbox.Visible)
                    {
                        _grid.Rows[e.RowIndex].Tag = searchResultModel;
                    }
                    e.Value = searchResultModel.Updated;
                    return;
                }
                if (e.ColumnIndex == colCount.Index && colCount.Visible)
                {
                    e.Value = searchResultModel.Count;
                    return;
                }
                string colName = _grid.Columns[e.ColumnIndex].Name.ToLower();
                SearchResultPropertyModel searchResultPropertyModel = searchResultModel.Properties
                    .FirstOrDefault(q => q.AttributeId.ToString().ToLower() == colName);
                if (searchResultPropertyModel != null)
                {
                    e.Value = searchResultPropertyModel.Value;
                }
            }
        }

        private void _grid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == _col_Checkbox.Index && _grid.Rows[e.RowIndex].Tag is SearchResultModel searchResultModel)
            {
                searchResultModel.Selected = !searchResultModel.Selected;
            }
        }

        private void _cbb_PageSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_loaded)
            {
                return;
            }
            object selectedValue = _cbb_PageSize.SelectedValue;
            if (selectedValue is int)
            {
                if ((_pageSize = (int)selectedValue) > 2000)
                {
                    _pageSize = _countTotal;
                }
                Search(_pageSize, _pageIndex, rePaging: true);
            }
        }

        private void _cbb_Pazing_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_loaded)
            {
                return;
            }
            object selectedValue = _cbb_Pazing.SelectedValue;
            if (selectedValue is int)
            {
                int num = (int)selectedValue;
                if (_pageIndex != num)
                {
                    _pageIndex = num;
                    Search(_pageSize, _pageIndex, rePaging: false);
                }
            }
        }

        private void _grid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex >= 0 && e.RowIndex >= 0 && _loaded)
            {
                _loaded = false;
                var obj = _grid.Rows[e.RowIndex].Tag as SearchResultModel;
                CellDoubleClick?.Invoke(obj);
                _loaded = true;
            }
        }

        public void RefreshClient(SearchResultModel client)
        {
            var dataGridViewRow = (from DataGridViewRow q in _grid.Rows
                                   where ((SearchResultModel)q.Tag).ClientId == client.ClientId
                                   select q).FirstOrDefault();
            if (dataGridViewRow != null)
            {
                if (client.Count > 1)
                {
                    dataGridViewRow.Cells[colCount.Index].Value = client.Count;
                }
                else
                {
                    _data.Remove((SearchResultModel)dataGridViewRow.Tag);
                    _grid.Rows.Remove(dataGridViewRow);
                }
                _grid.Refresh();
            }
        }

        private void _cbx_SelectAll_CheckedChanged(object sender, EventArgs e)
        {
            if (_data != null)
            {
                _data.ForEach(m => m.Selected = _cbx_SelectAll.Checked);
                _grid.Invalidate();
            }
        }

        private void _bt_Back_Click(object sender, EventArgs e)
        {
            if (_pageIndex > 1)
            {
                _pageIndex--;
                _cbb_Pazing.SelectedValue = _pageIndex;
                Search(_pageSize, _pageIndex, rePaging: false);
            }
        }

        private void _bt_Next_Click(object sender, EventArgs e)
        {
            if (_pageIndex < _pageTotal)
            {
                _pageIndex++;
                _cbb_Pazing.SelectedValue = _pageIndex;
                Search(_pageSize, _pageIndex, rePaging: false);
            }
        }

        private void Search(int pageSize, int pageIndex, bool rePaging)
        {
            try
            {
                if (searching)
                {
                    return;
                }
                searching = true;
                _grid.ClearRows();
                _rePaging = rePaging;
                searchItem = new SearchModel
                {
                    DisplayConditionIds = _conditionIds?.ToList(),
                    PageIndex = pageIndex,
                    PageSize = pageSize,
                    RePaging = rePaging
                };
                if (_SearchDoubleClient)
                {
                    var source = GetConditionsFunc();
                    var list = source.Select(q => new SearchConditionItemModel
                    {
                        Id = q.Id,
                        Checked = q.Checked,
                        UsedCount = q.UsedCount,
                        Title = q.Title
                    }).ToList();
                    LoadConditions(list);
                    searchItem.DisplayConditionIds = (from w in source
                                                      where w.IsDisplay
                                                      select w.Id).ToList();
                    searchItem.IsSearchLike = false;
                    searchItem.Conditions = (from w in source
                                             where w.Checked
                                             select new SearchItemModel
                                             {
                                                 Id = w.Id
                                             }).ToList();
                    _clientBusiness.SearchDoubleClients(_user, searchItem, SearchCompleted);
                }
                else
                {
                    string text = _txtSearch.Text;
                    Guid id = default(Guid);
                    if (_cbSearchConditions.Items.Count > 0)
                    {
                        if (_cbSearchConditions.SelectedValue == null)
                        {
                            return;
                        }
                        id = (Guid)_cbSearchConditions.SelectedValue;
                    }
                    searchItem.Conditions = new List<SearchItemModel>
                    {
                        new SearchItemModel
                        {
                            Id = id,
                            Text = text
                        }
                    };
                    searchItem.IsSearchLike = true;
                    _clientBusiness.SearchClients(_user, searchItem, SearchCompleted);
                    _txtSearch.Focus();
                }
                searching = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
            }
        }

        private void SearchCompleted(ResponseModel<DataPaging<SearchResultModel>> response)
        {
            if (!response.IsSuccess)
            {
                MessageBox.Show(response.Message, "Lỗi");
                return;
            }
            var data = response.Data;
            if (data.Data != null)
            {
                _data = data.Data.ToList();
                _grid.RowCount = _data.Count;
                if (data.Data.Count() == 0)
                {
                    _grid.Columns[_col_Time_Edit.Index].Visible = false;
                    _grid.Columns[_col_Checkbox.Index].Visible = false;
                }
                else
                {
                    _grid.Columns[_col_Time_Edit.Index].Visible = true;
                    _grid.Columns[_col_Checkbox.Index].Visible = ShowCheckBox;
                }
                if (_rePaging)
                {
                    _pageTotal = data.Paging.TotalPage;
                    _countTotal = data.Paging.TotalRecord;
                    _lblClientTotal.Text = data.Paging.TotalRecord.ToString();
                    _cbb_Pazing.DataSource = GetPageIndexes(data.Paging.TotalPage);
                }
            }
            _loaded = true;
        }

        private void _txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                Search(_pageSize, _pageIndex, rePaging: true);
            }
        }

        private void U_Client_Grid_Load(object sender, EventArgs e)
        {
            // Logic when grid loads
            _grid.ApplyModernStyle();
        }

        private void LoadConditions(List<SearchConditionItemModel> list)
        {
            _grid.ClearRows();
            _conditions = list;
            _grid.Columns.Clear();
            _grid.Columns.Add(_col_Checkbox);
            _grid.Columns.Add(_col_Time_Edit);
            if (_SearchDoubleClient)
            {
                colCount.Visible = true;
                _grid.Columns.Add(colCount);
            }
            _cbSearchConditions.DataSource = list;
            _conditionIds = list.Select(m => m.Id);
            foreach (var item in list)
            {
                var dataGridViewColumn = new DataGridViewTextBoxColumn
                {
                    Width = 200,
                    ReadOnly = true,
                    HeaderText = item.Title,
                    Name = item.Id.ToString()
                };
                _grid.Columns.Add(dataGridViewColumn);
            }
            _countTotal = _clientBusiness.GetCountCustomer(_user);
            if (!_SearchDoubleClient)
            {
                Search(_pageSize, _pageIndex, rePaging: true);
            }
            else
            {
                _loaded = true;
            }
        }

        private List<KeyValue> GetPageSizes()
        {
            return new List<KeyValue>
            {
                new KeyValue { Key = "Hiển thị 50", Value = 50 },
                new KeyValue { Key = "Hiển thị 100", Value = 100 },
                new KeyValue { Key = "Hiển thị 200", Value = 200 },
                new KeyValue { Key = "Hiển thị 500", Value = 500 },
                new KeyValue { Key = "Hiển thị 1000", Value = 1000 },
                new KeyValue { Key = "Hiển thị 2000", Value = 2000 }
            };
        }

        private List<KeyValue> GetPageIndexes(int total)
        {
            if (total <= 0)
            {
                total = 1;
            }
            var list = new List<KeyValue>();
            for (int i = 0; i < total; i++)
            {
                list.Add(new KeyValue
                {
                    Key = $"Trang {i + 1}/{total}",
                    Value = i + 1
                });
            }
            return list;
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new Sunny.UI.UIPanel();
            this.lbStatus = new Controls.Controls.LabelMB();
            this._cbb_PageSize = new Sunny.UI.UIComboBox();
            this.clientTotal = new Controls.Controls.LabelMB();
            this._cbb_Pazing = new Sunny.UI.UIComboBox();
            this._cbx_SelectAll = new Sunny.UI.UICheckBox();
            this._lblClientTotal = new Controls.Controls.LabelMB();
            this._bt_Back = new Sunny.UI.UISymbolButton();
            this._bt_Next = new Sunny.UI.UISymbolButton();
            this._btSearch = new Sunny.UI.UISymbolButton();
            this._btSetting = new Sunny.UI.UISymbolButton();
            this._txtSearch = new Sunny.UI.UITextBox();
            this._cbSearchConditions = new Sunny.UI.UIComboBox();
            this._grid = new Controls.Controls.Grid5491();
            this._col_Checkbox = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this._col_Time_Edit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._grid)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.Controls.Add(this.lbStatus);
            this.panel1.Controls.Add(this._cbb_PageSize);
            this.panel1.Controls.Add(this.clientTotal);
            this.panel1.Controls.Add(this._cbb_Pazing);
            this.panel1.Controls.Add(this._cbx_SelectAll);
            this.panel1.Controls.Add(this._lblClientTotal);
            this.panel1.Controls.Add(this._bt_Back);
            this.panel1.Controls.Add(this._bt_Next);
            this.panel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.panel1.Location = new System.Drawing.Point(0, 384);
            this.panel1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.panel1.MinimumSize = new System.Drawing.Size(1, 1);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(818, 32);
            this.panel1.TabIndex = 54;
            this.panel1.Text = null;
            this.panel1.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbStatus
            // 
            this.lbStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lbStatus.AutoSize = true;
            this.lbStatus.BackColor = Color.FromArgb(243, 249, 255);
            this.lbStatus.Location = new System.Drawing.Point(30, 5);
            this.lbStatus.Name = "lbStatus";
            this.lbStatus.Size = new System.Drawing.Size(386, 29);
            this.lbStatus.TabIndex = 78;
            this.lbStatus.Text = "Nhấp đôi từng dòng để xem chi tiết";
            this.lbStatus.Visible = false;
            // 
            // _cbb_PageSize
            // 
            this._cbb_PageSize.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this._cbb_PageSize.DataSource = null;
            this._cbb_PageSize.DisplayMember = "Key";
            this._cbb_PageSize.FillColor = System.Drawing.Color.White;
            this._cbb_PageSize.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._cbb_PageSize.FormattingEnabled = true;
            this._cbb_PageSize.ItemHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(200)))), ((int)(((byte)(255)))));
            this._cbb_PageSize.ItemSelectForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this._cbb_PageSize.Location = new System.Drawing.Point(521, 4);
            this._cbb_PageSize.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this._cbb_PageSize.MinimumSize = new System.Drawing.Size(63, 0);
            this._cbb_PageSize.Name = "_cbb_PageSize";
            this._cbb_PageSize.Padding = new System.Windows.Forms.Padding(0, 0, 30, 2);
            this._cbb_PageSize.Size = new System.Drawing.Size(116, 23);
            this._cbb_PageSize.SymbolSize = 24;
            this._cbb_PageSize.TabIndex = 47;
            this._cbb_PageSize.DropDownStyle = Sunny.UI.UIDropDownStyle.DropDownList;
            this._cbb_PageSize.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this._cbb_PageSize.ValueMember = "Value";
            this._cbb_PageSize.Watermark = "";
            this._cbb_PageSize.SelectedIndexChanged += new System.EventHandler(this._cbb_PageSize_SelectedIndexChanged);
            // 
            // clientTotal
            // 
            this.clientTotal.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.clientTotal.BackColor = Color.FromArgb(243, 249, 255);
            this.clientTotal.AutoSize = true;
            this.clientTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.clientTotal.Location = new System.Drawing.Point(457, 5);
            this.clientTotal.Name = "clientTotal";
            this.clientTotal.Size = new System.Drawing.Size(91, 29);
            this.clientTotal.TabIndex = 37;
            this.clientTotal.Text = "kết quả";
            this.clientTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // _cbb_Pazing
            // 
            this._cbb_Pazing.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this._cbb_Pazing.DataSource = null;
            this._cbb_Pazing.DisplayMember = "Key";
            this._cbb_Pazing.FillColor = System.Drawing.Color.White;
            this._cbb_Pazing.DropDownStyle = Sunny.UI.UIDropDownStyle.DropDownList;
            this._cbb_Pazing.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._cbb_Pazing.FormattingEnabled = true;
            this._cbb_Pazing.ItemHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(200)))), ((int)(((byte)(255)))));
            this._cbb_Pazing.Items.AddRange(new object[] {
            "50",
            "100",
            "200",
            "Tất cả"});
            this._cbb_Pazing.ItemSelectForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this._cbb_Pazing.Location = new System.Drawing.Point(668, 4);
            this._cbb_Pazing.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this._cbb_Pazing.MinimumSize = new System.Drawing.Size(63, 0);
            this._cbb_Pazing.Name = "_cbb_Pazing";
            this._cbb_Pazing.Padding = new System.Windows.Forms.Padding(0, 0, 30, 2);
            this._cbb_Pazing.Size = new System.Drawing.Size(116, 23);
            this._cbb_Pazing.SymbolSize = 24;
            this._cbb_Pazing.TabIndex = 47;
            this._cbb_Pazing.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this._cbb_Pazing.ValueMember = "Value";
            this._cbb_Pazing.Watermark = "";
            this._cbb_Pazing.SelectedIndexChanged += new System.EventHandler(this._cbb_Pazing_SelectedIndexChanged);
            // 
            // _cbx_SelectAll
            // 
            this._cbx_SelectAll.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this._cbx_SelectAll.AutoSize = true;
            this._cbx_SelectAll.Cursor = System.Windows.Forms.Cursors.Hand;
            this._cbx_SelectAll.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._cbx_SelectAll.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this._cbx_SelectAll.Location = new System.Drawing.Point(10, 4);
            this._cbx_SelectAll.MinimumSize = new System.Drawing.Size(1, 1);
            this._cbx_SelectAll.Name = "_cbx_SelectAll";
            this._cbx_SelectAll.Size = new System.Drawing.Size(155, 34);
            this._cbx_SelectAll.TabIndex = 48;
            this._cbx_SelectAll.Text = "Chọn tất cả";
            this._cbx_SelectAll.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this._cbx_SelectAll.CheckedChanged += new System.EventHandler(this._cbx_SelectAll_CheckedChanged);
            // 
            // _lblClientTotal
            // 
            this._lblClientTotal.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this._lblClientTotal.BackColor = Color.FromArgb(243, 249, 255);
            this._lblClientTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._lblClientTotal.Location = new System.Drawing.Point(350, 5);
            this._lblClientTotal.Name = "_lblClientTotal";
            this._lblClientTotal.Size = new System.Drawing.Size(109, 20);
            this._lblClientTotal.TabIndex = 43;
            this._lblClientTotal.Text = "0";
            this._lblClientTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // _bt_Back
            // 
            this._bt_Back.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this._bt_Back.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this._bt_Back.Cursor = System.Windows.Forms.Cursors.Hand;
            this._bt_Back.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._bt_Back.Location = new System.Drawing.Point(640, 4);
            this._bt_Back.MinimumSize = new System.Drawing.Size(1, 1);
            this._bt_Back.Name = "_bt_Back";
            this._bt_Back.Size = new System.Drawing.Size(27, 23);
            this._bt_Back.Symbol = 61513;
            this._bt_Back.SymbolColor = System.Drawing.Color.Purple;
            this._bt_Back.TabIndex = 44;
            this._bt_Back.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this._bt_Back.Click += new System.EventHandler(this._bt_Back_Click);
            // 
            // _bt_Next
            // 
            this._bt_Next.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this._bt_Next.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this._bt_Next.Cursor = System.Windows.Forms.Cursors.Hand;
            this._bt_Next.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._bt_Next.Location = new System.Drawing.Point(785, 4);
            this._bt_Next.MinimumSize = new System.Drawing.Size(1, 1);
            this._bt_Next.Name = "_bt_Next";
            this._bt_Next.Size = new System.Drawing.Size(27, 23);
            this._bt_Next.Symbol = 61520;
            this._bt_Next.SymbolColor = System.Drawing.Color.Purple;
            this._bt_Next.TabIndex = 44;
            this._bt_Next.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this._bt_Next.Click += new System.EventHandler(this._bt_Next_Click);
            // 
            // _btSearch
            // 
            this._btSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._btSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._btSearch.Location = new System.Drawing.Point(720, -1);
            this._btSearch.MinimumSize = new System.Drawing.Size(1, 1);
            this._btSearch.Name = "_btSearch";
            this._btSearch.Radius = 10;
            this._btSearch.Size = new System.Drawing.Size(99, 28);
            this._btSearch.Symbol = 61454;
            this._btSearch.SymbolHoverColor = System.Drawing.Color.IndianRed;
            this._btSearch.TabIndex = 57;
            this._btSearch.Text = "&Tìm kiếm";
            this._btSearch.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this._btSearch.Click += new System.EventHandler(this._btSearch_Click);
            // 
            // _btSetting
            // 
            this._btSetting.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btSetting.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this._btSetting.Location = new System.Drawing.Point(-1, -1);
            this._btSetting.MinimumSize = new System.Drawing.Size(1, 1);
            this._btSetting.Name = "_btSetting";
            this._btSetting.Radius = 10;
            this._btSetting.Size = new System.Drawing.Size(28, 28);
            this._btSetting.Style = Sunny.UI.UIStyle.Custom;
            this._btSetting.Symbol = 559576;
            this._btSetting.SymbolHoverColor = System.Drawing.Color.IndianRed;
            this._btSetting.TabIndex = 58;
            this._btSetting.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this._btSetting.Click += new System.EventHandler(this._btSetting_Click);
            // 
            // _txtSearch
            // 
            this._txtSearch.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this._txtSearch.Cursor = System.Windows.Forms.Cursors.IBeam;
            this._txtSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._txtSearch.Location = new System.Drawing.Point(248, 0);
            this._txtSearch.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this._txtSearch.MinimumSize = new System.Drawing.Size(1, 16);
            this._txtSearch.Name = "_txtSearch";
            this._txtSearch.Padding = new System.Windows.Forms.Padding(5);
            this._txtSearch.ShowText = false;
            this._txtSearch.Size = new System.Drawing.Size(468, 27);
            this._txtSearch.TabIndex = 56;
            this._txtSearch.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this._txtSearch.Watermark = "";
            this._txtSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this._txtSearch_KeyDown);
            // 
            // _cbSearchConditions
            // 
            this._cbSearchConditions.DataSource = null;
            this._cbSearchConditions.DisplayMember = "Title";
            this._cbSearchConditions.FillColor = System.Drawing.Color.White;
            this._cbSearchConditions.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._cbSearchConditions.FormattingEnabled = true;
            this._cbSearchConditions.ItemHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(200)))), ((int)(((byte)(255)))));
            this._cbSearchConditions.ItemSelectForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this._cbSearchConditions.Location = new System.Drawing.Point(30, 0);
            this._cbSearchConditions.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this._cbSearchConditions.MinimumSize = new System.Drawing.Size(63, 0);
            this._cbSearchConditions.Name = "_cbSearchConditions";
            this._cbSearchConditions.Padding = new System.Windows.Forms.Padding(0, 0, 30, 2);
            this._cbSearchConditions.Size = new System.Drawing.Size(212, 27);
            this._cbSearchConditions.SymbolSize = 24;
            this._cbSearchConditions.TabIndex = 55;
            this._cbSearchConditions.DropDownStyle = Sunny.UI.UIDropDownStyle.DropDownList;
            this._cbSearchConditions.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this._cbSearchConditions.ValueMember = "Id";
            this._cbSearchConditions.Watermark = "";
            // 
            // _grid
            // 
            this._grid.AllowUserToAddRows = false;
            this._grid.AllowUserToDeleteRows = false;
            dataGridViewCellStyle7.BackColor = Color.FromArgb(235, 243, 255);
            this._grid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle7;
            this._grid.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this._grid.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this._grid.BackgroundColor = System.Drawing.Color.White;
            this._grid.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.EnableWithoutHeaderText;
            this._grid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = Color.FromArgb(235, 243, 255);
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this._grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle8;
            this._grid.ColumnHeadersHeight = 32;
            this._grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this._grid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this._col_Checkbox,
            this._col_Time_Edit,
            this.colCount});
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle10.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle10.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle10.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle10.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this._grid.DefaultCellStyle = dataGridViewCellStyle10;
            this._grid.EnableHeadersVisualStyles = false;
            this._grid.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this._grid.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
            this._grid.Location = new System.Drawing.Point(0, 30);
            this._grid.Margin = new System.Windows.Forms.Padding(0);
            this._grid.Name = "_grid";
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle11.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle11.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            dataGridViewCellStyle11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            dataGridViewCellStyle11.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle11.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this._grid.RowHeadersDefaultCellStyle = dataGridViewCellStyle11;
            this._grid.RowHeadersVisible = false;
            this._grid.RowHeadersWidth = 20;
            dataGridViewCellStyle12.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle12.BackColor = Color.White;
            this._grid.RowsDefaultCellStyle = dataGridViewCellStyle12;
            this._grid.RowTemplate.Height = 25;
            this._grid.SelectedIndex = -1;
            this._grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this._grid.Size = new System.Drawing.Size(818, 355);
            this._grid.StripeEvenColor = System.Drawing.Color.Empty;
            this._grid.StripeOddColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this._grid.TabIndex = 53;
            this._grid.VirtualMode = true;
            this._grid.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this._grid_CellContentClick);
            this._grid.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this._grid_CellDoubleClick);
            this._grid.CellValueNeeded += new System.Windows.Forms.DataGridViewCellValueEventHandler(this._grid_CellValueNeeded);
            // 
            // _col_Checkbox
            // 
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle9.NullValue = "False";
            this._col_Checkbox.DefaultCellStyle = dataGridViewCellStyle9;
            this._col_Checkbox.HeaderText = "Chọn";
            this._col_Checkbox.MinimumWidth = 8;
            this._col_Checkbox.Name = "_col_Checkbox";
            this._col_Checkbox.Width = 54;
            // 
            // _col_Time_Edit
            // 
            this._col_Time_Edit.HeaderText = "Ngày chỉnh sửa";
            this._col_Time_Edit.MinimumWidth = 8;
            this._col_Time_Edit.Name = "_col_Time_Edit";
            this._col_Time_Edit.ReadOnly = true;
            this._col_Time_Edit.Width = 186;
            // 
            // colCount
            // 
            this.colCount.HeaderText = "Trùng";
            this.colCount.MinimumWidth = 8;
            this.colCount.Name = "colCount";
            this.colCount.Visible = false;
            this.colCount.Width = 50;
            // 
            // U_Client_Grid
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this._btSetting);
            this.Controls.Add(this._btSearch);
            this.Controls.Add(this._txtSearch);
            this.Controls.Add(this._cbSearchConditions);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this._grid);
            this.Name = "U_Client_Grid";
            this.Size = new System.Drawing.Size(818, 416);
            this.Load += new System.EventHandler(this.U_Client_Grid_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._grid)).EndInit();
            this.ResumeLayout(false);

        }
    }
}