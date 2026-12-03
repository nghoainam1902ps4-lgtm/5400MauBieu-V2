using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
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

public class gd_Template_FileMauBieu_edit : BaseForm
{
	private int _isFromFileType;

	private string _selectedId;

	private bool _hasLoad;

	private bool _suppressFileFromChanged;

	private IDocumentStore _documentStore;

	private FormHelper<DocumentEditModel> _formHelper;

	private ITemplateDocumentService _templateDocumentService;

	private IContainer components;

	private Btn_Switch _cbIsShow;

	private TextBox_5491 _txtFileName;

	private TextBox_5491 _txtAttributeName;

	private Button_5491 _btClose;

	private Button_5491 _btSelectFile;

	private Button_5491 _btSave;

	private TextBox_5491 _txtPosition;

	private Btn_Switch _cbViewPdf;

	private Button_5491 _btDownload;

	private ComboBox_5491 _cb_FileFrom;

	private TextBox_5491 _txtColor;

	private Button_5491 _btColor;

	private TextBox_MB _txt_Note;

	private LabelMB _label1;

	private Btn_Switch cbAddBreackLine;

	private Btn_Switch cbMultiPrint;

	private ComboBox_5491 cbbMultiPrintAssetCode;

	public EventHandler SuccessCallBack { get; set; }

	public gd_Template_FileMauBieu_edit(ITemplateDocumentService templateDocumentService, IDocumentStore documentStore)
	{
		InitializeComponent();
		_documentStore = documentStore;
		_templateDocumentService = templateDocumentService;
		_formHelper = new FormHelper<DocumentEditModel>();
	}

	public void Init(Guid documentId, Guid folderId)
	{
		_formHelper.Map(_txtAttributeName, (DocumentEditModel m) => m.Title).Map(_txtFileName, (DocumentEditModel m) => m.FileName).Map(_cbIsShow, (DocumentEditModel m) => m.Show)
			.Map(_txtPosition, (DocumentEditModel m) => m.Position)
			.Map(_cbViewPdf, (DocumentEditModel m) => m.IsPdf)
			.Map(_txtColor, (DocumentEditModel m) => m.Color)
			.Map(_txt_Note, (DocumentEditModel m) => m.Note);
		DocumentEditModel model = _templateDocumentService.GetUpdateTemplateDocument(FormCore.User, documentId);
		_selectedId = model.FileId;
		_isFromFileType = model.FromFileType;
		cbAddBreackLine.Checked = model.IsShowBreakLine;
		if (folderId != Guid.Empty)
		{
			List<AssetCategoryListItemModel> assetCategoryFromFolderId = _templateDocumentService.GetAssetCategoryFromFolderId(FormCore.User, folderId);
			cbbMultiPrintAssetCode.DataSource = assetCategoryFromFolderId;
			cbMultiPrint.Checked = model.IsMultiPrint;
			if (model.IsMultiPrint)
			{
				AssetCategoryListItemModel assetCategoryListItemModel = assetCategoryFromFolderId.FirstOrDefault((AssetCategoryListItemModel q) => q.Code.ToLower() == model.MultiPrintAssetCode.ToLower());
				if (assetCategoryListItemModel != null)
				{
					cbbMultiPrintAssetCode.SelectedValue = assetCategoryListItemModel.Id;
				}
			}
		}
		if (model.FromFileType == FileFrom.Local.GetId())
		{
			string fileName = model.FileName;
			if (fileName == null || !fileName.Contains("/"))
			{
				string fileName2 = model.FileName;
				if (fileName2 == null || !fileName2.Contains("\\"))
				{
					goto IL_0352;
				}
			}
			FileInfo fileInfo = new FileInfo(model.FileName);
			model.FileName = fileInfo.Name;
		}
		goto IL_0352;
		IL_0352:
		_formHelper.Model = model;
	}

