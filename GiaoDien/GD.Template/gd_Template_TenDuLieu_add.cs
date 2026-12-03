using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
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
using Models.Interfaces.Client;
using Models.Interfaces.Core;
using Models.Interfaces.Template;
using Models.Models.Core;
using Models.Models.Template;
using Models.ResourceFiles.Messages;
using Sunny.UI;

namespace GD.Template;

public class gd_Template_TenDuLieu_add : BaseForm
{
	private Guid _folderId;

	private IClientService _clientService;

	private ITemplateAttributeService _templateAttributeService;

	private FormHelper<AttributeCreateModel> _formHelper;

	private IContainer components;

	private Button_5491 _btSave;

	private Button_5491 _btClose;

	private Btn_Switch _cbIsShow;

	private RichText_MB _txtFormular;

	private DropDownList_5491 _cbDataType;

	private Button_5491 _btColor;

	private TextBox_5491 _txtColor;

	private Btn_Switch _IsSearch;

	private TextBox_5491 _txtAttributeTitle;

	private TextBox_5491 _txtPosition;

	private Button_5491 _formFormular;

	private Btn_Switch _cbIsPrimary;

	private TextBox_5491 txtFontColor;

	private Button_5491 btnFontColor;

	private DropDownList_5491 _txtAutoFormular;

	private DropDownList_5491 _txtReference;

	private ToolTip toolTipMain;

	private TableLayoutPanel tableLayoutPanel1;

	private Panel panel1;

	private Panel panel2;

	private Panel panel3;

	private Panel panel4;

	private Panel panel5;

	private Label btnFormulaHelp;

	public EventHandler SuccessCallBack { get; set; }

	public gd_Template_TenDuLieu_add(ITemplateAttributeService templateAttributeService, IClientService clientService)
	{
		InitializeComponent();
		_clientService = clientService;
		_templateAttributeService = templateAttributeService;
		_formHelper = new FormHelper<AttributeCreateModel>();
	}

	public void Init(Guid folderId, int nextPosition)
	{
		_cbIsShow.Checked = true;
		_txtPosition.Text = nextPosition.ToString();
		_folderId = folderId;
		_formHelper.Model.FolderId = _folderId;
		_formHelper.Map(_txtFormular, (AttributeCreateModel m) => m.Formular).Map(_txtColor, (AttributeCreateModel m) => m.Color).Map(_IsSearch, (AttributeCreateModel m) => m.IsSearch)
			.Map(_cbIsShow, (AttributeCreateModel m) => m.IsShow)
			.Map(_cbIsPrimary, (AttributeCreateModel m) => m.IsPrimary)
			.Map(_txtPosition, (AttributeCreateModel m) => m.Position)
			.Map(txtFontColor, (AttributeCreateModel m) => m.FontColor);
		_cbDataType.SetDataSourceEnum<DataType>();
		_txtAutoFormular.SetDataSource(FormulaHelper.GetAutoFormulaList(), "Value", "Key");
		if (nextPosition == 1)
		{
			_cbIsPrimary.Checked = true;
		}
		List<AttributeListItemModel> attributes = _templateAttributeService.GetAttributes(FormCore.User, folderId);
		attributes.Insert(0, new AttributeListItemModel
		{
			Id = Guid.Empty,
			AttributeName = ""
		});
		_txtReference.SetDataSource(attributes, "AttributeName", "Id");
	}

