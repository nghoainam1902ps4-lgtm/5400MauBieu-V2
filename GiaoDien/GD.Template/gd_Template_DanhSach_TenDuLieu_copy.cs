using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Ninject;
using Ninject.Parameters;
using Models.Enums;
using Models.Helpers;
using Models.Interfaces.Core;
using Models.Interfaces.Template;
using Models.Models.Core;
using Models.Models.Template;
using Models.ResourceFiles.Messages;
using Models.ResourceFiles.Template;
using Sunny.UI;

namespace GD.Template;

public class gd_Template_DanhSach_TenDuLieu_copy : BaseForm
{
	public delegate void CopySuccessEvent();

	private int _maxPosition;

	private Guid _folderId;

	private Guid _assetCategoryId;

	private ITemplateAssetService _templateAssetService;

	private ITemplateFolderService _templateFolderService;

	private ITemplateCategoryService _templateCategoryService;

	private ITemplateAttributeService _templateAttributeService;

	public CopySuccessEvent CopySuccessEventHandler;

	private IContainer components;

	private Button_5491 _btClose;

	private Button_5491 _btCopy;

	private ComboBox_5491 _cbGroups;

	private ComboBox_5491 _cbCategories;

	private ComboBox_5491 _cbFolders;

	private ComboBox_5491 _cbAssetCategories;

	private Grid5491 _grid;

	private DataGridViewCheckBoxColumn _col_select;

	private DataGridViewTextBoxColumn _col_Title;

	private UIRadioButton rdbtAsset;

	private UIRadioButton rdbtFolder;

	private TableLayoutPanel tableLayoutPanel1;

	private Panel panel1;

	private Btn_Switch cbCheckAll;

	public gd_Template_DanhSach_TenDuLieu_copy(ITemplateAssetService templateAssetService, ITemplateCategoryService templateCategoryService, ITemplateFolderService templateFolderService, ITemplateAttributeService templateAttributeService)
	{
		InitializeComponent();
		_templateAssetService = templateAssetService;
		_templateFolderService = templateFolderService;
		_templateCategoryService = templateCategoryService;
		_templateAttributeService = templateAttributeService;
	}

	public void Init(Guid folderId, Guid assetCategoryId, int maxPosition)
	{
		_folderId = folderId;
		_maxPosition = maxPosition;
		_assetCategoryId = assetCategoryId;
	}