	private void f_template_document_edit_Load(object sender, EventArgs e)
	{
		_suppressFileFromChanged = true; // chặn sự kiện khi set SelectedIndex bằng code
		if (_formHelper.Model.FromFileType == 1)
		{
			_cb_FileFrom.SelectedIndex = FileFrom.Server.GetId();
		}
		else if (_formHelper.Model.FromFileType == 2)
		{
			_cb_FileFrom.SelectedIndex = FileFrom.SeverFolder.GetId();
		}
		else
		{
			_cb_FileFrom.SelectedIndex = FileFrom.Local.GetId();
		}
		_suppressFileFromChanged = false; // mở lại sự kiện cho người dùng
		_hasLoad = true; // đánh dấu đã load xong để lần thay đổi của người dùng sẽ áp dụng logic xóa
		ColorHelper.TryApply(_formHelper.Model.Color, delegate(Color color)
		{
			_txtColor.ForeColor = color;
		});
	}

	public void _cb_FileFrom_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (_suppressFileFromChanged)
		{
			return; // bỏ qua sự kiện phát sinh trong lúc khởi tạo
		}
		if (_cb_FileFrom.SelectedIndex == FileFrom.SeverFolder.GetId())
		{
			_txtFileName.Label = "Tên thư mục";
			_btSelectFile.Text = "Chọn t.mục";
			_btSelectFile.ButtonType = ButtonType.List;
			_btDownload.Enabled = false;
		}
		else
		{
			_txtFileName.Label = "Chọn file";
			_btSelectFile.Text = "Chọn file     ";
			_btSelectFile.ButtonType = ButtonType.Attach_File;
			_btDownload.Enabled = true;
		}
		if (_hasLoad)
		{
			// Chỉ xóa khi người dùng thật sự đổi nguồn file khác với model ban đầu
			if (_cb_FileFrom.SelectedIndex != _formHelper.Model.FromFileType)
			{
				_txtFileName.Text = null;
			}
		}
		_hasLoad = true;
	}

	private void _btSelectFile_Click(object sender, EventArgs e)
	{
		if (_cb_FileFrom.SelectedIndex == FileFrom.Local.GetId())
		{
			OpenFileDialog openFileDialog = new OpenFileDialog
			{
				Multiselect = false,
				RestoreDirectory = true,
				Filter = "Chọn file|*.*"
			};
			if (openFileDialog.ShowDialog() == DialogResult.OK)
			{
				_txtFileName.Text = openFileDialog.FileName;
			}
			return;
		}
		IDocViewer docViewer = MauBieuIoc.Kernel.Get<IDocViewer>(new IParameter[0]);
		string projectName = "Dự án";
		docViewer.IsSelectFileMode = _cb_FileFrom.SelectedIndex == FileFrom.Server.GetId();
		docViewer.IsSelectFoldelMode = _cb_FileFrom.SelectedIndex == FileFrom.SeverFolder.GetId();
		if (docViewer.ShowDialog(projectName) != DialogResult.OK)
		{
			return;
		}
		if (_cb_FileFrom.SelectedIndex == FileFrom.SeverFolder.GetId())
		{
			if (!docViewer.SelectedFolderId.HasValue)
			{
				//ShowMessage("Vui lòng chọn thư mục cụ thể!");
				this.ShowInfoDialog2("Vui lòng chọn thư mục cụ thể!");
				return;
			}
			_txtFileName.Text = docViewer.SelectedFolderName;
			_selectedId = docViewer.SelectedFolderId?.ToString();
		}
		else
		{
			_txtFileName.Text = docViewer.SelectedName;
			_selectedId = docViewer.SelectedFileId;
		}
	}

	private void _btColor_Click(object sender, EventArgs e)
	{
		ColorDialog colorDialog = new ColorDialog();
		if (colorDialog.ShowDialog() == DialogResult.OK)
		{
			_txtColor.ForeColor = colorDialog.Color;
			_txtColor.Text = colorDialog.Color.ToArgb().ToString();
		}
	}

	private void _btSave_Click(object sender, EventArgs e)
	{
		DocumentEditModel model = _formHelper.Model;
		string text = _txtFileName.Text;
		if (model.FromFileType != _isFromFileType)
		{
			model.HasChangedFile = true;
		}
		model.IsShowBreakLine = cbAddBreackLine.Checked;
		model.IsMultiPrint = cbMultiPrint.Checked;
		if (cbMultiPrint.Checked)
		{
			if (!(cbbMultiPrintAssetCode.SelectedItem is AssetCategoryListItemModel assetCategoryListItemModel))
			{
				//ShowMessage("Vui lòng chọn danh sách cần xuất mẫu biểu!");
                this.ShowInfoDialog2("Vui lòng chọn danh sách cần xuất mẫu biểu!");
                return;
			}
			model.MultiPrintAssetCode = assetCategoryListItemModel.Code;
		}
		else
		{
			model.MultiPrintAssetCode = string.Empty;
		}
		if (_cb_FileFrom.SelectedIndex == FileFrom.Local.GetId())
		{
			if (!string.IsNullOrEmpty(text) && (text.Contains("/") || text.Contains("\\")))
			{
				FileInfo fileInfo = new FileInfo(text);
				if (!fileInfo.Exists)
				{
					//ShowMessage(Res_ValidationMessage.NotFoundData);
					this.ShowInfoDialog2(Res_Messages.NoData, Res_ValidationMessage.NotFoundData);
                    return;
				}
				model.HasChangedFile = true;
				model.FileName = fileInfo.Name;
				if (!(fileInfo.Extension.ToLower() == ".doc") && !(fileInfo.Extension.ToLower() == ".docx"))
				{
					_ = fileInfo.Extension.ToLower() == ".docm";
				}
				model.FileData = FileHelper.ReadFile(fileInfo.FullName, out var status);
				switch (status)
				{
				case FileStatus.Opening:
					//ShowMessage(TemplateRes.FileOpening);
                        this.ShowWarningDialog(Res_Warning.ConfirmTitle, TemplateRes.FileOpening, UIStyle.Orange, true, 3000);
                       return;
				case FileStatus.Error:
					//ShowMessage(TemplateRes.FileError);
                        this.ShowWarningDialog(Res_Warning.ConfirmTitle, TemplateRes.FileError, UIStyle.Orange, true, 3000);
						return;
				}
			}
			model.FromFileType = FileFrom.Local.GetId();
		}
		else
		{
			if (string.IsNullOrWhiteSpace(_selectedId))
			{
				//ShowMessage("Vui lòng chọn " + _txtFileName.Label);
                this.ShowWarningDialog(Res_Warning.ConfirmTitle, "Vui lòng chọn " + _txtFileName.Label, UIStyle.Orange, true, 5000);
                return;
			}
			model.FromFileType = _cb_FileFrom.SelectedIndex;
			model.FileId = _selectedId;
		}
		ResponseModel responseModel = _templateDocumentService.UpdateTemplateDocument(FormCore.User, model);
		if (responseModel.Status != Status.Success)
		{
			this.ShowErrorDialog(Res_Warning.ErrorTitle, responseModel.Message, UIStyle.Red, true, 3000);
            //ShowMessage(responseModel.Message);
			return;
		}
		_documentStore.DeleteTempDocuments();
		SuccessCallBack?.Invoke(this, null);
		Close();
	}

	private void _btDownload_Click(object sender, EventArgs e)
	{
		if (_cb_FileFrom.SelectedIndex >= FileFrom.Server.GetId())
		{
			//ShowMessage(TemplateRes.CantNotEditContentFile);
			this.ShowErrorDialog(Res_Warning.ErrorTitle, TemplateRes.CantNotEditContentFile, UIStyle.Red, true, 3000);

            return;
		}
		string text = _txtFileName.Text;
		if (string.IsNullOrEmpty(text))
		{
			this.ShowErrorDialog(Res_Warning.ErrorTitle, TemplateRes.NoHasFile, UIStyle.Red, true, 3000);
            //ShowMessage(TemplateRes.NoHasFile);
			return;
		}
		if (!text.Contains("/") && !text.Contains("\\"))
		{
			if (string.IsNullOrEmpty(_formHelper.Model.FileId))
			{
				//ShowMessage(TemplateRes.NotFoundTheFile);
                this.ShowErrorDialog(Res_Warning.ErrorTitle, TemplateRes.NotFoundTheFile, UIStyle.Red, true, 3000);

                return;
			}
			text = _documentStore.Download(FolderName.Temp, Guid.Parse(_formHelper.Model.FileId), _formHelper.Model.FileName, out var errorMessage);
			if (!string.IsNullOrEmpty(errorMessage))
			{
				//ShowMessage(errorMessage);
                this.ShowErrorDialog(Res_Warning.ErrorTitle, errorMessage, UIStyle.Red, true, 3000);
                return;
			}
			_txtFileName.Text = text;
		}
		if (!File.Exists(text))
		{
			//ShowMessage(TemplateRes.NotFoundTheFile);
            this.ShowErrorDialog(Res_Warning.ErrorTitle, TemplateRes.NotFoundTheFile, UIStyle.Red, true, 3000);
        }
		else if (FileHelper.IsSafeToOpen(text))
		{
			Process.Start(text);
		}
	}

	private void _btClose_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void cbMultiPrint_CheckedChanged(object sender, EventArgs e)
	{
		cbbMultiPrintAssetCode.Visible = cbMultiPrint.Checked;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.Template.gd_Template_FileMauBieu_edit));
		this._cbIsShow = new Controls.Controls.Btn_Switch();
		this._txtFileName = new Controls.Controls.TextBox_5491();
		this._txtAttributeName = new Controls.Controls.TextBox_5491();
		this._btClose = new Controls.Controls.Button_5491();
		this._btSelectFile = new Controls.Controls.Button_5491();
		this._btSave = new Controls.Controls.Button_5491();
		this._txtPosition = new Controls.Controls.TextBox_5491();
		this._cbViewPdf = new Controls.Controls.Btn_Switch();
		this._btDownload = new Controls.Controls.Button_5491();
		this._cb_FileFrom = new Controls.Controls.ComboBox_5491();
		this._txtColor = new Controls.Controls.TextBox_5491();
		this._btColor = new Controls.Controls.Button_5491();
		this._txt_Note = new Controls.Controls.TextBox_MB();
		this._label1 = new Controls.Controls.LabelMB();
		this.cbAddBreackLine = new Controls.Controls.Btn_Switch();
		this.cbMultiPrint = new Controls.Controls.Btn_Switch();
        this.cbbMultiPrintAssetCode = new Controls.Controls.ComboBox_5491();
		base.SuspendLayout();
		this._cbIsShow.Checked = false;
		this._cbIsShow.Label = "Hiển thị";
		this._cbIsShow.Location = new System.Drawing.Point(12, 392);
		this._cbIsShow.Margin = new System.Windows.Forms.Padding(4);
		this._cbIsShow.Name = "_cbIsShow";
		this._cbIsShow.Size = new System.Drawing.Size(116, 24);
		this._cbIsShow.TabIndex = 4;
		this._txtFileName.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._txtFileName.HideLabel = false;
		this._txtFileName.Label = "Tên file";
		this._txtFileName.Location = new System.Drawing.Point(13, 142);
		this._txtFileName.Margin = new System.Windows.Forms.Padding(4);
		this._txtFileName.Name = "_txtFileName";
		this._txtFileName.ReadOnly = true;
		this._txtFileName.Size = new System.Drawing.Size(365, 60);
		this._txtFileName.TabIndex = 1;
		this._txtFileName.UseSystemPasswordChar = false;
		this._txtAttributeName.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._txtAttributeName.HideLabel = false;
		this._txtAttributeName.Label = "Tên biểu mẫu";
		this._txtAttributeName.Location = new System.Drawing.Point(13, 0);
		this._txtAttributeName.Margin = new System.Windows.Forms.Padding(4);
		this._txtAttributeName.Name = "_txtAttributeName";
		this._txtAttributeName.ReadOnly = false;
		this._txtAttributeName.Size = new System.Drawing.Size(593, 60);
		this._txtAttributeName.TabIndex = 0;
		this._txtAttributeName.UseSystemPasswordChar = false;
		this._btClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btClose.ButtonType = global::Controls.Controls.ButtonType.Close;
		this._btClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this._btClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btClose.Location = new System.Drawing.Point(521, 450);
		this._btClose.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this._btClose.Name = "_btClose";
		this._btClose.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btClose.Size = new System.Drawing.Size(85, 32);
		this._btClose.TabIndex = 7;
		this._btClose.Text = "Đón&g";
		this._btClose.Click += new System.EventHandler(_btClose_Click);
		this._btSelectFile.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this._btSelectFile.ButtonType = global::Controls.Controls.ButtonType.Attach_File;
		this._btSelectFile.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btSelectFile.Location = new System.Drawing.Point(386, 172);
		this._btSelectFile.Margin = new System.Windows.Forms.Padding(4);
		this._btSelectFile.Name = "_btSelectFile";
		this._btSelectFile.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btSelectFile.Size = new System.Drawing.Size(135, 29);
		this._btSelectFile.TabIndex = 2;
		this._btSelectFile.Text = "Chọn file     ";
		this._btSelectFile.Click += new System.EventHandler(_btSelectFile_Click);
		this._btSave.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btSave.ButtonType = global::Controls.Controls.ButtonType.Done;
		this._btSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btSave.Location = new System.Drawing.Point(436, 450);
		this._btSave.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this._btSave.Name = "_btSave";
		this._btSave.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btSave.Size = new System.Drawing.Size(77, 32);
		this._btSave.TabIndex = 6;
		this._btSave.Text = "&Lưu";
		this._btSave.Click += new System.EventHandler(_btSave_Click);
		this._txtPosition.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._txtPosition.HideLabel = false;
		this._txtPosition.Label = "Vị trí hiển thị";
		this._txtPosition.Location = new System.Drawing.Point(12, 266);
		this._txtPosition.Margin = new System.Windows.Forms.Padding(4);
		this._txtPosition.Name = "_txtPosition";
		this._txtPosition.ReadOnly = false;
		this._txtPosition.Size = new System.Drawing.Size(297, 60);
		this._txtPosition.TabIndex = 3;
		this._txtPosition.UseSystemPasswordChar = false;
		this._cbViewPdf.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this._cbViewPdf.Checked = false;
		this._cbViewPdf.Label = "Hiển thị dạng PDF?";
		this._cbViewPdf.Location = new System.Drawing.Point(368, 392);
		this._cbViewPdf.Margin = new System.Windows.Forms.Padding(4);
		this._cbViewPdf.Name = "_cbViewPdf";
		this._cbViewPdf.Size = new System.Drawing.Size(191, 24);
		this._cbViewPdf.TabIndex = 5;
		this._btDownload.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this._btDownload.ButtonType = global::Controls.Controls.ButtonType.Edit;
		this._btDownload.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btDownload.Location = new System.Drawing.Point(529, 172);
		this._btDownload.Margin = new System.Windows.Forms.Padding(4);
		this._btDownload.Name = "_btDownload";
		this._btDownload.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btDownload.Size = new System.Drawing.Size(77, 29);
		this._btDownload.TabIndex = 2;
		this._btDownload.Text = "Sửa";
		this._btDownload.Click += new System.EventHandler(_btDownload_Click);
		this._cb_FileFrom.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		//this._cb_FileFrom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cb_FileFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		//this._cb_FileFrom.FormattingEnabled = true;
		this._cb_FileFrom.IsUserChange = false;
		this._cb_FileFrom.AddRange(new object[3] { "Chọn file từ máy tính", "Chọn file từ Mẫu biểu chung", "Chọn thư mục từ Mẫu biểu chung" });
		this._cb_FileFrom.Location = new System.Drawing.Point(13, 114);
		this._cb_FileFrom.Name = "_cb_FileFrom";
		this._cb_FileFrom.Optional = null;
		this._cb_FileFrom.Size = new System.Drawing.Size(593, 28);
		this._cb_FileFrom.TabIndex = 9;
		this._cb_FileFrom.SelectedIndexChanged += new System.EventHandler(_cb_FileFrom_SelectedIndexChanged);
		this._txtColor.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._txtColor.HideLabel = false;
		this._txtColor.Label = "Màu chữ";
		this._txtColor.Location = new System.Drawing.Point(12, 204);
		this._txtColor.Margin = new System.Windows.Forms.Padding(4);
		this._txtColor.Name = "_txtColor";
		this._txtColor.ReadOnly = false;
		this._txtColor.Size = new System.Drawing.Size(469, 60);
		this._txtColor.TabIndex = 3;
		this._txtColor.UseSystemPasswordChar = false;
		this._btColor.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this._btColor.ButtonType = global::Controls.Controls.ButtonType.Color;
		this._btColor.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btColor.Location = new System.Drawing.Point(490, 234);
		this._btColor.Margin = new System.Windows.Forms.Padding(4);
		this._btColor.Name = "_btColor";
		this._btColor.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btColor.Size = new System.Drawing.Size(116, 29);
		this._btColor.TabIndex = 2;
		this._btColor.Text = "Chọn màu";
		this._btColor.Click += new System.EventHandler(_btColor_Click);
		this._txt_Note.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._txt_Note.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txt_Note.Label = null;
		this._txt_Note.Location = new System.Drawing.Point(12, 359);
		this._txt_Note.Name = "_txt_Note";
		this._txt_Note.Size = new System.Drawing.Size(593, 26);
		this._txt_Note.TabIndex = 12;
		this._label1.AutoSize = true;
		this._label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._label1.Location = new System.Drawing.Point(8, 336);
		this._label1.Name = "_label1";
		this._label1.Size = new System.Drawing.Size(64, 20);
		this._label1.TabIndex = 11;
		this._label1.Text = "Ghi chú";
		this.cbAddBreackLine.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.cbAddBreackLine.Checked = false;
		this.cbAddBreackLine.Label = "Tạo đường phân cách";
		this.cbAddBreackLine.Location = new System.Drawing.Point(319, 302);
		this.cbAddBreackLine.Margin = new System.Windows.Forms.Padding(4);
		this.cbAddBreackLine.Name = "cbAddBreackLine";
		this.cbAddBreackLine.Size = new System.Drawing.Size(288, 24);
		this.cbAddBreackLine.TabIndex = 13;
		this.cbMultiPrint.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.cbMultiPrint.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f);
		this.cbMultiPrint.Location = new System.Drawing.Point(12, 394);
		this.cbMultiPrint.Name = "cbMultiPrint";
		this.cbMultiPrint.Size = new System.Drawing.Size(263, 52);
		this.cbMultiPrint.TabIndex = 14;
		this.cbMultiPrint.Label = "Xuất mẫu biểu theo\n danh sách được chọn";
		//this.cbMultiPrint.UseVisualStyleBackColor = true;
		this.cbMultiPrint.Visible = true;
		this.cbMultiPrint.CheckedChanged += new System.EventHandler(cbMultiPrint_CheckedChanged);
		this.cbbMultiPrintAssetCode.Anchor = System.Windows.Forms.AnchorStyles.Bottom |  System.Windows.Forms.AnchorStyles.Right;
		this.cbbMultiPrintAssetCode.DisplayMember = "Title";
		//this.cbbMultiPrintAssetCode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cbbMultiPrintAssetCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		//this.cbbMultiPrintAssetCode.FormattingEnabled = true;
		this.cbbMultiPrintAssetCode.IsUserChange = false;
		this.cbbMultiPrintAssetCode.AddRange(new object[3] { "Chọn file từ máy tính", "Chọn file từ Mẫu biểu chung", "Chọn thư mục từ Mẫu biểu chung" });
		this.cbbMultiPrintAssetCode.Location = new System.Drawing.Point(283, 405);
		this.cbbMultiPrintAssetCode.Name = "cbbMultiPrintAssetCode";
		this.cbbMultiPrintAssetCode.Optional = null;
		this.cbbMultiPrintAssetCode.Size = new System.Drawing.Size(323, 28);
		this.cbbMultiPrintAssetCode.TabIndex = 15;
		this.cbbMultiPrintAssetCode.ValueMember = "Id";
		this.cbbMultiPrintAssetCode.Visible = false;
		base.AcceptButton = this._btSave;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
		base.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
		base.CancelButton = this._btClose;
		base.ClientSize = new System.Drawing.Size(619, 496);
		base.Controls.Add(this.cbbMultiPrintAssetCode);
		base.Controls.Add(this.cbMultiPrint);
		base.Controls.Add(this.cbAddBreackLine);
		base.Controls.Add(this._txt_Note);
		base.Controls.Add(this._label1);
		base.Controls.Add(this._cb_FileFrom);
		base.Controls.Add(this._cbViewPdf);
		base.Controls.Add(this._txtColor);
		base.Controls.Add(this._txtPosition);
		base.Controls.Add(this._cbIsShow);
		base.Controls.Add(this._txtFileName);
		base.Controls.Add(this._txtAttributeName);
		base.Controls.Add(this._btClose);
		base.Controls.Add(this._btDownload);
		base.Controls.Add(this._btColor);
		base.Controls.Add(this._btSelectFile);
		base.Controls.Add(this._btSave);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.Name = "f_template_document_edit";
		this.Text = "Sửa mẫu biểu";
		base.Load += new System.EventHandler(f_template_document_edit_Load);
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
