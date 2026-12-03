using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Web.UI.Design.WebControls;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Controls.Interfaces;
using Ninject;
using Ninject.Parameters;
using Models.Enums;
using Models.Helpers;
using Models.Interfaces.Client;
using Models.Interfaces.Core;
using Models.Interfaces.Template;
using Models.Models.Core;
using Models.Models.Template;
using Models.ResourceFiles.Template;
using Models.ResourceFiles.Messages;
using Sunny.UI;

namespace GD.Template;

public class gd_Template_DanhSach_TenDuLieu_edit : BaseForm
{
	private FormHelper<TemplateAssetAttributeEditModel> _formHelper;

	private IClientService _clientService;

	private ITemplateAssetService _templateAssetService;

	private Guid _folderId;

	private Guid _assetCategoryId;

	private IContainer components;

	private DropDownList_5491 _cbDataType;

	private Btn_Switch _cbIsShow;

	private TextBox_5491 _txtColor;

	private RichText_MB _txtFormular;

	private Button_5491 _btClose;

	private Button_5491 _btColor;

	private Button_5491 _btSave;

	private TextBox_5491 _txtPosition;

	private Button_5491 _formFormular;

	private TextBox_MB _txtTotalName;

	private TextBox_5491 _txtTotalString;

	private Btn_Switch _cbTotal;

	private TextBox_5491 _txtExtension;

	private TextBox_5491 _txtAttributeName;

	private TextBox_5491 txtFontColor;

	private Button_5491 btnFontColor;

	private DropDownList_5491 _txtAutoFormular;

	private DropDownList_5491 _txtReference;

	private ToolTip toolTipMain;

	private TableLayoutPanel tableLayoutPanel1;

	private Panel panel1;

	private Label btnFormulaHelp;

	private Panel panel2;

	private Panel panel3;

	private Panel panel4;

	private Panel panel5;

	public EventHandler SuccessCallBack { get; set; }

	public gd_Template_DanhSach_TenDuLieu_edit(ITemplateAssetService templateAssetService, IClientService clientService)
	{
		InitializeComponent();
		_clientService = clientService;
		_templateAssetService = templateAssetService;
		_formHelper = new FormHelper<TemplateAssetAttributeEditModel>();
	}

	public void Init(Guid templateAssetId, Guid folderId, Guid assetCategoryId)
	{
		_folderId = folderId;
		_assetCategoryId = assetCategoryId;
		_formHelper.Map(_txtAttributeName, (TemplateAssetAttributeEditModel m) => m.AttributeName).Map(_txtFormular, (TemplateAssetAttributeEditModel m) => m.Formular).Map(_txtColor, (TemplateAssetAttributeEditModel m) => m.Color)
			.Map(_cbIsShow, (TemplateAssetAttributeEditModel m) => m.IsShow)
			.Map(_cbTotal, (TemplateAssetAttributeEditModel m) => m.HasTotal)
			.Map(_txtPosition, (TemplateAssetAttributeEditModel m) => m.Position)
			.Map(_txtExtension, (TemplateAssetAttributeEditModel m) => m.Extension)
			.Map(txtFontColor, (TemplateAssetAttributeEditModel m) => m.FontColor);
		_cbDataType.SetDataSourceEnum<DataType>();
		_formHelper.Model = _templateAssetService.GetUpdateTemplateAssetAttribute(FormCore.User, templateAssetId);
		if (_formHelper.Model != null)
		{
			ColorHelper.TryApply(_formHelper.Model.Color, delegate(Color color)
			{
				_txtColor.BackColor = color;
			});
			ColorHelper.TryApply(_formHelper.Model.FontColor, delegate(Color color)
			{
				txtFontColor.ForeColor = color;
			});
		}
		//_txtAutoFormular.SetDataSource(FormulaHelper.GetAutoFormulaList_0323(), "Value", "Key");
        _txtAutoFormular.SetDataSource(FormulaHelper.GetAutoFormulaList(), "Value", "Key");
        _txtAutoFormular.SelectedValue = _formHelper.Model.AutoFormular;
		UpdateTotalName();
		_cbDataType.SelectedValue = _formHelper.Model.DataType;
		List<TemplateAssetAttributeListItemModel> templateAssets = _templateAssetService.GetTemplateAssets(FormCore.User, folderId, assetCategoryId);
		templateAssets = templateAssets.Where((TemplateAssetAttributeListItemModel q) => q.Id != templateAssetId).ToList();
		templateAssets.Insert(0, new TemplateAssetAttributeListItemModel
		{
			Id = Guid.Empty,
			AttributeName = ""
		});
		_txtReference.SetDataSource(templateAssets, "AttributeName", "Id");
		_txtReference.SelectedValue = _formHelper.Model.AttrReference;
	}

