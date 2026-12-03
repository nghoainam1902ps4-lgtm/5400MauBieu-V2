using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Ninject;
using Ninject.Parameters;
using Models.Helpers;
using Models.Interfaces.Client;
using Models.Interfaces.Template;
using Models.Models.Client;
using Models.Models.Client.Export;
using Models.ResourceFiles.Client;
using Models.ResourceFiles.Messages;
using Sunny.UI;

namespace GD.KhachHang;

public class GD_KhachHang_Import_DuLieuKH : BaseForm
{
	private IClientService _clientService;

	private IClientImportBusiness _clientImportBusiness;

	private ITemplateAssetService _templateAssetService;

	private IContainer components;

	private UITextBox _txtFilePath;

	private Button_5491 _btSelectFile;

	private Button_5491 _btUpdate;

	private Button_5491 _btClose;

	private Button_5491 _btCheck;

	private Grid5491 _gridGeneral;

    //private TabControl _tabPanel;
    private UITabControlMenu _tabPanel;
    private TabPage _tabGeneralInfo;

	private TabPage _tabAssetCategory;

	private Grid5491 _grid_asset_categories;

	private TabPage _tabAsset;

	private Grid5491 _grid_asset;

	private LabelMB lbStatus;

	private Button_5491 _btStop;

	//private ContextMenuStrip _menuSetting;
    private UIContextMenuStrip _menuSetting;

    private Button_5491 _bt_Setting;

	private ToolStripMenuItem _menuConfig;

	private DataGridViewTextBoxColumn _col_general_import_name;

	private DataGridViewTextBoxColumn _col_general_inapp;

	private DataGridViewTextBoxColumn _col_asset_cate_import;

	private DataGridViewTextBoxColumn _col_asset_cate_inapp;

	private DataGridViewTextBoxColumn _col_asset_import;

	private DataGridViewTextBoxColumn _col_asset_inapp;

	private ToolStripMenuItem _menuDowloadFileExcel;

	private Button_5491 _bt_Help;

	private Label label1;

	private UICheckBox cbIsUpdateClient;

	private string _ClientIdColumnKey => "ID";

	private string _ClientIdColumnText => "[Id Khách hàng]";

	private Color _ClientIdColumnColor => Color.Green;

	public GD_KhachHang_Import_DuLieuKH(IClientService clientService, ITemplateAssetService templateAssetService, IClientImportBusiness clientImportBusiness)
	{
		InitializeComponent();
		_clientService = clientService;
		_clientImportBusiness = clientImportBusiness;
		_templateAssetService = templateAssetService;
	}

	private void F_Client_Import_Load(object sender, EventArgs e)
	{
		_clientImportBusiness.InitForImport(this, FormCore.User);
		_clientImportBusiness.ShowMessage = ((FormCore)this).ShowMessage;
		_clientImportBusiness.ClearRows = delegate
		{
			cbIsUpdateClient.Checked = false;
			cbIsUpdateClient.Enabled = false;
			_gridGeneral.ClearRows();
			_grid_asset.ClearRows();
			_grid_asset_categories.ClearRows();
		};
		_clientImportBusiness.AddAssetRowAction = AddAsset;
		_clientImportBusiness.AddGeneralRowAction = AddGeneralInfo;
		_clientImportBusiness.AddAssetCategoryRowAction = AddAssetCategoryRow;
		_clientImportBusiness.ShowStatus = ShowStatus;
        _gridGeneral.ApplyModernStyle();
        _grid_asset.ApplyModernStyle();
        _grid_asset_categories.ApplyModernStyle();
    }

	private void _btSelectFile_Click(object sender, EventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog
		{
			RestoreDirectory = true,
			Filter = "Excel, client.dom, bk files (*.xlsx;*.dom;*.bk;*.db)|*.xlsx;*.dom;*.bk;*.db",
			InitialDirectory = PathHelper.MapPath("Imports")
		};
		if (openFileDialog.ShowDialog() == DialogResult.OK)
		{
			_txtFilePath.Text = openFileDialog.FileName;
			_clientImportBusiness.ReviewImport(_txtFilePath.Text);
		}
	}

	private void _btCheck_Click(object sender, EventArgs e)
	{
		_clientImportBusiness.ReviewImport(_txtFilePath.Text);
	}

	private void _bt_Setting_Click(object sender, EventArgs e)
	{
		_menuSetting.Show(_bt_Setting, new Point(_bt_Setting.Width, _bt_Setting.Width - _menuSetting.Height));
	}

	private void _menuConfig_Click(object sender, EventArgs e)
	{
		GD_KhachHang_CauHinh_Import f_Client_Import_Config = MauBieuIoc.Kernel.Get<GD_KhachHang_CauHinh_Import>(new IParameter[0]);
		f_Client_Import_Config.Callback = delegate
		{
			List<ClientImportAttributeModel> source = _clientImportBusiness.ChangeImportAttributes(FormCore.User);
			for (int i = 0; i < _gridGeneral.RowCount; i++)
			{
				if (_gridGeneral.Rows[i].Tag is ImportAttributeInfo importAttributeInfo && importAttributeInfo.InAppAttributeId == Guid.Empty)
				{
					string colName = _gridGeneral.Rows[i].Cells[_col_general_import_name.Index].Value as string;
					if (!string.IsNullOrEmpty(colName))
					{
						ClientImportAttributeModel clientImportAttributeModel = source.FirstOrDefault((ClientImportAttributeModel m) => m.ColumnName == colName);
						if (clientImportAttributeModel != null)
						{
							importAttributeInfo.InAppAttributeId = clientImportAttributeModel.Id;
							importAttributeInfo.InAppAttributeName = clientImportAttributeModel.AttributeTitle;
							_gridGeneral.Rows[i].Tag = importAttributeInfo;
							_gridGeneral.Rows[i].Cells[_col_general_inapp.Index].Style.ForeColor = Color.Black;
							_gridGeneral.Rows[i].Cells[_col_general_inapp.Index].Value = clientImportAttributeModel.AttributeTitle;
							_gridGeneral.Rows[i].Cells[_col_general_inapp.Index].ToolTipText = ClientRes.ImportClientClickToChange;
						}
					}
				}
			}
		};
		f_Client_Import_Config.ShowDialog();
	}

