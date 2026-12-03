using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Controls.Interfaces;
using Ninject;
using Ninject.Parameters;
using Models.Enums;
using Models.Extensions;
using Models.Helpers;
using Models.Interfaces.Template;
using Models.Models.Core;
using Models.Models.Template;
using Models.ResourceFiles.Messages;
using Models.ResourceFiles.Template;
using Sunny.UI;

namespace GD.Template;

public class gd_Template_FileMauBieu_manage : BaseForm
{
	private ITemplateFolderService _templateFolderService;

	private ITemplateCategoryService _templateCategoryService;

	private ITemplateDocumentService _templateDocumentService;

	private IDocumentStore _documentStore;

	private IContainer components;

	private Button_5491 _btAdd;

	private Button_5491 _btDelete;

	private Button_5491 _btClose;

	private Button_5491 _btEdit;

	private ComboBox_5491 _cbCategories;

	private ComboBox_5491 _cbFolders;

	private ComboBox_5491 _cbGroups;

	private Button_5491 _btCopy;

	private Grid5491 _grid;

	private Button_5491 btnRename;

	private Button_5491 btnDownload;

	private Button_5491 btnCheckError;

	private DataGridViewTextBoxColumn _col_Title;

	private DataGridViewTextBoxColumn _col_File;

	private DataGridViewTextBoxColumn _col_ExportSelectedTab;

	private DataGridViewCheckBoxColumn _col_pdf;

	private DataGridViewCheckBoxColumn _col_Show;

	private DataGridViewTextBoxColumn _col_Position;

	public gd_Template_FileMauBieu_manage(ITemplateCategoryService templateCategoryService, ITemplateFolderService templateFolderService, ITemplateDocumentService templateDocumentService, IDocumentStore documentStore)
	{
		InitializeComponent();
		_templateFolderService = templateFolderService;
		_templateCategoryService = templateCategoryService;
		_templateDocumentService = templateDocumentService;
		_documentStore = documentStore;
	}

	private void f_template_document_list_Load(object sender, EventArgs e)
	{
		_cbGroups.AddOptional();
		_cbGroups.SetItems(_templateCategoryService.GetGroups(FormCore.User), "Title");
		_cbGroups.SelectedIndex = 0;
	}

	private void _cbGroup_SelectedIndexChanged(object sender, EventArgs e)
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