	private void f_template_asset_edit_Load(object sender, EventArgs e)
	{
		Guid categoryId = _formHelper.Model.CategoryId;
		_txtAttributeName.AutoCompleteSource = AutoCompleteSource.CustomSource;
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(this);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			eLoading.Result = _clientService.GetSuggestAssetAttributes(FormCore.User, categoryId);
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			if (eLoading.Result is string[] value)
			{
				_txtAttributeName.AutoCompleteCustomSource.AddRange(value);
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
			_txtColor.FillColor = colorDialog.Color;
		}
	}

	private void _btSave_Click(object sender, EventArgs e)
	{
		if (string.IsNullOrWhiteSpace(_txtAttributeName.Text))
		{
            this.ShowErrorDialog(Res_Warning.ErrorTitle, TemplateRes.PropertiesNameRequired, UIStyle.Red, true, 3000);
            return;
		}
		string text = _txtAutoFormular.SelectedValueT<string>();
		if (text != null)
		{
			_formHelper.Model.AutoFormular = text.ToString();
		}
		_txtFormular.Text = _txtFormular.Text.Trim();
		_formHelper.Model.AttrReference = _txtReference.SelectedValueT<Guid?>();
		_formHelper.Model.DataType = _cbDataType.SelectedValueT<int>();
		if (_formHelper.Model.AttrReference == Guid.Empty)
		{
			_formHelper.Model.AttrReference = null;
		}
		ResponseModel responseModel = _templateAssetService.UpdateTemplateAssetAttribute(FormCore.User, _formHelper.Model);
		if (responseModel.Status == Status.Success)
		{
			SuccessCallBack?.Invoke(this, null);
			this.ShowSuccessTip(Res_Messages.UpdateSuccess);
			Close();
		}
		else
		{
            this.ShowErrorDialog(Res_Warning.ErrorTitle, responseModel.Message, UIStyle.Red, true, 3000);
        }
	}

	private void _formFormular_Click(object sender, EventArgs e)
	{
		MauBieuIoc.Kernel.Get<IFormularHelpForm>(new IParameter[0]).ShowDialog();
		base.DialogResult = DialogResult.None;
	}

	private void _txtAttributeName_Leave(object sender, EventArgs e)
	{
		UpdateTotalName();
	}

	private void _cbTotal_CheckedChanged(object sender, EventArgs e)
	{
		UpdateTotalName();
	}