	private void _menuDowloadFileExcel_Click(object sender, EventArgs e)
	{
		MauBieuIoc.Kernel.Get<GD_KhachHang_TaiFile_Excel_Mau>(new IParameter[0]).ShowDialog();
	}

	private void _btUpdate_Click(object sender, EventArgs e)
	{
		FileInfo fileInfo = new FileInfo(_txtFilePath.Text);
		if (fileInfo.Exists)
		{
			if (_gridGeneral.Rows.Count == 0)
			{
				//ShowMessage(Res_Messages.NoData);
                this.ShowWarningDialog(Res_Warning.ConfirmTitle, Res_Messages.NoData, UIStyle.Orange, true, 3000);
            }
			else if (ShowConfirm(ClientRes.ImportClientConfirm) == DialogResult.Yes)
			{
				_btStop.Enabled = true;
				_btUpdate.Enabled = false;
				lbStatus.Text = string.Empty;
				_clientImportBusiness.Import(fileInfo.FullName, GetImportMapping(), delegate
				{
					_btStop.Enabled = true;
					_btUpdate.Enabled = false;
				}, delegate(string count)
				{
					lbStatus.Text = "Đã import: " + count + " Khách hàng";
				}, delegate
				{
					_btStop.Enabled = false;
					_btUpdate.Enabled = true;
				});
			}
		}
		else
		{
			//ShowMessage(Res_Messages.NoData);
            this.ShowWarningDialog(Res_Warning.ConfirmTitle, Res_Messages.NoData, UIStyle.Orange, true, 3000);
        }
	}

	private void _gridGeneral_CellClick(object sender, DataGridViewCellEventArgs e)
	{
		if (e.ColumnIndex != _col_general_inapp.Index || e.RowIndex <= -1)
		{
			return;
		}
		DataGridViewCell cell = _gridGeneral.Rows[e.RowIndex].Cells[e.ColumnIndex];
		CellClick(cell, _clientImportBusiness.AppGeneralAttributes, delegate(IImportAttributeModel item)
		{
			if (_gridGeneral.Rows[e.RowIndex].Tag is ImportAttributeInfo importAttributeInfo)
			{
				cell.Value = item.Title;
				importAttributeInfo.InAppAttributeId = item.Id;
				importAttributeInfo.InAppAttributeName = item.Title;
			}
		});
	}

	private void _grid_asset_categories_CellClick(object sender, DataGridViewCellEventArgs e)
	{
		if (e.ColumnIndex != _col_asset_cate_inapp.Index || e.RowIndex <= -1)
		{
			return;
		}
		DataGridViewCell cell = _grid_asset_categories.Rows[e.RowIndex].Cells[e.ColumnIndex];
		CellClick(cell, _clientImportBusiness.AppAssetCategories, delegate(IImportAttributeModel item)
		{
			cell.Value = item.Title;
			if (_grid_asset_categories.Rows[e.RowIndex].Tag is ImportRowAssetCategoryInfo importRowAssetCategoryInfo && !string.IsNullOrEmpty(importRowAssetCategoryInfo.ImportAssetCategoryName))
			{
				importRowAssetCategoryInfo.InAppAssetCategoryId = item.Id;
				importRowAssetCategoryInfo.InAppAssetCategoryName = item.Title;
				new List<int>();
				for (int num = _grid_asset.Rows.Count - 1; num >= 0; num--)
				{
					if (_grid_asset.Rows[num].Tag is ImportRowAssetInfo importRowAssetInfo && importRowAssetInfo.Category.InAppAssetCategoryId == importRowAssetCategoryInfo.InAppAssetCategoryId)
					{
						_grid_asset.Rows.RemoveAt(num);
					}
				}
				if (!item.IsNotImport)
				{
					ImportInAppAssetCategoryListItemModel appAssetCategory = _clientImportBusiness.GetAppAssetCategory(item.Title);
					if (appAssetCategory != null && appAssetCategory.AssetAttributes != null)
					{
						_clientImportBusiness.AddAsset(importRowAssetCategoryInfo, appAssetCategory);
					}
				}
			}
		});
	}

	private void _grid_asset_CellClick(object sender, DataGridViewCellEventArgs e)
	{
		if (e.ColumnIndex != _col_asset_inapp.Index || e.RowIndex <= -1)
		{
			return;
		}
		DataGridViewCell cell = _grid_asset.Rows[e.RowIndex].Cells[_col_asset_inapp.Index];
		ImportRowAssetInfo rowInfo = _grid_asset.Rows[e.RowIndex].Tag as ImportRowAssetInfo;
		if (rowInfo == null)
		{
			return;
		}
		ImportInAppAssetCategoryListItemModel appAssetCategory = _clientImportBusiness.GetAppAssetCategory(rowInfo.Category.InAppAssetCategoryId);
		if (appAssetCategory != null)
		{
			CellClick(cell, appAssetCategory.AssetAttributes, delegate(IImportAttributeModel item)
			{
				cell.Value = item.Title;
				rowInfo.InAppAssetId = item.Id;
				rowInfo.InAppAssetName = item.Title;
			});
		}
	}

