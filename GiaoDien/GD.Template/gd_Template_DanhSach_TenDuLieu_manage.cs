using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Ninject;
using Ninject.Parameters;
using Models.Enums;
using Models.Helpers;
using Models.Interfaces.Template;
using Models.Models.Core;
using Models.Models.Template;
using Models.ResourceFiles.Messages;
using Models.ResourceFiles.Template;
using Sunny.UI;

namespace GD.Template;

public class gd_Template_DanhSach_TenDuLieu_manage : BaseForm
{
	private ITemplateAssetService _templateAssetService;

	private ITemplateFolderService _templateFolderService;

	private ITemplateCategoryService _templateCategoryService;

	private gd_Template_DanhSach_TenDuLieu_add addForm;

	private gd_Template_DanhSach_TenDuLieu_edit editForm;

	private IContainer components;

	private Button_5491 _btAdd;

	private Button_5491 _btDelete;

	private Button_5491 _btEdit;

	private Button_5491 _btClose;

	private Button_5491 _btSave;

	private Grid5491 _grid;

	private ComboBox_5491 _cbFolders;

	private ComboBox_5491 _cbGroups;

	private ComboBox_5491 _cbCategories;

	private ComboBox_5491 _cbAssetCategories;

	private Btn_Switch _cbIsShow;

	private Button_5491 _btCopyAsset;

	private TableLayoutPanel tableLayoutPanel1;

	private DataGridViewTextBoxColumn _col_Title;

	private DataGridViewTextBoxColumn _col_DataType;

	private DataGridViewTextBoxColumn _col_Formular;

	private DataGridViewCheckBoxColumn _col_Total;

	private DataGridViewTextBoxColumn _col_Ext;

	private DataGridViewCheckBoxColumn _col_Show;

	private DataGridViewTextBoxColumn _col_Position;

	private Button_5491 btnColorAndFont;

	public gd_Template_DanhSach_TenDuLieu_manage(ITemplateAssetService templateAssetService, ITemplateCategoryService templateCategoryService, ITemplateFolderService templateFolderService)
	{
		InitializeComponent();
		_templateAssetService = templateAssetService;
		_templateFolderService = templateFolderService;
		_templateCategoryService = templateCategoryService;
	}

	private void f_template_asset_Load(object sender, EventArgs e)
	{
		_cbAssetCategories.AddOptional();
		_cbAssetCategories.SetItems(_templateAssetService.GetAssetCategories(FormCore.User), "Title");
		_cbAssetCategories.SelectedIndex = 0;
		_cbGroups.AddOptional();
		_cbGroups.SetItems(_templateCategoryService.GetGroups(FormCore.User), "Title");
		_cbGroups.SelectedIndex = 0;
	}

	private void _cbGroups_SelectedIndexChanged(object sender, EventArgs e)
	{
		_cbCategories.ClearItems();
		_cbCategories.AddOptional();
		TemplateGroupListItemModel selected = _cbGroups.GetSelected<TemplateGroupListItemModel>();
		if (selected != null)
		{
			_cbCategories.SetItems(_templateCategoryService.GetCategories(FormCore.User, selected.Id), "Title");
		}
		_cbCategories.SelectedIndex = 0;
	}

	private void _cbCategories_SelectedIndexChanged(object sender, EventArgs e)
	{
		_cbFolders.ClearItems();
		_cbFolders.AddOptional();
		CategoryListItemModel selected = _cbCategories.GetSelected<CategoryListItemModel>();
		if (selected != null)
		{
			_cbFolders.SetItems(_templateFolderService.GetFolders(FormCore.User, selected.Id), "Title");
		}
		_cbFolders.SelectedIndex = 0;
	}

	private void _cbFolders_SelectedIndexChanged(object sender, EventArgs e)
	{
		LoadData();
	}

	private void _cbAssetCategories_SelectedIndexChanged(object sender, EventArgs e)
	{
		LoadData();
	}