	private void _btAdd_Click(object sender, EventArgs e)
	{
		FolderListItemModel selected = _cbFolders.GetSelected<FolderListItemModel>();
		if (selected != null)
		{
			gd_Template_FileMauBieu_add obj = MauBieuIoc.Kernel.Get<gd_Template_FileMauBieu_add>(new IParameter[0]);
			obj.Init(selected.Id, _grid.GetNextPosition());
			obj.SuccessCallBack = delegate
			{
				LoadData();
			};
			obj.ShowDialog();
		}
		else
		{
			this.ShowErrorTip(TemplateRes.TemplateFolderRequired);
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
		List<DocumentListItemModel> selectedRows = _grid.GetSelectedRows<DocumentListItemModel>();
		if (selectedRows != null && selectedRows.Count > 0)
		{
			//if (ShowConfirm(Res_Warning.DeleteMessage) != DialogResult.Yes)
            if (!this.ShowAskDialog(Res_Warning.ConfirmTitle, Res_Warning.DeleteMessage, UIStyle.Orange, false))
                {
                    return;
			}
			ResponseModel responseModel = new ResponseModel();
			foreach (DocumentListItemModel item in selectedRows)
			{
				responseModel = _templateDocumentService.DeleteTemplateDocument(FormCore.User, item.Id);
				if (responseModel.Status != Status.Success)
				{
					break;
				}
			}
			if (responseModel.Status != Status.Success)
			{
				this.ShowWarningTip(responseModel.Message);
			}
			this.ShowSuccessTip(Res_Messages.DeleteSuccess);
			LoadData();
		}
		else
		{
            this.ShowErrorDialog(Res_Warning.ErrorTitle, TemplateRes.NoItemSelected, UIStyle.Red, true, 3000);
        }
	}

	private void _btCopy_Click(object sender, EventArgs e)
	{
		FolderListItemModel selected = _cbFolders.GetSelected<FolderListItemModel>();
		if (selected == null)
		{
            this.ShowErrorDialog(Res_Warning.ErrorTitle, Res_Messages.NoDataSelected, UIStyle.Red, true, 3000);
            return;
		}
		gd_Template_FileMauBieu_copy obj = MauBieuIoc.Kernel.Get<gd_Template_FileMauBieu_copy>(new IParameter[0]);
		obj.Init(selected.Id, _grid.GetNextPosition());
		obj.CopySuccessHandler = delegate
		{
			LoadData();
		};
		obj.ShowDialog();
	}

	private void _btClose_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void LoadData()
	{
		_grid.ClearRows();
		FolderListItemModel selected = _cbFolders.GetSelected<FolderListItemModel>();
		if (selected == null)
		{
			return;
		}
		foreach (DocumentListItemModel templateDocument in _templateDocumentService.GetTemplateDocuments(FormCore.User, selected.Id))
		{
			DataGridViewRow row = _grid.AddRow(templateDocument);
			row.Cells[_col_Show.Index].Value = templateDocument.Show;
			row.Cells[_col_Title.Index].Value = templateDocument.Title;
			row.Cells[_col_Title.Index].ToolTipText = templateDocument.Note;
			row.Cells[_col_File.Index].Value = templateDocument.FileName;
			row.Cells[_col_Position.Index].Value = templateDocument.Position;
			row.Cells[_col_pdf.Index].Value = templateDocument.IsPdf;
			ColorHelper.TryApply(templateDocument.Color, delegate(Color color)
			{
				row.Cells[_col_Title.Index].Style.ForeColor = color;
			});
			if (templateDocument.FromFileType == 1)
			{
				row.HeaderCell.Value = "*";
				row.Cells[_col_File.Index].Value = "[" + templateDocument.FolderTitle + "]\\" + templateDocument.FileName;
			}
			else if (templateDocument.FromFileType == 2)
			{
				row.HeaderCell.Value = "**";
			}
			if (templateDocument.IsMultiPrint)
			{
				row.Cells[_col_ExportSelectedTab.Index].Value = templateDocument.MultiPrintAssetCode;
			}
		}
	}

	private void Edit()
	{
		DocumentListItemModel selectedRow = _grid.GetSelectedRow<DocumentListItemModel>();
		FolderListItemModel selected = _cbFolders.GetSelected<FolderListItemModel>();
		if (selectedRow != null)
		{
			gd_Template_FileMauBieu_edit obj = MauBieuIoc.Kernel.Get<gd_Template_FileMauBieu_edit>(new IParameter[0]);
			obj.Init(selectedRow.Id, selected.Id);
			obj.SuccessCallBack = delegate
			{
				LoadData();
			};
			obj.Show();
		}
		else
		{
			this.ShowErrorDialog(Res_Warning.ErrorTitle, TemplateRes.NoItemSelected, UIStyle.Red, true, 3000);
        }
	}

	private void btnRename_Click(object sender, EventArgs e)
	{
		DocumentListItemModel selectedRow = _grid.GetSelectedRow<DocumentListItemModel>();
		_cbFolders.GetSelected<FolderListItemModel>();
		if (selectedRow != null)
		{
			if (selectedRow.FromFileType == 1)
			{
                this.ShowWarningDialog(Res_Warning.ConfirmTitle, "Vui lòng vào \"Cài đặt\\Cấu hình\\Mẫu biểu chung\" để đổi tên", UIStyle.Orange, true, 3000);
                return;
			}
			if (selectedRow.FromFileType == 2)
			{
                this.ShowWarningDialog(Res_Warning.ConfirmTitle, "Không thể đổi tên thư mục từ Mẫu biểu chung!", UIStyle.Orange, true, 3000);
                return;
			}
			gd_Template_FileMauBieu_renamefile obj = MauBieuIoc.Kernel.Get<gd_Template_FileMauBieu_renamefile>(new IParameter[0]);
			obj.Init(selectedRow.Id);
			obj.SuccessCallBack = delegate
			{
				LoadData();
			};
			obj.ShowDialog();
		}
		else
		{
            this.ShowErrorDialog(Res_Warning.ErrorTitle, TemplateRes.NoItemSelected, UIStyle.Red, true, 3000);
        }
	}

	private void btnDownload_Click(object sender, EventArgs e)
	{
		DocumentListItemModel selectedDocument = _grid.GetSelectedRow<DocumentListItemModel>();
		if (selectedDocument != null)
		{
			if (selectedDocument.FromFileType == 2)
			{
				this.ShowWarningDialog(Res_Warning.ConfirmTitle, "Không thể tải thư mục từ Mẫu biểu chung", UIStyle.Orange, true, 3000);
                return;
			}
			SaveFileDialog saveFileDialog = new SaveFileDialog();
			saveFileDialog.Filter = "|*" + Path.GetExtension(selectedDocument.FileName);
			saveFileDialog.FileName = selectedDocument.FileName;
			saveFileDialog.FileOk += delegate
			{
				_documentStore.Download(FolderName.Customize, Guid.Parse(selectedDocument.FileId), saveFileDialog.FileName, out var errorMessage);
				if (errorMessage.IsNotNullAndWhiteSpace())
				{
                    this.ShowErrorDialog(Res_Warning.ErrorTitle, errorMessage, UIStyle.Red, true, 3000);
                }
			};
			saveFileDialog.ShowDialog();
		}
		else
		{
			this.ShowErrorDialog(Res_Warning.ErrorTitle, TemplateRes.NoItemSelected, UIStyle.Red, true, 3000);
        }
	}

	private void btnCheckError_Click(object sender, EventArgs e)
	{
		List<DocumentListItemModel> selectedRows = _grid.GetSelectedRows<DocumentListItemModel>();
		if (selectedRows != null && selectedRows.Count > 0)
		{
			if (selectedRows.Exists((DocumentListItemModel q) => q.FromFileType == 2))
			{
				this.ShowErrorDialog(Res_Warning.ErrorTitle, "Không thể kiểm tra lỗi thư mục từ Mẫu biểu chung", UIStyle.Red, true, 3000);
                return;
			}
			FolderListItemModel selected = _cbFolders.GetSelected<FolderListItemModel>();
			gd_Template_FileMauBieu_check_invalid obj = MauBieuIoc.Kernel.Get<gd_Template_FileMauBieu_check_invalid>(new IParameter[0]);
			obj.Init(selected.Id, selectedRows);
			obj.Show();
		}
		else
		{
			this.ShowErrorDialog(Res_Warning.ErrorTitle, TemplateRes.NoItemSelected, UIStyle.Red, true, 3000);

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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.Template.gd_Template_FileMauBieu_manage));
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
		this._btAdd = new Controls.Controls.Button_5491();
		this._btDelete = new Controls.Controls.Button_5491();
		this._btClose = new Controls.Controls.Button_5491();
		this._btEdit = new Controls.Controls.Button_5491();
		this._cbCategories = new Controls.Controls.ComboBox_5491();
		this._cbFolders = new Controls.Controls.ComboBox_5491();
		this._cbGroups = new Controls.Controls.ComboBox_5491();
		this._btCopy = new Controls.Controls.Button_5491();
		this._grid = new Controls.Controls.Grid5491();
		this._col_Title = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._col_File = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._col_ExportSelectedTab = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._col_pdf = new System.Windows.Forms.DataGridViewCheckBoxColumn();
		this._col_Show = new System.Windows.Forms.DataGridViewCheckBoxColumn();
		this._col_Position = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.btnRename = new Controls.Controls.Button_5491();
		this.btnDownload = new Controls.Controls.Button_5491();
		this.btnCheckError = new Controls.Controls.Button_5491();
		((System.ComponentModel.ISupportInitialize)this._grid).BeginInit();
		base.SuspendLayout();
		this._btAdd.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this._btAdd.ButtonType = global::Controls.Controls.ButtonType.Add;
		this._btAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btAdd.Location = new System.Drawing.Point(13, 485);
		this._btAdd.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this._btAdd.Name = "_btAdd";
		this._btAdd.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btAdd.Size = new System.Drawing.Size(84, 32);
		this._btAdd.TabIndex = 1;
		this._btAdd.Text = "&Thêm";
		this._btAdd.Click += new System.EventHandler(_btAdd_Click);
		this._btDelete.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this._btDelete.ButtonType = global::Controls.Controls.ButtonType.Delete;
		this._btDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btDelete.Location = new System.Drawing.Point(191, 485);
		this._btDelete.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this._btDelete.Name = "_btDelete";
		this._btDelete.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btDelete.Size = new System.Drawing.Size(76, 32);
		this._btDelete.TabIndex = 1;
		this._btDelete.Text = "&Xóa";
		this._btDelete.Click += new System.EventHandler(_btDelete_Click);
		this._btClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btClose.ButtonType = global::Controls.Controls.ButtonType.Close;
		this._btClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this._btClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btClose.Location = new System.Drawing.Point(882, 485);
		this._btClose.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this._btClose.Name = "_btClose";
		this._btClose.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btClose.Size = new System.Drawing.Size(87, 32);
		this._btClose.TabIndex = 1;
		this._btClose.Text = "Đón&g";
		this._btClose.Click += new System.EventHandler(_btClose_Click);
		this._btEdit.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this._btEdit.ButtonType = global::Controls.Controls.ButtonType.Edit;
		this._btEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btEdit.Location = new System.Drawing.Point(105, 485);
		this._btEdit.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this._btEdit.Name = "_btEdit";
		this._btEdit.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btEdit.Size = new System.Drawing.Size(78, 32);
		this._btEdit.TabIndex = 1;
		this._btEdit.Text = "&Sửa";
		this._btEdit.Click += new System.EventHandler(_btEdit_Click);
		//this._cbCategories.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cbCategories.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		//this._cbCategories.FormattingEnabled = true;
		this._cbCategories.IsUserChange = false;
		this._cbCategories.Location = new System.Drawing.Point(316, 36);
		this._cbCategories.Name = "_cbCategories";
		this._cbCategories.Optional = "-- Nhóm hồ sơ --";
		this._cbCategories.Size = new System.Drawing.Size(313, 24);
		this._cbCategories.TabIndex = 2;
		this._cbCategories.SelectedIndexChanged += new System.EventHandler(_cbCategories_SelectedIndexChanged);
		this._cbFolders.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		//this._cbFolders.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cbFolders.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		//this._cbFolders.FormattingEnabled = true;
		this._cbFolders.IsUserChange = false;
		this._cbFolders.Location = new System.Drawing.Point(635, 36);
		this._cbFolders.Name = "_cbFolders";
		this._cbFolders.Optional = "-- Hồ sơ --";
		this._cbFolders.Size = new System.Drawing.Size(334, 24);
		this._cbFolders.TabIndex = 2;
		this._cbFolders.SelectedIndexChanged += new System.EventHandler(_cbFolders_SelectedIndexChanged);
		//this._cbGroups.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cbGroups.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		//this._cbGroups.FormattingEnabled = true;
		this._cbGroups.IsUserChange = false;
		this._cbGroups.Location = new System.Drawing.Point(12, 36);
		this._cbGroups.Name = "_cbGroups";
		this._cbGroups.Optional = "-- Menu --";
		this._cbGroups.Size = new System.Drawing.Size(298, 24);
		this._cbGroups.TabIndex = 2;
		this._cbGroups.SelectedIndexChanged += new System.EventHandler(_cbGroup_SelectedIndexChanged);
		this._btCopy.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this._btCopy.ButtonType = global::Controls.Controls.ButtonType.Copy;
		this._btCopy.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btCopy.Location = new System.Drawing.Point(275, 485);
		this._btCopy.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this._btCopy.Name = "_btCopy";
		this._btCopy.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btCopy.Size = new System.Drawing.Size(176, 32);
		this._btCopy.TabIndex = 1;
		this._btCopy.Text = "&Copy từ form khác";
		this._btCopy.Click += new System.EventHandler(_btCopy_Click);
		this._grid.AllowUserToAddRows = false;
		this._grid.AllowUserToDeleteRows = false;
		this._grid.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._grid.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
		this._grid.BackgroundColor = System.Drawing.Color.White;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle.BackColor = Color.FromArgb(235, 243, 255);
        dataGridViewCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this._grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		this._grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this._grid.Columns.AddRange(this._col_Title, this._col_File, this._col_ExportSelectedTab, this._col_pdf, this._col_Show, this._col_Position);
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f);
		dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grid.DefaultCellStyle = dataGridViewCellStyle2;
		this._grid.Location = new System.Drawing.Point(11, 67);
		this._grid.Margin = new System.Windows.Forms.Padding(2);
		this._grid.Name = "_grid";
		this._grid.ReadOnly = true;
		this._grid.RowHeadersWidth = 50;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f);
		dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
        this._grid.RowsDefaultCellStyle = dataGridViewCellStyle3;
        this._grid.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(235, 243, 255); // Dòng chẵn
        this._grid.RowTemplate.Height = 25;
		this._grid.Size = new System.Drawing.Size(958, 407);
		this._grid.TabIndex = 5;
		this._grid.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(_grid_CellDoubleClick);
		this._col_Title.HeaderText = "Tên mẫu biểu";
		this._col_Title.Name = "_col_Title";
		this._col_Title.ReadOnly = true;
		this._col_Title.Resizable = System.Windows.Forms.DataGridViewTriState.True;
		this._col_Title.Width = 205;
		this._col_File.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		this._col_File.HeaderText = "Tên file, thư mục";
		this._col_File.Name = "_col_File";
		this._col_File.ReadOnly = true;
		this._col_ExportSelectedTab.HeaderText = "Xuất";
		this._col_ExportSelectedTab.Name = "_col_ExportSelectedTab";
		this._col_ExportSelectedTab.ReadOnly = true;
		this._col_ExportSelectedTab.Resizable = System.Windows.Forms.DataGridViewTriState.True;
		this._col_ExportSelectedTab.ToolTipText = "Xuất mẫu biểu theo số tab danh sách được chọn";
		this._col_ExportSelectedTab.Width = 70;
		this._col_pdf.HeaderText = "PDF";
		this._col_pdf.Name = "_col_pdf";
		this._col_pdf.ReadOnly = true;
		this._col_pdf.Width = 70;
		this._col_Show.HeaderText = "Hiển thị";
		this._col_Show.Name = "_col_Show";
		this._col_Show.ReadOnly = true;
		this._col_Show.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
		this._col_Show.Width = 70;
		this._col_Position.HeaderText = "Vị trí";
		this._col_Position.Name = "_col_Position";
		this._col_Position.ReadOnly = true;
		this._col_Position.Width = 70;
		this.btnRename.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.btnRename.ButtonType = global::Controls.Controls.ButtonType.Edit;
		this.btnRename.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnRename.Location = new System.Drawing.Point(459, 485);
		this.btnRename.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this.btnRename.Name = "btnRename";
		this.btnRename.Size = new System.Drawing.Size(110, 32);
		this.btnRename.TabIndex = 6;
		this.btnRename.Text = "Đổi tên file";
		this.btnRename.Click += new System.EventHandler(btnRename_Click);
		this.btnDownload.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.btnDownload.ButtonType = global::Controls.Controls.ButtonType.Download;
		this.btnDownload.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnDownload.Location = new System.Drawing.Point(578, 485);
		this.btnDownload.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this.btnDownload.Name = "btnDownload";
		this.btnDownload.Size = new System.Drawing.Size(110, 32);
		this.btnDownload.TabIndex = 7;
		this.btnDownload.Text = "Tải xuống";
		this.btnDownload.Click += new System.EventHandler(btnDownload_Click);
		this.btnCheckError.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.btnCheckError.ButtonType = global::Controls.Controls.ButtonType.Check;
		this.btnCheckError.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnCheckError.Location = new System.Drawing.Point(697, 485);
		this.btnCheckError.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this.btnCheckError.Name = "btnCheckError";
		this.btnCheckError.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this.btnCheckError.Size = new System.Drawing.Size(120, 32);
		this.btnCheckError.TabIndex = 8;
		this.btnCheckError.Text = "Check lỗi";
		this.btnCheckError.Click += new System.EventHandler(btnCheckError_Click);
		base.AcceptButton = this._btAdd;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
		base.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
		base.CancelButton = this._btClose;
		base.ClientSize = new System.Drawing.Size(981, 530);
		base.Controls.Add(this.btnCheckError);
		base.Controls.Add(this.btnDownload);
		base.Controls.Add(this.btnRename);
		base.Controls.Add(this._grid);
		base.Controls.Add(this._cbGroups);
		base.Controls.Add(this._cbFolders);
		base.Controls.Add(this._cbCategories);
		base.Controls.Add(this._btClose);
		base.Controls.Add(this._btCopy);
		base.Controls.Add(this._btDelete);
		base.Controls.Add(this._btEdit);
		base.Controls.Add(this._btAdd);
		base.Name = "f_template_document_list";
		this.Text = "Quản lý mẫu biểu";
		base.Load += new System.EventHandler(f_template_document_list_Load);
		((System.ComponentModel.ISupportInitialize)this._grid).EndInit();
		base.ResumeLayout(false);
	}
}
