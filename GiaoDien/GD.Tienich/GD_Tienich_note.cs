using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Ninject;
using Ninject.Parameters;
using Models.Enums;
using Models.Helpers;
using Models.Interfaces.Core;
using Models.Interfaces.Utility;
using Models.Models.Core;
using Models.Models.Utility;
using Sunny.UI;

namespace GD.Tienich;

public class GD_Tienich_note : BaseForm
{
	public delegate void UpdateSuccess();

	private IUtilityService _utilityServices;

	public UpdateSuccess UpdateSuccessHandler;

	private IContainer components;

	private Button_5491 _btnSave;

	private Button_5491 _btnClose;

	private UITextBox _txtrbContent;

	private Label lbStatus;

	public GD_Tienich_note(IUtilityService utilityservice)
	{
		InitializeComponent();
		_utilityServices = utilityservice;
	}

	private void f_utility_note_Load(object sender, EventArgs e)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(this);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			UtilityModel contentUtility = _utilityServices.GetContentUtility(FormCore.User);
			eLoading.Result = contentUtility;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			if (eLoading.Result is UtilityModel utilityModel)
			{
				_txtrbContent.Text = utilityModel.Content;
			}
		};
		loading.RunWorkerAsync();
	}

	private void _btnSave_Click(object sender, EventArgs e)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(this);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			ResponseModel result = _utilityServices.UpdateAppUtility(FormCore.User, new UtilityModel
			{
				Content = _txtrbContent.Text
			});
			eLoading.Result = result;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			ResponseModel responseModel = eLoading.Result as ResponseModel;
			if (responseModel.Status != Status.Success)
			{
				ShowMessage(responseModel.Message);
                this.ShowSuccessTip(responseModel.Message);
            }
			else
			{
				UpdateSuccessHandler?.Invoke();
                //ShowMessage("Lưu thành công!");
                this.ShowSuccessTip("Lưu thành công!");
            }
		};
		loading.RunWorkerAsync();
	}

	private void _btnClose_Click(object sender, EventArgs e)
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.Tienich.GD_Tienich_note));
		this._btnClose = new Controls.Controls.Button_5491();
		this._btnSave = new Controls.Controls.Button_5491();
		this._txtrbContent = new Sunny.UI.UITextBox();
        this.lbStatus = new System.Windows.Forms.Label();
		base.SuspendLayout();
		this._btnClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btnClose.ButtonType = global::Controls.Controls.ButtonType.Close;
		this._btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this._btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		

		this._btnClose.Location = new System.Drawing.Point(737, 567);
		this._btnClose.Name = "_btnClose";
		this._btnClose.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btnClose.Size = new System.Drawing.Size(86, 32);
		this._btnClose.TabIndex = 4;
		this._btnClose.Text = "Đón&g";

		//this._btnClose.UseVisualStyleBackColor = true;
		this._btnClose.Click += new System.EventHandler(_btnClose_Click);
		this._btnSave.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btnSave.ButtonType = global::Controls.Controls.ButtonType.Done;
		this._btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);


		this._btnSave.Location = new System.Drawing.Point(654, 567);
		this._btnSave.Name = "_btnSave";
		this._btnSave.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btnSave.Size = new System.Drawing.Size(77, 32);
		this._btnSave.TabIndex = 4;
		this._btnSave.Text = "&Lưu";

		//this._btnSave.UseVisualStyleBackColor = true;
		this._btnSave.Click += new System.EventHandler(_btnSave_Click);
		this._txtrbContent.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._txtrbContent.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtrbContent.Location = new System.Drawing.Point(12, 45);
		this._txtrbContent.Multiline = true;
		this._txtrbContent.Name = "_txtrbContent";
		//this._txtrbContent.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._txtrbContent.Size = new System.Drawing.Size(811, 510);
		this._txtrbContent.TabIndex = 5;
		this.lbStatus.AutoSize = true;
		this.lbStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lbStatus.ForeColor = System.Drawing.Color.Blue;
		this.lbStatus.Location = new System.Drawing.Point(12, 576);
		this.lbStatus.Name = "lbStatus";
		this.lbStatus.Size = new System.Drawing.Size(0, 16);
		this.lbStatus.TabIndex = 6;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this._btnClose;
		base.ClientSize = new System.Drawing.Size(835, 611);
		base.Controls.Add(this.lbStatus);
		base.Controls.Add(this._txtrbContent);
		base.Controls.Add(this._btnSave);
		base.Controls.Add(this._btnClose);
		base.Name = "f_utility_note";
		this.Text = "Ghi Chú";
		base.Load += new System.EventHandler(f_utility_note_Load);
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
