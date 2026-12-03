using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Controls.Interfaces;
using Models.Interfaces.Utility;
using Models.Models.Utility;

namespace GD.Tienich;

public class GD_Tienich_Letter_Manager_Edit : BaseForm
{
	public delegate void successCallBack();

	private IDocumentStore _documentStore;

	private IUtilityLetterBusiness _business;

	private FormHelper<LetterEditModel> _formHelper;

	public successCallBack SuccessCallBackHanlder;

	private IContainer components;

	private TextBox_5491 _txtPosition;

	private TextBox_5491 _txtNote;

	private Btn_Switch _cbIsShow;

	private TextBox_5491 _txtFilePath;

	private TextBox_5491 _txtLetterName;

	private Button_5491 _btClose;

	private Button_5491 _btSelectFile;

	private Button_5491 _btSave;

	private Button_5491 _btDowloadFile;

	public GD_Tienich_Letter_Manager_Edit(IUtilityLetterBusiness business, IDocumentStore documentStore)
	{
		InitializeComponent();
		_business = business;
		_documentStore = documentStore;
		_formHelper = new FormHelper<LetterEditModel>();
	}

	public void Init(Guid letterId)
	{
		_business.Init(this);
		_business.ShowMessage = ((FormCore)this).ShowMessage;
		_formHelper.Map(_txtLetterName, (LetterEditModel m) => m.Title).Map(_txtFilePath, (LetterEditModel m) => m.FileName).Map(_cbIsShow, (LetterEditModel m) => m.Show)
			.Map(_txtPosition, (LetterEditModel m) => m.Position)
			.Map(_txtNote, (LetterEditModel m) => m.Note);
		LetterEditModel updateLetter = _business.GetUpdateLetter(FormCore.User, letterId);
		_formHelper.Model = updateLetter;
	}

