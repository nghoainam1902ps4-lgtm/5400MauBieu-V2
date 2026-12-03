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
using Models.Helpers;
using Models.Interfaces.Template;
using Models.Models.Core;
using Models.Models.Template;
using Models.ResourceFiles.Messages;
using Sunny.UI;

namespace GD.Template;

public class gd_Template_FileMauBieu_add : BaseForm
{
    private Guid _selectedId;

    private Guid _folderId;

    private FormHelper<DocumentCreateModel> _formHelper;

    private ITemplateDocumentService _templateDocumentService;

    private IContainer components;

    private Button_5491 _btSave;

    private Button_5491 _btClose;

    private TextBox_5491 _txtAttributeName;

    private Btn_Switch _cbIsShow;

    private TextBox_5491 _txtFileName;

    private Button_5491 _btSelectFile;

    private TextBox_5491 _txtPosition;

    private Btn_Switch _cbViewPdf;

    private ComboBox_5491 _cbSelectList;

    private TextBox_5491 _txtColor;

    private Button_5491 _btColor;

    private LabelMB _label1;

    private TextBox_MB _txt_Note;

    private Btn_Switch cbAddBreackLine;

    private Btn_Switch cbMultiPrint;

    private ComboBox_5491 cbbMultiPrintAssetCode;

    public EventHandler SuccessCallBack { get; set; }

    public gd_Template_FileMauBieu_add(ITemplateDocumentService templateDocumentService)
    {
        InitializeComponent();
        _templateDocumentService = templateDocumentService;
        _formHelper = new FormHelper<DocumentCreateModel>();
    }

    public void Init(Guid folderId, int nextPosition)
    {
        _cbIsShow.Checked = true;
        _txtPosition.Text = nextPosition.ToString();
        _folderId = folderId;
        if (folderId != Guid.Empty)
        {
            List<AssetCategoryListItemModel> assetCategoryFromFolderId = _templateDocumentService.GetAssetCategoryFromFolderId(FormCore.User, folderId);
            cbbMultiPrintAssetCode.DataSource = assetCategoryFromFolderId;
        }
        _formHelper.Model.FolderId = folderId;
        _formHelper.Map(_txtAttributeName, (DocumentCreateModel m) => m.Title).Map(_txtFileName, (DocumentCreateModel m) => m.FileName).Map(_cbIsShow, (DocumentCreateModel m) => m.Show)
            .Map(_txtPosition, (DocumentCreateModel m) => m.Position)
            .Map(_cbViewPdf, (DocumentCreateModel m) => m.IsPdf)
            .Map(_txt_Note, (DocumentCreateModel m) => m.Note);
    }

    private void f_template_document_Load(object sender, EventArgs e)
    {
        _cbSelectList.SelectedIndex = 0;
    }

    private void _btSelectFile_Click(object sender, EventArgs e)
    {
        if (_cbSelectList.SelectedIndex == 0)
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
        docViewer.IsSelectFileMode = _cbSelectList.SelectedIndex == 1;
        docViewer.IsSelectFoldelMode = _cbSelectList.SelectedIndex == 2;
        string projectName = "Dự án";
        if (docViewer.ShowDialog(projectName) == DialogResult.OK)
        {
            if (_cbSelectList.SelectedIndex == 2)
            {
                _txtFileName.Text = docViewer.SelectedFolderName;
                _selectedId = docViewer.SelectedFolderId.Value;
            }
            else
            {
                _txtFileName.Text = docViewer.SelectedName;
                _selectedId = Guid.Parse(docViewer.SelectedFileId);
            }
        }
    }

    private void _btColor_Click(object sender, EventArgs e)
    {
        DocumentCreateModel model = _formHelper.Model;
        ColorDialog colorDialog = new ColorDialog();
        if (colorDialog.ShowDialog() == DialogResult.OK)
        {
            _txtColor.Text = colorDialog.Color.ToArgb().ToString();
            _txtColor.ForeColor = colorDialog.Color;
        }
        model.Color = _txtColor.Text.ToString();
    }

    private void _cbSelectList_SelectedIndexChanged(object sender, EventArgs e)
    {
        _ = _formHelper.Model;
        if (_cbSelectList.SelectedIndex == 2)
        {
            _txtFileName.Label = "Tên thư mục";
            _btSelectFile.Text = "Chọn t.mục";
            _btSelectFile.ButtonType = ButtonType.List;
        }
        else
        {
            _txtFileName.Label = "Chọn file";
            _btSelectFile.Text = "Chọn file     ";
            _btSelectFile.ButtonType = ButtonType.Attach_File;
        }
        _txtFileName.Text = null;
    }

