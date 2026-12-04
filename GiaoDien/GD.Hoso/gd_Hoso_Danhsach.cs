using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using GD.Tienich;
using Ninject;
using Ninject.Parameters;
using Models.Enums;
using Models.Extensions;
using Models.Helpers;
using Models.Interfaces.Client;
using Models.Interfaces.Core;
using Models.Interfaces.Info;
using Models.Interfaces.Main;
using Models.Interfaces.Profile;
using Models.Models.Client;
using Models.Models.Core;
using Models.Models.Info;
using Models.Models.Profile;
using Models.ResourceFiles.Core;
using Models.ResourceFiles.Messages;
using Models.ResourceFiles.Profile;
using Sunny.UI;
using Dpi = Controls.Helpers.DpiHelper;

namespace GD.Hoso;

public partial class gd_Hoso_Danhsach : BaseForm
{
	public delegate void UpdateClientAssetCategory(ProfileClientAssetCategoryModel category, bool changed);

	private Guid _templateId;

	private bool _hasChange;

	private IInfoService _infoService;

	private IProfileService _profileService;

	private IMainService _mainService;

	private IClientService _clientService;

	private bool closingChecked;

	private ProfileClientInfoModel _clientInfo;

	private List<InfoGeneralModel> _generalInfo;

	private ProfileTemplateTableModel _assetTable;

	private ProfileClientAssetCategoryModel _currentAssetCategory;

	public Dictionary<ExtFormulaName, Func<string, DataType, string>> ProfileFormulas;

	private List<AttributeReferenceRowModel> attributeRows = new List<AttributeReferenceRowModel>();

	private const string _colName_Name = "_col_Name";

	private const string _colName_Value = "_col_Value";

	private const string _colName_Formular = "_col_Formular";

	private const string _colName_DataType = "_col_DataType";

	private const string _colName_AutoFormular = "_col_AutoFormular";

	private IContainer components;

	private TabControl _tabControl;

	private ToolStripMenuItem _duplicateMenu;

	private TabPage _tab1;

	private Button_5491 _btSave;

	private Button_5491 _btDelTab;

	private Button_5491 _btShowAssetTotalList;

	private Button_5491 _btAddNewTab;

	private UIContextMenuStrip _rightClickTabMenu;

	private Button_5491 apcbtnLoadExcel;

	private OpenFileDialog openFileLoadExcel;

	private ToolStripMenuItem menuGoToLeft;

	private ToolStripMenuItem menuGoToRight;

	private ToolStripSeparator toolStripSeparator1;

	private ToolStripSeparator toolStripSeparator2;

	private ToolStripMenuItem menuChangeName;

	private ToolStripMenuItem menuCopyFromAnother;

	private LabelMB _label1;

	private Button_5491 btnClipboard;

	private ToolTip toolTipMain;

	private Button_5491 btnScanQR;

	private FlowLayoutPanel flowLayoutPanel1;

	private Button_5491 btnQueryUpdateAsset;

	private Panel pnMain;

	private List<ClipboardConfigModel> ClipboardConfigs { get; set; }

	private List<QRCodeConfigModel> QRCodeConfigs { get; set; }

	private string ClipboardGroup => "Profile";

	private bool attributeLoaded { get; set; }

	private bool hasExtFormula { get; set; }

	public int BaseHashCode { get; set; }

	public Action<Guid> ReloadClientAction { get; set; }

	public UpdateClientAssetCategory UpdateClientAssetCategoryHandler { get; set; }

	public gd_Hoso_Danhsach(IInfoService infoService, IProfileService profileService, IMainService mainService, IClientService clientService)
	{
		InitializeComponent();
		_infoService = infoService;
		_profileService = profileService;
		_mainService = mainService;
		_clientService = clientService;
		ImageList imageList = new ImageList
		{
			Images = { (Image)Icons.ic_done }
		};
		_tabControl.ImageList = imageList;
	}

	public string DanhSach(string valueStr, DataType typeMatch)
	{
		string[] item = FormulaHelper.MatchSplit(valueStr, "(?:(\\{\\{;\\}\\}))").Item2;
		if (item.Length != 3)
		{
			item = FormulaHelper.MatchSplit(valueStr.Trim(), "\\][ ]*\\[").Item2;
			if (item.Length != 3)
			{
				return "#ERROR?";
			}
			item[0] = item[0].Trim().TrimStart('[');
			item[2] = item[2].Trim().TrimEnd(']');
		}
		else
		{
			item[0] = item[0].Trim().TrimStart('[').TrimEnd(']');
			item[2] = item[2].Trim().TrimStart('[').TrimEnd(']');
		}
		string text = FormulaHelper.UnMaskDeepChars(item[0]);
		string expression = item[1];
		string rowName = FormulaHelper.UnMaskDeepChars(item[2]);
		if (_assetTable.Code != text)
		{
			return ProfileFormulas[ExtFormulaName.DanhSach](valueStr, typeMatch);
		}
		Tuple<int?, bool> tuple = NumberHelper.ParseToInt32(expression);
		if (!tuple.HasValue() || tuple.Item1.Value < 1)
		{
			return "#ERROR?";
		}
		if (_tabControl.TabPages.Count < tuple.Item1.Value)
		{
			return string.Empty;
		}
		Grid5491 grid5491 = _tabControl.TabPages[tuple.Item1.Value - 1].Controls["mainPanel"].Controls["dataGridView"] as Grid5491;
		int rowIndex = grid5491.GetRowIndex(rowName);
		if (rowIndex >= 0)
		{
			return string.Format("{0}", grid5491.Rows[rowIndex].Cells["_col_Value"].Value);
		}
		return string.Empty;
	}

