using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Controls.Helpers;
using Models.Helpers;
using Models.Models.Core;
using Sunny.UI;
using Dpi = Controls.Helpers.DpiHelper;

namespace GD.Template;

public class gd_Template_Import_formula : BaseForm
{
	private IContainer components;

	private TableLayoutPanel tableMain;

	private RichText_MB txtText;

	private Button_5491 btnOK;

	private FlowLayoutPanel pnFormulas;

	private LabelMB lbFormula;

	private LabelMB _label1;

	private Grid5491 gridAttrs;

	private DataGridViewTextBoxColumn Column1;

	public Action<string> TextChangingEvent { get; set; }

	public gd_Template_Import_formula(string txt)
	{
		InitializeComponent();
		txtText.Font = FontHelper.GetFont(FontType.Default);
		txtText.Text = txt;
	}

	public void Init(List<string> attrs)
	{
		foreach (string attr in attrs)
		{
			int index = gridAttrs.Rows.Add();
			gridAttrs.Rows[index].Cells[0].Value = "[" + attr + "]";
		}
	}

	private void label_Click(object sender, EventArgs e)
	{
	}

	private void button_Click(object sender, EventArgs e)
	{
		if ((sender as Control).Tag is FormulaModel formulaModel)
		{
			txtText.SelectedText = formulaModel.Template ?? "";
			txtText.Focus();
		}
	}

	private void txtText_TextChanged(object sender, EventArgs e)
	{
	}

	private void txtText_KeyDown(object sender, KeyEventArgs e)
	{
	}

	private void f_template_edit_formula_Load(object sender, EventArgs e)
	{
		foreach (FormulaModel availableFormula in FormulaHelper.GetAvailableFormulas())
		{
			Button_5491HS button5491Old = new Button_5491HS();
			button5491Old.Text = availableFormula.Title;
			button5491Old.Width = Dpi.Scale(115);
			button5491Old.Tag = availableFormula;
			button5491Old.Margin = new Padding(0);
			button5491Old.Padding = new Padding(0);
			button5491Old.Font = FontHelper.GetFont(FontType.GridView);
			button5491Old.Click += button_Click;
			pnFormulas.Controls.Add(button5491Old);
		}
	}

	private void btnOK_Click(object sender, EventArgs e)
	{
		TextChangingEvent?.Invoke(txtText.Text);
        this.ShowSuccessTip("Thực hiện thành công!");
        Close();
	}

	private void gridAttrs_CellClick(object sender, DataGridViewCellEventArgs e)
	{
		if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
		{
			txtText.SelectedText = $"{gridAttrs.Rows[e.RowIndex].Cells[0].Value}";
			txtText.SelectionStart = txtText.Text.Length;
			txtText.SelectionLength = 0;
			txtText.Focus();
		}
	}