	private void _btStop_Click(object sender, EventArgs e)
	{
		_clientImportBusiness.StopImport();
	}

	private void F_Client_Import_FormClosing(object sender, FormClosingEventArgs e)
	{
		_clientImportBusiness.StopImport();
	}

	private void _bt_Help_Click(object sender, EventArgs e)
	{
		MauBieuIoc.Kernel.Get<GD_KhachHang_HuongDan_Import>(new IParameter[0]).Show();
	}

	private void _btClose_Click(object sender, EventArgs e)
	{
		Close();
	}

	private ImportMappingModel GetImportMapping()
	{
		ImportMappingModel importMappingModel = new ImportMappingModel
		{
			IsCheckClientId = cbIsUpdateClient.Checked,
			MappingAssets = new List<ImportMappingAsset>(),
			ClientInfoProperties = new List<ImportMappingAttribute>()
		};
		foreach (DataGridViewRow item in (IEnumerable)_gridGeneral.Rows)
		{
			ImportAttributeInfo rowInfo = item.Tag as ImportAttributeInfo;
			if (rowInfo != null && !importMappingModel.ClientInfoProperties.Exists((ImportMappingAttribute q) => q.Name == rowInfo.ImportColumnName))
			{
				importMappingModel.ClientInfoProperties.Add(new ImportMappingAttribute
				{
					Name = rowInfo.ImportColumnName,
					Id = rowInfo.InAppAttributeId,
					DataType = rowInfo.DataType
				});
			}
		}
		foreach (DataGridViewRow item2 in (IEnumerable)_grid_asset_categories.Rows)
		{
			ImportRowAssetCategoryInfo rowInfo2 = item2.Tag as ImportRowAssetCategoryInfo;
			if (rowInfo2 == null || importMappingModel.MappingAssets.Any((ImportMappingAsset m) => m.ImportAssetCategoryName == rowInfo2.ImportAssetCategoryName))
			{
				continue;
			}
			ImportMappingAsset importMappingAsset = new ImportMappingAsset
			{
				AssetAttributes = new List<ImportMappingAttribute>(),
				InAppAssetCategoryId = rowInfo2.InAppAssetCategoryId,
				ImportAssetCategoryCode = rowInfo2.ImportAssetCategoryCode,
				ImportAssetCategoryName = rowInfo2.ImportAssetCategoryName
			};
			foreach (DataGridViewRow item3 in (IEnumerable)_grid_asset.Rows)
			{
				ImportRowAssetInfo rowAssetInfo = item3.Tag as ImportRowAssetInfo;
				if (rowAssetInfo != null && rowAssetInfo.Category != null && rowAssetInfo.Category.InAppAssetCategoryId == rowInfo2.InAppAssetCategoryId && !importMappingAsset.AssetAttributes.Exists((ImportMappingAttribute q) => q.Name == rowAssetInfo.ImportAssetName))
				{
					importMappingAsset.AssetAttributes.Add(new ImportMappingAttribute
					{
						Name = rowAssetInfo.ImportAssetName,
						Id = rowAssetInfo.InAppAssetId,
						DataType = rowAssetInfo.InAppAssetDataType
					});
				}
			}
			importMappingModel.MappingAssets.Add(importMappingAsset);
		}
		return importMappingModel;
	}

	private void CellClick<T>(DataGridViewCell cell, IEnumerable<T> items, Action<IImportAttributeModel> selectedHandler) where T : IImportAttributeModel
	{
		string cellValue = cell.Value as string;
		if (cell.Style.ForeColor == _ClientIdColumnColor && cellValue == _ClientIdColumnText)
		{
			return;
		}
		GD_KhachHang_ThayDoiTenDuLieu_Import f_Client_Import_ChangeAttribute = MauBieuIoc.Kernel.Get<GD_KhachHang_ThayDoiTenDuLieu_Import>(new IParameter[0]);
		f_Client_Import_ChangeAttribute.Init(items.Where((T m) => !m.IsSelected || m.IsNotImport), "Title", cellValue);
		f_Client_Import_ChangeAttribute.SelectItemEventHandler = delegate(object item)
		{
			if (!string.IsNullOrEmpty(cellValue))
			{
				T val = items.FirstOrDefault((T m) => m.Title.Equals(cellValue, StringComparison.OrdinalIgnoreCase));
				if (val != null)
				{
					val.IsSelected = false;
				}
			}
			IImportAttributeModel importAttributeModel = (IImportAttributeModel)item;
			if (importAttributeModel != null)
			{
				importAttributeModel.IsSelected = true;
				if (importAttributeModel.IsNotImport)
				{
					cell.Style.ForeColor = Color.Red;
				}
				else
				{
					cell.Style.ForeColor = Color.Black;
				}
				selectedHandler?.Invoke(importAttributeModel);
			}
		};
		f_Client_Import_ChangeAttribute.Owner = this;
		f_Client_Import_ChangeAttribute.ShowDialog();
	}