    private void _btSave_Click(object sender, EventArgs e)
    {
        DocumentCreateModel model = _formHelper.Model;
        model.IsShowBreakLine = cbAddBreackLine.Checked;
        model.IsMultiPrint = cbMultiPrint.Checked;
        if (cbMultiPrint.Checked)
        {
            if (!(cbbMultiPrintAssetCode.SelectedItem is AssetCategoryListItemModel assetCategoryListItemModel))
            {
                //ShowMessage("Vui lòng chọn danh sách cần xuất mẫu biểu!");
                this.ShowInfoDialog2("Thông báo", "Vui lòng chọn danh sách cần xuất mẫu biểu!");
                return;
            }
            model.MultiPrintAssetCode = assetCategoryListItemModel.Code;
        }
        else
        {
            model.MultiPrintAssetCode = string.Empty;
        }
        if (!string.IsNullOrEmpty(_txtFileName.Text))
        {
            if (_cbSelectList.SelectedIndex == 0)
            {
                DirectoryInfo directoryInfo = new DirectoryInfo(PathHelper.MapPath("MauHoSo"));
                if (!directoryInfo.Exists)
                {
                    directoryInfo.Create();
                }
                FileInfo fileInfo = new FileInfo(_txtFileName.Text.ToString());
                if (fileInfo.Exists)
                {
                    model.FileName = fileInfo.Name;
                    model.FileData = File.ReadAllBytes(fileInfo.FullName);
                }
            }
            else
            {
                FileInfo fileInfo2 = new FileInfo(_txtFileName.Text.ToString());
                model.FileName = fileInfo2.Name;
                model.FileId = _selectedId;
            }
            model.FromFileType = _cbSelectList.SelectedIndex;
        }
        if (_selectedId == Guid.Empty)
        {
            _ = _cbSelectList.SelectedIndex;
        }
        ResponseModel responseModel = _templateDocumentService.CreateTemplateDocument(FormCore.User, model);
        if (responseModel.Status == Status.Success)
        {
            SuccessCallBack?.Invoke(this, null);
            this.ShowSuccessTip(Res_Messages.Complete);
            Close();
        }
        else
        {
            //ShowMessage(responseModel.Message);
            this.ShowErrorDialog(Res_Warning.ErrorTitle, responseModel.Message, UIStyle.Red, true, 3000);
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
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.Template.gd_Template_FileMauBieu_add));
        this._cbIsShow = new Controls.Controls.Btn_Switch();
        this._txtFileName = new Controls.Controls.TextBox_5491();
        this._txtAttributeName = new Controls.Controls.TextBox_5491();
        this._btClose = new Controls.Controls.Button_5491();
        this._btSave = new Controls.Controls.Button_5491();
        this._btSelectFile = new Controls.Controls.Button_5491();
        this._txtPosition = new Controls.Controls.TextBox_5491();
        this._cbViewPdf = new Controls.Controls.Btn_Switch();
        this._cbSelectList = new Controls.Controls.ComboBox_5491();
        this._txtColor = new Controls.Controls.TextBox_5491();
        this._btColor = new Controls.Controls.Button_5491();
        this._label1 = new Controls.Controls.LabelMB();
        this._txt_Note = new Controls.Controls.TextBox_MB();
        this.cbAddBreackLine = new Controls.Controls.Btn_Switch();
        this.cbMultiPrint = new Controls.Controls.Btn_Switch();
        this.cbbMultiPrintAssetCode = new Controls.Controls.ComboBox_5491();
        base.SuspendLayout();
        this._cbIsShow.Checked = false;
        this._cbIsShow.Label = "Hiển thị";
        this._cbIsShow.Location = new System.Drawing.Point(12, 392);
        this._cbIsShow.Margin = new System.Windows.Forms.Padding(4);
        this._cbIsShow.Name = "_cbIsShow";
        this._cbIsShow.Size = new System.Drawing.Size(126, 24);
        this._cbIsShow.TabIndex = 4;
        this._txtFileName.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.None;
        this._txtFileName.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None;
        this._txtFileName.HideLabel = false;
        this._txtFileName.Label = "Tên file";
        this._txtFileName.Location = new System.Drawing.Point(13, 142);
        this._txtFileName.Margin = new System.Windows.Forms.Padding(4);
        this._txtFileName.Name = "_txtFileName";
        this._txtFileName.ReadOnly = true;
        this._txtFileName.Size = new System.Drawing.Size(451, 60);
        this._txtFileName.TabIndex = 1;
        this._txtFileName.UseSystemPasswordChar = false;
        this._txtAttributeName.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.None;
        this._txtAttributeName.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None;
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
        this._btClose.Location = new System.Drawing.Point(520, 450);
        this._btClose.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
        this._btClose.Name = "_btClose";
        this._btClose.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
        this._btClose.Size = new System.Drawing.Size(86, 32);
        this._btClose.TabIndex = 7;
        this._btClose.Text = "Đón&g";
        this._btClose.Click += new System.EventHandler(_btClose_Click);
        this._btSave.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
        this._btSave.ButtonType = global::Controls.Controls.ButtonType.Done;
        this._btSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this._btSave.Location = new System.Drawing.Point(436, 450);
        this._btSave.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
        this._btSave.Name = "_btSave";
        this._btSave.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
        this._btSave.Size = new System.Drawing.Size(76, 32);
        this._btSave.TabIndex = 6;
        this._btSave.Text = "&Lưu";
        this._btSave.Click += new System.EventHandler(_btSave_Click);
        this._btSelectFile.ButtonType = global::Controls.Controls.ButtonType.Attach_File;
        this._btSelectFile.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this._btSelectFile.Location = new System.Drawing.Point(472, 172);
        this._btSelectFile.Margin = new System.Windows.Forms.Padding(4);
        this._btSelectFile.Name = "_btSelectFile";
        this._btSelectFile.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
        this._btSelectFile.Size = new System.Drawing.Size(135, 29);
        this._btSelectFile.TabIndex = 2;
        this._btSelectFile.Text = "Chọn file     ";
        this._btSelectFile.Click += new System.EventHandler(_btSelectFile_Click);
        this._txtPosition.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.None;
        this._txtPosition.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None;
        this._txtPosition.HideLabel = false;
        this._txtPosition.Label = "Vị trí hiển thị";
        this._txtPosition.Location = new System.Drawing.Point(12, 266);
        this._txtPosition.Margin = new System.Windows.Forms.Padding(4);
        this._txtPosition.Name = "_txtPosition";
        this._txtPosition.ReadOnly = false;
        this._txtPosition.Size = new System.Drawing.Size(258, 60);
        this._txtPosition.TabIndex = 3;
        this._txtPosition.UseSystemPasswordChar = false;
        this._cbViewPdf.Checked = false;
        this._cbViewPdf.Label = "Hiển thị dạng PDF";
        this._cbViewPdf.Location = new System.Drawing.Point(368, 392);
        this._cbViewPdf.Margin = new System.Windows.Forms.Padding(4);
        this._cbViewPdf.Name = "_cbViewPdf";
        this._cbViewPdf.Size = new System.Drawing.Size(203, 24);
        this._cbViewPdf.TabIndex = 5;
        //this._cbSelectList.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this._cbSelectList.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        //this._cbSelectList.FormattingEnabled = true;
        this._cbSelectList.IsUserChange = false;
        this._cbSelectList.AddRange(new object[3] { "Chọn file từ máy tính", "Chọn file từ Mẫu biểu chung", "Chọn thư mục từ Mẫu biểu chung" });
        this._cbSelectList.Location = new System.Drawing.Point(12, 114);
        this._cbSelectList.Name = "_cbSelectList";
        this._cbSelectList.Optional = null;
        this._cbSelectList.Size = new System.Drawing.Size(594, 28);
        this._cbSelectList.TabIndex = 8;
        this._cbSelectList.SelectedIndexChanged += new System.EventHandler(_cbSelectList_SelectedIndexChanged);
        this._txtColor.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.None;
        this._txtColor.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None;
        this._txtColor.HideLabel = false;
        this._txtColor.Label = "Màu chữ";
        this._txtColor.Location = new System.Drawing.Point(12, 204);
        this._txtColor.Margin = new System.Windows.Forms.Padding(4);
        this._txtColor.Name = "_txtColor";
        this._txtColor.ReadOnly = false;
        this._txtColor.Size = new System.Drawing.Size(452, 60);
        this._txtColor.TabIndex = 1;
        this._txtColor.UseSystemPasswordChar = false;
        this._btColor.ButtonType = global::Controls.Controls.ButtonType.Color;
        this._btColor.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this._btColor.Location = new System.Drawing.Point(472, 234);
        this._btColor.Margin = new System.Windows.Forms.Padding(4);
        this._btColor.Name = "_btColor";
        this._btColor.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
        this._btColor.Size = new System.Drawing.Size(119, 28);
        this._btColor.TabIndex = 2;
        this._btColor.Text = "Chọn màu";
        this._btColor.Click += new System.EventHandler(_btColor_Click);
        this._label1.AutoSize = true;
        this._label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this._label1.Location = new System.Drawing.Point(8, 336);
        this._label1.Name = "_label1";
        this._label1.Size = new System.Drawing.Size(64, 20);
        this._label1.TabIndex = 9;
        this._label1.Text = "Ghi chú";
        this._txt_Note.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this._txt_Note.Label = null;
        this._txt_Note.Location = new System.Drawing.Point(12, 359);
        this._txt_Note.Name = "_txt_Note";
        this._txt_Note.Size = new System.Drawing.Size(594, 26);
        this._txt_Note.TabIndex = 10;
        //this.cbAddBreackLine.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
        this.cbAddBreackLine.Checked = false;
        this.cbAddBreackLine.Label = "Tạo đường phân cách";
        this.cbAddBreackLine.Location = new System.Drawing.Point(319, 302);
        this.cbAddBreackLine.Margin = new System.Windows.Forms.Padding(4);
        this.cbAddBreackLine.Name = "cbAddBreackLine";
        this.cbAddBreackLine.Size = new System.Drawing.Size(288, 24);
        this.cbAddBreackLine.TabIndex = 14;
        this.cbMultiPrint.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        this.cbMultiPrint.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f);
        this.cbMultiPrint.Location = new System.Drawing.Point(13, 394);
        this.cbMultiPrint.Name = "cbMultiPrint";
        this.cbMultiPrint.Size = new System.Drawing.Size(257, 52);
        this.cbMultiPrint.TabIndex = 15;
        this.cbMultiPrint.Label = "Xuất mẫu biểu theo\n danh sách được chọn";
        this.cbMultiPrint.Visible = true;
        //this.cbMultiPrint.UseVisualStyleBackColor = true;
        this.cbMultiPrint.CheckedChanged += new System.EventHandler(cbMultiPrint_CheckedChanged);
        this.cbbMultiPrintAssetCode.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
        this.cbbMultiPrintAssetCode.DisplayMember = "Title";
        //this.cbbMultiPrintAssetCode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cbbMultiPrintAssetCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        //this.cbbMultiPrintAssetCode.FormattingEnabled = true;
        this.cbbMultiPrintAssetCode.IsUserChange = false;
        this.cbbMultiPrintAssetCode.AddRange(new object[3] { "Chọn file từ máy tính", "Chọn file từ Mẫu biểu chung", "Chọn thư mục từ Mẫu biểu chung" });
        this.cbbMultiPrintAssetCode.Location = new System.Drawing.Point(284, 405);
        this.cbbMultiPrintAssetCode.Name = "cbbMultiPrintAssetCode";
        this.cbbMultiPrintAssetCode.Optional = null;
        this.cbbMultiPrintAssetCode.Size = new System.Drawing.Size(323, 28);
        this.cbbMultiPrintAssetCode.TabIndex = 16;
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
        base.Controls.Add(this._cbSelectList);
        base.Controls.Add(this._txtPosition);
        base.Controls.Add(this._cbViewPdf);
        base.Controls.Add(this._cbIsShow);
        base.Controls.Add(this._txtColor);
        base.Controls.Add(this._txtFileName);
        base.Controls.Add(this._txtAttributeName);
        base.Controls.Add(this._btClose);
        base.Controls.Add(this._btColor);
        base.Controls.Add(this._btSelectFile);
        base.Controls.Add(this._btSave);
        base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        base.Name = "f_template_document_add";
        this.Text = "Thêm mới mẫu biểu";
        base.Load += new System.EventHandler(f_template_document_Load);
        base.ResumeLayout(false);
        base.PerformLayout();
    }
}
