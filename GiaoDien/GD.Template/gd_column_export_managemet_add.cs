using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Models.Helpers;
using Models.Interfaces.Template;
using Models.Models.Template.ExportModels;
using Models.ResourceFiles.Template;

namespace GD.Template;

public class gd_column_export_managemet_add : BaseForm
{
	public delegate void UpdateSuccess();

	private bool _selectAll;

	private ITemplateExportBusiness _business;

	public UpdateSuccess UpdateSuccessHanlder;

	private IContainer components;

	private TextBox_MB _txtGroupName;

	private LabelMB _label1;

	private Button_5491 _btClose;

	private Button_5491 _btSave;

	private CheckedListBox _chlbColumns;

	private Button_5491 _btCheckAll;

	public gd_column_export_managemet_add(ITemplateExportBusiness business)
	{
		InitializeComponent();
		_business = business;
	}

	private void f_column_export_managemet_list_Load(object sender, EventArgs e)
	{
		_business.ShowMessages = ((FormCore)this).ShowMessage;
		Init();
	}

	public void Init()
	{
		_chlbColumns.DisplayMember = "Title";
		_business.Init(this, FormCore.User);
		_business.GetAllColumns(delegate(List<AllColumnsExportViewModel> list)
		{
			_chlbColumns.Items.Clear();
			CheckedListBox.ObjectCollection items = _chlbColumns.Items;
			object[] items2 = list.ToArray();
			items.AddRange(items2);
		});
	}

	private void _btCheckAll_Click(object sender, EventArgs e)
	{
		_selectAll = !_selectAll;
		for (int i = 0; i < _chlbColumns.Items.Count; i++)
		{
			_chlbColumns.SetItemChecked(i, _selectAll);
		}
	}

	private void _btSave_Click(object sender, EventArgs e)
	{
		List<ColumnsCheckedExportModel> list = new List<ColumnsCheckedExportModel>();
		for (int i = 0; i < _chlbColumns.CheckedItems.Count; i++)
		{
			AllColumnsExportViewModel allColumnsExportViewModel = _chlbColumns.CheckedItems[i] as AllColumnsExportViewModel;
			list.Add(new ColumnsCheckedExportModel
			{
				Id = allColumnsExportViewModel.Id
			});
		}
		string value = JsonHelper.Serialize(list);
		if (!string.IsNullOrEmpty(_txtGroupName.Text))
		{
			ExportExcelTemplateModel model = new ExportExcelTemplateModel
			{
				Title = _txtGroupName.Text,
				Value = value
			};
			_business.SaveCreatedGroup(model, delegate
			{
				UpdateSuccessHanlder?.Invoke();
			});
		}
		else
		{
			ShowMessage(TemplateRes.NameGroupRequire);
		}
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.Template.gd_column_export_managemet_add));
		this._txtGroupName = new Controls.Controls.TextBox_MB();
		this._label1 = new Controls.Controls.LabelMB();
		this._btClose = new Controls.Controls.Button_5491();
		this._btSave = new Controls.Controls.Button_5491();
		this._chlbColumns = new System.Windows.Forms.CheckedListBox();
		this._btCheckAll = new Controls.Controls.Button_5491();
		base.SuspendLayout();
		this._txtGroupName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        this._txtGroupName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtGroupName.Label = null;
		this._txtGroupName.Location = new System.Drawing.Point(12, 65);
		this._txtGroupName.Name = "_txtGroupName";
		this._txtGroupName.Size = new System.Drawing.Size(540, 26);
		this._txtGroupName.TabIndex = 2;
		this._label1.Anchor = AnchorStyles.Top | AnchorStyles.Left;
		this._label1.AutoSize = true;
		this._label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._label1.Location = new System.Drawing.Point(12, 35);
		this._label1.Name = "_label1";
		this._label1.Size = new System.Drawing.Size(80, 20);
		this._label1.TabIndex = 3;
		this._label1.Text = "Tên nhóm";
		this._btClose.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        this._btClose.ButtonType = global::Controls.Controls.ButtonType.Close;
		this._btClose.DialogResult = System.Windows.Forms.DialogResult.None;
		//this._btClose.Image = (System.Drawing.Image)resources.GetObject("_btClose.Image");
		this._btClose.Text = "Đón&g";
		this._btClose.Location = new System.Drawing.Point(464, 388);
		this._btClose.Name = "_btClose";
		this._btClose.Size = new System.Drawing.Size(88, 32);
		this._btClose.TabIndex = 4;
		//this._btClose.UseVisualStyleBackColor = true;
		this._btClose.Click += new System.EventHandler(_btClose_Click);
		this._btSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
		this._btSave.ButtonType = global::Controls.Controls.ButtonType.Done;
		this._btSave.DialogResult = System.Windows.Forms.DialogResult.None;
		//this._btSave.Image = (System.Drawing.Image)resources.GetObject("_btSave.Image");
		this._btSave.Text = "&Lưu";
		this._btSave.Location = new System.Drawing.Point(376, 388);
		this._btSave.Name = "_btSave";
		this._btSave.Size = new System.Drawing.Size(82, 32);
		this._btSave.TabIndex = 5;
		//this._btSave.UseVisualStyleBackColor = true;
		this._btSave.Click += new System.EventHandler(_btSave_Click);
		this._chlbColumns.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
		this._chlbColumns.CheckOnClick = true;
		this._chlbColumns.BackColor = Color.FromArgb(243, 249, 255);
		this._chlbColumns.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._chlbColumns.FormattingEnabled = true;
		this._chlbColumns.Location = new System.Drawing.Point(12, 100);
		this._chlbColumns.Name = "_chlbColumns";
		this._chlbColumns.Size = new System.Drawing.Size(540, 288);
		this._chlbColumns.TabIndex = 1;
		this._btCheckAll.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
		this._btCheckAll.ButtonType = global::Controls.Controls.ButtonType.List;
		this._btCheckAll.DialogResult = System.Windows.Forms.DialogResult.None;
		this._btCheckAll.Image = (System.Drawing.Image)resources.GetObject("_btCheckAll.Image");
		this._btCheckAll.Text = "&Chọn tất cả";
		this._btCheckAll.Location = new System.Drawing.Point(12, 388);
		this._btCheckAll.Name = "_btCheckAll";
		this._btCheckAll.Size = new System.Drawing.Size(129, 32);
		this._btCheckAll.TabIndex = 6;
		//this._btCheckAll.UseVisualStyleBackColor = true;
		this._btCheckAll.Click += new System.EventHandler(_btCheckAll_Click);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
		base.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
		base.ClientSize = new System.Drawing.Size(564, 432);
		base.Controls.Add(this._btCheckAll);
		base.Controls.Add(this._btSave);
		base.Controls.Add(this._btClose);
		base.Controls.Add(this._label1);
		base.Controls.Add(this._txtGroupName);
		base.Controls.Add(this._chlbColumns);
		base.Name = "f_column_export_managemet_add";
		this.Text = "Thêm nhóm dữ liệu xuất Excel";
		base.Load += new System.EventHandler(f_column_export_managemet_list_Load);
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