	private void _btAdd_Click(object sender, EventArgs e)
	{
		FolderListItemModel selected = _cbFolders.GetSelected<FolderListItemModel>();
		AssetCategoryListItemModel selected2 = _cbAssetCategories.GetSelected<AssetCategoryListItemModel>();
		if (selected != null && selected2 != null)
		{
			addForm = MauBieuIoc.Kernel.Get<gd_Template_DanhSach_TenDuLieu_add>(new IParameter[0]);
			addForm.Init(selected.Id, selected2.Id, _grid.GetNextPosition());
			addForm.SuccessCallBack = delegate
			{
				LoadData();
			};
			addForm.Show();
		}
		else if (selected == null)
		{
            this.ShowErrorDialog(Res_Warning.ErrorTitle, TemplateRes.TemplateFolderRequired, UIStyle.Red, true, 3000);
        }
		else
		{
            this.ShowErrorDialog(Res_Warning.ErrorTitle, TemplateRes.TemplateAssetCategoryRequired, UIStyle.Red, true, 3000);
        }
	}

	private void _btEdit_Click(object sender, EventArgs e)
	{
		Edit();
	}

	private void _grid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		Edit();
	}

	private void _btDelete_Click(object sender, EventArgs e)
	{
		List<TemplateAssetAttributeListItemModel> selectedRows = _grid.GetSelectedRows<TemplateAssetAttributeListItemModel>();
		if (selectedRows != null)
		{
			//if (ShowConfirm(Res_Warning.DeleteMessage) != DialogResult.Yes)
            if (!this.ShowAskDialog(Res_Warning.ConfirmTitle, Res_Warning.DeleteMessage, UIStyle.Orange, false))
                {
				return;
			}
			ResponseModel responseModel = new ResponseModel();
			foreach (TemplateAssetAttributeListItemModel item in selectedRows)
			{
				responseModel = _templateAssetService.DeleteTemplateAssetAttribute(FormCore.User, item.Id);
				if (responseModel.Status != Status.Success)
				{
					break;
				}
			}
			if (responseModel.Status != Status.Success)
			{
				this.ShowErrorTip(responseModel.Message);
			}
			this.ShowSuccessTip(Res_Messages.DeleteSuccess);
			LoadData();
		}
		else
		{
            this.ShowErrorDialog(Res_Warning.ErrorTitle, TemplateRes.NoItemSelected, UIStyle.Red, true, 3000);
        }
	}

	private void _btCopyAsset_Click(object sender, EventArgs e)
	{
		FolderListItemModel selected = _cbFolders.GetSelected<FolderListItemModel>();
		AssetCategoryListItemModel selected2 = _cbAssetCategories.GetSelected<AssetCategoryListItemModel>();
		if (selected != null && selected2 != null)
		{
			gd_Template_DanhSach_TenDuLieu_copy obj = MauBieuIoc.Kernel.Get<gd_Template_DanhSach_TenDuLieu_copy>(new IParameter[0]);
			obj.Init(selected.Id, selected2.Id, _grid.GetNextPosition());
			obj.CopySuccessEventHandler = delegate
			{
				LoadData();
			};
			obj.ShowDialog();
		}
		else if (selected == null)
		{
            this.ShowErrorDialog(Res_Warning.ErrorTitle, TemplateRes.TemplateFolderRequired, UIStyle.Red, true, 3000);
        }
		else
		{
            this.ShowErrorDialog(Res_Warning.ErrorTitle, TemplateRes.TemplateAssetCategoryRequired, UIStyle.Red, true, 3000);
        }
	}

	private void _btSave_Click(object sender, EventArgs e)
	{
		FolderListItemModel selected = _cbFolders.GetSelected<FolderListItemModel>();
		AssetCategoryListItemModel selected2 = _cbAssetCategories.GetSelected<AssetCategoryListItemModel>();
		if (selected != null && selected2 != null)
		{
			TemplateAssetUpdateModel model = new TemplateAssetUpdateModel
			{
				IsShow = _cbIsShow.Checked,
				FolderId = selected.Id,
				CategoryId = selected2.Id
			};
			ResponseModel responseModel = _templateAssetService.UpdateTemplateAsset(FormCore.User, model);
			//ShowMessage(responseModel.Message);
			this.ShowSuccessTip(responseModel.Message);
		}
		else
		{
            this.ShowErrorDialog(Res_Warning.ErrorTitle, Res_Messages.NoDataSelected, UIStyle.Red, true, 3000);
        }
	}

	private void _btClose_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void LoadData()
	{
		_grid.ClearRows();
		FolderListItemModel selected = _cbFolders.GetSelected<FolderListItemModel>();
		AssetCategoryListItemModel selected2 = _cbAssetCategories.GetSelected<AssetCategoryListItemModel>();
		if (selected == null || selected2 == null)
		{
			return;
		}
		foreach (TemplateAssetAttributeListItemModel templateAsset2 in _templateAssetService.GetTemplateAssets(FormCore.User, selected.Id, selected2.Id))
		{
			DataGridViewRow dataGridViewRow = _grid.AddRow(templateAsset2);
			dataGridViewRow.Cells[_col_Show.Index].Value = templateAsset2.Show;
			dataGridViewRow.Cells[_col_DataType.Index].Value = templateAsset2.DataTypeDesc;
			dataGridViewRow.Cells[_col_Position.Index].Value = templateAsset2.Position;
			dataGridViewRow.Cells[_col_Formular.Index].Value = templateAsset2.Formular;
			dataGridViewRow.Cells[_col_Total.Index].Value = templateAsset2.ShowTotal;
			dataGridViewRow.Cells[_col_Ext.Index].Value = templateAsset2.TotalExt;
			dataGridViewRow.Cells[_col_Title.Index].Value = $"[{selected2.Code}.{templateAsset2.AttributeName}]";
			if (int.TryParse(templateAsset2.Color, out var result))
			{
				dataGridViewRow.DefaultCellStyle.BackColor = Color.FromArgb(result);
			}
			if (int.TryParse(templateAsset2.FontColor, out result))
			{
				dataGridViewRow.DefaultCellStyle.ForeColor = Color.FromArgb(result);
			}
		}
		TemplateAssetUpdateModel templateAsset = _templateAssetService.GetTemplateAsset(FormCore.User, selected.Id, selected2.Id);
		_cbIsShow.Checked = templateAsset.IsShow;
	}

	private void Edit()
	{
		TemplateAssetAttributeListItemModel selectedRow = _grid.GetSelectedRow<TemplateAssetAttributeListItemModel>();
		FolderListItemModel selected = _cbFolders.GetSelected<FolderListItemModel>();
		AssetCategoryListItemModel selected2 = _cbAssetCategories.GetSelected<AssetCategoryListItemModel>();
		if (selectedRow != null && selected != null && selected2 != null)
		{
			editForm = MauBieuIoc.Kernel.Get<gd_Template_DanhSach_TenDuLieu_edit>(new IParameter[0]);
			editForm.Init(selectedRow.Id, selected.Id, selected2.Id);
			editForm.SuccessCallBack = delegate
			{
				LoadData();
			};
			editForm.Show();
		}
		else
		{
            this.ShowErrorDialog(Res_Warning.ErrorTitle, TemplateRes.NoItemSelected, UIStyle.Red, true, 3000);
        }
	}

	private void btnColorAndFont_Click(object sender, EventArgs e)
	{
		List<TemplateAssetAttributeListItemModel> selectedRows = _grid.GetSelectedRows<TemplateAssetAttributeListItemModel>();
		if (selectedRows != null && selectedRows.Count > 0)
		{
			List<Guid> ids = selectedRows.Select((TemplateAssetAttributeListItemModel m) => m.Id).ToList();
			gd_template_font_and_color obj = new gd_template_font_and_color();
			obj.SuccessFunc = delegate(string backColor, string foreColor)
			{
				ResponseModel responseModel = _templateAssetService.UpdateAssetAttributeColor(FormCore.User, new FontAndColorUpdateModel
				{
					BackColor = backColor,
					ForeColor = foreColor,
					Ids = ids
				});
				if (responseModel.IsSuccess)
				{
					LoadData();
				}
				else
				{
					this.ShowErrorTip(responseModel.Message);
				}
			};
			obj.ShowDialog();
		}
		else
		{
            this.ShowErrorDialog(Res_Warning.ErrorTitle, TemplateRes.NoItemSelected, UIStyle.Red, true, 3000);
        }
	}

	private void f_template_asset_list_Activated(object sender, EventArgs e)
	{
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            this._btAdd = new Controls.Controls.Button_5491();
            this._btDelete = new Controls.Controls.Button_5491();
            this._btEdit = new Controls.Controls.Button_5491();
            this._btClose = new Controls.Controls.Button_5491();
            this._btSave = new Controls.Controls.Button_5491();
            this._grid = new Controls.Controls.Grid5491();
            this._col_Title = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._col_DataType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._col_Formular = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._col_Total = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this._col_Ext = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._col_Show = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this._col_Position = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._cbFolders = new Controls.Controls.ComboBox_5491();
            this._cbGroups = new Controls.Controls.ComboBox_5491();
            this._cbCategories = new Controls.Controls.ComboBox_5491();
            this._cbAssetCategories = new Controls.Controls.ComboBox_5491();
            this._cbIsShow = new Controls.Controls.Btn_Switch();
            this._btCopyAsset = new Controls.Controls.Button_5491();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.btnColorAndFont = new Controls.Controls.Button_5491();
            ((System.ComponentModel.ISupportInitialize)(this._grid)).BeginInit();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // _btAdd
            // 
            this._btAdd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this._btAdd.ButtonType = global::Controls.Controls.ButtonType.Add;
            this._btAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._btAdd.Location = new System.Drawing.Point(13, 542);
            this._btAdd.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this._btAdd.MinimumSize = new System.Drawing.Size(1, 1);
            this._btAdd.Name = "_btAdd";
            this._btAdd.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this._btAdd.Radius = 10;
            this._btAdd.Size = new System.Drawing.Size(84, 32);
            this._btAdd.Style = Sunny.UI.UIStyle.Custom;
            this._btAdd.Symbol = 557390;
            this._btAdd.SymbolColor = System.Drawing.Color.FromArgb(((int)(((byte)(189)))), ((int)(((byte)(38)))), ((int)(((byte)(55)))));
            this._btAdd.TabIndex = 1;
            this._btAdd.Text = "&Thêm";
            this._btAdd.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this._btAdd.Click += new System.EventHandler(this._btAdd_Click);
            // 
            // _btDelete
            // 
            this._btDelete.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this._btDelete.ButtonType = global::Controls.Controls.ButtonType.Delete;
            this._btDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btDelete.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this._btDelete.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this._btDelete.FillHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(171)))), ((int)(((byte)(160)))));
            this._btDelete.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(109)))));
            this._btDelete.FillSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(109)))));
            this._btDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._btDelete.LightColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(248)))), ((int)(((byte)(248)))));
            this._btDelete.Location = new System.Drawing.Point(189, 542);
            this._btDelete.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this._btDelete.MinimumSize = new System.Drawing.Size(1, 1);
            this._btDelete.Name = "_btDelete";
            this._btDelete.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this._btDelete.Radius = 10;
            this._btDelete.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this._btDelete.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(171)))), ((int)(((byte)(160)))));
            this._btDelete.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(109)))));
            this._btDelete.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(109)))));
            this._btDelete.Size = new System.Drawing.Size(75, 32);
            this._btDelete.Symbol = 361944;
            this._btDelete.SymbolColor = System.Drawing.Color.Firebrick;
            this._btDelete.TabIndex = 1;
            this._btDelete.Text = "&Xóa";
            this._btDelete.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this._btDelete.Click += new System.EventHandler(this._btDelete_Click);
            // 
            // _btEdit
            // 
            this._btEdit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this._btEdit.ButtonType = global::Controls.Controls.ButtonType.Edit;
            this._btEdit.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._btEdit.Location = new System.Drawing.Point(105, 542);
            this._btEdit.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this._btEdit.MinimumSize = new System.Drawing.Size(1, 1);
            this._btEdit.Name = "_btEdit";
            this._btEdit.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this._btEdit.Radius = 10;
            this._btEdit.Size = new System.Drawing.Size(76, 32);
            this._btEdit.Style = Sunny.UI.UIStyle.Custom;
            this._btEdit.Symbol = 563628;
            this._btEdit.SymbolColor = System.Drawing.Color.FromArgb(((int)(((byte)(189)))), ((int)(((byte)(38)))), ((int)(((byte)(55)))));
            this._btEdit.TabIndex = 1;
            this._btEdit.Text = "&Sửa";
            this._btEdit.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this._btEdit.Click += new System.EventHandler(this._btEdit_Click);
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
            this._btClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._btClose.LightColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(243)))), ((int)(((byte)(243)))));
            this._btClose.Location = new System.Drawing.Point(856, 542);
            this._btClose.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this._btClose.MinimumSize = new System.Drawing.Size(1, 1);
            this._btClose.Name = "_btClose";
            this._btClose.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this._btClose.Radius = 10;
            this._btClose.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this._btClose.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(115)))), ((int)(((byte)(115)))));
            this._btClose.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this._btClose.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this._btClose.Size = new System.Drawing.Size(85, 32);
            this._btClose.Style = Sunny.UI.UIStyle.Custom;
            this._btClose.Symbol = 361453;
            this._btClose.TabIndex = 8;
            this._btClose.Text = "Đón&g";
            this._btClose.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this._btClose.Click += new System.EventHandler(this._btClose_Click);
            // 
            // _btSave
            // 
            this._btSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this._btSave.ButtonType = global::Controls.Controls.ButtonType.Done;
            this._btSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._btSave.Location = new System.Drawing.Point(773, 542);
            this._btSave.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this._btSave.MinimumSize = new System.Drawing.Size(1, 1);
            this._btSave.Name = "_btSave";
            this._btSave.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this._btSave.Radius = 10;
            this._btSave.Size = new System.Drawing.Size(75, 32);
            this._btSave.Style = Sunny.UI.UIStyle.Custom;
            this._btSave.Symbol = 559510;
            this._btSave.TabIndex = 7;
            this._btSave.Text = "&Lưu";
            this._btSave.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this._btSave.Click += new System.EventHandler(this._btSave_Click);
            // 
            // _grid
            // 
            this._grid.AllowUserToAddRows = false;
            this._grid.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this._grid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this._grid.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this._grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this._grid.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this._grid.BackgroundColor = System.Drawing.Color.White;
            this._grid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this._grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this._grid.ColumnHeadersHeight = 32;
            this._grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this._grid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this._col_Title,
            this._col_DataType,
            this._col_Formular,
            this._col_Total,
            this._col_Ext,
            this._col_Show,
            this._col_Position});
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this._grid.DefaultCellStyle = dataGridViewCellStyle6;
            this._grid.EnableHeadersVisualStyles = false;
            this._grid.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this._grid.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
            this._grid.Location = new System.Drawing.Point(12, 95);
            this._grid.Name = "_grid";
            this._grid.ReadOnly = true;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            dataGridViewCellStyle7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this._grid.RowHeadersDefaultCellStyle = dataGridViewCellStyle7;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this._grid.RowsDefaultCellStyle = dataGridViewCellStyle8;
            this._grid.RowTemplate.Height = 25;
            this._grid.SelectedIndex = -1;
            this._grid.Size = new System.Drawing.Size(929, 419);
            this._grid.StripeOddColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this._grid.TabIndex = 10;
            this._grid.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this._grid_CellDoubleClick);
            // 
            // _col_Title
            // 
            this._col_Title.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this._col_Title.HeaderText = "Tên dữ liệu";
            this._col_Title.Name = "_col_Title";
            this._col_Title.ReadOnly = true;
            this._col_Title.Width = 205;
            // 
            // _col_DataType
            // 
            this._col_DataType.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this._col_DataType.DefaultCellStyle = dataGridViewCellStyle3;
            this._col_DataType.HeaderText = "Kiểu dữ liệu";
            this._col_DataType.Name = "_col_DataType";
            this._col_DataType.ReadOnly = true;
            this._col_DataType.Width = 90;
            // 
            // _col_Formular
            // 
            this._col_Formular.HeaderText = "Công thức";
            this._col_Formular.Name = "_col_Formular";
            this._col_Formular.ReadOnly = true;
            // 
            // _col_Total
            // 
            this._col_Total.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this._col_Total.HeaderText = "Tính tổng";
            this._col_Total.Name = "_col_Total";
            this._col_Total.ReadOnly = true;
            this._col_Total.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this._col_Total.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this._col_Total.Width = 80;
            // 
            // _col_Ext
            // 
            this._col_Ext.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this._col_Ext.DefaultCellStyle = dataGridViewCellStyle4;
            this._col_Ext.HeaderText = "Mở rộng";
            this._col_Ext.Name = "_col_Ext";
            this._col_Ext.ReadOnly = true;
            this._col_Ext.Width = 80;
            // 
            // _col_Show
            // 
            this._col_Show.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this._col_Show.HeaderText = "Hiển thị";
            this._col_Show.Name = "_col_Show";
            this._col_Show.ReadOnly = true;
            this._col_Show.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this._col_Show.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this._col_Show.Width = 60;
            // 
            // _col_Position
            // 
            this._col_Position.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this._col_Position.DefaultCellStyle = dataGridViewCellStyle5;
            this._col_Position.FillWeight = 50F;
            this._col_Position.HeaderText = "Vị trí";
            this._col_Position.Name = "_col_Position";
            this._col_Position.ReadOnly = true;
            this._col_Position.Width = 50;
            // 
            // _cbFolders
            // 
            this._cbFolders.Dock = System.Windows.Forms.DockStyle.Fill;
            //this._cbFolders.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cbFolders.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            //this._cbFolders.FormattingEnabled = true;
            this._cbFolders.IsUserChange = false;
            this._cbFolders.Location = new System.Drawing.Point(3, 31);
            this._cbFolders.Name = "_cbFolders";
            this._cbFolders.Optional = "-- Hồ sơ --";
            this._cbFolders.Size = new System.Drawing.Size(461, 24);
            this._cbFolders.TabIndex = 11;
            this._cbFolders.SelectedIndexChanged += new System.EventHandler(this._cbFolders_SelectedIndexChanged);
            // 
            // _cbGroups
            // 
            this._cbGroups.Dock = System.Windows.Forms.DockStyle.Fill;
           //this._cbGroups.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cbGroups.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            //this._cbGroups.FormattingEnabled = true;
            this._cbGroups.IsUserChange = false;
            this._cbGroups.Location = new System.Drawing.Point(3, 3);
            this._cbGroups.Name = "_cbGroups";
            this._cbGroups.Optional = "-- Menu --";
            this._cbGroups.Size = new System.Drawing.Size(461, 24);
            this._cbGroups.TabIndex = 12;
            this._cbGroups.SelectedIndexChanged += new System.EventHandler(this._cbGroups_SelectedIndexChanged);
            // 
            // _cbCategories
            // 
            this._cbCategories.Dock = System.Windows.Forms.DockStyle.Fill;
            //this._cbCategories.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cbCategories.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            //this._cbCategories.FormattingEnabled = true;
            this._cbCategories.IsUserChange = false;
            this._cbCategories.Location = new System.Drawing.Point(470, 3);
            this._cbCategories.Name = "_cbCategories";
            this._cbCategories.Optional = "-- Nhóm hồ sơ --";
            this._cbCategories.Size = new System.Drawing.Size(461, 24);
            this._cbCategories.TabIndex = 13;
            this._cbCategories.SelectedIndexChanged += new System.EventHandler(this._cbCategories_SelectedIndexChanged);
            // 
            // _cbAssetCategories
            // 
            this._cbAssetCategories.Dock = System.Windows.Forms.DockStyle.Fill;
            //this._cbAssetCategories.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cbAssetCategories.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            //this._cbAssetCategories.FormattingEnabled = true;
            this._cbAssetCategories.IsUserChange = false;
            this._cbAssetCategories.Location = new System.Drawing.Point(470, 31);
            this._cbAssetCategories.Name = "_cbAssetCategories";
            this._cbAssetCategories.Optional = "-- Loại danh sách --";
            this._cbAssetCategories.Size = new System.Drawing.Size(461, 24);
            this._cbAssetCategories.TabIndex = 14;
            this._cbAssetCategories.SelectedIndexChanged += new System.EventHandler(this._cbAssetCategories_SelectedIndexChanged);
            // 
            // _cbIsShow
            // 
            this._cbIsShow.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this._cbIsShow.AutoSize = true;
            this._cbIsShow.Checked = false;
            this._cbIsShow.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._cbIsShow.Label = "Hiển thị?";
            this._cbIsShow.Location = new System.Drawing.Point(12, 518);
            this._cbIsShow.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this._cbIsShow.Name = "_cbIsShow";
            this._cbIsShow.Size = new System.Drawing.Size(97, 20);
            this._cbIsShow.TabIndex = 15;
            // 
            // _btCopyAsset
            // 
            this._btCopyAsset.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this._btCopyAsset.ButtonType = global::Controls.Controls.ButtonType.Copy;
            this._btCopyAsset.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btCopyAsset.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this._btCopyAsset.Location = new System.Drawing.Point(271, 542);
            this._btCopyAsset.MinimumSize = new System.Drawing.Size(1, 1);
            this._btCopyAsset.Name = "_btCopyAsset";
            this._btCopyAsset.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this._btCopyAsset.Radius = 10;
            this._btCopyAsset.Size = new System.Drawing.Size(176, 32);
            this._btCopyAsset.Style = Sunny.UI.UIStyle.Custom;
            this._btCopyAsset.Symbol = 557715;
            this._btCopyAsset.SymbolColor = System.Drawing.Color.FromArgb(((int)(((byte)(189)))), ((int)(((byte)(38)))), ((int)(((byte)(55)))));
            this._btCopyAsset.TabIndex = 16;
            this._btCopyAsset.Text = "&Copy từ form khác";
            this._btCopyAsset.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this._btCopyAsset.Click += new System.EventHandler(this._btCopyAsset_Click);
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this._cbGroups, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this._cbCategories, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this._cbFolders, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this._cbAssetCategories, 1, 1);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(9, 35);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(934, 57);
            this.tableLayoutPanel1.TabIndex = 17;
            // 
            // btnColorAndFont
            // 
            this.btnColorAndFont.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnColorAndFont.ButtonType = global::Controls.Controls.ButtonType.Color;
            this.btnColorAndFont.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnColorAndFont.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btnColorAndFont.Location = new System.Drawing.Point(453, 542);
            this.btnColorAndFont.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnColorAndFont.Name = "btnColorAndFont";
            this.btnColorAndFont.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.btnColorAndFont.Radius = 10;
            this.btnColorAndFont.Size = new System.Drawing.Size(141, 32);
            this.btnColorAndFont.Style = Sunny.UI.UIStyle.Custom;
            this.btnColorAndFont.Symbol = 558295;
            this.btnColorAndFont.SymbolColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(204)))), ((int)(((byte)(0)))));
            this.btnColorAndFont.TabIndex = 18;
            this.btnColorAndFont.Text = "Màu nền, chữ";
            this.btnColorAndFont.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnColorAndFont.Click += new System.EventHandler(this.btnColorAndFont_Click);
            // 
            // f_template_asset_list
            // 
            this.AcceptButton = this._btAdd;
            // Scale theo DPI màn hình (trước đây None: không scale). Ở 100% hệ số = 1, không đổi gì.
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.CancelButton = this._btClose;
            this.ClientSize = new System.Drawing.Size(954, 588);
            this.Controls.Add(this.btnColorAndFont);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this._btCopyAsset);
            this.Controls.Add(this._cbIsShow);
            this.Controls.Add(this._grid);
            this.Controls.Add(this._btClose);
            this.Controls.Add(this._btSave);
            this.Controls.Add(this._btDelete);
            this.Controls.Add(this._btEdit);
            this.Controls.Add(this._btAdd);
            this.Name = "f_template_asset_list";
            this.Text = "Quản lý Danh sách";
            this.ZoomScaleRect = new System.Drawing.Rectangle(15, 15, 954, 588);
            this.Activated += new System.EventHandler(this.f_template_asset_list_Activated);
            this.Load += new System.EventHandler(this.f_template_asset_Load);
            ((System.ComponentModel.ISupportInitialize)(this._grid)).EndInit();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

	}
}