	public string DanhSachTongCong(string valueStr, DataType typeMatch)
	{
		string[] item = FormulaHelper.MatchSplit(valueStr, "(?:(\\{\\{;\\}\\}))").Item2;
		if (item != null && item.Length != 0)
		{
			List<decimal> list = new List<decimal>();
			string[] array = item;
			foreach (string text in array)
			{
				string[] array2 = Regex.Replace(Regex.Replace(text.Trim(), "^\\[[ ]*", ""), "\\][ ]*$", "").Trim().Split(".".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
				if (array2.Length != 2)
				{
					continue;
				}
				string text2 = FormulaHelper.UnMaskDeepChars(array2[0].Trim());
				string propName = FormulaHelper.UnMaskDeepChars(array2[1].Trim() ?? "");
				if (_assetTable.Code != text2)
				{
					string text3 = ProfileFormulas[ExtFormulaName.DanhSachTongCong](text, typeMatch);
					if (text3.IsNotNullAndWhiteSpace())
					{
						decimal valueOrDefault = (NumberHelper.ParseDecimal(text3)?.Item1).GetValueOrDefault();
						list.Add(valueOrDefault);
					}
					continue;
				}
				ProfileTemplateAssetTotalModel profileTemplateAssetTotalModel = _assetTable.AssetTotals?.Where((ProfileTemplateAssetTotalModel q) => q.TotalName == "[" + propName + "]").FirstOrDefault();
				if (profileTemplateAssetTotalModel == null)
				{
					continue;
				}
				foreach (TabPage tabPage in _tabControl.TabPages)
				{
                    if (!((Btn_Switch)tabPage.Controls["topPanel"].Controls["cbChoose"]).Checked)
					{
						continue;
					}
					Grid5491 grid5491 = (Grid5491)tabPage.Controls["mainPanel"].Controls["dataGridView"];
					int rowIndex = grid5491.GetRowIndex(profileTemplateAssetTotalModel.PropName);
					if (rowIndex >= 0)
					{
						string text4 = grid5491.Rows[rowIndex].Cells["_col_Value"].Value as string;
						if (!string.IsNullOrEmpty(text4))
						{
							decimal valueOrDefault2 = (NumberHelper.ParseDecimal(text4)?.Item1).GetValueOrDefault();
							list.Add(valueOrDefault2);
						}
					}
				}
			}
			if (list.Count == 0)
			{
				return string.Empty;
			}
			if (typeMatch == DataType.Number)
			{
				return ConvertHelper.GroupDecimal(list.Sum(), isSmallestOrMaxDefault: false);
			}
			return NumberHelper.ToString(list.Sum());
		}
		return string.Empty;
	}

	public string DanhSachNoi(string valueStr, DataType typeMatch)
	{
		string[] item = FormulaHelper.MatchSplit(valueStr, "(?:(\\{\\{;\\}\\}))").Item2;
		if (item.Length < 2)
		{
			return "#ERROR?";
		}
		string text = item[0].Trim();
		string text2 = item[1];
		if (item.Length > 2)
		{
			for (int i = 2; i < item.Length; i++)
			{
				text2 = text2 + "{{;}}" + item[i];
			}
		}
		if (text.IsNotNullAndWhiteSpace())
		{
			if (Regex.IsMatch(text2, "^[ ]*\".*\"[ ]*"))
			{
				text2 = text2.Trim();
				text2 = Regex.Replace(text2, "^\"", "");
				text2 = Regex.Replace(text2, "\"$", "");
			}
			text = Regex.Replace(text, "^\\[[ ]*", "");
			text = Regex.Replace(text, "\\][ ]*", "").Trim();
			string[] array = text.Split(".".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
			if (array.Length != 2)
			{
				return string.Empty;
			}
			List<string> list = new List<string>();
			string text3 = FormulaHelper.UnMaskDeepChars(array[0].Trim());
			string rowName = FormulaHelper.UnMaskDeepChars(array[1].Trim() ?? "");
			if (_assetTable.Code != text3)
			{
				return ProfileFormulas[ExtFormulaName.DanhSachNoi](valueStr, typeMatch);
			}
			foreach (TabPage tabPage in _tabControl.TabPages)
			{
                if (!((Btn_Switch)tabPage.Controls["topPanel"].Controls["cbChoose"]).Checked)
				{
					continue;
				}
				Grid5491 grid5491 = (Grid5491)tabPage.Controls["mainPanel"].Controls["dataGridView"];
				int rowIndex = grid5491.GetRowIndex(rowName);
				if (rowIndex >= 0)
				{
					string text4 = grid5491.Rows[rowIndex].Cells["_col_Value"].Value as string;
					if (!string.IsNullOrEmpty(text4))
					{
						list.Add(text4);
					}
				}
			}
			return string.Join(text2, list);
		}
		return string.Empty;
	}

	public void Init(ProfileClientInfoModel clientInfo, ProfileTemplateTableModel assetTable, Guid templateId, List<ClipboardConfigModel> clipboardConfigs, List<QRCodeConfigModel> qRCodeConfigs, List<InfoGeneralModel> generalInfo)
	{
		_templateId = templateId;
		_hasChange = false;
		Text = assetTable.Title;
		_clientInfo = clientInfo;
		_assetTable = assetTable;
		_generalInfo = generalInfo;
		ClipboardConfigs = clipboardConfigs;
		QRCodeConfigs = qRCodeConfigs;
		_tabControl.TabPages.Clear();
		attributeRows.Clear();
		if (_clientInfo != null && _clientInfo.AssetCategories != null)
		{
			_currentAssetCategory = _clientInfo.AssetCategories.FirstOrDefault((ProfileClientAssetCategoryModel m) => m.CategoryId == _assetTable.CategoryId && m.CategoryCode == _assetTable.Code);
			foreach (ProfileTemplateTableRowModel property in _assetTable.Properties)
			{
				hasExtFormula = FormulaHelper.IsContainExtFormula(property.Formula);
				if (hasExtFormula)
				{
					break;
				}
			}
		}
		if (_currentAssetCategory == null)
		{
			_currentAssetCategory = new ProfileClientAssetCategoryModel(_assetTable.CategoryId, isSelected: true);
			_currentAssetCategory.CategoryCode = _assetTable.Code;
			_currentAssetCategory.CategoryName = _assetTable.Title;
		}
		List<ProfileClientAssetModel> clientAssets = _currentAssetCategory.ClientAssets.OrderBy((ProfileClientAssetModel q) => q.Position).ToList();
		CreateClientAssetTab(clientAssets);
		_tabControl.SelectedIndex = _tabControl.TabCount - 1;
		ChangeGridFontSize(FormCore.AppSetting.ProfileFontSize);
		AddPhuongAnButton();
	}

	public void RefreshGridData(Grid5491 grid)
	{
		List<string> executedNames = grid?.ExcuteMethods(null);
		if (!hasExtFormula)
		{
			return;
		}
		foreach (TabPage tabPage in _tabControl.TabPages)
		{
			Grid5491 _grid = (Grid5491)tabPage.Controls["mainPanel"].Controls["dataGridView"];
			ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(null, null);
			loading.DoWork += delegate
			{
				_grid.Invoke((MethodInvoker)delegate
				{
					_grid.ExcuteExtMethods(executedNames);
				});
			};
			loading.RunWorkerAsync();
		}
	}

	private void ChangeGridFontSize(float fontSize)
	{
		if (_tabControl.TabPages.Count <= 0)
		{
			return;
		}
		foreach (TabPage tabPage in _tabControl.TabPages)
		{
			Grid5491 grid5491 = (Grid5491)tabPage.Controls["mainPanel"].Controls["dataGridView"];
			if (grid5491 != null)
			{
				Font font = grid5491.RowsDefaultCellStyle.Font;
				Font font2 = new Font(font.FontFamily, fontSize, font.Unit);
				grid5491.RowsDefaultCellStyle.Font = font2;
				grid5491.Font = font2;
			}
		}
	}

	private void f_profile_asset_Load(object sender, EventArgs e)
	{
	}

	private void f_profile_asset_Shown(object sender, EventArgs e)
	{
		Refresh();
		LoadInitData();
	}

	private void _btAddNewTab_Click(object sender, EventArgs e)
	{
		_hasChange = false;
		_ = _tabControl.TabPages.Count;
		ProfileClientAssetModel item = new ProfileClientAssetModel(_currentAssetCategory.CategoryId)
		{
			IsSelected = true
		};
		CreateClientAssetTab(new List<ProfileClientAssetModel> { item });
		LoadInitData();
		this.ShowSuccessTip(Res_Messages.UpdateSuccess);
        _tabControl.SelectedIndex = _tabControl.TabCount - 1;
	}

	private void _btDelTab_Click(object sender, EventArgs e)
	{
		if (_tabControl.TabPages.Count == 0)
		{
			//ShowMessage(Res_Messages.NoData);
			this.ShowWarningTip(Res_Messages.NoData);
        }
        //else if (MessageBox.Show(string.Format(Res_Warning.DeleteMessageTheField, " [" + _tabControl.SelectedTab.Text + "]"), Res_Warning.DeleteTitle, MessageBoxButtons.YesNo) == DialogResult.Yes)

        if (this.ShowAskDialog(Res_Warning.ConfirmTitle, string.Format(Res_Warning.DeleteMessageTheField, " [" + _tabControl.SelectedTab.Text + "]"), UIStyle.Orange, false))

        {
            TabPage selectedTab = _tabControl.SelectedTab;
			if (_tabControl.SelectedIndex > 0)
			{
				_tabControl.SelectTab(_tabControl.SelectedIndex - 1);
			}
			_tabControl.TabPages.Remove(selectedTab);
			for (int i = 0; i < _tabControl.TabPages.Count; i++)
			{
			}
			RefreshGridData(null);
			this.ShowSuccessTip(Res_Messages.DeleteSuccess);
		}
	}

	private void _btSave_Click(object sender, EventArgs e)
	{
		_hasChange = true;
		UpdateClientAssetCategoryFromTab(_currentAssetCategory);
		UpdateClientAssetCategoryHandler?.Invoke(_currentAssetCategory, _hasChange);
		_hasChange = false;
		this.ShowSuccessTip(Res_Messages.UpdateSuccess);
        Close();
	}

	private void _btShowAssetTotalList_Click(object sender, EventArgs e)
	{
		ProfileClientAssetCategoryModel profileClientAssetCategoryModel = _currentAssetCategory.Clone();
		_hasChange = true;
		UpdateClientAssetCategoryFromTab(profileClientAssetCategoryModel);
		_hasChange = false;
		gd_Hoso_danhsach_total obj = MauBieuIoc.Kernel.Get<gd_Hoso_danhsach_total>(new IParameter[0]);
		obj.Init(_assetTable, profileClientAssetCategoryModel);
		obj.ShowDialog();
	}

	private void _grid_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
	{
		if (e.Control is DataGridViewComboBoxEditingControl dataGridViewComboBoxEditingControl)
		{
			dataGridViewComboBoxEditingControl.SelectedIndexChanged -= _comboBox_SelectedIndexChanged;
			dataGridViewComboBoxEditingControl.SelectedIndexChanged += _comboBox_SelectedIndexChanged;
		}
	}

	private void _comboBox_SelectedIndexChanged(object sender, EventArgs e)
	{
		DataGridViewComboBoxEditingControl dataGridViewComboBoxEditingControl = (DataGridViewComboBoxEditingControl)sender;
		if (dataGridViewComboBoxEditingControl != null)
		{
			dataGridViewComboBoxEditingControl.EditingControlDataGridView.Rows[dataGridViewComboBoxEditingControl.EditingControlRowIndex].Cells["_col_Value"].Tag = dataGridViewComboBoxEditingControl.SelectedIndex;
		}
	}

	private void LoopCheckToEnd(Grid5491 grid, int colValueIndex, int rowIndex, int comboSelectedIndex)
	{
		AttributeReferenceRowModel attrRow = attributeRows.FirstOrDefault((AttributeReferenceRowModel q) => q.RowIndex == rowIndex);
		if (attrRow == null || comboSelectedIndex < 0)
		{
			return;
		}
		if (attrRow.AttrReference.HasValue)
		{
			_ = grid.Rows[attrRow.RowIndex].Cells[colValueIndex];
			List<AttributeReferenceRowModel> list = attributeRows.Where((AttributeReferenceRowModel q) => q.Id == attrRow.AttrReference.Value).ToList();
			if (list != null && list.Count > 0)
			{
				foreach (AttributeReferenceRowModel item in list)
				{
					if (grid.Rows[item.RowIndex].Cells[colValueIndex] is DataGridViewComboBoxCell dataGridViewComboBoxCell)
					{
						int index = Math.Min(dataGridViewComboBoxCell.Items.Count - 1, comboSelectedIndex);
						dataGridViewComboBoxCell.Value = dataGridViewComboBoxCell.Items[index];
						attrRow.IsLooping = true;
						if (!item.IsLooping)
						{
							LoopCheckToEnd(grid, colValueIndex, item.RowIndex, comboSelectedIndex);
						}
						attrRow.IsLooping = false;
					}
				}
			}
		}
		if (!attributeRows.Exists((AttributeReferenceRowModel q) => q.AttrReference == attrRow.Id))
		{
			return;
		}
		_ = grid.Rows[attrRow.RowIndex].Cells[colValueIndex];
		List<AttributeReferenceRowModel> list2 = attributeRows.Where((AttributeReferenceRowModel q) => q.AttrReference == attrRow.Id).ToList();
		if (list2 == null || list2.Count <= 0)
		{
			return;
		}
		foreach (AttributeReferenceRowModel item2 in list2)
		{
			if (grid.Rows[item2.RowIndex].Cells[colValueIndex] is DataGridViewComboBoxCell dataGridViewComboBoxCell2)
			{
				int index2 = Math.Min(dataGridViewComboBoxCell2.Items.Count - 1, comboSelectedIndex);
				dataGridViewComboBoxCell2.Value = dataGridViewComboBoxCell2.Items[index2];
				attrRow.IsLooping = true;
				if (!item2.IsLooping)
				{
					LoopCheckToEnd(grid, colValueIndex, item2.RowIndex, comboSelectedIndex);
				}
				attrRow.IsLooping = false;
			}
		}
	}

	private void DataGridView_CellEndEdit(object sender, DataGridViewCellEventArgs e)
	{
		Grid5491 grid5491 = sender as Grid5491;
		if (e.ColumnIndex == 1)
		{
			if (grid5491.Rows[e.RowIndex].Cells[e.ColumnIndex] is DataGridViewComboBoxCell)
			{
				int? num = grid5491.Rows[e.RowIndex].Cells[e.ColumnIndex].Tag as int?;
				if (num.HasValue)
				{
					LoopCheckToEnd(grid5491, e.ColumnIndex, e.RowIndex, num.Value);
				}
			}
			grid5491.ExcuteMethods(e.RowIndex);
			RefreshGridData(null);
		}
		_hasChange = true;
	}

	private void UpdateClientAssetCategoryFromTab(ProfileClientAssetCategoryModel currentAssetCategory)
	{
		if (!_hasChange)
		{
			return;
		}
		currentAssetCategory.ClientAssets.Clear();
		if (_tabControl.TabCount <= 0)
		{
			return;
		}
		int num = 0;
		foreach (TabPage tabPage in _tabControl.TabPages)
		{
			ProfileClientAssetModel profileClientAssetModel = new ProfileClientAssetModel(currentAssetCategory.CategoryId)
			{
				Position = num,
				AssetId = ((tabPage.Tag != null) ? ((Guid)tabPage.Tag) : Guid.Empty),
                IsSelected = ((Btn_Switch)tabPage.Controls["topPanel"].Controls["cbChoose"]).Checked,
				Title = tabPage.Text
			};
			foreach (DataGridViewRow item2 in (IEnumerable)((DataGridView)tabPage.Controls["mainPanel"].Controls["dataGridView"]).Rows)
			{
				if (item2.Tag is ProfileTemplateTableRowModel { DataType: not DataType.Note } profileTemplateTableRowModel)
				{
					object value = item2.Cells["_col_Value"].Value;
					ProfileClientAssetPropertyModel item = new ProfileClientAssetPropertyModel
					{
						Key = (item2.Cells["_col_Name"].Value as string),
						Value = ((value == null) ? string.Empty : value.ToString()),
						ClientAssetAttributeId = profileTemplateTableRowModel.ClientAssetAttributeId
					};
					profileClientAssetModel.Properties.Add(item);
				}
			}
			currentAssetCategory.ClientAssets.Add(profileClientAssetModel);
			num++;
		}
	}

	private void CreateClientAssetTab(List<ProfileClientAssetModel> clientAssets)
	{
		int num = _tabControl.TabCount + 1;
		for (int i = 0; i < clientAssets.Count; i++)
		{
			ProfileClientAssetModel profileClientAssetModel = clientAssets[i];
			TabPage tabPage = new TabPage
			{
				//BackColor = Color.White,
                BackColor = Color.FromArgb(243, 249, 255),
                Text = ((!string.IsNullOrEmpty(profileClientAssetModel.Title)) ? " " + profileClientAssetModel.Title : $"{_assetTable.Title} {i + num}"),
				Name = $"asset{i + num}",
				Tag = profileClientAssetModel.AssetId,
				ImageIndex = ((!profileClientAssetModel.IsSelected) ? (-1) : 0),
				AutoScroll = true
			};
            // Tính toán độ dài tiêu đề tab
            Size textSize = TextRenderer.MeasureText(tabPage.Text, _tabControl.Font);
            int tabWidth = textSize.Width + Dpi.Scale(30); // Thêm một khoảng cách cho padding
            _tabControl.ItemSize = new Size(tabWidth, Dpi.Scale(30)); // Cập nhật kích thước ItemSize




            Panel panel = new Panel();
            panel.Name = "topPanel";
            panel.Height = Dpi.Scale(30);
			panel.Dock = DockStyle.Top;
			Panel panel2 = new Panel();
			panel2.Name = "mainPanel";
			//panel2.BackColor = Color.FromArgb(243, 249, 255);
			panel2.Dock = DockStyle.Fill;
            Btn_Switch checkBox = new Btn_Switch
            {
				Width = Dpi.Scale(90),
                Label = "Chọn",
                Name = "cbChoose",
                Location = new Point(Dpi.Scale(6), Dpi.Scale(2)),
				Checked = profileClientAssetModel.IsSelected
			};
			checkBox.CheckedChanged += delegate(object sender, EventArgs e)
			{
                TabPage tabPage2 = (TabPage)((Btn_Switch)sender).Parent.Parent;
				if (checkBox.Checked)
				{
					tabPage2.ImageIndex = 0;
				}
				else
				{
					tabPage2.ImageIndex = -1;
				}
				Grid5491 grid = (Grid5491)tabPage2.Controls["mainPanel"].Controls["dataGridView"];
				RefreshGridData(grid);
			};
            Btn_Switch checkBox2 = new Btn_Switch();
			checkBox2.Name = "cbSelectAll";
			checkBox2.Label = "Chọn tất cả";
            checkBox2.Width = Dpi.Scale(200);
            checkBox2.Location = new Point(Dpi.Scale(95), Dpi.Scale(2));
			checkBox2.CheckedChanged += delegate(object sender, EventArgs e)
			{
				if (_tabControl.TabPages.Count > 0)
				{
					foreach (TabPage tabPage3 in _tabControl.TabPages)
					{
                        ((Btn_Switch)tabPage3.Controls["topPanel"].Controls["cbChoose"]).Checked = ((Btn_Switch)sender).Checked;
                        ((Btn_Switch)tabPage3.Controls["topPanel"].Controls["cbSelectAll"]).Checked = ((Btn_Switch)sender).Checked;
					}
				}
			};
			Grid5491 grid5491 = new Grid5491();
			grid5491.Tag = profileClientAssetModel;
			grid5491.BackgroundColor = Color.White;
			//grid5491.BackgroundColor = Color.FromArgb(243, 249, 255);
            grid5491.BorderStyle = BorderStyle.None;
			grid5491.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			grid5491.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(235, 243, 255);
			grid5491.RowsDefaultCellStyle.BackColor = System.Drawing.Color.White;
            // Thêm vào sau khi tạo Grid5491 trong f_profile_asset.cs
            grid5491.RowsDefaultCellStyle.Padding = new Padding(2, 0, 2, 1); // Giảm padding
            grid5491.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(235, 243, 255);
            grid5491.Dock = DockStyle.Fill;
			grid5491.Name = "dataGridView";
			//grid5491.RowTemplate.Height = 27;
			grid5491.Size = new Size(Dpi.Scale(790), Dpi.Scale(460));
			grid5491.TabIndex = 0;
			grid5491.AllowUserToOrderColumns = false;
			grid5491.AllowUserToDeleteRows = false;
			grid5491.RowHeadersVisible = false;
			grid5491.AllowUserToAddRows = false;
			grid5491.ScrollBars = ScrollBars.Vertical;
			grid5491.SelectionMode = DataGridViewSelectionMode.CellSelect;
			grid5491.DefaultCellStyle = new DataGridViewCellStyle
			{
				WrapMode = DataGridViewTriState.False
			};
			grid5491.CellValueChanged += _grid_CellValueChanged;
			grid5491.ExtensionFormulas = new Dictionary<ExtFormulaName, Func<string, DataType, string>>
			{
				[ExtFormulaName.DanhSach] = DanhSach,
				[ExtFormulaName.HoSo] = ProfileFormulas[ExtFormulaName.HoSo],
				[ExtFormulaName.DanhSachTongCong] = DanhSachTongCong,
				[ExtFormulaName.DanhSachNoi] = DanhSachNoi
			};
			grid5491.EditingControlShowing += _grid_EditingControlShowing;
			DataGridViewTextBoxColumn dataGridViewTextBoxColumn = new DataGridViewTextBoxColumn
			{
				HeaderText = "Tên dữ liệu",
				Name = "_col_Name",
				Width = 186,
				SortMode = DataGridViewColumnSortMode.NotSortable,
				ReadOnly = true
			};
			dataGridViewTextBoxColumn.DefaultCellStyle.BackColor = Color.FromArgb(224, 224, 224);
			DataGridViewCellStyle dataGridViewCellStyle = new DataGridViewCellStyle();
			dataGridViewCellStyle.WrapMode = DataGridViewTriState.True;
			DataGridViewTextBoxColumn dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn
			{
				HeaderText = "Dữ liệu",
				Name = "_col_Value",
				SortMode = DataGridViewColumnSortMode.NotSortable,
				AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
				DefaultCellStyle = dataGridViewCellStyle,
				Resizable = DataGridViewTriState.True
			};
			DataGridViewTextBoxColumn dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn
			{
				HeaderText = "Công thức",
				Name = "_col_Formular",
				Width = 8,
				Visible = false
			};
			DataGridViewTextBoxColumn dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn
			{
				HeaderText = "Data Type",
				Name = "_col_DataType",
				Width = 10,
				Visible = false
			};
			DataGridViewTextBoxColumn dataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn
			{
				HeaderText = "Tự động sửa văn bản",
				Name = "_col_AutoFormular",
				Width = 8,
				Visible = false
			};
			dataGridViewTextBoxColumn4.SortMode = DataGridViewColumnSortMode.NotSortable;
            grid5491.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            grid5491.AllowUserToResizeRows = true;
			grid5491.Columns.AddRange(dataGridViewTextBoxColumn, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn4, dataGridViewTextBoxColumn3, dataGridViewTextBoxColumn5);
			grid5491.CellEndEdit += DataGridView_CellEndEdit;
			grid5491.Rows.Clear();
			Font font = grid5491.RowsDefaultCellStyle.Font;
			Font font2 = new Font(font.FontFamily, FormCore.AppSetting.ProfileFontSize, font.Unit);
			grid5491.RowsDefaultCellStyle.Font = font2;
			grid5491.Font = font2;
			foreach (ProfileTemplateTableRowModel property in _assetTable.Properties)
			{
				DataGridViewRow row = grid5491.AddFormulaRow(property.Key, new FormulaAttributeRow
				{
					AutoFormula = property.AutoFormula,
					Formula = property.Formula,
					DataType = property.DataType,
					RowType = GridRowType.Client
				});
				row.Tag = property;
				row.Visible = !property.IsHideRow;
				row.Cells[dataGridViewTextBoxColumn.Index].Value = property.Key;
				row.Cells[dataGridViewTextBoxColumn4.Index].Value = (int)property.DataType;
				row.Cells[dataGridViewTextBoxColumn3.Index].Value = property.Formula;
				row.Cells[dataGridViewTextBoxColumn5.Index].Value = property.AutoFormula;
				ColorHelper.TryApply(property.Color, delegate(Color color)
				{
					row.DefaultCellStyle.BackColor = color;
				});
				ColorHelper.TryApply(property.FontColor, delegate(Color color)
				{
					row.DefaultCellStyle.ForeColor = color;
				});
				if (!attributeLoaded)
				{
					property.RowIndex = row.Index;
					attributeRows.Add(new AttributeReferenceRowModel
					{
						Id = property.AttributeId,
						AttrReference = property.AttrReference,
						RowIndex = row.Index,
						RowType = GridRowType.Client
					});
				}
			}
			attributeLoaded = true;
			panel.Controls.Add(checkBox);
			panel.Controls.Add(checkBox2);
			// «Chọn» tự nới theo chữ (và theo DPI) nên có thể tràn sang chỗ «Chọn tất cả», che mất công tắc: luôn đặt «Chọn tất cả» sau mép phải của «Chọn».
			checkBox2.Left = Math.Max(checkBox2.Left, checkBox.Right + Dpi.Scale(8));
			checkBox.SizeChanged += delegate { checkBox2.Left = checkBox.Right + Dpi.Scale(8); };
			checkBox2.BringToFront();
			panel2.Controls.Add(grid5491);
			tabPage.Controls.Add(panel2);
			tabPage.Controls.Add(panel);
			_tabControl.TabPages.Add(tabPage);
        }
		_tabControl.Refresh();
    }

	private void LoadInitData()
	{
		bool[] tasks = new bool[_tabControl.TabCount];
		for (int num = _tabControl.TabCount - 1; num >= 0; num--)
		{
			int tempIndex = num;
			TabPage tabPage = _tabControl.TabPages[tempIndex];
            Grid5491 _grid = (Grid5491)tabPage.Controls["mainPanel"].Controls["dataGridView"];
			if (_grid.Tag == null)
			{
				tasks[tempIndex] = true;
			}
			else
			{
				ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(null, null);
				loading.DoWork += delegate
				{
					_grid.Invoke((MethodInvoker)delegate
					{
						ProfileClientAssetModel profileClientAssetModel = _grid.Tag as ProfileClientAssetModel;
						foreach (ProfileTemplateTableRowModel attr in _assetTable.Properties)
						{
							int rowIndex = _grid.GetRowIndex(attr.Key);
							if (rowIndex >= 0)
							{
								string text = profileClientAssetModel.Properties.FirstOrDefault((ProfileClientAssetPropertyModel m) => m.ClientAssetAttributeId == attr.ClientAssetAttributeId)?.Value;
								GridRowType rowType = GridRowType.Client;
								InfoGeneralModel infoGeneralModel = _generalInfo.FirstOrDefault((InfoGeneralModel m) => m.Key == attr.Key);
                                //if (attr.Formula.IsNullOrWhiteSpace() && infoGeneralModel != null && text == null)
                                if (Models.Extensions.StringExtension.IsNullOrWhiteSpace(attr.Formula) && infoGeneralModel != null && text == null)
                                {
									text = infoGeneralModel.Value;
									if (attr.Formula.IsNotNullAndWhiteSpace())
									{
										if (!attr.IsContainAllFormula.HasValue)
										{
											attr.IsContainAllFormula = FormulaHelper.IsContainAllFormula(attr.Formula);
										}
										if (!attr.IsContainAllFormula.Value)
										{
											string formula = attr.Formula;
											if (formula != null && !formula.Contains('|'))
											{
												text = attr.Formula;
											}
										}
									}
								}
                                //if (infoGeneralModel != null && attr.Formula.IsNullOrEmpty())
                                if (infoGeneralModel != null && Sunny.UI.StringEx.IsNullOrEmpty(attr.Formula))
                                {
									_grid.CreateComboboxCell(rowIndex, infoGeneralModel.ExecutedValues);
									if (infoGeneralModel.ExecutedValues.Length > 1 && !infoGeneralModel.ExecutedValues.Contains(text))
									{
										text = infoGeneralModel.Value;
									}
								}
								_grid.ShowEditorCellNew(rowIndex, text, attr.Formula, attr.AutoFormula, attr.DataType, rowType);
							}
						}
						_grid.ExcuteMethods(null);
						_grid.Tag = null;
						tasks[tempIndex] = true;
					});
				};
				loading.RunWorkerAsync();
			}
		}
		ILoading loading2 = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(null, null);
		loading2.DoWork += delegate
		{
			while (tasks.Any((bool q) => !q))
			{
				Thread.Sleep(100);
			}
		};
		loading2.RunWorkerCompleted += delegate
		{
			RefreshGridData(null);
		};
		loading2.RunWorkerAsync();
	}

	private void _grid_CellValueChanged(object sender, DataGridViewCellEventArgs e)
	{
		Grid5491 grid5491 = (Grid5491)sender;
		if (e.ColumnIndex == 1 && e.RowIndex >= 0)
		{
			_ = grid5491.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;
		}
	}

	private void _duplicateMenu_Click(object sender, EventArgs e)
	{
		int num = _tabControl.TabPages.Count + 1;
		TabPage selectedTab = _tabControl.SelectedTab;
		List<ProfileClientAssetPropertyModel> list = new List<ProfileClientAssetPropertyModel>();
		Grid5491 grid5491 = (Grid5491)selectedTab.Controls["mainPanel"].Controls["dataGridView"];
		grid5491.EndEdit(DataGridViewDataErrorContexts.Commit);
		foreach (DataGridViewRow item in (IEnumerable)grid5491.Rows)
		{
			ProfileTemplateTableRowModel profileTemplateTableRowModel = (ProfileTemplateTableRowModel)item.Tag;
			if (profileTemplateTableRowModel != null && profileTemplateTableRowModel.DataType != DataType.Note)
			{
				object value = item.Cells["_col_Value"].Value;
				list.Add(new ProfileClientAssetPropertyModel
				{
					ClientAssetAttributeId = profileTemplateTableRowModel.ClientAssetAttributeId,
					Key = (item.Cells["_col_Name"].Value as string),
					Value = ((value == null) ? string.Empty : value.ToString())
				});
			}
		}
		ProfileClientAssetModel profileClientAssetModel = new ProfileClientAssetModel(_currentAssetCategory.CategoryId)
		{
			IsSelected = true,
			Properties = list
		};
		string empty = string.Empty;
		empty = ((!selectedTab.Text.Contains(_assetTable.Title)) ? (Text + " (copy)") : (_assetTable.Title + " " + num));
		profileClientAssetModel.Title = empty;
		CreateClientAssetTab(new List<ProfileClientAssetModel> { profileClientAssetModel });
		LoadInitData();
		RefreshGridData(grid5491);
		this.ShowSuccessTip(Res_Messages.UpdateSuccess);
        _tabControl.SelectedIndex = _tabControl.TabCount - 1;
	}

	private void apcbtnLoadExcel_Click(object sender, EventArgs e)
	{
		openFileLoadExcel.ShowDialog();
	}

	private void openFileLoadExcel_FileOk(object sender, CancelEventArgs e)
	{
		List<string> columns = null;
		List<string> second_row = null;
		ResponseModel response = new ResponseModel();
		response.Status = Status.Fail;
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(this, pnMain);
		loading.DoWork += delegate
		{
			ResponseModel<string[][]> responseModel = ExcelHelper.Read(openFileLoadExcel.FileName, 1, thousandFormat: false, keepRawText: true);
			if (responseModel.Status != Status.Success)
			{
				response.Message = responseModel.Message;
			}
			else if (responseModel.Data.Length < 2)
			{
				response.Message = "Không có nội dung!";
			}
			else
			{
				columns = responseModel.Data[0].ToList();
				second_row = responseModel.Data[1].ToList();
				response.Status = Status.Success;
			}
		};
		loading.RunWorkerCompleted += delegate(object s2, RunWorkerCompletedEventArgs e2)
		{
			if (e2.Error != null)
			{
				response.Status = Status.Fail;
				response.Message = e2.Error.Message;
			}
			if (!response.IsSuccess)
			{
				//ShowMessage();
                this.ShowWarningDialog(Res_Warning.ConfirmTitle, response.Message, UIStyle.Orange, true, 3000);
            }
			else
			{
				Grid5491 grid5491 = (Grid5491)_tabControl.SelectedTab.Controls["mainPanel"].Controls["dataGridView"];
				bool flag = false;
				foreach (DataGridViewRow item in (IEnumerable)grid5491.Rows)
				{
					string key = item.Cells["_col_Name"].Value.ToString();
					string text = columns.Where((string q) => q.ToLower() == key.ToLower()).FirstOrDefault();
					if (!string.IsNullOrEmpty(text))
					{
						item.Cells["_col_Value"].Value = second_row[columns.IndexOf(text)];
						flag = true;
					}
				}
				if (flag)
				{
					grid5491.ExcuteMethods(null);
				}
			}
		};
		loading.RunWorkerAsync();
	}

	private void menuChangeName_Click(object sender, EventArgs e)
	{
		TabPage selectedTab = _tabControl.SelectedTab;
		gd_Hoso_Danhsach_Rename obj = new gd_Hoso_Danhsach_Rename();
		obj.Init(selectedTab.Text);
		obj.ShowDialog();
		if (!string.IsNullOrWhiteSpace(gd_Hoso_Danhsach_Rename.NewName))
		{
			selectedTab.Text = gd_Hoso_Danhsach_Rename.NewName;
		}
	}

	private void menuGoToLeft_Click(object sender, EventArgs e)
	{
		TabPage selectedTab = _tabControl.SelectedTab;
		int num = _tabControl.TabPages.IndexOf(selectedTab);
		int num2 = num - 1;
		if (num2 >= 0 && num2 < _tabControl.TabPages.Count)
		{
			TabPage value = _tabControl.TabPages[num2];
			_tabControl.TabPages[num2] = selectedTab;
			_tabControl.TabPages[num] = value;
			_tabControl.SelectedTab = selectedTab;
			_tabControl.Refresh();
		}
	}

	private void menuGoToRight_Click(object sender, EventArgs e)
	{
		TabPage selectedTab = _tabControl.SelectedTab;
		int num = _tabControl.TabPages.IndexOf(selectedTab);
		int num2 = num + 1;
		if (num2 >= 0 && num2 < _tabControl.TabPages.Count)
		{
			TabPage value = _tabControl.TabPages[num2];
			_tabControl.TabPages[num2] = selectedTab;
			_tabControl.TabPages[num] = value;
			_tabControl.SelectedTab = selectedTab;
			_tabControl.Refresh();
		}
	}

	private void menuCopyFromAnother_Click(object sender, EventArgs e)
	{
		new gd_Hoso_Danhsach_Copy(_currentAssetCategory.CategoryId, _templateId).ShowDialog();
		List<ProfileClientAssetSearchModel> checkData = gd_Hoso_Danhsach_Copy.CheckData;
		if (checkData.Count > 0)
		{
			List<Guid> assetIds = checkData.Select((ProfileClientAssetSearchModel q) => q.AssetId).ToList();
			List<ProfileClientAssetModel> list = _profileService.GetAsset(FormCore.User, assetIds).AssetCategories.SelectMany((ProfileClientAssetCategoryModel q) => q.ClientAssets).ToList();
			list.ForEach(delegate(ProfileClientAssetModel q)
			{
				q.AssetId = Guid.Empty;
			});
			CreateClientAssetTab(list);
			LoadInitData();
			_tabControl.SelectedIndex = _tabControl.TabCount - 1;
		}
	}

	private void f_profile_asset_FormClosing(object sender, FormClosingEventArgs e)
	{
		if (!closingChecked && _clientInfo.ClientId.GetValueOrDefault(Guid.Empty) == Guid.Empty)
		{
			closingChecked = true;
			_btSave_Click(null, null);
		}
	}

	private void btnClipboard_Click(object sender, EventArgs e)
	{
		if (ClipboardConfigs == null)
		{
			//ShowMessage(ProfileRes.ClipboardNotConfig);
			this.ShowWarningTip(ProfileRes.ClipboardNotConfig, 5000);
            return;
		}
		List<ClipboardConfigModel> source = ClipboardConfigs.Where((ClipboardConfigModel q) => q.GroupCode == ClipboardGroup).ToList();
		string text = Clipboard.GetText();
		if (string.IsNullOrEmpty(text))
		{
			//ShowMessage(ProfileRes.ClipboardEmpty);
            this.ShowWarningTip(ProfileRes.ClipboardEmpty, 5000);
            return;
		}
		string[] array = text.Split('\n');
		if (array.Length < 2 || string.IsNullOrEmpty(array[0]) || string.IsNullOrEmpty(array[1]))
		{
			return;
		}
		string[] array2 = array[0].Split('\t');
		string[] array3 = array[1].Split('\t');
		List<KeyValuePair<string, string>> list = new List<KeyValuePair<string, string>>();
		for (int i = 0; i < array2.Length; i++)
		{
			string outSiteKey = array2[i].ToLower().Replace("\r", "");
			List<ClipboardConfigModel> list2 = source.Where((ClipboardConfigModel q) => q.OutSiteCode.ToLower() == outSiteKey).ToList();
			if (list2 == null || list2.Count <= 0 || array3.Length < i + 1)
			{
				continue;
			}
			foreach (ClipboardConfigModel item in list2)
			{
				string text2 = array3[i].Replace("\r", "");
				if (!string.IsNullOrWhiteSpace(text2))
				{
					list.Add(new KeyValuePair<string, string>(item.InsiteCode.ToLower(), text2.Trim()));
				}
			}
		}
		TabPage selectedTab = _tabControl.SelectedTab;
		if (selectedTab == null)
		{
			return;
		}
		Grid5491 grid5491 = (Grid5491)selectedTab.Controls["mainPanel"].Controls["dataGridView"];
		grid5491.EndEdit(DataGridViewDataErrorContexts.Commit);
		bool flag = false;
		foreach (KeyValuePair<string, string> item2 in list)
		{
			int rowIndex = grid5491.GetRowIndex(item2.Key);
			if (rowIndex >= 0)
			{
				grid5491.Rows[rowIndex].Cells["_col_Value"].Value = item2.Value;
				flag = true;
			}
		}
		if (flag)
		{
			grid5491.ExcuteMethods(null);
		}
	}

	private void btnScanQR_Click(object sender, EventArgs e)
	{
		GD_Tienich_QRCodeScanMini f_Utility_QRCodeScanMini = MauBieuIoc.Kernel.Get<GD_Tienich_QRCodeScanMini>(new IParameter[0]);
		f_Utility_QRCodeScanMini.Init(QRCodeConfigs);
		f_Utility_QRCodeScanMini.ConfirmFunc = delegate(Dictionary<int, Dictionary<string, string>> qrData)
		{
			TabPage selectedTab = _tabControl.SelectedTab;
			if (selectedTab != null)
			{
				Grid5491 grid5491 = (Grid5491)selectedTab.Controls["mainPanel"].Controls["dataGridView"];
				grid5491.EndEdit(DataGridViewDataErrorContexts.Commit);
				bool flag = false;
				foreach (int item in qrData.Keys.ToList())
				{
					foreach (KeyValuePair<string, string> item2 in qrData[item])
					{
						int rowIndex = grid5491.GetRowIndex(item2.Key);
						if (rowIndex >= 0)
						{
							grid5491.Rows[rowIndex].Cells["_col_Value"].Value = item2.Value;
							flag = true;
						}
					}
				}
				if (flag)
				{
					grid5491.ExcuteMethods(null);
				}
			}
		};
		f_Utility_QRCodeScanMini.ShowDialog();
	}

	private void btnQueryUpdateAsset_Click(object sender, EventArgs e)
	{
		TabPage selectedTab = _tabControl.SelectedTab;
		if (selectedTab == null)
		{
			return;
		}
		Grid5491 grid5491 = (Grid5491)selectedTab.Controls["mainPanel"].Controls["dataGridView"];
		grid5491.EndEdit(DataGridViewDataErrorContexts.Commit);
		List<ClientAttributeValueListItemModel> source = new List<ClientAttributeValueListItemModel>();
		if (_clientInfo.ClientId.GetValueOrDefault() != Guid.Empty)
		{
			source = _clientService.GetAttributeClient(FormCore.User, _clientInfo.ClientId.Value);
		}
		bool flag = false;
		foreach (DataGridViewRow item in (IEnumerable)grid5491.Rows)
		{
			if (!(item.Tag is ProfileTemplateTableRowModel { DataType: not DataType.Note }))
			{
				continue;
			}
			string propName = item.Cells["_col_Name"].Value.ToString();
			if (!string.IsNullOrWhiteSpace(propName))
			{
				ClientAttributeValueListItemModel clientAttributeValueListItemModel = source.Where((ClientAttributeValueListItemModel q) => q.Title.ToLower() == propName.ToLower()).FirstOrDefault();
				if (clientAttributeValueListItemModel != null)
				{
					item.Cells["_col_Value"].Value = clientAttributeValueListItemModel.Value;
					flag = true;
				}
				ProfileClientPropertyModel profileClientPropertyModel = _clientInfo.Properties.Where((ProfileClientPropertyModel q) => q.Key.ToLower() == propName.ToLower()).FirstOrDefault();
				if (profileClientPropertyModel != null)
				{
					item.Cells["_col_Value"].Value = profileClientPropertyModel.Value;
					flag = true;
				}
			}
		}
		if (flag)
		{
			grid5491.ExcuteMethods(null);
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.Hoso.gd_Hoso_Danhsach));
        this._tabControl = new System.Windows.Forms.TabControl();
        //this._tabControl = new Sunny.UI.UITabControl();
        //this._rightClickTabMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
        this._rightClickTabMenu = new Sunny.UI.UIContextMenuStrip();
        this._duplicateMenu = new System.Windows.Forms.ToolStripMenuItem();
		this.menuCopyFromAnother = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
		this.menuGoToLeft = new System.Windows.Forms.ToolStripMenuItem();
		this.menuGoToRight = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
		this.menuChangeName = new System.Windows.Forms.ToolStripMenuItem();
		this._tab1 = new System.Windows.Forms.TabPage();
		this._btSave = new Controls.Controls.Button_5491();
        this._btDelTab = new Controls.Controls.Button_5491();
        this._btShowAssetTotalList = new Controls.Controls.Button_5491();
		this._btAddNewTab = new Controls.Controls.Button_5491();
		this.apcbtnLoadExcel = new Controls.Controls.Button_5491();
		this.openFileLoadExcel = new System.Windows.Forms.OpenFileDialog();
		this._label1 = new Controls.Controls.LabelMB();
		this.btnClipboard = new Controls.Controls.Button_5491();
		this.toolTipMain = new System.Windows.Forms.ToolTip(this.components);
		this.btnScanQR = new Controls.Controls.Button_5491();
		this.btnQueryUpdateAsset = new Controls.Controls.Button_5491();
		this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
		this.pnMain = new System.Windows.Forms.Panel();
		this._tabControl.SuspendLayout();
		this._rightClickTabMenu.SuspendLayout();
		this.flowLayoutPanel1.SuspendLayout();
		this.pnMain.SuspendLayout();
		base.SuspendLayout();
		this._tabControl.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._tabControl.ContextMenuStrip = this._rightClickTabMenu;
		this._tabControl.Controls.Add(this._tab1);
		this._tabControl.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._tabControl.Location = new System.Drawing.Point(7, 1);
		//this._tabControl.MenuStyle = Sunny.UI.UIMenuStyle.White;
		this._tabControl.ItemSize = new System.Drawing.Size(150, 30);
		//this._tabControl.TabBackColor = System.Drawing.Color.FromArgb(243, 249, 255);
        this._tabControl.Multiline = true;
		this._tabControl.Name = "_tabControl";
		this._tabControl.SelectedIndex = 0;
		this._tabControl.Size = new System.Drawing.Size(813, 462);
		this._tabControl.TabIndex = 7;
		this._rightClickTabMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[7] { this._duplicateMenu, this.menuCopyFromAnother, this.toolStripSeparator1, this.menuGoToLeft, this.menuGoToRight, this.toolStripSeparator2, this.menuChangeName });
		this._rightClickTabMenu.Name = "rightClickTabMenu";
		this._rightClickTabMenu.Size = new System.Drawing.Size(216, 126);
		this._duplicateMenu.Name = "_duplicateMenu";
		this._duplicateMenu.Image = Icons.ic_content_copy;
		this._duplicateMenu.Size = new System.Drawing.Size(215, 22);
		this._duplicateMenu.Text = "Sao chép tab đang hiển thị";
		this._duplicateMenu.Click += new System.EventHandler(_duplicateMenu_Click);
		this.menuCopyFromAnother.Name = "menuCopyFromAnother";
		this.menuCopyFromAnother.Image = Icons.ic_clipboard;
        this.menuCopyFromAnother.Size = new System.Drawing.Size(215, 22);
		this.menuCopyFromAnother.Text = "Sao chép từ KH khác";
		this.menuCopyFromAnother.Click += new System.EventHandler(menuCopyFromAnother_Click);
		this.toolStripSeparator1.Name = "toolStripSeparator1";
		this.toolStripSeparator1.Size = new System.Drawing.Size(212, 6);
		this.menuGoToLeft.Name = "menuGoToLeft";
		this.menuGoToLeft.Image = Icons.ic_arrow_left;
		this.menuGoToLeft.Size = new System.Drawing.Size(215, 22);
		this.menuGoToLeft.Text = "Chuyển sang trái";
		this.menuGoToLeft.Click += new System.EventHandler(menuGoToLeft_Click);
		this.menuGoToRight.Name = "menuGoToRight";
		this.menuGoToRight.Image = Icons.ic_arrow_right;
		this.menuGoToRight.Size = new System.Drawing.Size(215, 22);
		this.menuGoToRight.Text = "Chuyển sang phải";
		this.menuGoToRight.Click += new System.EventHandler(menuGoToRight_Click);
		this.toolStripSeparator2.Name = "toolStripSeparator2";
		this.toolStripSeparator2.Size = new System.Drawing.Size(212, 6);
		this.menuChangeName.Name = "menuChangeName";
		this.menuChangeName.Image = Icons.ic_edit;
		this.menuChangeName.Size = new System.Drawing.Size(215, 22);
		this.menuChangeName.Text = "Đổi tên";
		this.menuChangeName.Click += new System.EventHandler(menuChangeName_Click);
		this._tab1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._tab1.Location = new System.Drawing.Point(4, 29);
		this._tab1.BackColor = Color.FromArgb(243, 249, 255);
		this._tab1.Margin = new System.Windows.Forms.Padding(0);
		this._tab1.Name = "_tab1";
		this._tab1.Size = new System.Drawing.Size(805, 459);
		this._tab1.TabIndex = 0;
		this._tab1.Text = "Tài sản 1";
		//this._tab1.UseVisualStyleBackColor = true;
		this._btSave.ButtonType = global::Controls.Controls.ButtonType.Done;
        this._btSave.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btSave.Image = (System.Drawing.Image)resources.GetObject("_btSave.Image");
		this._btSave.Location = new System.Drawing.Point(743, 522);
		this._btSave.Name = "_btSave";
		this._btSave.Size = new System.Drawing.Size(77, 32);
		this._btSave.TabIndex = 8;
		this._btSave.Text = "&Xong";
		this._btSave.Click += new System.EventHandler(_btSave_Click);
		this._btDelTab.ButtonType = global::Controls.Controls.ButtonType.Delete;
        this._btDelTab.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this._btDelTab.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btDelTab.Image = (System.Drawing.Image)resources.GetObject("_btDelTab.Image");
		this._btDelTab.Location = new System.Drawing.Point(533, 3);
		this._btDelTab.Name = "_btDelTab";
		this._btDelTab.Size = new System.Drawing.Size(66, 32);
		this._btDelTab.TabIndex = 6;
		this._btDelTab.Text = "&Xóa";
		this.toolTipMain.SetToolTip(this._btDelTab, "Xóa tab đang hiển thị");
		this._btDelTab.Click += new System.EventHandler(_btDelTab_Click);
		this._btShowAssetTotalList.ButtonType = global::Controls.Controls.ButtonType.FromHS;
        this._btShowAssetTotalList.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this._btShowAssetTotalList.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btShowAssetTotalList.Image = (System.Drawing.Image)resources.GetObject("_btShowAssetTotalList.Image");
		this._btShowAssetTotalList.Location = new System.Drawing.Point(415, 3);
		this._btShowAssetTotalList.Name = "_btShowAssetTotalList";
		this._btShowAssetTotalList.Size = new System.Drawing.Size(112, 32);
		this._btShowAssetTotalList.TabIndex = 4;
		this._btShowAssetTotalList.Text = "&Tổng cộng";
		this.toolTipMain.SetToolTip(this._btShowAssetTotalList, "Tổng các giá trị ở các tab");
		this._btShowAssetTotalList.Click += new System.EventHandler(_btShowAssetTotalList_Click);
		this._btAddNewTab.ButtonType = global::Controls.Controls.ButtonType.FromHS;
        this._btAddNewTab.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this._btAddNewTab.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btAddNewTab.Image = (System.Drawing.Image)resources.GetObject("_btAddNewTab.Image");
		this._btAddNewTab.Location = new System.Drawing.Point(3, 3);
		this._btAddNewTab.Name = "_btAddNewTab";
		this._btAddNewTab.Size = new System.Drawing.Size(107, 32);
		this._btAddNewTab.TabIndex = 5;
		this._btAddNewTab.Text = "&Thêm mới";
		this.toolTipMain.SetToolTip(this._btAddNewTab, "Thêm một tab mới");
		this._btAddNewTab.Click += new System.EventHandler(_btAddNewTab_Click);
		this.apcbtnLoadExcel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.apcbtnLoadExcel.ButtonType = global::Controls.Controls.ButtonType.FromHS;
        this.apcbtnLoadExcel.Image = (System.Drawing.Image)resources.GetObject("btnExcel.Image");
        this.apcbtnLoadExcel.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.apcbtnLoadExcel.Location = new System.Drawing.Point(116, 3);
		this.apcbtnLoadExcel.Name = "apcbtnLoadExcel";
		this.apcbtnLoadExcel.Size = new System.Drawing.Size(84, 32);
		this.apcbtnLoadExcel.TabIndex = 16;
		this.apcbtnLoadExcel.Text = "Excel";
		this.toolTipMain.SetToolTip(this.apcbtnLoadExcel, "Lấy dữ liệu từ file excel vào chương trình");
		this.apcbtnLoadExcel.Click += new System.EventHandler(apcbtnLoadExcel_Click);
		this.openFileLoadExcel.Filter = "|*.xlsx";
		this.openFileLoadExcel.FileOk += new System.ComponentModel.CancelEventHandler(openFileLoadExcel_FileOk);
		this._label1.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this._label1.AutoSize = true;
		this._label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._label1.ForeColor = System.Drawing.Color.Red;
		this._label1.Location = new System.Drawing.Point(8, 498);
		this._label1.Name = "_label1";
		this._label1.Size = new System.Drawing.Size(413, 18);
		this._label1.TabIndex = 19;
		this._label1.Text = "Có thể bấm chuột phải để thực hiện thêm các chức năng khác";
		this.btnClipboard.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.btnClipboard.ButtonType = global::Controls.Controls.ButtonType.FromHS;
		this.btnClipboard.Image = (System.Drawing.Image)resources.GetObject("_btClipboard.Image");
        this.btnClipboard.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnClipboard.Location = new System.Drawing.Point(203, 3);
		this.btnClipboard.Margin = new System.Windows.Forms.Padding(0, 1, 1, 3);
		this.btnClipboard.Name = "btnClipboard";
		this.btnClipboard.Size = new System.Drawing.Size(100, 32);
		this.btnClipboard.TabIndex = 20;
		this.btnClipboard.Text = "Clipboard";
		this.toolTipMain.SetToolTip(this.btnClipboard, "Lấy dữ liệu từ clipboard vào chương trình");
		this.btnClipboard.Click += new System.EventHandler(btnClipboard_Click);
		this.btnScanQR.ButtonType = global::Controls.Controls.ButtonType.FromHS;
		this.btnScanQR.Image = (System.Drawing.Image)resources.GetObject("btnQR.Image");
        this.btnScanQR.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnScanQR.Location = new System.Drawing.Point(287, 3);
		this.btnScanQR.Name = "btnScanQR";
		this.btnScanQR.Size = new System.Drawing.Size(100, 32);
		this.btnScanQR.TabIndex = 21;
		this.btnScanQR.Text = "Scan QR";
		this.toolTipMain.SetToolTip(this.btnScanQR, "Lấy dữ liệu từ Scan QR code vào chương trình");
		this.btnScanQR.Click += new System.EventHandler(btnScanQR_Click);
		this.btnQueryUpdateAsset.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.btnQueryUpdateAsset.ButtonType = global::Controls.Controls.ButtonType.FromHS;
		this.btnQueryUpdateAsset.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnQueryUpdateAsset.Image = (System.Drawing.Image)resources.GetObject("btnQueryUpdateAsset.Image");
		this.btnQueryUpdateAsset.Location = new System.Drawing.Point(373, 3);
		this.btnQueryUpdateAsset.Name = "btnQueryUpdateAsset";
		this.btnQueryUpdateAsset.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this.btnQueryUpdateAsset.Size = new System.Drawing.Size(36, 32);
		this.btnQueryUpdateAsset.TabIndex = 22;
		this.toolTipMain.SetToolTip(this.btnQueryUpdateAsset, "Lấy dữ liệu (nếu có) từ thông tin KH vào");
		this.btnQueryUpdateAsset.Click += new System.EventHandler(btnQueryUpdateAsset_Click);
		this.flowLayoutPanel1.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.flowLayoutPanel1.Controls.Add(this._btAddNewTab);
		this.flowLayoutPanel1.Controls.Add(this.apcbtnLoadExcel);
		this.flowLayoutPanel1.Controls.Add(this.btnClipboard);
		this.flowLayoutPanel1.Controls.Add(this.btnScanQR);
		this.flowLayoutPanel1.Controls.Add(this.btnQueryUpdateAsset);
		this.flowLayoutPanel1.Controls.Add(this._btShowAssetTotalList);
		this.flowLayoutPanel1.Controls.Add(this._btDelTab);
		this.flowLayoutPanel1.Location = new System.Drawing.Point(7, 519);
		this.flowLayoutPanel1.Name = "flowLayoutPanel1";
		this.flowLayoutPanel1.Size = new System.Drawing.Size(722, 39);
		this.flowLayoutPanel1.TabIndex = 22;
		this.pnMain.Controls.Add(this._tabControl);
		this.pnMain.Controls.Add(this._label1);
		this.pnMain.Controls.Add(this._btSave);
		this.pnMain.Controls.Add(this.flowLayoutPanel1);
		this.pnMain.Dock = System.Windows.Forms.DockStyle.Fill;
		this.pnMain.Location = new System.Drawing.Point(0, 0);
		this.pnMain.Name = "pnMain";
		this.pnMain.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.pnMain.Size = new System.Drawing.Size(827, 561);
		this.pnMain.TabIndex = 23;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
		base.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
		base.ClientSize = new System.Drawing.Size(827, 561);
		base.Controls.Add(this.pnMain);
		base.Name = "f_profile_asset";
		this.Text = "Danh sách";
		base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(f_profile_asset_FormClosing);
		base.Load += new System.EventHandler(f_profile_asset_Load);
		base.Shown += new System.EventHandler(f_profile_asset_Shown);
		this._tabControl.ResumeLayout(false);
		this._rightClickTabMenu.ResumeLayout(false);
		this.flowLayoutPanel1.ResumeLayout(false);
		this.pnMain.ResumeLayout(false);
		this.pnMain.PerformLayout();
		base.ResumeLayout(false);
	}
}