	private void f_template_asset_copy_Load(object sender, EventArgs e)
	{
		_cbGroups.AddOptional();
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(this);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			List<TemplateGroupListItemModel> groups = _templateCategoryService.GetGroups(FormCore.User);
			eLoading.Result = groups;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			List<TemplateGroupListItemModel> list = eLoading.Result as List<TemplateGroupListItemModel>;
			_cbGroups.SetItems(list, "Title");
			_cbGroups.SelectedIndex = 0;
		};
		loading.RunWorkerAsync();
	}

	private void _cbGroups_SelectedIndexChanged(object sender, EventArgs e)
	{
		_cbCategories.ClearItems();
		_cbCategories.AddOptional();
		TemplateGroupListItemModel group = _cbGroups.GetSelected<TemplateGroupListItemModel>();
		if (group != null)
		{
			ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(this);
			loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
			{
				List<CategoryListItemModel> categories = _templateCategoryService.GetCategories(FormCore.User, group.Id);
				eLoading.Result = categories;
			};
			loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
			{
				if (eLoading.Result != null)
				{
					List<CategoryListItemModel> list = eLoading.Result as List<CategoryListItemModel>;
					_cbCategories.SetItems(list, "Title");
				}
				_cbCategories.SelectedIndex = 0;
			};
			loading.RunWorkerAsync();
		}
		_cbCategories.SelectedIndex = 0;
	}

	private void _cbCategories_SelectedIndexChanged(object sender, EventArgs e)
	{
		_cbFolders.ClearItems();
		_cbFolders.AddOptional();
		CategoryListItemModel selectedCategory = _cbCategories.GetSelected<CategoryListItemModel>();
		if (selectedCategory != null)
		{
			ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(this);
			loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
			{
				List<FolderListItemModel> folders = _templateFolderService.GetFolders(FormCore.User, selectedCategory.Id);
				eLoading.Result = folders;
			};
			loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
			{
				if (eLoading.Result != null)
				{
					_cbFolders.SetItems(eLoading.Result as List<FolderListItemModel>, "Title");
				}
				_cbFolders.SelectedIndex = 0;
			};
			loading.RunWorkerAsync();
		}
		_cbFolders.SelectedIndex = 0;
	}

	private void _cbFolders_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (rdbtFolder.Checked)
		{
			LoadFolderData();
			return;
		}
		_cbAssetCategories.ClearItems();
		_cbAssetCategories.AddOptional();
		FolderListItemModel selectedFolder = _cbFolders.GetSelected<FolderListItemModel>();
		if (selectedFolder != null)
		{
			ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(this);
			loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
			{
				List<AssetCategoryListItemModel> assetCategoriesByFolderId = _templateAssetService.GetAssetCategoriesByFolderId(FormCore.User, selectedFolder.Id);
				eLoading.Result = assetCategoriesByFolderId;
			};
			loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
			{
				List<AssetCategoryListItemModel> list = eLoading.Result as List<AssetCategoryListItemModel>;
				_cbAssetCategories.SetItems(list, "Title");
				_cbAssetCategories.SelectedIndex = 0;
			};
			loading.RunWorkerAsync();
		}
		_cbAssetCategories.SelectedIndex = 0;
	}

	private void _cbAssetCategories_SelectedIndexChanged(object sender, EventArgs e)
	{
		LoadData();
	}

	private void LoadData()
	{
		_grid.ClearRows();
		FolderListItemModel selected = _cbFolders.GetSelected<FolderListItemModel>();
		AssetCategoryListItemModel selected2 = _cbAssetCategories.GetSelected<AssetCategoryListItemModel>();
		if (selected == null || selected2 == null)
		{
			return;
		}
		List<TemplateAssetAttributeListItemModel> templateAssets = _templateAssetService.GetTemplateAssets(FormCore.User, selected.Id, selected2.Id);
		if (templateAssets == null)
		{
			return;
		}
		foreach (TemplateAssetAttributeListItemModel item in templateAssets)
		{
			DataGridViewRow dataGridViewRow = _grid.AddRow(item);
			dataGridViewRow.Cells[_col_select.Index].Value = true;
			dataGridViewRow.Cells[_col_Title.Index].Value = item.AttributeName;
		}
	}

	private void LoadFolderData()
	{
		_grid.ClearRows();
		FolderListItemModel selected = _cbFolders.GetSelected<FolderListItemModel>();
		if (selected == null)
		{
			return;
		}
		foreach (AttributeListItemModel attribute in _templateAttributeService.GetAttributes(FormCore.User, selected.Id))
		{
			DataGridViewRow dataGridViewRow = _grid.AddRow(attribute);
			dataGridViewRow.Cells[_col_select.Index].Value = true;
			dataGridViewRow.Cells[_col_Title.Index].Value = attribute.AttributeName;
		}
	}

	private void _btSelectAll_Click(object sender, EventArgs e)
	{
		bool flag = true;
		foreach (DataGridViewRow item in (IEnumerable)_grid.Rows)
		{
			object value = item.Cells[_col_select.Index].Value;
			if (value == null || !(bool)value)
			{
				flag = false;
				break;
			}
		}
		foreach (DataGridViewRow item2 in (IEnumerable)_grid.Rows)
		{
			item2.Cells[_col_select.Index].Value = !flag;
		}
	}

	private void _btCopy_Click(object sender, EventArgs e)
	{
		_grid.EndEdit();
		if (rdbtFolder.Checked)
		{
			List<AttributeListItemModel> copyList = new List<AttributeListItemModel>();
			foreach (DataGridViewRow item in (IEnumerable)_grid.Rows)
			{
				if ((bool)item.Cells[_col_select.Index].Value)
				{
					copyList.Add((AttributeListItemModel)item.Tag);
				}
			}
			if (copyList.Count == 0)
			{
				//ShowMessage();
                this.ShowErrorDialog(Res_Warning.ErrorTitle, TemplateRes.CopyAssetNoAttribute, UIStyle.Red, true, 3000);
            }
			else if (_cbFolders.GetSelected<FolderListItemModel>() != null)
			{
				ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(this);
				loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
				{
					ResponseModel responseModel = new ResponseModel();
					if (copyList.Count > 0)
					{
						Dictionary<Guid, TemplateAssetAttributeCreateModel> dictionary = new Dictionary<Guid, TemplateAssetAttributeCreateModel>();
						foreach (AttributeListItemModel item2 in copyList)
						{
							TemplateAssetAttributeCreateModel value = new TemplateAssetAttributeCreateModel
							{
								Id = Guid.NewGuid(),
								IsShow = item2.IsShow,
								Color = item2.Color,
								FolderId = _folderId,
								Formular = item2.Formular,
								Position = _maxPosition + copyList.IndexOf(item2),
								DataType = item2.DataTypeInt,
								CategoryId = _assetCategoryId,
								AttributeName = item2.AttributeName,
								AutoFormular = item2.AutoFormular,
								FontColor = item2.FontColor,
								AttrReference = item2.AttrReference
							};
							dictionary.Add(item2.Id, value);
						}
						foreach (TemplateAssetAttributeCreateModel value3 in dictionary.Values)
						{
							if (value3.AttrReference.HasValue)
							{
								if (dictionary.ContainsKey(value3.AttrReference.Value))
								{
									value3.AttrReference = dictionary[value3.AttrReference.Value].Id;
								}
								else
								{
									value3.AttrReference = null;
								}
							}
						}
						int num = 0;
						foreach (TemplateAssetAttributeCreateModel item3 in (from q in dictionary.Values.ToList()
							orderby q.Position
							select q).ToList())
						{
							if (_templateAssetService.CreateTemplateAssetAttribute(FormCore.User, item3).Status == Status.Success)
							{
								num++;
							}
						}
						responseModel.Status = Status.Success;
						responseModel.Message = string.Format(TemplateRes.CopyAssetAttributeTotal, num);
					}
					else
					{
						responseModel.Status = Status.NotFound;
						responseModel.Message = TemplateRes.CopyAssetNoAttribute;
					}
					eLoading.Result = responseModel;
				};
				loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
				{
					ResponseModel responseModel2 = eLoading.Result as ResponseModel;
					//ShowMessage(responseModel2.Message);
					this.ShowSuccessTip(responseModel2.Message);
					CopySuccessEventHandler?.Invoke();
					Close();
				};
				loading.RunWorkerAsync();
			}
			else
			{
				//ShowMessage();
                this.ShowErrorDialog(Res_Warning.ErrorTitle, Res_Messages.NoDataSelected, UIStyle.Red, true, 3000);
            }
			return;
		}
		List<TemplateAssetAttributeListItemModel> copyList2 = new List<TemplateAssetAttributeListItemModel>();
		foreach (DataGridViewRow item4 in (IEnumerable)_grid.Rows)
		{
			if ((bool)item4.Cells[_col_select.Index].Value)
			{
				copyList2.Add((TemplateAssetAttributeListItemModel)item4.Tag);
			}
		}
		if (copyList2.Count == 0)
		{
			//ShowMessage();
            this.ShowErrorDialog(Res_Warning.ErrorTitle, TemplateRes.CopyAssetNoAttribute, UIStyle.Red, true, 3000);
            return;
		}
		FolderListItemModel selected = _cbFolders.GetSelected<FolderListItemModel>();
		AssetCategoryListItemModel selected2 = _cbAssetCategories.GetSelected<AssetCategoryListItemModel>();
		if (selected != null && selected2 != null)
		{
			ILoading loading2 = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(this);
			loading2.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
			{
				ResponseModel responseModel3 = new ResponseModel();
				if (copyList2.Count > 0)
				{
					int num2 = 0;
					Dictionary<Guid, TemplateAssetAttributeCreateModel> dictionary2 = new Dictionary<Guid, TemplateAssetAttributeCreateModel>();
					foreach (TemplateAssetAttributeListItemModel item5 in copyList2)
					{
						TemplateAssetAttributeCreateModel value2 = new TemplateAssetAttributeCreateModel
						{
							Id = Guid.NewGuid(),
							IsShow = item5.Show,
							Color = item5.Color,
							FolderId = _folderId,
							Formular = item5.Formular,
							Position = _maxPosition + copyList2.IndexOf(item5),
							DataType = item5.DataType,
							Extension = item5.TotalExt,
							HasTotal = item5.ShowTotal,
							CategoryId = _assetCategoryId,
							AttributeName = item5.AttributeName,
							AutoFormular = item5.AutoFormular,
							FontColor = item5.FontColor,
							AttrReference = item5.AttrReference
						};
						dictionary2.Add(item5.Id, value2);
					}
					foreach (TemplateAssetAttributeCreateModel value4 in dictionary2.Values)
					{
						if (value4.AttrReference.HasValue)
						{
							if (dictionary2.ContainsKey(value4.AttrReference.Value))
							{
								value4.AttrReference = dictionary2[value4.AttrReference.Value].Id;
							}
							else
							{
								value4.AttrReference = null;
							}
						}
					}
					foreach (TemplateAssetAttributeCreateModel item6 in (from q in dictionary2.Values.ToList()
						orderby q.Position
						select q).ToList())
					{
						if (_templateAssetService.CreateTemplateAssetAttribute(FormCore.User, item6).Status == Status.Success)
						{
							num2++;
						}
					}
					responseModel3.Status = Status.Success;
					responseModel3.Message = string.Format(TemplateRes.CopyAssetAttributeTotal, num2);
				}
				else
				{
					responseModel3.Status = Status.NotFound;
					responseModel3.Message = TemplateRes.CopyAssetNoAttribute;
				}
				eLoading.Result = responseModel3;
			};
			loading2.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
			{
				ResponseModel responseModel4 = eLoading.Result as ResponseModel;
				//ShowMessage(responseModel4.Message);
				this.ShowSuccessTip(responseModel4.Message);
				CopySuccessEventHandler?.Invoke();
				Close();
			};
			loading2.RunWorkerAsync();
		}
		else
		{
            this.ShowErrorDialog(Res_Warning.ErrorTitle, Res_Messages.NoDataSelected, UIStyle.Red, true, 3000);
        }
	}

	private void rdbtFolder_CheckedChanged(object sender, EventArgs e)
	{
		if (rdbtFolder.Checked)
		{
			_cbAssetCategories.SelectedIndex = 0;
			_cbAssetCategories.Enabled = false;
			LoadFolderData();
		}
		else
		{
			_cbAssetCategories.Enabled = true;
			LoadData();
		}
	}

	private void cbCheckAll_CheckedChanged(object sender, EventArgs e)
	{
		foreach (DataGridViewRow item in (IEnumerable)_grid.Rows)
		{
			item.Cells[_col_select.Index].Value = cbCheckAll.Checked;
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            this._btClose = new Controls.Controls.Button_5491();
            this._btCopy = new Controls.Controls.Button_5491();
            this._cbGroups = new Controls.Controls.ComboBox_5491();
            this._cbCategories = new Controls.Controls.ComboBox_5491();
            this._cbFolders = new Controls.Controls.ComboBox_5491();
            this._cbAssetCategories = new Controls.Controls.ComboBox_5491();
            this._grid = new Controls.Controls.Grid5491();
            this._col_select = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this._col_Title = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.rdbtAsset = new Sunny.UI.UIRadioButton();
            this.rdbtFolder = new Sunny.UI.UIRadioButton();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.cbCheckAll = new Controls.Controls.Btn_Switch();
            ((System.ComponentModel.ISupportInitialize)(this._grid)).BeginInit();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // _btClose
            // 
            this._btClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this._btClose.ButtonType = global::Controls.Controls.ButtonType.Close;
            this._btClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this._btClose.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this._btClose.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this._btClose.FillHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(115)))), ((int)(((byte)(115)))));
            this._btClose.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this._btClose.FillSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this._btClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._btClose.LightColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(243)))), ((int)(((byte)(243)))));
            this._btClose.Location = new System.Drawing.Point(568, 520);
            this._btClose.MinimumSize = new System.Drawing.Size(1, 1);
            this._btClose.Name = "_btClose";
            this._btClose.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this._btClose.Radius = 10;
            this._btClose.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this._btClose.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(115)))), ((int)(((byte)(115)))));
            this._btClose.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this._btClose.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this._btClose.Size = new System.Drawing.Size(89, 32);
            this._btClose.Style = Sunny.UI.UIStyle.Custom;
            this._btClose.Symbol = 361453;
            this._btClose.TabIndex = 6;
            this._btClose.Text = "&Đóng";
            this._btClose.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this._btClose.Click += new System.EventHandler(this._btClose_Click);
            // 
            // _btCopy
            // 
            this._btCopy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this._btCopy.ButtonType = global::Controls.Controls.ButtonType.Copy;
            this._btCopy.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btCopy.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._btCopy.Location = new System.Drawing.Point(448, 520);
            this._btCopy.MinimumSize = new System.Drawing.Size(1, 1);
            this._btCopy.Name = "_btCopy";
            this._btCopy.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this._btCopy.Radius = 10;
            this._btCopy.Size = new System.Drawing.Size(114, 32);
            this._btCopy.Style = Sunny.UI.UIStyle.Custom;
            this._btCopy.Symbol = 557715;
            this._btCopy.SymbolColor = System.Drawing.Color.FromArgb(((int)(((byte)(189)))), ((int)(((byte)(38)))), ((int)(((byte)(55)))));
            this._btCopy.TabIndex = 7;
            this._btCopy.Text = "&Sao chép";
            this._btCopy.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this._btCopy.Click += new System.EventHandler(this._btCopy_Click);
            // 
            // _cbGroups
            // 
            this._cbGroups.DataSource = null;
            this._cbGroups.DisplayMember = "";
            this._cbGroups.Dock = System.Windows.Forms.DockStyle.Fill;
            this._cbGroups.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._cbGroups.IsUserChange = false;
            this._cbGroups.Location = new System.Drawing.Point(3, 3);
            this._cbGroups.Name = "_cbGroups";
            this._cbGroups.Optional = "-- Menu --";
            this._cbGroups.SelectedIndex = -1;
            this._cbGroups.SelectedItem = null;
            this._cbGroups.SelectedValue = null;
            this._cbGroups.Size = new System.Drawing.Size(316, 27);
            this._cbGroups.TabIndex = 13;
            this._cbGroups.ValueMember = "";
            this._cbGroups.Watermark = "Chọn một mục";
            this._cbGroups.SelectedIndexChanged += new System.EventHandler(this._cbGroups_SelectedIndexChanged);
            // 
            // _cbCategories
            // 
            this._cbCategories.Dock = System.Windows.Forms.DockStyle.Fill;
            //this._cbCategories.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cbCategories.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            //this._cbCategories.FormattingEnabled = true;
            this._cbCategories.IsUserChange = false;
            this._cbCategories.Location = new System.Drawing.Point(325, 3);
            this._cbCategories.Name = "_cbCategories";
            this._cbCategories.Optional = "-- Nhóm hồ sơ --";
            this._cbCategories.Size = new System.Drawing.Size(317, 24);
            this._cbCategories.TabIndex = 14;
            this._cbCategories.SelectedIndexChanged += new System.EventHandler(this._cbCategories_SelectedIndexChanged);
            // 
            // _cbFolders
            // 
            this._cbFolders.Dock = System.Windows.Forms.DockStyle.Fill;
            //this._cbFolders.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cbFolders.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            //this._cbFolders.FormattingEnabled = true;
            this._cbFolders.IsUserChange = false;
            this._cbFolders.Location = new System.Drawing.Point(3, 36);
            this._cbFolders.Name = "_cbFolders";
            this._cbFolders.Optional = "-- Hồ sơ --";
            this._cbFolders.Size = new System.Drawing.Size(316, 24);
            this._cbFolders.TabIndex = 15;
            this._cbFolders.SelectedIndexChanged += new System.EventHandler(this._cbFolders_SelectedIndexChanged);
            // 
            // _cbAssetCategories
            // 
            this.tableLayoutPanel1.SetColumnSpan(this._cbAssetCategories, 2);
            this._cbAssetCategories.Dock = System.Windows.Forms.DockStyle.Fill;
            //this._cbAssetCategories.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cbAssetCategories.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            //this._cbAssetCategories.FormattingEnabled = true;
            this._cbAssetCategories.IsUserChange = false;
            this._cbAssetCategories.Location = new System.Drawing.Point(3, 69);
            this._cbAssetCategories.Name = "_cbAssetCategories";
            this._cbAssetCategories.Optional = "-- Loại danh sách --";
            this._cbAssetCategories.Size = new System.Drawing.Size(639, 24);
            this._cbAssetCategories.TabIndex = 16;
            this._cbAssetCategories.SelectedIndexChanged += new System.EventHandler(this._cbAssetCategories_SelectedIndexChanged);
            // 
            // _grid
            // 
            this._grid.AllowUserToAddRows = false;
            this._grid.AllowUserToDeleteRows = false;
            this._grid.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this._grid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this._grid.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this._grid.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this._grid.BackgroundColor = System.Drawing.Color.White;
            this._grid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._grid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this._grid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this._grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this._grid.ColumnHeadersHeight = 44;
            this._grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this._grid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this._col_select,
            this._col_Title});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this._grid.DefaultCellStyle = dataGridViewCellStyle3;
            this._grid.EnableHeadersVisualStyles = false;
            this._grid.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this._grid.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
            this._grid.Location = new System.Drawing.Point(12, 140);
            this._grid.MultiSelect = false;
            this._grid.Name = "_grid";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this._grid.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this._grid.RowHeadersVisible = false;
            this._grid.RowHeadersWidth = 20;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._grid.RowsDefaultCellStyle = dataGridViewCellStyle5;
            this._grid.RowTemplate.Height = 25;
            this._grid.SelectedIndex = -1;
            this._grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this._grid.Size = new System.Drawing.Size(645, 364);
            this._grid.StripeEvenColor = System.Drawing.Color.Empty;
            this._grid.StripeOddColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this._grid.TabIndex = 17;
            // 
            // _col_select
            // 
            this._col_select.HeaderText = "Chọn";
            this._col_select.Name = "_col_select";
            this._col_select.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this._col_select.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this._col_select.Width = 60;
            // 
            // _col_Title
            // 
            this._col_Title.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this._col_Title.HeaderText = "Tên dữ liệu";
            this._col_Title.Name = "_col_Title";
            this._col_Title.ReadOnly = true;
            this._col_Title.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            // 
            // rdbtAsset
            // 
            this.rdbtAsset.Checked = true;
            this.rdbtAsset.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdbtAsset.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.rdbtAsset.Location = new System.Drawing.Point(3, 3);
            this.rdbtAsset.MinimumSize = new System.Drawing.Size(1, 1);
            this.rdbtAsset.Name = "rdbtAsset";
            this.rdbtAsset.Size = new System.Drawing.Size(146, 24);
            this.rdbtAsset.TabIndex = 19;
            this.rdbtAsset.Text = "Chọn từ danh sách";
            // 
            // rdbtFolder
            // 
            this.rdbtFolder.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.rdbtFolder.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdbtFolder.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.rdbtFolder.Location = new System.Drawing.Point(174, 3);
            this.rdbtFolder.MinimumSize = new System.Drawing.Size(1, 1);
            this.rdbtFolder.Name = "rdbtFolder";
            this.rdbtFolder.Size = new System.Drawing.Size(146, 24);
            this.rdbtFolder.TabIndex = 20;
            this.rdbtFolder.Text = "Chọn từ hồ sơ";
            this.rdbtFolder.CheckedChanged += new System.EventHandler(this.rdbtFolder_CheckedChanged);
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.panel1, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this._cbCategories, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this._cbGroups, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this._cbAssetCategories, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this._cbFolders, 0, 1);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(12, 35);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 3;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(645, 100);
            this.tableLayoutPanel1.TabIndex = 21;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.rdbtAsset);
            this.panel1.Controls.Add(this.rdbtFolder);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(322, 33);
            this.panel1.Margin = new System.Windows.Forms.Padding(0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(323, 33);
            this.panel1.TabIndex = 0;
            // 
            // cbCheckAll
            // 
            this.cbCheckAll.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.cbCheckAll.AutoSize = true;
            this.cbCheckAll.Checked = true;
            this.cbCheckAll.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.cbCheckAll.Label = "Chọn tất cả";
            this.cbCheckAll.Location = new System.Drawing.Point(12, 520);
            this.cbCheckAll.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cbCheckAll.Name = "cbCheckAll";
            this.cbCheckAll.Size = new System.Drawing.Size(123, 22);
            this.cbCheckAll.TabIndex = 22;
            this.cbCheckAll.CheckedChanged += new System.EventHandler(this.cbCheckAll_CheckedChanged);
            // 
            // f_template_asset_copy
            // 
            this.AcceptButton = this._btCopy;
            // Scale theo DPI màn hình (trước đây None: không scale). Ở 100% hệ số = 1, không đổi gì.
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.CancelButton = this._btClose;
            this.ClientSize = new System.Drawing.Size(670, 572);
            this.Controls.Add(this.cbCheckAll);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this._grid);
            this.Controls.Add(this._btCopy);
            this.Controls.Add(this._btClose);
            this.Name = "f_template_asset_copy";
            this.Text = "Copy Tên dữ liệu danh sách từ hồ sơ khác";
            this.ZoomScaleRect = new System.Drawing.Rectangle(15, 15, 670, 572);
            this.Load += new System.EventHandler(this.f_template_asset_copy_Load);
            ((System.ComponentModel.ISupportInitialize)(this._grid)).EndInit();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

	}
}
