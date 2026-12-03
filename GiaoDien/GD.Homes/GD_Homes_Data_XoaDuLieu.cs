using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Models.Interfaces.Core;
using Models.Interfaces.Main;
using Models.Models.Main;
using Models.ResourceFiles.Main;
using Sunny.UI;

namespace GD.Homes;

public class GD_Homes_Data_XoaDuLieu : BaseForm, IFormOwner
{
	private bool _isChecked;

	private IMainStartupBusiness _startupBusiness;

	private IContainer components;

	private Btn_Switch _cbxCustomer;

	private Btn_Switch _cbxBranche;

	private Btn_Switch _cbxPersonal;

	private Button_5491 _btDelete;

	private Button_5491 _btClose;

	private Btn_Switch _cbxFolder;

	private Btn_Switch _cbxGeneral;

	private Btn_Switch _cbxNote;

	private Btn_Switch _cbxAll;

	private LabelMB _label1;

	private LabelMB _label3;

	private LabelMB _label2;

	private LabelMB _label4;

	private LabelMB _label5;

	private LabelMB _label6;

	public GD_Homes_Data_XoaDuLieu(IMainStartupBusiness startupBusiness)
	{
		InitializeComponent();
		_startupBusiness = startupBusiness;
	}

	private void F_Main_Delete_Data_Load(object sender, EventArgs e)
	{
		_startupBusiness.Init(this);
		_startupBusiness.ShowMessage = ((FormCore)this).ShowMessage;
	}

	private void _btDelete_Click(object sender, EventArgs e)
	{
		DeleteDataModel deleteDataModel = new DeleteDataModel
		{
			DeleteAll = _cbxAll.Checked,
			DeleteNote = _cbxNote.Checked,
			DeleteFolder = _cbxFolder.Checked,
			DeleteGeneral = _cbxGeneral.Checked,
			DeleteBranche = _cbxBranche.Checked,
			DeletePersonal = _cbxPersonal.Checked,
			DeleteCustomer = _cbxCustomer.Checked
		};
		if (!deleteDataModel.DeleteBranche && !deleteDataModel.DeleteCustomer && !deleteDataModel.DeleteFolder && !deleteDataModel.DeleteGeneral && !deleteDataModel.DeletePersonal && !deleteDataModel.DeleteNote && !deleteDataModel.DeleteAll)
		{
			ShowMessage(MainRes.RequireSelectDataDelete);
		}
		else if (ShowConfirm(MainRes.ConfirmDelete) == DialogResult.Yes)
		{
			_startupBusiness.DeleteData(deleteDataModel, delegate
			{
				FormCore.MainForm.ReloadMenu();
			});
		}
	}