	private void _btClose_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void UpdateTotalName()
	{
		string text = string.Empty;
		string text2 = string.Empty;
		if (_cbTotal.Checked && !string.IsNullOrEmpty(_txtAttributeName.Text))
		{
			text = string.Format(TemplateRes.TotalName, _txtAttributeName.Text);
			text2 = string.Format(TemplateRes.TotalNameString, _txtAttributeName.Text);
		}
		if (_cbTotal.Checked)
		{
			_txtExtension.ReadOnly = false;
		}
		else
		{
			_txtExtension.Text = null;
			_txtExtension.ReadOnly = false;
		}
		_txtTotalName.Text = text;
		_txtTotalString.Text = text2;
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
		List<TemplateAssetAttributeListItemModel> templateAssets = _templateAssetService.GetTemplateAssets(FormCore.User, _folderId, _assetCategoryId);
		gd_Template_Import_formula obj = new gd_Template_Import_formula(_txtFormular.Text);
		obj.Init(templateAssets.Select((TemplateAssetAttributeListItemModel q) => q.AttributeName).ToList());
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.Template.gd_Template_DanhSach_TenDuLieu_edit));
		this._cbDataType = new Controls.Controls.DropDownList_5491();
		this._cbIsShow = new Controls.Controls.Btn_Switch();
		this._txtColor = new Controls.Controls.TextBox_5491();
		this._txtFormular = new Controls.Controls.RichText_MB();
		this._btClose = new Controls.Controls.Button_5491();
		this._btColor = new Controls.Controls.Button_5491();
		this._btSave = new Controls.Controls.Button_5491();
		this._txtPosition = new Controls.Controls.TextBox_5491();
		this._formFormular = new Controls.Controls.Button_5491();
		this._txtTotalName = new Controls.Controls.TextBox_MB();
		this._txtTotalString = new Controls.Controls.TextBox_5491();
		this._cbTotal = new Controls.Controls.Btn_Switch();
		this._txtExtension = new Controls.Controls.TextBox_5491();
		this._txtAttributeName = new Controls.Controls.TextBox_5491();
		this.txtFontColor = new Controls.Controls.TextBox_5491();
		this.btnFontColor = new Controls.Controls.Button_5491();
		this._txtAutoFormular = new Controls.Controls.DropDownList_5491();
		this._txtReference = new Controls.Controls.DropDownList_5491();
		this.toolTipMain = new System.Windows.Forms.ToolTip(this.components);
		this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
		this.panel3 = new System.Windows.Forms.Panel();
		this.panel1 = new System.Windows.Forms.Panel();
		this.btnFormulaHelp = new System.Windows.Forms.Label();
		this.panel2 = new System.Windows.Forms.Panel();
		this.panel4 = new System.Windows.Forms.Panel();
		this.panel5 = new System.Windows.Forms.Panel();
		this.tableLayoutPanel1.SuspendLayout();
		this.panel3.SuspendLayout();
		this.panel1.SuspendLayout();
		this.panel2.SuspendLayout();
		this.panel4.SuspendLayout();
		this.panel5.SuspendLayout();
		base.SuspendLayout();
		//this._cbDataType.ComboBoxStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cbDataType.Dock = System.Windows.Forms.DockStyle.Fill;
		this._cbDataType.IsTrigger = false;
		this._cbDataType.Label = "Loại dữ liệu";
		this._cbDataType.Location = new System.Drawing.Point(12, 59);
		this._cbDataType.Margin = new System.Windows.Forms.Padding(4);
		this._cbDataType.Name = "_cbDataType";
		this._cbDataType.SelectedIndex = -1;
		this._cbDataType.SelectedValue = null;
		this._cbDataType.Size = new System.Drawing.Size(376, 47);
		this._cbDataType.TabIndex = 1;
		this._cbIsShow.Checked = false;
		this._cbIsShow.Dock = System.Windows.Forms.DockStyle.Fill;
		this._cbIsShow.Label = "Hiển thị";
		this._cbIsShow.Location = new System.Drawing.Point(12, 417);
		this._cbIsShow.Margin = new System.Windows.Forms.Padding(4);
		this._cbIsShow.Name = "_cbIsShow";
		this._cbIsShow.Size = new System.Drawing.Size(376, 47);
		this._cbIsShow.TabIndex = 9;
		this._txtColor.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._txtColor.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.None;
		this._txtColor.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None;
		this._txtColor.HideLabel = false;
		this._txtColor.Label = "Màu nền";
		this._txtColor.Location = new System.Drawing.Point(2, 2);
		this._txtColor.Margin = new System.Windows.Forms.Padding(4);
		this._txtColor.Name = "_txtColor";
		this._txtColor.ReadOnly = false;
		this._txtColor.Size = new System.Drawing.Size(287, 50);
		this._txtColor.TabIndex = 3;
		this._txtColor.UseSystemPasswordChar = false;
		this._txtFormular.Dock = System.Windows.Forms.DockStyle.Fill;
		this._txtFormular.HideLabel = false;
		this._txtFormular.Label = "Công thức";
		this._txtFormular.Location = new System.Drawing.Point(0, 0);
		this._txtFormular.Margin = new System.Windows.Forms.Padding(4);
		this._txtFormular.Name = "_txtFormular";
		this._txtFormular.Padding = new System.Windows.Forms.Padding(3, 0, 3, 3);
		this._txtFormular.ReadOnly = false;
		this._txtFormular.Size = new System.Drawing.Size(768, 138);
		this._txtFormular.TabIndex = 2;
		this._txtFormular.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(_txtFormular_MouseDoubleClick);
		this._btClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btClose.ButtonType = global::Controls.Controls.ButtonType.Close;
		this._btClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this._btClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btClose.Location = new System.Drawing.Point(295, 4);
		this._btClose.Name = "_btClose";
		this._btClose.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btClose.Size = new System.Drawing.Size(85, 32);
		this._btClose.TabIndex = 12;
		this._btClose.Text = "Đón&g";
		this._btClose.Click += new System.EventHandler(_btClose_Click);
		this._btColor.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btColor.ButtonType = global::Controls.Controls.ButtonType.Color;
		this._btColor.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btColor.Location = new System.Drawing.Point(296, 23);
		this._btColor.Name = "_btColor";
		this._btColor.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btColor.Size = new System.Drawing.Size(85, 30);
		this._btColor.TabIndex = 4;
		this._btColor.Text = "&Chọn";
		this._btColor.Click += new System.EventHandler(_btColor_Click);
		this._btSave.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btSave.ButtonType = global::Controls.Controls.ButtonType.Done;
		this._btSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btSave.Location = new System.Drawing.Point(214, 4);
		this._btSave.Name = "_btSave";
		this._btSave.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btSave.Size = new System.Drawing.Size(73, 32);
		this._btSave.TabIndex = 11;
		this._btSave.Text = "&Lưu";
		this._btSave.Click += new System.EventHandler(_btSave_Click);
		this._txtPosition.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.None;
		this._txtPosition.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None;
		this._txtPosition.Dock = System.Windows.Forms.DockStyle.Fill;
		this._txtPosition.HideLabel = false;
		this._txtPosition.Label = "Vị trí hiển thị";
		this._txtPosition.Location = new System.Drawing.Point(12, 307);
		this._txtPosition.Margin = new System.Windows.Forms.Padding(4);
		this._txtPosition.Name = "_txtPosition";
		this._txtPosition.ReadOnly = false;
		this._txtPosition.Size = new System.Drawing.Size(376, 47);
		this._txtPosition.TabIndex = 5;
		this._txtPosition.UseSystemPasswordChar = false;
		this._formFormular.ButtonType = global::Controls.Controls.ButtonType.Help;
		this._formFormular.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this._formFormular.Dock = System.Windows.Forms.DockStyle.Left;
		this._formFormular.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._formFormular.Location = new System.Drawing.Point(11, 471);
		this._formFormular.Name = "_formFormular";
		this._formFormular.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._formFormular.Size = new System.Drawing.Size(186, 34);
		this._formFormular.TabIndex = 10;
		this._formFormular.Text = "Danh sách các hàm";
		this._formFormular.Click += new System.EventHandler(_formFormular_Click);
		this._txtTotalName.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._txtTotalName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtTotalName.Label = null;
		this._txtTotalName.Location = new System.Drawing.Point(3, 22);
		this._txtTotalName.Name = "_txtTotalName";
		this._txtTotalName.ReadOnly = true;
		this._txtTotalName.Size = new System.Drawing.Size(378, 29);
		this._txtTotalName.TabIndex = 6;
		this._txtTotalString.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.None;
		this._txtTotalString.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None;
		this._txtTotalString.Dock = System.Windows.Forms.DockStyle.Fill;
		this._txtTotalString.HideLabel = false;
		this._txtTotalString.Label = "Tên Dữ Liệu tổng cộng bằng chữ";
		this._txtTotalString.Location = new System.Drawing.Point(11, 361);
		this._txtTotalString.Name = "_txtTotalString";
		this._txtTotalString.ReadOnly = true;
		this._txtTotalString.Size = new System.Drawing.Size(378, 49);
		this._txtTotalString.TabIndex = 7;
		this._txtTotalString.UseSystemPasswordChar = false;
		//this._cbTotal.AutoSize = true;
		this._cbTotal.Checked = false;
		this._cbTotal.Label = "Chọn tính tổng cộng";
		this._cbTotal.Location = new System.Drawing.Point(3, 3);
		this._cbTotal.Name = "_cbTotal";
		this._cbTotal.Size = new System.Drawing.Size(197, 24);
		this._cbTotal.TabIndex = 6;
		this._cbTotal.CheckedChanged += new System.EventHandler(_cbTotal_CheckedChanged);
		this._txtExtension.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.None;
		this._txtExtension.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None;
		this._txtExtension.Dock = System.Windows.Forms.DockStyle.Fill;
		this._txtExtension.HideLabel = false;
		this._txtExtension.Label = "Chuỗi mở rộng sau phần đọc chữ";
		this._txtExtension.Location = new System.Drawing.Point(395, 361);
		this._txtExtension.Name = "_txtExtension";
		this._txtExtension.ReadOnly = true;
		this._txtExtension.Size = new System.Drawing.Size(378, 49);
		this._txtExtension.TabIndex = 8;
		this._txtExtension.UseSystemPasswordChar = false;
		this._txtAttributeName.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
		this._txtAttributeName.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.tableLayoutPanel1.SetColumnSpan(this._txtAttributeName, 2);
		this._txtAttributeName.Dock = System.Windows.Forms.DockStyle.Fill;
		this._txtAttributeName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtAttributeName.HideLabel = false;
		this._txtAttributeName.Label = "Tên dữ liệu";
		this._txtAttributeName.Location = new System.Drawing.Point(12, 5);
		this._txtAttributeName.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this._txtAttributeName.Name = "_txtAttributeName";
		this._txtAttributeName.ReadOnly = false;
		this._txtAttributeName.Size = new System.Drawing.Size(760, 45);
		this._txtAttributeName.TabIndex = 0;
		this._txtAttributeName.UseSystemPasswordChar = false;
		this.txtFontColor.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtFontColor.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.None;
		this.txtFontColor.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None;
		this.txtFontColor.HideLabel = false;
		this.txtFontColor.Label = "Màu chữ";
		this.txtFontColor.Location = new System.Drawing.Point(2, 2);
		this.txtFontColor.Margin = new System.Windows.Forms.Padding(4);
		this.txtFontColor.Name = "txtFontColor";
		this.txtFontColor.ReadOnly = false;
		this.txtFontColor.Size = new System.Drawing.Size(286, 50);
		this.txtFontColor.TabIndex = 18;
		this.txtFontColor.UseSystemPasswordChar = false;
		this.btnFontColor.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnFontColor.ButtonType = global::Controls.Controls.ButtonType.Color;
		this.btnFontColor.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnFontColor.Location = new System.Drawing.Point(295, 23);
		this.btnFontColor.Name = "btnFontColor";
		this.btnFontColor.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this.btnFontColor.Size = new System.Drawing.Size(85, 30);
		this.btnFontColor.TabIndex = 19;
		this.btnFontColor.Text = "&Chọn";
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
		this._txtAutoFormular.TabIndex = 24;
		//this._txtReference.ComboBoxStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._txtReference.Dock = System.Windows.Forms.DockStyle.Fill;
		this._txtReference.IsTrigger = false;
		this._txtReference.Label = "Dữ liệu liên kết";
		this._txtReference.Location = new System.Drawing.Point(395, 416);
		this._txtReference.Name = "_txtReference";
		this._txtReference.SelectedIndex = -1;
		this._txtReference.SelectedValue = null;
		this._txtReference.Size = new System.Drawing.Size(378, 49);
		this._txtReference.TabIndex = 25;
		this.tableLayoutPanel1.ColumnCount = 2;
		this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
		this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
		this.tableLayoutPanel1.Controls.Add(this.panel3, 1, 3);
		this.tableLayoutPanel1.Controls.Add(this._txtReference, 1, 6);
		this.tableLayoutPanel1.Controls.Add(this._txtAttributeName, 0, 0);
		this.tableLayoutPanel1.Controls.Add(this._cbDataType, 0, 1);
		this.tableLayoutPanel1.Controls.Add(this._txtPosition, 0, 4);
		this.tableLayoutPanel1.Controls.Add(this._cbIsShow, 0, 6);
		this.tableLayoutPanel1.Controls.Add(this._formFormular, 0, 7);
		this.tableLayoutPanel1.Controls.Add(this._txtExtension, 1, 5);
		this.tableLayoutPanel1.Controls.Add(this._txtAutoFormular, 1, 1);
		this.tableLayoutPanel1.Controls.Add(this.panel1, 0, 2);
		this.tableLayoutPanel1.Controls.Add(this.panel2, 0, 3);
		this.tableLayoutPanel1.Controls.Add(this.panel4, 1, 4);
		this.tableLayoutPanel1.Controls.Add(this._txtTotalString, 0, 5);
		this.tableLayoutPanel1.Controls.Add(this.panel5, 1, 7);
		this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
		this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
		this.tableLayoutPanel1.Name = "tableLayoutPanel1";
		this.tableLayoutPanel1.Padding = new System.Windows.Forms.Padding(8, 0, 8, 3);
		this.tableLayoutPanel1.RowCount = 8;
		this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 75f));
		this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 65f));
		this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
		this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 55f));
		this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 65f));
		this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 65f));
		this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 65f));
		this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40f));
		this.tableLayoutPanel1.Size = new System.Drawing.Size(784, 511);
		this.tableLayoutPanel1.TabIndex = 26;
		this.panel3.Controls.Add(this.txtFontColor);
		this.panel3.Controls.Add(this.btnFontColor);
		this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
		this.panel3.Location = new System.Drawing.Point(392, 248);
		this.panel3.Margin = new System.Windows.Forms.Padding(0);
		this.panel3.Name = "panel3";
		this.panel3.Size = new System.Drawing.Size(384, 55);
		this.panel3.TabIndex = 27;
		this.tableLayoutPanel1.SetColumnSpan(this.panel1, 2);
		this.panel1.Controls.Add(this.btnFormulaHelp);
		this.panel1.Controls.Add(this._txtFormular);
		this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		this.panel1.Location = new System.Drawing.Point(8, 110);
		this.panel1.Margin = new System.Windows.Forms.Padding(0);
		this.panel1.Name = "panel1";
		this.panel1.Size = new System.Drawing.Size(768, 138);
		this.panel1.TabIndex = 25;
		this.btnFormulaHelp.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btnFormulaHelp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.btnFormulaHelp.Cursor = System.Windows.Forms.Cursors.Hand;
		this.btnFormulaHelp.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnFormulaHelp.Location = new System.Drawing.Point(622, 0);
		this.btnFormulaHelp.Margin = new System.Windows.Forms.Padding(0);
		this.btnFormulaHelp.Name = "btnFormulaHelp";
		this.btnFormulaHelp.Size = new System.Drawing.Size(142, 26);
		this.btnFormulaHelp.TabIndex = 3;
		this.btnFormulaHelp.Text = "Công thức";
		this.btnFormulaHelp.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.btnFormulaHelp.Click += new System.EventHandler(btnFormulaHelp_Click);
		this.panel2.Controls.Add(this._txtColor);
		this.panel2.Controls.Add(this._btColor);
		this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
		this.panel2.Location = new System.Drawing.Point(8, 248);
		this.panel2.Margin = new System.Windows.Forms.Padding(0);
		this.panel2.Name = "panel2";
		this.panel2.Size = new System.Drawing.Size(384, 55);
		this.panel2.TabIndex = 26;
		this.panel4.Controls.Add(this._txtTotalName);
		this.panel4.Controls.Add(this._cbTotal);
		this.panel4.Dock = System.Windows.Forms.DockStyle.Fill;
		this.panel4.Location = new System.Drawing.Point(392, 303);
		this.panel4.Margin = new System.Windows.Forms.Padding(0);
		this.panel4.Name = "panel4";
		this.panel4.Size = new System.Drawing.Size(384, 55);
		this.panel4.TabIndex = 28;
		this.panel5.Controls.Add(this._btClose);
		this.panel5.Controls.Add(this._btSave);
		this.panel5.Dock = System.Windows.Forms.DockStyle.Fill;
		this.panel5.Location = new System.Drawing.Point(392, 468);
		this.panel5.Margin = new System.Windows.Forms.Padding(0);
		this.panel5.Name = "panel5";
		this.panel5.Size = new System.Drawing.Size(384, 40);
		this.panel5.TabIndex = 29;
		base.AcceptButton = this._btSave;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
		base.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
		base.CancelButton = this._btClose;
		base.ClientSize = new System.Drawing.Size(784, 571);
		base.Controls.Add(this.tableLayoutPanel1);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.MaximizeBox = false;
		base.Name = "f_template_asset_edit";
		this.Text = "Sửa Tên dữ liệu danh sách";
		base.Load += new System.EventHandler(f_template_asset_edit_Load);
		this.tableLayoutPanel1.ResumeLayout(false);
		this.panel3.ResumeLayout(false);
		this.panel1.ResumeLayout(false);
		this.panel2.ResumeLayout(false);
		this.panel4.ResumeLayout(false);
		this.panel4.PerformLayout();
		this.panel5.ResumeLayout(false);
		base.ResumeLayout(false);
	}
}