	private void AddGeneralInfo(ImportAttributeInfo rowInfo)
	{
		DataGridViewRow dataGridViewRow = _gridGeneral.AddRow(rowInfo);
		dataGridViewRow.Cells[_col_general_import_name.Index].Value = rowInfo.ImportColumnName;
		dataGridViewRow.Cells[_col_general_inapp.Index].Value = rowInfo.InAppAttributeName;
		dataGridViewRow.Cells[_col_general_inapp.Index].ToolTipText = ClientRes.ImportClientClickToChange;
		if (rowInfo.InAppAttributeId == Guid.Empty)
		{
			if (rowInfo.InAppAttributeName == _ClientIdColumnText)
			{
				cbIsUpdateClient.Enabled = true;
				dataGridViewRow.Cells[_col_general_inapp.Index].Style.ForeColor = _ClientIdColumnColor;
				dataGridViewRow.Cells[_col_general_inapp.Index].ToolTipText = "Là Id của Khách hàng, dùng để cập nhật lại thông tin của Khách hàng đã có trong ứng dụng (không thể đổi)";
			}
			else
			{
				dataGridViewRow.Cells[_col_general_inapp.Index].Style.ForeColor = Color.Red;
			}
		}
	}

	private void AddAssetCategoryRow(ImportRowAssetCategoryInfo rowCateInfo)
	{
		DataGridViewRow dataGridViewRow = _grid_asset_categories.Rows[_grid_asset_categories.Rows.Add()];
		dataGridViewRow.Tag = rowCateInfo;
		dataGridViewRow.Cells[_col_asset_cate_import.Index].Value = rowCateInfo.ImportAssetCategoryName;
		dataGridViewRow.Cells[_col_asset_cate_inapp.Index].ToolTipText = ClientRes.ImportClientClickToChange;
		dataGridViewRow.Cells[_col_asset_cate_inapp.Index].Value = rowCateInfo.InAppAssetCategoryName;
		if (rowCateInfo.InAppAssetCategoryId == Guid.Empty)
		{
			dataGridViewRow.Cells[_col_asset_cate_inapp.Index].Style.ForeColor = Color.Red;
		}
	}

	private void AddAsset(ImportRowAssetInfo rowAssetInfo)
	{
		DataGridViewRow dataGridViewRow = _grid_asset.Rows[_grid_asset.Rows.Add()];
		dataGridViewRow.Tag = rowAssetInfo;
		dataGridViewRow.Cells[_col_asset_inapp.Index].Value = rowAssetInfo.InAppAssetName;
		dataGridViewRow.Cells[_col_asset_import.Index].Value = rowAssetInfo.ImportAssetName;
		dataGridViewRow.Cells[_col_asset_inapp.Index].ToolTipText = ClientRes.ImportClientClickToChange;
		if (rowAssetInfo.InAppAssetId == Guid.Empty)
		{
			dataGridViewRow.Cells[_col_asset_inapp.Index].Style.ForeColor = Color.Red;
		}
	}