	private void gridAttrs_KeyDown(object sender, KeyEventArgs e)
	{
		e.Handled = true;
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
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.Template.gd_Template_Import_formula));
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
        this.tableMain = new System.Windows.Forms.TableLayoutPanel();
        this._label1 = new Controls.Controls.LabelMB();
        this.btnOK = new Controls.Controls.Button_5491();
        //this.txtText = new System.Windows.Forms.RichTextBox();
        this.txtText = new Controls.Controls.RichText_MB();
        this.pnFormulas = new System.Windows.Forms.FlowLayoutPanel();
        this.lbFormula = new Controls.Controls.LabelMB();
        this.gridAttrs = new Controls.Controls.Grid5491();
        this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.tableMain.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)this.gridAttrs).BeginInit();
        base.SuspendLayout();

        // Thiết lập số lượng cột và hàng
        this.tableMain.ColumnCount = 2;
        this.tableMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 153f));
        this.tableMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
        this.tableMain.RowCount = 4;
        this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 18f));
        this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 135f));
        this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
        this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35f));

        // Thêm các điều khiển vào tableMain
        this.tableMain.Controls.Add(this._label1, 0, 0);
        this.tableMain.Controls.Add(this.btnOK, 1, 3);
        this.tableMain.Controls.Add(this.txtText, 1, 2);
        this.tableMain.Controls.Add(this.pnFormulas, 1, 1);
        this.tableMain.Controls.Add(this.lbFormula, 1, 0);
        this.tableMain.Controls.Add(this.gridAttrs, 0, 1);

        // Thiết lập Docking và Padding
        this.tableMain.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tableMain.Location = new System.Drawing.Point(0, 35);
        this.tableMain.Name = "tableMain";
        this.tableMain.Padding = new System.Windows.Forms.Padding(10); // Thiết lập Padding 5 pixel

        // Kích thước của tableMain
        this.tableMain.Size = new System.Drawing.Size(884, 461);
        this.tableMain.TabIndex = 0;

        // Thiết lập cho _label1
        this._label1.AutoSize = true;
        this._label1.Dock = System.Windows.Forms.DockStyle.Bottom;
        this._label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this._label1.Location = new System.Drawing.Point(3, 10);
        this._label1.Name = "_label1";
        this._label1.Size = new System.Drawing.Size(174, 20);
        this._label1.TabIndex = 6;
        this._label1.Text = "Tên Dữ Liệu sẵn có";

        // Thiết lập cho btnOK
        this.btnOK.ButtonType = global::Controls.Controls.ButtonType.Done;
        this.btnOK.Dock = System.Windows.Forms.DockStyle.Right;
        this.btnOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this.btnOK.Location = new System.Drawing.Point(786, 429);
        this.btnOK.Name = "btnOK";
        this.btnOK.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
        this.btnOK.Size = new System.Drawing.Size(95, 29);
        this.btnOK.TabIndex = 1;
        this.btnOK.Text = "Đồng ý";
        this.btnOK.Click += new System.EventHandler(btnOK_Click);

        // Thiết lập cho txtText
        this.txtText.DetectUrls = false;
        this.txtText.Dock = System.Windows.Forms.DockStyle.Fill;
        this.txtText.Location = new System.Drawing.Point(183, 168);
        this.txtText.Name = "txtText";
        this.txtText.Size = new System.Drawing.Size(698, 255);
        this.txtText.TabIndex = 0;
        this.txtText.Text = "";
        this.txtText.HideLabel = false;
        this.txtText.Label = "Công thức:";
        this.txtText.TextChanged += new System.EventHandler(txtText_TextChanged);
        this.txtText.KeyDown += new System.Windows.Forms.KeyEventHandler(txtText_KeyDown);

        // Thiết lập cho pnFormulas
        this.pnFormulas.AutoScroll = true;
        this.pnFormulas.Dock = System.Windows.Forms.DockStyle.Fill;
        this.pnFormulas.Location = new System.Drawing.Point(183, 33);
        this.pnFormulas.Name = "pnFormulas";
        this.pnFormulas.Size = new System.Drawing.Size(698, 129);
        this.pnFormulas.TabIndex = 2;

        // Thiết lập cho lbFormula
        this.lbFormula.AutoSize = true;
        this.lbFormula.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.lbFormula.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this.lbFormula.Location = new System.Drawing.Point(183, 10);
        this.lbFormula.Name = "lbFormula";
        this.lbFormula.Size = new System.Drawing.Size(698, 20);
        this.lbFormula.TabIndex = 4;
        this.lbFormula.Text = "Hàm tạo sẵn";

        // Thiết lập cho gridAttrs
        this.gridAttrs.AllowUserToAddRows = false;
        this.gridAttrs.AllowUserToDeleteRows = false;
        this.gridAttrs.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
        this.gridAttrs.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
        this.gridAttrs.BackgroundColor = System.Drawing.Color.White;
        this.gridAttrs.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.EnableWithoutHeaderText;
        dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
        dataGridViewCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
        dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
        dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
        dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
        this.gridAttrs.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
        this.gridAttrs.ColumnHeadersHeight = 32;
        this.gridAttrs.ColumnHeadersVisible = false;
        this.gridAttrs.Columns.AddRange(this.Column1);
        this.gridAttrs.Dock = System.Windows.Forms.DockStyle.Fill;
        this.gridAttrs.Location = new System.Drawing.Point(3, 33);
        this.gridAttrs.Name = "gridAttrs";
        this.gridAttrs.ReadOnly = true;
        this.gridAttrs.RowHeadersVisible = false;
        dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this.gridAttrs.RowsDefaultCellStyle = dataGridViewCellStyle2;
        this.tableMain.SetRowSpan(this.gridAttrs, 2);
        this.gridAttrs.RowTemplate.Height = 25;
        this.gridAttrs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
        this.gridAttrs.Size = new System.Drawing.Size(174, 390);
        this.gridAttrs.TabIndex = 7;
        this.gridAttrs.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(gridAttrs_CellClick);
        this.gridAttrs.KeyDown += new System.Windows.Forms.KeyEventHandler(gridAttrs_KeyDown);
        this.Column1.HeaderText = "Tên dữ liệu sẵn có1";
        this.Column1.Name = "Column1";
        this.Column1.ReadOnly = true;
        this.Column1.Width = 5;

        // Cài đặt cho form
        base.AcceptButton = this.btnOK;
        base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
        base.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
        base.ClientSize = new System.Drawing.Size(884, 461);
        base.Controls.Add(this.tableMain);
        base.MaximizeBox = false;
        base.MinimizeBox = false;
        base.Name = "f_template_edit_formula";
        this.Text = "Hỗ trợ nhập nhanh Công thức";
        base.Load += new System.EventHandler(f_template_edit_formula_Load);
        this.tableMain.ResumeLayout(false);
        this.tableMain.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)this.gridAttrs).EndInit();
        base.ResumeLayout(false);
    }
}