	private void _cbxAll_CheckedChanged(object sender, EventArgs e)
	{
		_isChecked = !_isChecked;
		_cbxNote.Checked = _isChecked;
		_cbxBranche.Checked = _isChecked;
		_cbxCustomer.Checked = _isChecked;
		_cbxFolder.Checked = _isChecked;
		_cbxGeneral.Checked = _isChecked;
		_cbxPersonal.Checked = _isChecked;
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
            this._btClose = new Controls.Controls.Button_5491();
        this._btDelete = new Controls.Controls.Button_5491();
        this._cbxPersonal = new Controls.Controls.Btn_Switch();
        this._cbxGeneral = new Controls.Controls.Btn_Switch();
        this._cbxBranche = new Controls.Controls.Btn_Switch();
        this._cbxFolder = new Controls.Controls.Btn_Switch();
        this._cbxCustomer = new Controls.Controls.Btn_Switch();
        this._cbxNote = new Controls.Controls.Btn_Switch();
        this._cbxAll = new Controls.Controls.Btn_Switch();
        this._label1 = new Controls.Controls.LabelMB();
            this._label3 = new Controls.Controls.LabelMB();
            this._label2 = new Controls.Controls.LabelMB();
            this._label4 = new Controls.Controls.LabelMB();
            this._label5 = new Controls.Controls.LabelMB();
            this._label6 = new Controls.Controls.LabelMB();
            this.SuspendLayout();
            // 
            // _btClose
            // 
            this._btClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this._btClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btClose.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this._btClose.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this._btClose.FillHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(115)))), ((int)(((byte)(115)))));
            this._btClose.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this._btClose.FillSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this._btClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this._btClose.LightColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(243)))), ((int)(((byte)(243)))));
            this._btClose.Location = new System.Drawing.Point(225, 353);
            this._btClose.MinimumSize = new System.Drawing.Size(1, 1);
            this._btClose.Name = "_btClose";

            this._btClose.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this._btClose.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(115)))), ((int)(((byte)(115)))));
            this._btClose.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this._btClose.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this._btClose.Size = new System.Drawing.Size(89, 32);
            this._btClose.ButtonType = global::Controls.Controls.ButtonType.Close;

        this._btClose.TabIndex = 1;
            this._btClose.Text = "Đón&g";
            this._btClose.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this._btClose.Click += new System.EventHandler(this._btClose_Click);
            // 
            // _btDelete
            // 
            this._btDelete.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this._btDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btDelete.ButtonType = global::Controls.Controls.ButtonType.Delete;
        this._btDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this._btDelete.Location = new System.Drawing.Point(140, 353);
            this._btDelete.MinimumSize = new System.Drawing.Size(1, 1);
            this._btDelete.Name = "_btDelete";
            this._btDelete.Size = new System.Drawing.Size(79, 32);
            this._btDelete.TabIndex = 1;
            this._btDelete.Text = "&Xóa";
            this._btDelete.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this._btDelete.Click += new System.EventHandler(this._btDelete_Click);
            // 
            // _cbxPersonal
            // 
            this._cbxPersonal.Checked = false;
            this._cbxPersonal.Label = "Xóa thông tin người dùng";
            this._cbxPersonal.Location = new System.Drawing.Point(12, 142);
            this._cbxPersonal.Name = "_cbxPersonal";
            this._cbxPersonal.Size = new System.Drawing.Size(300, 22);
            this._cbxPersonal.TabIndex = 0;
            // 
            // _cbxGeneral
            // 
            this._cbxGeneral.Checked = false;
            this._cbxGeneral.Label = "Xóa dữ liệu thông dụng";
            this._cbxGeneral.Location = new System.Drawing.Point(12, 187);
            this._cbxGeneral.Name = "_cbxGeneral";
            this._cbxGeneral.Size = new System.Drawing.Size(300, 22);
            this._cbxGeneral.TabIndex = 0;
            // 
            // _cbxBranche
            // 
            this._cbxBranche.Checked = false;
            this._cbxBranche.Label = "Xóa thông tin chung";
            this._cbxBranche.Location = new System.Drawing.Point(12, 97);
            this._cbxBranche.Name = "_cbxBranche";
            this._cbxBranche.Size = new System.Drawing.Size(300, 22);
            this._cbxBranche.TabIndex = 0;
            // 
            // _cbxFolder
            // 
            this._cbxFolder.Checked = false;
            this._cbxFolder.Label = "Xóa dữ liệu cấu hình hồ sơ";
            this._cbxFolder.Location = new System.Drawing.Point(12, 277);
            this._cbxFolder.Name = "_cbxFolder";
            this._cbxFolder.Size = new System.Drawing.Size(300, 22);
            this._cbxFolder.TabIndex = 0;
            // 
            // _cbxCustomer
            // 
            this._cbxCustomer.Checked = false;
            this._cbxCustomer.Label = "Xóa dữ liệu khách hàng";
            this._cbxCustomer.Location = new System.Drawing.Point(12, 55);
            this._cbxCustomer.Name = "_cbxCustomer";
            this._cbxCustomer.Size = new System.Drawing.Size(300, 22);
            this._cbxCustomer.TabIndex = 0;
            // 
            // _cbxNote
            // 
            this._cbxNote.Checked = false;
            this._cbxNote.Label = "Xóa dữ liệu ghi chú";
            this._cbxNote.Location = new System.Drawing.Point(12, 232);
            this._cbxNote.Name = "_cbxNote";
            this._cbxNote.Size = new System.Drawing.Size(300, 22);
            this._cbxNote.TabIndex = 3;
            // 
            // _cbxAll
            // 
            this._cbxAll.Checked = false;
            this._cbxAll.Label = "Chọn tất cả";
            this._cbxAll.Location = new System.Drawing.Point(12, 358);
            this._cbxAll.Name = "_cbxAll";
            this._cbxAll.Size = new System.Drawing.Size(150, 22);
            this._cbxAll.TabIndex = 4;
            this._cbxAll.CheckedChanged += new System.EventHandler(this._cbxAll_CheckedChanged);
            // 
            // _label1
            // 
            this._label1.AutoSize = true;
            this._label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._label1.Location = new System.Drawing.Point(25, 77);
            this._label1.Name = "_label1";
            this._label1.Size = new System.Drawing.Size(278, 16);
            this._label1.TabIndex = 5;
            this._label1.Text = "Gồm thông tin, các danh sách của khách hàng";
            // 
            // _label3
            // 
            this._label3.AutoSize = true;
            this._label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._label3.Location = new System.Drawing.Point(25, 304);
            this._label3.Name = "_label3";
            this._label3.Size = new System.Drawing.Size(315, 32);
            this._label3.TabIndex = 7;
            this._label3.Text = "Gồm Menu, nhóm hồ sơ, hồ sơ, Tên dữ liệu, mẫu\r\nbiểu,loại danh sách, da" +
    "nh sách, các file tài liệu";
            // 
            // _label2
            // 
            this._label2.AutoSize = true;
            this._label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._label2.Location = new System.Drawing.Point(25, 121);
            this._label2.Name = "_label2";
            this._label2.Size = new System.Drawing.Size(286, 16);
            this._label2.TabIndex = 8;
            this._label2.Text = "Dữ liệu trong menu Thông tin -> Thông tin chung";
            // 
            // _label4
            // 
            this._label4.AutoSize = true;
            this._label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._label4.Location = new System.Drawing.Point(25, 166);
            this._label4.Name = "_label4";
            this._label4.Size = new System.Drawing.Size(316, 16);
            this._label4.TabIndex = 9;
            this._label4.Text = "Dữ liệu trong menu Thông tin -> Thông tin người dùng";
            // 
            // _label5
            // 
            this._label5.AutoSize = true;
            this._label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._label5.Location = new System.Drawing.Point(25, 211);
            this._label5.Name = "_label5";
            this._label5.Size = new System.Drawing.Size(302, 16);
            this._label5.TabIndex = 10;
            this._label5.Text = "Dữ liệu trong menu Thông tin -> Dữ liệu thông dụng";
            // 
            // _label6
            // 
            this._label6.AutoSize = true;
            this._label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._label6.Location = new System.Drawing.Point(25, 256);
            this._label6.Name = "_label6";
            this._label6.Size = new System.Drawing.Size(228, 16);
            this._label6.TabIndex = 11;
            this._label6.Text = "Dữ liệu trong menu Tiện ích -> Ghi chú";
            // 
            // F_Main_Delete_Data
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.ClientSize = new System.Drawing.Size(330, 420);
            this.Controls.Add(this._label6);
            this.Controls.Add(this._label5);
            this.Controls.Add(this._label4);
            this.Controls.Add(this._label2);
            this.Controls.Add(this._label3);
            this.Controls.Add(this._label1);
            this.Controls.Add(this._cbxAll);
            this.Controls.Add(this._cbxNote);
            this.Controls.Add(this._btClose);
            this.Controls.Add(this._btDelete);
            this.Controls.Add(this._cbxPersonal);
            this.Controls.Add(this._cbxGeneral);
            this.Controls.Add(this._cbxBranche);
            this.Controls.Add(this._cbxFolder);
            this.Controls.Add(this._cbxCustomer);
            this.Name = "F_Main_Delete_Data";
            this.Text = "Xóa dữ liệu";
            this.ZoomScaleRect = new System.Drawing.Rectangle(15, 15, 356, 377);
            this.Load += new System.EventHandler(this.F_Main_Delete_Data_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

	}
}