	private void f_template_folder_add_Load(object sender, EventArgs e)
	{
		_txtAttributeTitle.AutoCompleteSource = AutoCompleteSource.CustomSource;
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(this);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			eLoading.Result = _clientService.GetSuggestAttributes(FormCore.User);
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			if (eLoading.Result is string[] value)
			{
				_txtAttributeTitle.AutoCompleteCustomSource.AddRange(value);
			}
		};
		loading.RunWorkerAsync();
	}

	private void _btColor_Click(object sender, EventArgs e)
	{
		ColorDialog colorDialog = new ColorDialog();
		if (colorDialog.ShowDialog() == DialogResult.OK)
		{
			_txtColor.Text = colorDialog.Color.ToArgb().ToString();
			//_txtColor.BackColor = colorDialog.Color;
			_txtColor.FillColor = colorDialog.Color;
		}
	}

	private void _btSave_Click(object sender, EventArgs e)
	{
		AttributeCreateModel model = _formHelper.Model;
		model.AttributeName = _txtAttributeTitle.Text.Trim();
		model.Formular = model.Formular.Trim();
        //if (model.AttributeName.IsNullOrWhiteSpace())
        if (Models.Extensions.StringExtension.IsNullOrWhiteSpace(model.AttributeName))
        {
			//ShowMessage("Tên dữ liệu không được để trống!");
            this.ShowWarningTip("Tên dữ liệu không được để trống!");
            return;
		}
		string text = _txtAutoFormular.SelectedValueT<string>();
		if (text != null)
		{
			model.AutoFormular = text.ToString();
		}
		model.AttrReference = _txtReference.SelectedValueT<Guid?>();
		model.DataType = _cbDataType.SelectedValueT<int>();
		if (model.AttrReference == Guid.Empty)
		{
			model.AttrReference = null;
		}
		ResponseModel responseModel = _templateAttributeService.CreateAttribute(FormCore.User, model);
		if (responseModel.Status == Status.Success)
		{
			SuccessCallBack?.Invoke(this, null);
			Close();
		}
		else
		{
			//ShowMessage(responseModel.Message);
			this.ShowErrorDialog(Res_Warning.ErrorTitle, responseModel.Message, UIStyle.Red, true, 3000);

        }
	}

	private void _formFormular_Click(object sender, EventArgs e)
	{
		MauBieuIoc.Kernel.Get<IFormularHelpForm>(new IParameter[0]).ShowDialog();
		base.DialogResult = DialogResult.None;
	}

	private void _btClose_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnFontColor_Click(object sender, EventArgs e)
	{
		ColorDialog colorDialog = new ColorDialog();
		if (colorDialog.ShowDialog() == DialogResult.OK)
		{
			txtFontColor.Text = colorDialog.Color.ToArgb().ToString();
			txtFontColor.ForeColor = colorDialog.Color;
		}
	}

	private void _txtFormular_MouseDoubleClick(object sender, MouseEventArgs e)
	{
	}

	private void btnFormulaHelp_Click(object sender, EventArgs e)
	{
		List<AttributeListItemModel> attributes = _templateAttributeService.GetAttributes(FormCore.User, _folderId);
		gd_Template_Import_formula obj = new gd_Template_Import_formula(_txtFormular.Text);
		obj.Init(attributes.Select((AttributeListItemModel q) => q.AttributeName).ToList());
		obj.TextChangingEvent = delegate(string txt)
		{
			_txtFormular.Text = txt;
		};
		obj.ShowDialog();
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
		this.components = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.Template.gd_Template_TenDuLieu_add));
		this._cbDataType = new Controls.Controls.DropDownList_5491();
		this._cbIsShow = new Controls.Controls.Btn_Switch();
		this._txtFormular = new Controls.Controls.RichText_MB();
		this._btClose = new Controls.Controls.Button_5491();
		this._btSave = new Controls.Controls.Button_5491();
		this._btColor = new Controls.Controls.Button_5491();
		this._txtColor = new Controls.Controls.TextBox_5491();
		this._IsSearch = new Controls.Controls.Btn_Switch();
		this._txtAttributeTitle = new Controls.Controls.TextBox_5491();
		this._txtPosition = new Controls.Controls.TextBox_5491();
		this._formFormular = new Controls.Controls.Button_5491();
		this._cbIsPrimary = new Controls.Controls.Btn_Switch();
		this.txtFontColor = new Controls.Controls.TextBox_5491();
		this.btnFontColor = new Controls.Controls.Button_5491();
		this._txtAutoFormular = new Controls.Controls.DropDownList_5491();
		this._txtReference = new Controls.Controls.DropDownList_5491();
		this.toolTipMain = new System.Windows.Forms.ToolTip(this.components);
		this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
		this.panel2 = new System.Windows.Forms.Panel();
		this.panel1 = new System.Windows.Forms.Panel();
		this.panel3 = new System.Windows.Forms.Panel();
		this.panel4 = new System.Windows.Forms.Panel();
		this.panel5 = new System.Windows.Forms.Panel();
		this.btnFormulaHelp = new System.Windows.Forms.Label();
		this.tableLayoutPanel1.SuspendLayout();
		this.panel2.SuspendLayout();
		this.panel1.SuspendLayout();
		this.panel3.SuspendLayout();
		this.panel4.SuspendLayout();
		this.panel5.SuspendLayout();
		base.SuspendLayout();
		//this._cbDataType.ComboBoxStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cbDataType.Dock = System.Windows.Forms.DockStyle.Fill;
		this._cbDataType.IsTrigger = false;
		this._cbDataType.Label = "Kiểu dữ liệu";
		this._cbDataType.Location = new System.Drawing.Point(12, 59);
		this._cbDataType.Margin = new System.Windows.Forms.Padding(4);
		this._cbDataType.Name = "_cbDataType";
		this._cbDataType.SelectedIndex = -1;
		this._cbDataType.SelectedValue = null;
		this._cbDataType.Size = new System.Drawing.Size(376, 47);
		this._cbDataType.TabIndex = 1;
		this._cbIsShow.Checked = false;
		this._cbIsShow.Label = "Hiển thị";
		this._cbIsShow.Location = new System.Drawing.Point(4, 4);
		this._cbIsShow.Margin = new System.Windows.Forms.Padding(4);
		this._cbIsShow.Name = "_cbIsShow";
		this._cbIsShow.Size = new System.Drawing.Size(115, 24);
		this._cbIsShow.TabIndex = 10;
		this._txtFormular.Dock = System.Windows.Forms.DockStyle.Fill;
		this._txtFormular.HideLabel = false;
		this._txtFormular.Label = "Công thức";
		this._txtFormular.Location = new System.Drawing.Point(0, 0);
		this._txtFormular.Margin = new System.Windows.Forms.Padding(4);
		this._txtFormular.Name = "_txtFormular";
		this._txtFormular.Padding = new System.Windows.Forms.Padding(3, 0, 3, 3);
		this._txtFormular.ReadOnly = false;
		this._txtFormular.Size = new System.Drawing.Size(768, 218);
		this._txtFormular.TabIndex = 3;
		this._txtFormular.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(_txtFormular_MouseDoubleClick);
		this._btClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btClose.ButtonType = global::Controls.Controls.ButtonType.Close;
		this._btClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this._btClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btClose.Location = new System.Drawing.Point(292, 4);
		this._btClose.Name = "_btClose";
		this._btClose.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btClose.Size = new System.Drawing.Size(87, 32);
		this._btClose.TabIndex = 14;
		this._btClose.Text = "&Đóng";
        this._btClose.Click += new System.EventHandler(_btClose_Click);
		this._btSave.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btSave.ButtonType = global::Controls.Controls.ButtonType.Done;
		this._btSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btSave.Location = new System.Drawing.Point(208, 4);
		this._btSave.Name = "_btSave";
		this._btSave.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btSave.Size = new System.Drawing.Size(76, 32);
		this._btSave.TabIndex = 13;
		this._btSave.Text = "&Lưu";
		this._btSave.Click += new System.EventHandler(_btSave_Click);
		this._btColor.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btColor.ButtonType = global::Controls.Controls.ButtonType.Color;
		this._btColor.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btColor.Location = new System.Drawing.Point(300, 21);
		this._btColor.Name = "_btColor";
		this._btColor.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btColor.Size = new System.Drawing.Size(80, 30);
		this._btColor.TabIndex = 5;
		this._btColor.Text = "&Màu";
		this._btColor.Click += new System.EventHandler(_btColor_Click);
		this._txtColor.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._txtColor.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.None;
		this._txtColor.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None;
		this._txtColor.HideLabel = false;
		this._txtColor.Label = "Màu nền";
		this._txtColor.Location = new System.Drawing.Point(2, 2);
		this._txtColor.Name = "_txtColor";
		this._txtColor.ReadOnly = false;
		this._txtColor.Size = new System.Drawing.Size(292, 49);
		this._txtColor.TabIndex = 4;
		this._txtColor.UseSystemPasswordChar = false;
		this._IsSearch.Checked = false;
		this._IsSearch.Label = "Cho phép tìm kiếm";
		this._IsSearch.Location = new System.Drawing.Point(118, 4);
		this._IsSearch.Margin = new System.Windows.Forms.Padding(4);
		this._IsSearch.Name = "_IsSearch";
		this._IsSearch.Size = new System.Drawing.Size(183, 24);
		this._IsSearch.TabIndex = 11;
		this._txtAttributeTitle.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
		this._txtAttributeTitle.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None;
		this.tableLayoutPanel1.SetColumnSpan(this._txtAttributeTitle, 2);
		this._txtAttributeTitle.Dock = System.Windows.Forms.DockStyle.Fill;
		this._txtAttributeTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtAttributeTitle.HideLabel = false;
		this._txtAttributeTitle.Label = "Tên dữ liệu";
		this._txtAttributeTitle.Location = new System.Drawing.Point(10, 35);
		this._txtAttributeTitle.Margin = new System.Windows.Forms.Padding(2);
		this._txtAttributeTitle.Name = "_txtAttributeTitle";
		this._txtAttributeTitle.ReadOnly = false;
		this._txtAttributeTitle.Size = new System.Drawing.Size(764, 51);
		this._txtAttributeTitle.TabIndex = 0;
		this._txtAttributeTitle.UseSystemPasswordChar = false;
		this._txtPosition.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.None;
		this._txtPosition.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None;
		this._txtPosition.Dock = System.Windows.Forms.DockStyle.Fill;
		this._txtPosition.HideLabel = false;
		this._txtPosition.Label = "Vị trí hiển thị";
		this._txtPosition.Location = new System.Drawing.Point(12, 387);
		this._txtPosition.Margin = new System.Windows.Forms.Padding(4);
		this._txtPosition.Name = "_txtPosition";
		this._txtPosition.ReadOnly = false;
		this._txtPosition.Size = new System.Drawing.Size(376, 47);
		this._txtPosition.TabIndex = 8;
		this._txtPosition.UseSystemPasswordChar = false;
		this._formFormular.ButtonType = global::Controls.Controls.ButtonType.Help;
		this._formFormular.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this._formFormular.Dock = System.Windows.Forms.DockStyle.Left;
		this._formFormular.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._formFormular.Location = new System.Drawing.Point(11, 471);
		this._formFormular.Name = "_formFormular";
		this._formFormular.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._formFormular.Size = new System.Drawing.Size(185, 34);
		this._formFormular.TabIndex = 15;
		this._formFormular.Text = "Danh sách các hàm";
		this._formFormular.Click += new System.EventHandler(_formFormular_Click);
		this._cbIsPrimary.Checked = false;
		this._cbIsPrimary.Label = "Bắt buộc nhập";
		this._cbIsPrimary.Location = new System.Drawing.Point(310, 4);
		this._cbIsPrimary.Margin = new System.Windows.Forms.Padding(4);
		this._cbIsPrimary.Name = "_cbIsPrimary";
		this._cbIsPrimary.Size = new System.Drawing.Size(158, 24);
		this._cbIsPrimary.TabIndex = 12;
		this.txtFontColor.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtFontColor.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.None;
		this.txtFontColor.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None;
		this.txtFontColor.HideLabel = false;
		this.txtFontColor.Label = "Màu chữ";
		this.txtFontColor.Location = new System.Drawing.Point(2, 2);
		this.txtFontColor.Name = "txtFontColor";
		this.txtFontColor.ReadOnly = false;
		this.txtFontColor.Size = new System.Drawing.Size(291, 49);
		this.txtFontColor.TabIndex = 6;
		this.txtFontColor.UseSystemPasswordChar = false;
		this.btnFontColor.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnFontColor.ButtonType = global::Controls.Controls.ButtonType.Color;
		this.btnFontColor.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnFontColor.Location = new System.Drawing.Point(299, 21);
		this.btnFontColor.Name = "btnFontColor";
		this.btnFontColor.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this.btnFontColor.Size = new System.Drawing.Size(80, 30);
		this.btnFontColor.TabIndex = 7;
		this.btnFontColor.Text = "&Màu";
		this.btnFontColor.Click += new System.EventHandler(btnFontColor_Click);
		//this._txtAutoFormular.ComboBoxStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._txtAutoFormular.Dock = System.Windows.Forms.DockStyle.Fill;
		this._txtAutoFormular.IsTrigger = false;
		this._txtAutoFormular.Label = "Tự động sửa văn bản";
		this._txtAutoFormular.Location = new System.Drawing.Point(395, 58);
		this._txtAutoFormular.Name = "_txtAutoFormular";
		this._txtAutoFormular.SelectedIndex = -1;
		this._txtAutoFormular.SelectedValue = null;
		this._txtAutoFormular.Size = new System.Drawing.Size(378, 49);
		this._txtAutoFormular.TabIndex = 2;
		//this._txtReference.ComboBoxStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._txtReference.Dock = System.Windows.Forms.DockStyle.Fill;
		this._txtReference.IsTrigger = false;
		this._txtReference.Label = "Dữ liệu liên kết";
		this._txtReference.Location = new System.Drawing.Point(395, 386);
		this._txtReference.Name = "_txtReference";
		this._txtReference.SelectedIndex = -1;
		this._txtReference.SelectedValue = null;
		this._txtReference.Size = new System.Drawing.Size(378, 49);
		this._txtReference.TabIndex = 9;
		this.tableLayoutPanel1.ColumnCount = 2;
		this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
		this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
		this.tableLayoutPanel1.Controls.Add(this.panel2, 1, 3);
		this.tableLayoutPanel1.Controls.Add(this._txtReference, 1, 4);
		this.tableLayoutPanel1.Controls.Add(this._txtAttributeTitle, 0, 0);
		this.tableLayoutPanel1.Controls.Add(this._cbDataType, 0, 1);
		this.tableLayoutPanel1.Controls.Add(this._txtAutoFormular, 1, 1);
		this.tableLayoutPanel1.Controls.Add(this.panel1, 0, 3);
		this.tableLayoutPanel1.Controls.Add(this._txtPosition, 0, 4);
		this.tableLayoutPanel1.Controls.Add(this._formFormular, 0, 6);
		this.tableLayoutPanel1.Controls.Add(this.panel3, 1, 6);
		this.tableLayoutPanel1.Controls.Add(this.panel4, 0, 5);
		this.tableLayoutPanel1.Controls.Add(this.panel5, 0, 2);
		this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
		this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
		this.tableLayoutPanel1.Name = "tableLayoutPanel1";
		this.tableLayoutPanel1.Padding = new System.Windows.Forms.Padding(8, 0, 8, 3);
		this.tableLayoutPanel1.RowCount = 7;
		this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 65f));
		this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 65f));
		this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
		this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 65f));
		this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 65f));
		this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30f));
		this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40f));
		this.tableLayoutPanel1.Size = new System.Drawing.Size(784, 511);
		this.tableLayoutPanel1.TabIndex = 26;
		this.panel2.Controls.Add(this.txtFontColor);
		this.panel2.Controls.Add(this.btnFontColor);
		this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
		this.panel2.Location = new System.Drawing.Point(392, 328);
		this.panel2.Margin = new System.Windows.Forms.Padding(0);
		this.panel2.Name = "panel2";
		this.panel2.Size = new System.Drawing.Size(384, 55);
		this.panel2.TabIndex = 26;
		this.panel1.Controls.Add(this._txtColor);
		this.panel1.Controls.Add(this._btColor);
		this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		this.panel1.Location = new System.Drawing.Point(8, 328);
		this.panel1.Margin = new System.Windows.Forms.Padding(0);
		this.panel1.Name = "panel1";
		this.panel1.Size = new System.Drawing.Size(384, 55);
		this.panel1.TabIndex = 25;
		this.panel3.Controls.Add(this._btClose);
		this.panel3.Controls.Add(this._btSave);
		this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
		this.panel3.Location = new System.Drawing.Point(392, 468);
		this.panel3.Margin = new System.Windows.Forms.Padding(0);
		this.panel3.Name = "panel3";
		this.panel3.Size = new System.Drawing.Size(384, 40);
		this.panel3.TabIndex = 27;
		this.tableLayoutPanel1.SetColumnSpan(this.panel4, 2);
		this.panel4.Controls.Add(this._cbIsShow);
		this.panel4.Controls.Add(this._IsSearch);
		this.panel4.Controls.Add(this._cbIsPrimary);
		this.panel4.Dock = System.Windows.Forms.DockStyle.Fill;
		this.panel4.Location = new System.Drawing.Point(8, 438);
		this.panel4.Margin = new System.Windows.Forms.Padding(0);
		this.panel4.Name = "panel4";
		this.panel4.Size = new System.Drawing.Size(768, 30);
		this.panel4.TabIndex = 28;
		this.tableLayoutPanel1.SetColumnSpan(this.panel5, 2);
		this.panel5.Controls.Add(this.btnFormulaHelp);
		this.panel5.Controls.Add(this._txtFormular);
		this.panel5.Dock = System.Windows.Forms.DockStyle.Fill;
		this.panel5.Location = new System.Drawing.Point(8, 110);
		this.panel5.Margin = new System.Windows.Forms.Padding(0);
		this.panel5.Name = "panel5";
		this.panel5.Size = new System.Drawing.Size(768, 218);
		this.panel5.TabIndex = 29;
		this.btnFormulaHelp.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btnFormulaHelp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.btnFormulaHelp.Cursor = System.Windows.Forms.Cursors.Hand;
		this.btnFormulaHelp.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnFormulaHelp.Location = new System.Drawing.Point(621, 0);
		this.btnFormulaHelp.Margin = new System.Windows.Forms.Padding(0);
		this.btnFormulaHelp.Name = "btnFormulaHelp";
		this.btnFormulaHelp.Size = new System.Drawing.Size(142, 26);
		this.btnFormulaHelp.TabIndex = 4;
		this.btnFormulaHelp.Text = "Công thức";
		this.btnFormulaHelp.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.btnFormulaHelp.Click += new System.EventHandler(btnFormulaHelp_Click);
		base.AcceptButton = this._btSave;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
		base.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
		base.CancelButton = this._btClose;
		base.ClientSize = new System.Drawing.Size(784, 511);
		base.Controls.Add(this.tableLayoutPanel1);
		base.Name = "f_template_attribute_add";
		this.Text = "Thêm Tên dữ liệu";
		base.Load += new System.EventHandler(f_template_folder_add_Load);
		this.tableLayoutPanel1.ResumeLayout(false);
		this.panel2.ResumeLayout(false);
		this.panel1.ResumeLayout(false);
		this.panel3.ResumeLayout(false);
		this.panel4.ResumeLayout(false);
		this.panel5.ResumeLayout(false);
		base.ResumeLayout(false);
	}
}