	private void _btSelectFile_Click(object sender, EventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Filter = "Word file (*.docx;*.docm)|*.docx;*.docm"
		};
		if (openFileDialog.ShowDialog() == DialogResult.OK)
		{
			_txtFilePath.Text = openFileDialog.FileName;
		}
	}

	private void _btSave_Click(object sender, EventArgs e)
	{
		LetterEditModel model = _formHelper.Model;
		_business.UpdateLetter(FormCore.User, model, _txtFilePath.Text, delegate
		{
			_documentStore.DeleteTempDocuments();
			SuccessCallBackHanlder?.Invoke();
		});
		Close();
	}

	private void _btDowloadFile_Click(object sender, EventArgs e)
	{
		LetterEditModel model = _formHelper.Model;
		_business.DownloadFile(_txtFilePath.Text, model, delegate(string dowloadFilePath)
		{
			_txtFilePath.Text = dowloadFilePath;
		});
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.Tienich.GD_Tienich_Letter_Manager_Edit));
		this._txtPosition = new Controls.Controls.TextBox_5491();
		this._txtNote = new Controls.Controls.TextBox_5491();
		this._cbIsShow = new Controls.Controls.Btn_Switch();
		this._txtFilePath = new Controls.Controls.TextBox_5491();
		this._txtLetterName = new Controls.Controls.TextBox_5491();
		this._btClose = new Controls.Controls.Button_5491();
		this._btSelectFile = new Controls.Controls.Button_5491();
		this._btSave = new Controls.Controls.Button_5491();
		this._btDowloadFile = new Controls.Controls.Button_5491();
		base.SuspendLayout();
		this._txtPosition.HideLabel = false;
		this._txtPosition.Label = "Position";
		this._txtPosition.Location = new System.Drawing.Point(13, 170);
		this._txtPosition.Margin = new System.Windows.Forms.Padding(4);
		this._txtPosition.Name = "_txtPosition";
		this._txtPosition.ReadOnly = false;
		this._txtPosition.Size = new System.Drawing.Size(510, 60);
		this._txtPosition.TabIndex = 26;
		this._txtPosition.UseSystemPasswordChar = false;
		this._txtNote.HideLabel = false;
		this._txtNote.Label = "Ghi chú";
		this._txtNote.Location = new System.Drawing.Point(13, 250);
		this._txtNote.Margin = new System.Windows.Forms.Padding(4);
		this._txtNote.Name = "_txtNote";
		this._txtNote.ReadOnly = false;
		this._txtNote.Size = new System.Drawing.Size(510, 60);
		this._txtNote.TabIndex = 22;
		this._txtNote.UseSystemPasswordChar = false;
		this._cbIsShow.Checked = false;
		this._cbIsShow.Label = "Hiển thị?";
		this._cbIsShow.Location = new System.Drawing.Point(13, 332);
		this._cbIsShow.Margin = new System.Windows.Forms.Padding(4);
		this._cbIsShow.Name = "_cbIsShow";
		this._cbIsShow.Size = new System.Drawing.Size(96, 24);
		this._cbIsShow.TabIndex = 23;
		this._txtFilePath.HideLabel = false;
		this._txtFilePath.Label = "File Name";
		this._txtFilePath.Location = new System.Drawing.Point(13, 100);
		this._txtFilePath.Margin = new System.Windows.Forms.Padding(4);
		this._txtFilePath.Name = "_txtFilePath";
		this._txtFilePath.ReadOnly = true;
		this._txtFilePath.Size = new System.Drawing.Size(307, 60);
		this._txtFilePath.TabIndex = 20;
		this._txtFilePath.UseSystemPasswordChar = false;
		this._txtLetterName.HideLabel = false;
		this._txtLetterName.Label = "Title";
		this._txtLetterName.Location = new System.Drawing.Point(13, 10);
		this._txtLetterName.Margin = new System.Windows.Forms.Padding(4);
		this._txtLetterName.Name = "_txtLetterName";
		this._txtLetterName.ReadOnly = false;
		this._txtLetterName.Size = new System.Drawing.Size(510, 60);
		this._txtLetterName.TabIndex = 19;
		this._txtLetterName.UseSystemPasswordChar = false;
		this._btClose.ButtonType = global::Controls.Controls.ButtonType.Close;
		this._btClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this._btClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btClose.Text = "Đón&g";
		this._btClose.Location = new System.Drawing.Point(441, 325);
		this._btClose.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this._btClose.Name = "_btClose";
		this._btClose.Size = new System.Drawing.Size(82, 32);
		this._btClose.TabIndex = 25;
		this._btClose.Click += new System.EventHandler(_btClose_Click);
		this._btSelectFile.ButtonType = global::Controls.Controls.ButtonType.Attach_File;
		this._btSelectFile.DialogResult = System.Windows.Forms.DialogResult.None;
		this._btSelectFile.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btSelectFile.Text = "&Chọn file";
		this._btSelectFile.Location = new System.Drawing.Point(328, 132);
		this._btSelectFile.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
		this._btSelectFile.Name = "_btSelectFile";
		this._btSelectFile.Size = new System.Drawing.Size(105, 28);
		this._btSelectFile.TabIndex = 21;
		this._btSelectFile.Click += new System.EventHandler(_btSelectFile_Click);
		this._btSave.ButtonType = global::Controls.Controls.ButtonType.Done;
		this._btSave.DialogResult = System.Windows.Forms.DialogResult.None;
		this._btSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btSave.Text = "&Lưu";
		this._btSave.Location = new System.Drawing.Point(357, 325);
		this._btSave.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this._btSave.Name = "_btSave";
		this._btSave.Size = new System.Drawing.Size(76, 32);
		this._btSave.TabIndex = 24;
		this._btSave.Click += new System.EventHandler(_btSave_Click);
		this._btDowloadFile.ButtonType = global::Controls.Controls.ButtonType.Edit;
		this._btDowloadFile.DialogResult = System.Windows.Forms.DialogResult.None;
		this._btDowloadFile.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btDowloadFile.Text = "&Sửa";
		this._btDowloadFile.Location = new System.Drawing.Point(441, 132);
		this._btDowloadFile.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
		this._btDowloadFile.Name = "_btDowloadFile";
		this._btDowloadFile.Size = new System.Drawing.Size(79, 28);
		this._btDowloadFile.TabIndex = 21;
		this._btDowloadFile.Click += new System.EventHandler(_btDowloadFile_Click);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
		base.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
		base.ClientSize = new System.Drawing.Size(523, 351);
		base.Controls.Add(this._txtPosition);
		base.Controls.Add(this._txtNote);
		base.Controls.Add(this._cbIsShow);
		base.Controls.Add(this._txtFilePath);
		base.Controls.Add(this._txtLetterName);
		base.Controls.Add(this._btClose);
		base.Controls.Add(this._btDowloadFile);
		base.Controls.Add(this._btSelectFile);
		base.Controls.Add(this._btSave);
		base.Name = "F_Utility_Letter_Manager_Edit";
		this.Text = "Sửa mẫu biểu Mail Merge";
		base.ResumeLayout(false);
	}
}