	private void ShowStatus(string txt)
	{
		lbStatus.Text = txt;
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
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.KhachHang.GD_KhachHang_Import_DuLieuKH));
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle13 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle14 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle15 = new System.Windows.Forms.DataGridViewCellStyle();
            //this._menuSetting = new System.Windows.Forms.ContextMenuStrip(this.components);
            this._menuSetting = new Sunny.UI.UIContextMenuStrip();
            this._menuConfig = new System.Windows.Forms.ToolStripMenuItem();
            this._menuDowloadFileExcel = new System.Windows.Forms.ToolStripMenuItem();
            this._btClose = new Controls.Controls.Button_5491();
            this._bt_Setting = new Controls.Controls.Button_5491();
            this._tabPanel = new Sunny.UI.UITabControlMenu();
            this._tabGeneralInfo = new System.Windows.Forms.TabPage();
            this._gridGeneral = new Controls.Controls.Grid5491();
            this._col_general_import_name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._col_general_inapp = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._tabAssetCategory = new System.Windows.Forms.TabPage();
            this._grid_asset_categories = new Controls.Controls.Grid5491();
            this._col_asset_cate_import = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._col_asset_cate_inapp = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._tabAsset = new System.Windows.Forms.TabPage();
            this._grid_asset = new Controls.Controls.Grid5491();
            this._col_asset_import = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._col_asset_inapp = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._btCheck = new Controls.Controls.Button_5491();
            this._btStop = new Controls.Controls.Button_5491();
            this._btUpdate = new Controls.Controls.Button_5491();
            this._btSelectFile = new Controls.Controls.Button_5491();
            this.lbStatus = new Controls.Controls.LabelMB();
            this._txtFilePath = new Sunny.UI.UITextBox();
            this._bt_Help = new Controls.Controls.Button_5491();
            this.label1 = new System.Windows.Forms.Label();
            this.cbIsUpdateClient = new Sunny.UI.UICheckBox();
            this._menuSetting.SuspendLayout();
            this._tabPanel.SuspendLayout();
            this._tabGeneralInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._gridGeneral)).BeginInit();
            this._tabAssetCategory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._grid_asset_categories)).BeginInit();
            this._tabAsset.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._grid_asset)).BeginInit();
            this.SuspendLayout();
            // 
            // _menuSetting
            // 
            this._menuSetting.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
        
        this._menuSetting.ImageScalingSize = new System.Drawing.Size(24, 24);
            this._menuSetting.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this._menuConfig,
            this._menuDowloadFileExcel});
            this._menuSetting.Name = "_menuSetting";
            this._menuSetting.Size = new System.Drawing.Size(383, 76);
            // 
            // _menuConfig
            // 
            this._menuConfig.Name = "_menuConfig";
            this._menuConfig.Image = (System.Drawing.Image)resources.GetObject("_bt_Setting.Image");
            this._menuConfig.Size = new System.Drawing.Size(382, 36);
            this._menuConfig.Text = "Cấu hình import khách hàng";
            this._menuConfig.Click += new System.EventHandler(this._menuConfig_Click);
            // 
            // _menuDowloadFileExcel
            // 
            this._menuDowloadFileExcel.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this._menuDowloadFileExcel.Image = (System.Drawing.Image)resources.GetObject("_menuDowloadFileExcel.Image");
            this._menuDowloadFileExcel.Name = "_menuDowloadFileExcel";
            this._menuDowloadFileExcel.Size = new System.Drawing.Size(382, 36);
            this._menuDowloadFileExcel.Text = "Tải file excel mẫu";
            this._menuDowloadFileExcel.Click += new System.EventHandler(this._menuDowloadFileExcel_Click);
            // 
            // _btClose
            // 
            this._btClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this._btClose.ButtonType = global::Controls.Controls.ButtonType.Close;
            this._btClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this._btClose.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this._btClose.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this._btClose.FillHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(115)))), ((int)(((byte)(115)))));
            this._btClose.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this._btClose.FillSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this._btClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._btClose.LightColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(243)))), ((int)(((byte)(243)))));
            this._btClose.Location = new System.Drawing.Point(763, 531);
            this._btClose.MinimumSize = new System.Drawing.Size(1, 1);
            this._btClose.Name = "_btClose";
            this._btClose.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this._btClose.Radius = 10;
            this._btClose.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this._btClose.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(115)))), ((int)(((byte)(115)))));
            this._btClose.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this._btClose.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this._btClose.Size = new System.Drawing.Size(82, 32);
            this._btClose.Style = Sunny.UI.UIStyle.Custom;
            this._btClose.Symbol = 361453;
            this._btClose.TabIndex = 3;
            this._btClose.Text = "Đón&g";
            this._btClose.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this._btClose.Click += new System.EventHandler(this._btClose_Click);
            // 
            // _bt_Setting
            // 

            this._bt_Setting.ButtonType = global::Controls.Controls.ButtonType.Setting;
            //this._bt_Setting.Image = (System.Drawing.Image)resources.GetObject("_bt_Setting.Image");
            this._bt_Setting.Cursor = System.Windows.Forms.Cursors.Hand;
            this._bt_Setting.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._bt_Setting.Location = new System.Drawing.Point(12, 35);
            this._bt_Setting.MinimumSize = new System.Drawing.Size(1, 1);
            this._bt_Setting.Name = "_bt_Setting";
            this._bt_Setting.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
        //this._bt_Setting.SymbolColor = Color.White;
            this._bt_Setting.Size = new System.Drawing.Size(32, 28);
            

            
            this._bt_Setting.TabIndex = 17;

            this._bt_Setting.Click += new System.EventHandler(this._bt_Setting_Click);
            // 
            // _tabPanel
            // 
            this._tabPanel.Alignment = System.Windows.Forms.TabAlignment.Left;
            this._tabPanel.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this._tabPanel.Controls.Add(this._tabGeneralInfo);
            this._tabPanel.Controls.Add(this._tabAssetCategory);
            this._tabPanel.Controls.Add(this._tabAsset);
            this._tabPanel.DrawMode = System.Windows.Forms.TabDrawMode.OwnerDrawFixed;
            this._tabPanel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
        this._tabPanel.TabBackColor = Color.FromArgb(243, 249, 255);
        this._tabPanel.TabSelectedColor = Color.FromArgb(80, 160, 255);
        this._tabPanel.Location = new System.Drawing.Point(12, 96);
        this._tabPanel.TabSelectedForeColor = Color.FromArgb(51, 153, 51);
        this._tabPanel.TabSelectedHighColor = Color.FromArgb(51, 153, 51);
        this._tabPanel.Multiline = true;
            this._tabPanel.Name = "_tabPanel";
            this._tabPanel.SelectedIndex = 0;
            this._tabPanel.Size = new System.Drawing.Size(834, 390);
            this._tabPanel.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this._tabPanel.TabIndex = 14;
            // 
            // _tabGeneralInfo
            // 
            this._tabGeneralInfo.Controls.Add(this._gridGeneral);
            this._tabGeneralInfo.Location = new System.Drawing.Point(201, 0);
            this._tabGeneralInfo.Name = "_tabGeneralInfo";
            this._tabGeneralInfo.Size = new System.Drawing.Size(633, 390);
            this._tabGeneralInfo.TabIndex = 0;
            this._tabGeneralInfo.Text = "Thông tin chung";
            this._tabGeneralInfo.UseVisualStyleBackColor = true;
            // 
            // _gridGeneral
            // 
            this._gridGeneral.AllowUserToAddRows = false;
            this._gridGeneral.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(235, 243, 255);
            this._gridGeneral.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this._gridGeneral.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this._gridGeneral.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this._gridGeneral.BackgroundColor = System.Drawing.Color.White;
            this._gridGeneral.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(235, 243, 255);
        dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this._gridGeneral.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this._gridGeneral.ColumnHeadersHeight = 32;
            this._gridGeneral.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this._gridGeneral.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this._col_general_import_name,
            this._col_general_inapp});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this._gridGeneral.DefaultCellStyle = dataGridViewCellStyle3;
            this._gridGeneral.EnableHeadersVisualStyles = false;
            this._gridGeneral.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this._gridGeneral.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
            this._gridGeneral.Location = new System.Drawing.Point(0, 0);
            this._gridGeneral.Name = "_gridGeneral";
            this._gridGeneral.ReadOnly = true;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this._gridGeneral.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this._gridGeneral.RowHeadersWidth = 62;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.BackColor = Color.White;    
        this._gridGeneral.RowsDefaultCellStyle = dataGridViewCellStyle5;
            this._gridGeneral.RowTemplate.Height = 25;
            this._gridGeneral.SelectedIndex = -1;
            this._gridGeneral.Size = new System.Drawing.Size(633, 378);
            this._gridGeneral.StripeEvenColor = System.Drawing.Color.Empty;
            this._gridGeneral.StripeOddColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this._gridGeneral.TabIndex = 13;
            this._gridGeneral.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this._gridGeneral_CellClick);
            // 
            // _col_general_import_name
            // 
            this._col_general_import_name.HeaderText = "Tên cột trong file Excel";
            this._col_general_import_name.MinimumWidth = 8;
            this._col_general_import_name.Name = "_col_general_import_name";
            this._col_general_import_name.ReadOnly = true;
            this._col_general_import_name.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this._col_general_import_name.Width = 250;
            // 
            // _col_general_inapp
            // 
            this._col_general_inapp.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this._col_general_inapp.HeaderText = "Tên trường dữ liệu trong ứng dụng";
            this._col_general_inapp.MinimumWidth = 8;
            this._col_general_inapp.Name = "_col_general_inapp";
            this._col_general_inapp.ReadOnly = true;
            this._col_general_inapp.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this._col_general_inapp.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // _tabAssetCategory
            // 
            this._tabAssetCategory.Controls.Add(this._grid_asset_categories);
            this._tabAssetCategory.Location = new System.Drawing.Point(201, 0);
            this._tabAssetCategory.Name = "_tabAssetCategory";
            this._tabAssetCategory.Size = new System.Drawing.Size(633, 390);
            this._tabAssetCategory.TabIndex = 1;
            this._tabAssetCategory.Text = "Loại danh sách";
            this._tabAssetCategory.UseVisualStyleBackColor = true;
            // 
            // _grid_asset_categories
            // 
            this._grid_asset_categories.AllowUserToAddRows = false;
            this._grid_asset_categories.AllowUserToDeleteRows = false;
            dataGridViewCellStyle6.BackColor = Color.FromArgb(235, 243, 255);
            this._grid_asset_categories.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle6;
            this._grid_asset_categories.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this._grid_asset_categories.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this._grid_asset_categories.BackgroundColor = System.Drawing.Color.White;
            this._grid_asset_categories.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = Color.FromArgb(235, 243, 255);
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this._grid_asset_categories.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this._grid_asset_categories.ColumnHeadersHeight = 32;
            this._grid_asset_categories.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this._grid_asset_categories.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this._col_asset_cate_import,
            this._col_asset_cate_inapp});
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this._grid_asset_categories.DefaultCellStyle = dataGridViewCellStyle8;
            this._grid_asset_categories.EnableHeadersVisualStyles = false;
            this._grid_asset_categories.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this._grid_asset_categories.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
            this._grid_asset_categories.Location = new System.Drawing.Point(0, 0);
            this._grid_asset_categories.Name = "_grid_asset_categories";
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle9.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            dataGridViewCellStyle9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this._grid_asset_categories.RowHeadersDefaultCellStyle = dataGridViewCellStyle9;
            this._grid_asset_categories.RowHeadersWidth = 62;
            dataGridViewCellStyle10.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._grid_asset_categories.RowsDefaultCellStyle = dataGridViewCellStyle10;
            this._grid_asset_categories.RowTemplate.Height = 25;
            this._grid_asset_categories.SelectedIndex = -1;
            this._grid_asset_categories.Size = new System.Drawing.Size(633, 378);
            this._grid_asset_categories.StripeEvenColor = System.Drawing.Color.Empty;
            this._grid_asset_categories.StripeOddColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this._grid_asset_categories.TabIndex = 15;
            this._grid_asset_categories.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this._grid_asset_categories_CellClick);
            // 
            // _col_asset_cate_import
            // 
            this._col_asset_cate_import.HeaderText = "Tên cột trong file Excel";
            this._col_asset_cate_import.MinimumWidth = 8;
            this._col_asset_cate_import.Name = "_col_asset_cate_import";
            this._col_asset_cate_import.ReadOnly = true;
            this._col_asset_cate_import.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this._col_asset_cate_import.Width = 250;
            // 
            // _col_asset_cate_inapp
            // 
            this._col_asset_cate_inapp.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this._col_asset_cate_inapp.HeaderText = "Tên trường dữ liệu trong ứng dụng";
            this._col_asset_cate_inapp.MinimumWidth = 8;
            this._col_asset_cate_inapp.Name = "_col_asset_cate_inapp";
            this._col_asset_cate_inapp.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this._col_asset_cate_inapp.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // _tabAsset
            // 
            this._tabAsset.Controls.Add(this._grid_asset);
            this._tabAsset.Location = new System.Drawing.Point(201, 0);
            this._tabAsset.Name = "_tabAsset";
            this._tabAsset.Size = new System.Drawing.Size(633, 390);
            this._tabAsset.TabIndex = 2;
            this._tabAsset.Text = "Danh sách";
            this._tabAsset.UseVisualStyleBackColor = true;
            // 
            // _grid_asset
            // 
            this._grid_asset.AllowUserToAddRows = false;
            this._grid_asset.AllowUserToDeleteRows = false;
            dataGridViewCellStyle11.BackColor = System.Drawing.Color.FromArgb(235, 243, 255);
            this._grid_asset.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle11;
            this._grid_asset.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this._grid_asset.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this._grid_asset.BackgroundColor = System.Drawing.Color.White;
            this._grid_asset.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle12.BackColor = Color.FromArgb(235, 243, 255);
        dataGridViewCellStyle12.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle12.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle12.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle12.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this._grid_asset.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle12;
            this._grid_asset.ColumnHeadersHeight = 32;
            this._grid_asset.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this._grid_asset.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this._col_asset_import,
            this._col_asset_inapp});
            dataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle13.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle13.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            dataGridViewCellStyle13.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            dataGridViewCellStyle13.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle13.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle13.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this._grid_asset.DefaultCellStyle = dataGridViewCellStyle13;
            this._grid_asset.EnableHeadersVisualStyles = false;
            this._grid_asset.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this._grid_asset.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
            this._grid_asset.Location = new System.Drawing.Point(0, 0);
            this._grid_asset.Name = "_grid_asset";
            dataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle14.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle14.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            dataGridViewCellStyle14.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            dataGridViewCellStyle14.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle14.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle14.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this._grid_asset.RowHeadersDefaultCellStyle = dataGridViewCellStyle14;
            this._grid_asset.RowHeadersWidth = 62;
            dataGridViewCellStyle15.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
        dataGridViewCellStyle15.BackColor = System.Drawing.Color.White;
        this._grid_asset.RowsDefaultCellStyle = dataGridViewCellStyle15;
            this._grid_asset.RowTemplate.Height = 25;
            this._grid_asset.SelectedIndex = -1;
            this._grid_asset.Size = new System.Drawing.Size(633, 378);
            this._grid_asset.StripeEvenColor = System.Drawing.Color.Empty;
            this._grid_asset.StripeOddColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this._grid_asset.TabIndex = 16;
            this._grid_asset.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this._grid_asset_CellClick);
            // 
            // _col_asset_import
            // 
            this._col_asset_import.HeaderText = "Tên cột trong file Excel";
            this._col_asset_import.MinimumWidth = 8;
            this._col_asset_import.Name = "_col_asset_import";
            this._col_asset_import.ReadOnly = true;
            this._col_asset_import.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this._col_asset_import.Width = 250;
            // 
            // _col_asset_inapp
            // 
            this._col_asset_inapp.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this._col_asset_inapp.HeaderText = "Tên trường dữ liệu trong ứng dụng";
            this._col_asset_inapp.MinimumWidth = 8;
            this._col_asset_inapp.Name = "_col_asset_inapp";
            this._col_asset_inapp.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this._col_asset_inapp.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // _btCheck
            // 
            this._btCheck.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._btCheck.ButtonType = global::Controls.Controls.ButtonType.Check;
            this._btCheck.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btCheck.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this._btCheck.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._btCheck.Location = new System.Drawing.Point(739, 35);
            this._btCheck.MinimumSize = new System.Drawing.Size(1, 1);
            this._btCheck.Name = "_btCheck";
            this._btCheck.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this._btCheck.Radius = 10;
            this._btCheck.Size = new System.Drawing.Size(107, 28);
            this._btCheck.Style = Sunny.UI.UIStyle.Custom;
            this._btCheck.Symbol = 559831;
            //this._btCheck.SymbolColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(153)))), ((int)(((byte)(51)))));
            this._btCheck.TabIndex = 3;
            this._btCheck.Text = "&Kiểm tra";
            this._btCheck.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this._btCheck.Click += new System.EventHandler(this._btCheck_Click);
            // 
            // _btStop
            // 
            this._btStop.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this._btStop.ButtonType = global::Controls.Controls.ButtonType.Stop;
            this._btStop.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btStop.Enabled = false;
            this._btStop.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._btStop.Location = new System.Drawing.Point(555, 531);
            this._btStop.MinimumSize = new System.Drawing.Size(1, 1);
            this._btStop.Name = "_btStop";
            this._btStop.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this._btStop.Radius = 10;
            this._btStop.Size = new System.Drawing.Size(84, 32);
            this._btStop.Style = Sunny.UI.UIStyle.Custom;
            this._btStop.Symbol = 561297;
            this._btStop.SymbolColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this._btStop.TabIndex = 3;
            this._btStop.Text = "&Dừng";
            this._btStop.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this._btStop.Click += new System.EventHandler(this._btStop_Click);
            // 
            // _btUpdate
            // 
            this._btUpdate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this._btUpdate.ButtonType = global::Controls.Controls.ButtonType.Done;
            this._btUpdate.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btUpdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._btUpdate.Location = new System.Drawing.Point(645, 531);
            this._btUpdate.MinimumSize = new System.Drawing.Size(1, 1);
            this._btUpdate.Name = "_btUpdate";
            this._btUpdate.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this._btUpdate.Radius = 10;
            this._btUpdate.Size = new System.Drawing.Size(112, 32);
            this._btUpdate.Style = Sunny.UI.UIStyle.Custom;
            this._btUpdate.Symbol = 559510;
            this._btUpdate.TabIndex = 3;
            this._btUpdate.Text = "&Thực hiện";
            this._btUpdate.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this._btUpdate.Click += new System.EventHandler(this._btUpdate_Click);
            // 
            // _btSelectFile
            // 
            this._btSelectFile.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._btSelectFile.ButtonType = global::Controls.Controls.ButtonType.Attach_File;
            this._btSelectFile.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btSelectFile.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._btSelectFile.Location = new System.Drawing.Point(630, 35);
            this._btSelectFile.MinimumSize = new System.Drawing.Size(1, 1);
            this._btSelectFile.Name = "_btSelectFile";
            this._btSelectFile.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this._btSelectFile.Radius = 10;
            this._btSelectFile.Size = new System.Drawing.Size(103, 28);
            this._btSelectFile.Style = Sunny.UI.UIStyle.Custom;
            this._btSelectFile.SymbolColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this._btSelectFile.TabIndex = 2;
            this._btSelectFile.Text = "&Chọn file";
            this._btSelectFile.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this._btSelectFile.Click += new System.EventHandler(this._btSelectFile_Click);
            // 
            // lbStatus
            // 
            this.lbStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lbStatus.AutoSize = true;
            this.lbStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbStatus.Location = new System.Drawing.Point(15, 536);
            this.lbStatus.Name = "lbStatus";
            this.lbStatus.Size = new System.Drawing.Size(123, 29);
            this.lbStatus.TabIndex = 1;
            this.lbStatus.Text = "Đã import:";
            // 
            // _txtFilePath
            // 
            this._txtFilePath.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this._txtFilePath.Cursor = System.Windows.Forms.Cursors.IBeam;
            this._txtFilePath.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._txtFilePath.Location = new System.Drawing.Point(50, 35);
            this._txtFilePath.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this._txtFilePath.MinimumSize = new System.Drawing.Size(1, 16);
            this._txtFilePath.Name = "_txtFilePath";
            this._txtFilePath.Padding = new System.Windows.Forms.Padding(5);
            this._txtFilePath.ShowText = false;
            this._txtFilePath.Size = new System.Drawing.Size(574, 26);
            this._txtFilePath.TabIndex = 0;
            this._txtFilePath.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this._txtFilePath.Watermark = "";
            // 
            // _bt_Help
            // 
            this._bt_Help.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this._bt_Help.ButtonType = global::Controls.Controls.ButtonType.Help;
            this._bt_Help.Cursor = System.Windows.Forms.Cursors.Hand;
            this._bt_Help.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this._bt_Help.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._bt_Help.Location = new System.Drawing.Point(421, 531);
            this._bt_Help.MinimumSize = new System.Drawing.Size(1, 1);
            this._bt_Help.Name = "_bt_Help";
            this._bt_Help.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this._bt_Help.Radius = 10;
            this._bt_Help.Size = new System.Drawing.Size(128, 32);
            this._bt_Help.Style = Sunny.UI.UIStyle.Custom;
            this._bt_Help.Symbol = 557542;
            this._bt_Help.SymbolColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(153)))), ((int)(((byte)(51)))));
            this._bt_Help.TabIndex = 3;
            this._bt_Help.Text = "Hướng dẫn";
            this._bt_Help.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this._bt_Help.Click += new System.EventHandler(this._bt_Help_Click);
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(16, 492);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(826, 36);
            this.label1.TabIndex = 18;
            this.label1.Text = "Những trường dữ liệu không import (được đánh dấu đỏ) tức là trong ứng trình không " +
    "có bất cứ hồ sơ nào sử dụng, do đó ứng trình sẽ không thực hiện để tăng tốc độ";
            // 
            // cbIsUpdateClient
            // 
            this.cbIsUpdateClient.AutoSize = true;
            this.cbIsUpdateClient.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cbIsUpdateClient.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbIsUpdateClient.ForeColor = System.Drawing.Color.Red;
            this.cbIsUpdateClient.Location = new System.Drawing.Point(55, 65);
            this.cbIsUpdateClient.MinimumSize = new System.Drawing.Size(1, 1);
            this.cbIsUpdateClient.Name = "cbIsUpdateClient";
            this.cbIsUpdateClient.Size = new System.Drawing.Size(379, 34);
            this.cbIsUpdateClient.TabIndex = 19;
            this.cbIsUpdateClient.Text = "Update dữ liệu khách hàng cũ";
            // 
            // F_Client_Import
            // 
            // Scale theo DPI màn hình (trước đây None: không scale). Ở 100% hệ số = 1, không đổi gì.
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.CancelButton = this._btClose;
            this.ClientSize = new System.Drawing.Size(858, 583);
            this.Controls.Add(this.cbIsUpdateClient);
            this.Controls.Add(this.label1);
            this.Controls.Add(this._bt_Setting);
            this.Controls.Add(this._tabPanel);
            this.Controls.Add(this._bt_Help);
            this.Controls.Add(this._btClose);
            this.Controls.Add(this._btCheck);
            this.Controls.Add(this._btStop);
            this.Controls.Add(this._btUpdate);
            this.Controls.Add(this._btSelectFile);
            this.Controls.Add(this.lbStatus);
            this.Controls.Add(this._txtFilePath);
            this.Name = "F_Client_Import";
            this.Text = "Nhập file dữ liệu khách hàng";
            this.ZoomScaleRect = new System.Drawing.Rectangle(22, 22, 858, 583);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.F_Client_Import_FormClosing);
            this.Load += new System.EventHandler(this.F_Client_Import_Load);
            this._menuSetting.ResumeLayout(false);
            this._tabPanel.ResumeLayout(false);
            this._tabGeneralInfo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._gridGeneral)).EndInit();
            this._tabAssetCategory.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._grid_asset_categories)).EndInit();
            this._tabAsset.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._grid_asset)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

	}
}
