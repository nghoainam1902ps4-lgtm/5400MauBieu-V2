using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Models.Extensions;
using Models.Interfaces.Template;
using Models.Models.Core;
using Models.Models.Template;
using Sunny.UI;
using Models.ResourceFiles.Messages;

namespace GD.Template;

public class gd_Template_FileMauBieu_renamefile : BaseForm
{
	private ITemplateDocumentService _templateDocumentService;

	private IContainer components;

	private TextBox_5491 _txtAttributeName;

	private Button_5491 _btClose;

	private Button_5491 _btSave;

	public EventHandler SuccessCallBack { get; set; }

	private DocumentEditModel model { get; set; }

	public gd_Template_FileMauBieu_renamefile(ITemplateDocumentService templateDocumentService)
	{
		InitializeComponent();
		_templateDocumentService = templateDocumentService;
	}

	public void Init(Guid documentId)
	{
		model = _templateDocumentService.GetUpdateTemplateDocument(FormCore.User, documentId);
		_txtAttributeName.Text = Path.GetFileNameWithoutExtension(model.FileName);
	}

	private void _btSave_Click(object sender, EventArgs e)
	{
		string text = _txtAttributeName.Text;
        //if (.IsNullOrWhiteSpace())
        if (Models.Extensions.StringExtension.IsNullOrWhiteSpace(text))
        {
			this.ShowWarningTip("Vui lòng điền tên file!");
            return;
		}
		model.FileName = text;
		ResponseModel responseModel = _templateDocumentService.RenameTemplateDocument(FormCore.User, model);
		if (!responseModel.IsSuccess)
		{
            this.ShowWarningDialog(Res_Warning.ConfirmTitle, responseModel.Message, UIStyle.Orange, true, 3000);
            return;
		}
		SuccessCallBack?.Invoke(this, null);
		this.ShowSuccessTip(Res_Messages.UpdateSuccess);
		Close();
	}

	private void _btClose_Click(object sender, EventArgs e)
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.Template.gd_Template_FileMauBieu_renamefile));
		this._txtAttributeName = new Controls.Controls.TextBox_5491();
		this._btClose = new Controls.Controls.Button_5491();
		this._btSave = new Controls.Controls.Button_5491();
		base.SuspendLayout();
		this._txtAttributeName.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._txtAttributeName.HideLabel = false;
		this._txtAttributeName.Label = "Tên file mới";
		this._txtAttributeName.Location = new System.Drawing.Point(13, 13);
		this._txtAttributeName.Margin = new System.Windows.Forms.Padding(4);
		this._txtAttributeName.Name = "_txtAttributeName";
		this._txtAttributeName.ReadOnly = false;
		this._txtAttributeName.Size = new System.Drawing.Size(508, 60);
		this._txtAttributeName.TabIndex = 1;
		this._txtAttributeName.UseSystemPasswordChar = false;
		this._btClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btClose.ButtonType = global::Controls.Controls.ButtonType.Close;
		this._btClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this._btClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btClose.Location = new System.Drawing.Point(436, 98);
		this._btClose.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this._btClose.Name = "_btClose";
		this._btClose.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btClose.Size = new System.Drawing.Size(85, 32);
		this._btClose.TabIndex = 9;
		this._btClose.Text = "Đón&g";
		this._btClose.Click += new System.EventHandler(_btClose_Click);
		this._btSave.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btSave.ButtonType = global::Controls.Controls.ButtonType.Done;
		this._btSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btSave.Location = new System.Drawing.Point(351, 98);
		this._btSave.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this._btSave.Name = "_btSave";
		this._btSave.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btSave.Size = new System.Drawing.Size(77, 32);
		this._btSave.TabIndex = 8;
		this._btSave.Text = "&Lưu";
		this._btSave.Click += new System.EventHandler(_btSave_Click);
		base.AcceptButton = this._btSave;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
		base.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
		base.CancelButton = this._btClose;
		base.ClientSize = new System.Drawing.Size(534, 144);
		base.Controls.Add(this._btClose);
		base.Controls.Add(this._btSave);
		base.Controls.Add(this._txtAttributeName);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "f_template_document_rename";
		this.Text = "Đổi tên file";
		base.ResumeLayout(false);
	}
}
