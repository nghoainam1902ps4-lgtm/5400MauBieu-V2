using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Models.ResourceFiles.Messages;
using Sunny.UI;

namespace GD.KhachHang;

public class GD_KhachHang_ThayDoiTenDuLieu_Import : BaseForm
{
	public delegate void SelectItemEvent(object item);

	public SelectItemEvent SelectItemEventHandler;

	private IContainer components;

	private ListBox _listBox;

	private Button_5491 _btClose;

	private Button_5491 _btSelect;

	public GD_KhachHang_ThayDoiTenDuLieu_Import()
	{
		InitializeComponent();
	}

	public void Init<T>(IEnumerable<T> items, string displayMember, string selectedText)
	{
		_listBox.DataSource = items.ToList();
		_listBox.DisplayMember = displayMember;
		base.MdiParent = null;
		foreach (object item in _listBox.Items)
		{
			if (item.GetType().GetProperty(displayMember).GetValue(item, null)
				.ToString() == selectedText)
			{
				_listBox.SelectedItem = item;
				break;
			}
		}
	}

	private void F_Client_Import_ChangeAttribute_Load(object sender, EventArgs e)
	{
	}

	private void _btSelect_Click(object sender, EventArgs e)
	{
		SelectItem();
	}

	private void _listBox_DoubleClick(object sender, EventArgs e)
	{
		SelectItem();
	}

	private void _btClose_Click(object sender, EventArgs e)
	{
		base.DialogResult = DialogResult.Cancel;
		Close();
	}

	private void SelectItem()
	{
		if (_listBox.SelectedItem == null)
		{
			//ShowMessage(Res_Messages.NoDataSelected);
			this.ShowWarningTip(Res_Messages.NoDataSelected);
			return;
		}
		SelectItemEventHandler?.Invoke(_listBox.SelectedItem);
		base.DialogResult = DialogResult.OK;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.KhachHang.GD_KhachHang_ThayDoiTenDuLieu_Import));
		this._listBox = new System.Windows.Forms.ListBox();
		this._btClose = new Controls.Controls.Button_5491();
		this._btSelect = new Controls.Controls.Button_5491();
		base.SuspendLayout();
		this._listBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._listBox.FormattingEnabled = true;
		this._listBox.ItemHeight = 20;
		// Dưới thanh tiêu đề (35px). Đặt y = 12 thì SunnyUI tự đẩy xuống 35 và danh sách che mất 2 nút ở đáy.
		this._listBox.Location = new System.Drawing.Point(12, 40);
		this._listBox.Name = "_listBox";
		this._listBox.Size = new System.Drawing.Size(508, 432);
		this._listBox.TabIndex = 0;
		this._listBox.DoubleClick += new System.EventHandler(_listBox_DoubleClick);
		this._btClose.ButtonType = global::Controls.Controls.ButtonType.Close;
		this._btClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;

		this._btClose.Text = "Đón&g";
		this._btClose.Location = new System.Drawing.Point(436, 480);
		this._btClose.Name = "_btClose";
		this._btClose.Size = new System.Drawing.Size(84, 32);
		this._btClose.TabIndex = 1;
		//this._btClose.UseVisualStyleBackColor = true;
		this._btClose.Click += new System.EventHandler(_btClose_Click);
		this._btSelect.ButtonType = global::Controls.Controls.ButtonType.Done;
		this._btSelect.DialogResult = System.Windows.Forms.DialogResult.None;
		
		this._btSelect.Text = "&Chọn";
		this._btSelect.Location = new System.Drawing.Point(344, 480);
		this._btSelect.Name = "_btSelect";
		this._btSelect.Size = new System.Drawing.Size(86, 32);
		this._btSelect.TabIndex = 1;
		//this._btSelect.UseVisualStyleBackColor = true;
		this._btSelect.Click += new System.EventHandler(_btSelect_Click);
		base.AcceptButton = this._btSelect;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
		base.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
		base.CancelButton = this._btClose;
		base.ClientSize = new System.Drawing.Size(532, 524);
		base.Controls.Add(this._btSelect);
		base.Controls.Add(this._btClose);
		base.Controls.Add(this._listBox);
		base.Name = "F_Client_Import_ChangeAttribute";
		this.Text = "Thay đổi dữ liệu import";
		base.Load += new System.EventHandler(F_Client_Import_ChangeAttribute_Load);
		base.ResumeLayout(false);
	}
}
