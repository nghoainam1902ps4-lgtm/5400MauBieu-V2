using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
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
using Models.Models.Template.ImportModels.EnterApp;
using Models.ResourceFiles.Messages;
using Sunny.UI;

namespace GD.Template;

public class gd_Template_LoaiHoSo_import : BaseForm
{
	public delegate void ImportSuccess();

	private string _filePath;

	private Guid _categoryId;

	private int _nextPosition;

	private IImportBusiness _importBusiness;

	public ImportSuccess ImportSuccessHandler;

	private IContainer components;

	private Button_5491 _btClose;

	private Button_5491 _btSave;

	private LabelMB _label1;

	private CheckBox_Old _cbFolderShow;

	private CheckBox_Old _cbFolderShowProject;

	private CheckBox_Old _cbFolderShowAsset;

	private TextBox _txtTitle;

	private TabPage tabPage4;

	private CheckBox_5491 _cbIsShowAsset;

	private Combobox_Old _cbAssetType;

	private LabelMB _label2;

	private TextBox _txtAssetTypeCode;

	private Grid5491 _gridAssets;

	private TabPage tabPage3;

	private Grid5491 _gridDocuments;

	private TabPage tabPage2;

	private Grid5491 _gridAttributes;

    //private TabControl tabControl1;
    private UITabControlMenu tabControl1;

    private DataGridViewTextBoxColumn _col_Document_DocName;

	private DataGridViewTextBoxColumn _col_Document_color;

	private DataGridViewTextBoxColumn _col_Document_DocPath;

	private DataGridViewButtonColumn _col_Document_Bt_ShowDoc;

	private DataGridViewCheckBoxColumn _col_Document_IsHideDoc;

	private DataGridViewCheckBoxColumn _col_Document_pdf;

	private DataGridViewTextBoxColumn _col_Document_note;

	private DataGridViewTextBoxColumn _col_Document_FromFileType;

	private DataGridViewTextBoxColumn _col_Document_ShowBreakLine;

	private DataGridViewTextBoxColumn _col_Document_FolderTitle;

	private DataGridViewTextBoxColumn _col_Document_IsMultiPrint;

	private DataGridViewTextBoxColumn _col_Document_MultiPrintAssetCode;

	private DataGridViewTextBoxColumn _col_Asset_Name;

	private DataGridViewTextBoxColumn _col_Asset_DataType;

	private DataGridViewTextBoxColumn _col_Asset_Formular;

	private DataGridViewCheckBoxColumn _col_Asset_Total;

	private DataGridViewCheckBoxColumn _col_Asset_Show;

	private DataGridViewTextBoxColumn _col_Asset_color;

	private DataGridViewTextBoxColumn _col_Asset_FontColor;

	private DataGridViewTextBoxColumn _col_Asset_AutoFormular;

	private DataGridViewTextBoxColumn _col_Asset_AttrReferenceName;

	private DataGridViewTextBoxColumn _col_ClientAttribute_Title;

	private DataGridViewTextBoxColumn _col_ClientAttribute_DataType;

	private DataGridViewTextBoxColumn _col_ClientAttribute_Formular;

	private DataGridViewCheckBoxColumn _col_ClientAttribute_IsShowRow;

	private DataGridViewCheckBoxColumn _col_ClientAttribute_search;

	private DataGridViewTextBoxColumn _col_ClientAttribute_color;

	private DataGridViewTextBoxColumn _col_ClientAttribute_FontColor;

	private DataGridViewCheckBoxColumn _col_ClientAttribute_IsPrimary;

	private DataGridViewTextBoxColumn _col_ClientAttribute_AutoFormular;

	private DataGridViewTextBoxColumn _col_ClientAttribute_AttrReferenceName;

	public gd_Template_LoaiHoSo_import(IImportBusiness importBusiness)
	{
		InitializeComponent();
		_importBusiness = importBusiness;
	}

	public void Init(Guid categoryId, int nextPosition, string filePath)
	{
		_filePath = filePath;
		_categoryId = categoryId;
		_nextPosition = nextPosition;
	}

	private void f_template_folder_import_Load(object sender, EventArgs e)
	{
		ResponseModel<string> response = _importBusiness.CopyToImportFolder(_filePath);
		if (response.Status == Status.Success)
		{
			ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(this);
			loading.DoWork += delegate(object senderLoading, DoWorkEventArgs eLoading)
			{
				ResponseModel<ImportModel> importData = _importBusiness.GetImportData(FormCore.User, _categoryId, response.Data);
				eLoading.Result = importData;
			};
			loading.RunWorkerCompleted += delegate(object senderLoading, RunWorkerCompletedEventArgs eLoading)
			{
				ResponseModel<ImportModel> responseModel = eLoading.Result as ResponseModel<ImportModel>;
				if (responseModel.Status == Status.Success)
				{
					if (responseModel.Data != null && responseModel.Data.Folder != null)
					{
						_txtTitle.Text = responseModel.Data.Folder.Title;
						_cbFolderShow.Checked = responseModel.Data.Folder.IsShow;
						_cbFolderShowAsset.Checked = responseModel.Data.Folder.IsShowAssetButton;
						_cbFolderShowProject.Checked = responseModel.Data.Folder.IsShowProjectButton;
						if (responseModel.Data.Folder.Attributes != null)
						{
							foreach (AttributeImportModel attribute in responseModel.Data.Folder.Attributes)
							{
								DataGridViewRow row = _gridAttributes.Rows[_gridAttributes.Rows.Add()];
								row.Cells[_col_ClientAttribute_Title.Index].Value = attribute.AttributeName;
								row.Cells[_col_ClientAttribute_DataType.Index].Value = EnumHelper.GetDescription<DataType>(attribute.DataType);
								row.Cells[_col_ClientAttribute_Formular.Index].Value = attribute.Formular;
								row.Cells[_col_ClientAttribute_IsShowRow.Index].Value = attribute.IsShow;
								row.Cells[_col_ClientAttribute_search.Index].Value = attribute.IsSearch;
								row.Cells[_col_ClientAttribute_color.Index].Value = attribute.Color;
								row.Cells[_col_ClientAttribute_FontColor.Index].Value = attribute.FontColor;
								row.Cells[_col_ClientAttribute_IsPrimary.Index].Value = attribute.IsPrimary;
								row.Cells[_col_ClientAttribute_AutoFormular.Index].Value = attribute.AutoFormular;
								row.Cells[_col_ClientAttribute_AttrReferenceName.Index].Value = attribute.AttrReferenceName;
								ColorHelper.TryApply(attribute.Color, delegate(Color color)
								{
									row.DefaultCellStyle.BackColor = color;
								});
								ColorHelper.TryApply(attribute.FontColor, delegate(Color color)
								{
									row.DefaultCellStyle.ForeColor = color;
								});
							}
						}
						if (responseModel.Data.Folder.Documents != null)
						{
							foreach (DocumentImportModel document in responseModel.Data.Folder.Documents)
							{
								DataGridViewRow row2 = _gridDocuments.Rows[_gridDocuments.Rows.Add()];
								row2.Cells[_col_Document_DocName.Index].Value = document.Title;
								row2.Cells[_col_Document_pdf.Index].Value = document.IsPdf;
								row2.Cells[_col_Document_IsHideDoc.Index].Value = document.Show;
								row2.Cells[_col_Document_Bt_ShowDoc.Index].Value = "Xem";
								row2.Cells[_col_Document_DocPath.Index].Value = document.FilePath;
								row2.Cells[_col_Document_color.Index].Value = document.Color;
								row2.Cells[_col_Document_note.Index].Value = document.Note;
								row2.Cells[_col_Document_FromFileType.Index].Value = document.FromFileType;
								row2.Cells[_col_Document_ShowBreakLine.Index].Value = document.IsShowBreakLine;
								row2.Cells[_col_Document_FolderTitle.Index].Value = document.FolderTitle;
								row2.Cells[_col_Document_IsMultiPrint.Index].Value = document.IsMultiPrint;
								row2.Cells[_col_Document_MultiPrintAssetCode.Index].Value = document.MultiPrintAssetCode;
								if (!string.IsNullOrEmpty(document.Note))
								{
									row2.Cells[_col_Document_DocName.Index].ToolTipText = document.Note;
								}
								ColorHelper.TryApply(document.Color, delegate(Color color)
								{
									row2.Cells[_col_Document_DocName.Index].Style.ForeColor = color;
								});
							}
						}
						if (responseModel.Data.AssetCategories != null && responseModel.Data.AssetCategories.Count > 0)
						{
							_cbAssetType.DisplayMember = "Title";
							_cbAssetType.Tag = responseModel.Data.Folder.Assets;
							ComboBox.ObjectCollection items = _cbAssetType.Items;
							object[] items2 = responseModel.Data.AssetCategories.ToArray();
							items.AddRange(items2);
							_cbAssetType.SelectedIndex = 0;
						}
					}
					else
					{
						//ShowMessage();
                        this.ShowErrorDialog(Res_Warning.ErrorTitle, Res_Warning.SystemError, UIStyle.Red, true, 3000);
                    }
				}
				else
				{
					//ShowMessage();
                    this.ShowErrorDialog(Res_Warning.ErrorTitle, responseModel.Message, UIStyle.Red, true, 3000);
                }
			};
			loading.RunWorkerAsync();
		}
		else
		{
			//ShowMessage();
            this.ShowErrorDialog(Res_Warning.ErrorTitle, response.Message, UIStyle.Red, true, 3000);
        }
	}

	private void _btSave_Click(object sender, EventArgs e)
	{
		ImportModel model = GetImportModel();
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(this);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			ResponseModel result = _importBusiness.SaveImportData(FormCore.User, _categoryId, model);
			eLoading.Result = result;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			ResponseModel responseModel = eLoading.Result as ResponseModel;
			//ShowMessage();
            this.ShowWarningDialog(Res_Warning.ConfirmTitle, responseModel.Message, UIStyle.Orange, true, 3000);

            if (responseModel.Status == Status.Success)
			{
				ImportSuccessHandler?.Invoke();
				Close();
				FormCore.MainForm.ReloadMenu();
			}
		};
		loading.RunWorkerAsync();
	}

	private void _gridDocuments_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
		if (e.ColumnIndex != _col_Document_Bt_ShowDoc.Index)
		{
			return;
		}
		string text = _gridDocuments.Rows[e.RowIndex].Cells[_col_Document_DocPath.Index].Value as string;
		if (!string.IsNullOrEmpty(text))
		{
			FileInfo fileInfo = new FileInfo(text);
			if (fileInfo.Exists)
			{
				Process.Start(fileInfo.FullName);
			}
			else
			{
				//ShowMessage();
                this.ShowErrorDialog(Res_Warning.ErrorTitle, Res_ValidationMessage.NotFoundData, UIStyle.Red, true, 3000);
            }
		}
		else
		{
			//ShowMessage(Res_ValidationMessage.NotFoundData);
            this.ShowErrorDialog(Res_Warning.ErrorTitle, Res_ValidationMessage.NotFoundData, UIStyle.Red, true, 3000);
        }
	}

	private void _cbAssetType_SelectedIndexChanged(object sender, EventArgs e)
	{
		_gridAssets.Rows.Clear();
		_txtAssetTypeCode.Text = null;
		_cbIsShowAsset.Checked = false;
		AssetCategoryImportModel assetType = _cbAssetType.SelectedItem as AssetCategoryImportModel;
		if (assetType == null)
		{
			return;
		}
		_txtAssetTypeCode.Text = assetType.Code;
		List<AssetImportModel> list = (List<AssetImportModel>)_cbAssetType.Tag;
		if (list == null)
		{
			return;
		}
		AssetImportModel assetImportModel = list.FirstOrDefault((AssetImportModel m) => m.Code == assetType.Code);
		if (assetImportModel == null)
		{
			return;
		}
		_cbIsShowAsset.Checked = assetImportModel.IsShow;
		foreach (AssetAttributeImportModel attribute in assetImportModel.Attributes)
		{
			DataGridViewRow row = _gridAssets.Rows[_gridAssets.Rows.Add()];
			row.Cells[_col_Asset_Name.Index].Value = attribute.Name;
			row.Cells[_col_Asset_Show.Index].Value = attribute.IsShow;
			row.Cells[_col_Asset_Formular.Index].Value = attribute.Formular;
			row.Cells[_col_Asset_color.Index].Value = attribute.Color;
			row.Cells[_col_Asset_FontColor.Index].Value = attribute.FontColor;
			row.Cells[_col_Asset_Total.Index].Value = attribute.ShowTotal;
			row.Cells[_col_Asset_DataType.Index].Value = EnumHelper.GetDescription<DataType>(attribute.DataType);
			ColorHelper.TryApply(attribute.Color, delegate(Color color)
			{
				row.DefaultCellStyle.BackColor = color;
			});
			ColorHelper.TryApply(attribute.FontColor, delegate(Color color)
			{
				row.DefaultCellStyle.ForeColor = color;
			});
			row.Cells[_col_ClientAttribute_AutoFormular.Index].Value = attribute.AutoFormular;
			row.Cells[_col_Asset_AttrReferenceName.Index].Value = attribute.AttrReferenceName;
		}
	}

	private void _btClose_Click(object sender, EventArgs e)
	{
		Close();
	}

	private ImportModel GetImportModel()
	{
		ImportModel importModel = new ImportModel
		{
			Folder = new FolderImportModel(),
			AssetCategories = new List<AssetCategoryImportModel>()
		};
		importModel.Folder.Title = _txtTitle.Text.ToString();
		importModel.Folder.Position = _nextPosition;
		importModel.Folder.IsShow = _cbFolderShow.Checked;
		importModel.Folder.IsShowAssetButton = _cbFolderShowAsset.Checked;
		importModel.Folder.IsShowProjectButton = _cbFolderShowProject.Checked;
		if (_gridAttributes.Rows.Count > 0)
		{
			importModel.Folder.Attributes = new List<AttributeImportModel>();
			foreach (DataGridViewRow item3 in (IEnumerable)_gridAttributes.Rows)
			{
				AttributeImportModel item = new AttributeImportModel
				{
					Color = (item3.Cells[_col_ClientAttribute_color.Index].Value as string),
					IsSearch = (bool)item3.Cells[_col_ClientAttribute_search.Index].Value,
					IsShow = (bool)item3.Cells[_col_ClientAttribute_IsShowRow.Index].Value,
					Formular = (item3.Cells[_col_ClientAttribute_Formular.Index].Value as string),
					AttributeName = (item3.Cells[_col_ClientAttribute_Title.Index].Value as string),
					DataType = GetDataType(item3.Cells[_col_ClientAttribute_DataType.Index].Value),
					FontColor = (item3.Cells[_col_ClientAttribute_FontColor.Index].Value as string),
					IsPrimary = (bool)item3.Cells[_col_ClientAttribute_IsPrimary.Index].Value,
					AutoFormular = (item3.Cells[_col_ClientAttribute_AutoFormular.Index].Value as string),
					AttrReferenceName = (item3.Cells[_col_ClientAttribute_AttrReferenceName.Index].Value as string)
				};
				importModel.Folder.Attributes.Add(item);
			}
		}
		if (_gridDocuments.Rows.Count > 0)
		{
			importModel.Folder.Documents = new List<DocumentImportModel>();
			foreach (DataGridViewRow item4 in (IEnumerable)_gridDocuments.Rows)
			{
				DocumentImportModel item2 = new DocumentImportModel
				{
					IsPdf = (bool)item4.Cells[_col_Document_pdf.Index].Value,
					Show = (bool)item4.Cells[_col_Document_IsHideDoc.Index].Value,
					Title = (item4.Cells[_col_Document_DocName.Index].Value as string),
					FilePath = (item4.Cells[_col_Document_DocPath.Index].Value as string),
					Color = (item4.Cells[_col_Document_color.Index].Value as string),
					Note = (item4.Cells[_col_Document_note.Index].Value as string),
					FromFileType = (item4.Cells[_col_Document_FromFileType.Index].Value as int?).GetValueOrDefault(),
					IsShowBreakLine = (item4.Cells[_col_Document_ShowBreakLine.Index].Value as bool? == true),
					FolderTitle = (item4.Cells[_col_Document_FolderTitle.Index].Value as string),
					IsMultiPrint = (item4.Cells[_col_Document_IsMultiPrint.Index].Value as bool? == true),
					MultiPrintAssetCode = (item4.Cells[_col_Document_MultiPrintAssetCode.Index].Value as string)
				};
				importModel.Folder.Documents.Add(item2);
			}
		}
		if (_cbAssetType.Items != null)
		{
			importModel.AssetCategories = new List<AssetCategoryImportModel>();
			foreach (AssetCategoryImportModel item5 in _cbAssetType.Items)
			{
				if (item5 != null)
				{
					importModel.AssetCategories.Add(new AssetCategoryImportModel
					{
						Code = item5.Code,
						Title = item5.Title
					});
				}
			}
		}
		if (_cbAssetType.Tag != null && _cbAssetType.Tag is List<AssetImportModel> list)
		{
			importModel.Folder.Assets = new List<AssetImportModel>();
			foreach (AssetImportModel item6 in list)
			{
				AssetImportModel assetImportModel = new AssetImportModel
				{
					Code = item6.Code,
					IsShow = item6.IsShow
				};
				if (item6.Attributes != null)
				{
					assetImportModel.Attributes = new List<AssetAttributeImportModel>();
					foreach (AssetAttributeImportModel attribute in item6.Attributes)
					{
						assetImportModel.Attributes.Add(new AssetAttributeImportModel
						{
							Name = attribute.Name,
							Color = attribute.Color,
							IsShow = attribute.IsShow,
							Formular = attribute.Formular,
							DataType = attribute.DataType,
							ShowTotal = attribute.ShowTotal,
							TotalExt = attribute.TotalExt,
							FontColor = attribute.FontColor,
							AutoFormular = attribute.AutoFormular,
							AttrReferenceName = attribute.AttrReferenceName
						});
					}
				}
				importModel.Folder.Assets.Add(assetImportModel);
			}
		}
		return importModel;
	}

	private int GetDataType(object description)
	{
		int result = 0;
		if (description != null)
		{
			if (description.ToString() == EnumHelper.GetDescription(DataType.Note))
			{
				result = 2;
			}
			else if (description.ToString() == EnumHelper.GetDescription(DataType.Number))
			{
				result = 1;
			}
			else if (description.ToString() == EnumHelper.GetDescription(DataType.Date))
			{
				result = 3;
			}
		}
		return result;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.Template.gd_Template_LoaiHoSo_import));
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
		this._btClose = new Controls.Controls.Button_5491();
		this._btSave = new Controls.Controls.Button_5491();
		this._label1 = new Controls.Controls.LabelMB();
		this._cbFolderShow = new Controls.Controls.CheckBox_Old();
		this._cbFolderShowProject = new Controls.Controls.CheckBox_Old();
		this._cbFolderShowAsset = new Controls.Controls.CheckBox_Old();
		this._txtTitle = new System.Windows.Forms.TextBox();
		this.tabPage4 = new System.Windows.Forms.TabPage();
		this._cbIsShowAsset = new Controls.Controls.CheckBox_5491();
		this._cbAssetType = new Controls.Controls.Combobox_Old();
		this._label2 = new Controls.Controls.LabelMB();
		this._txtAssetTypeCode = new System.Windows.Forms.TextBox();
		this._gridAssets = new Controls.Controls.Grid5491();
		this._col_Asset_Name = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._col_Asset_DataType = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._col_Asset_Formular = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._col_Asset_Total = new System.Windows.Forms.DataGridViewCheckBoxColumn();
		this._col_Asset_Show = new System.Windows.Forms.DataGridViewCheckBoxColumn();
		this._col_Asset_color = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._col_Asset_FontColor = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._col_Asset_AutoFormular = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._col_Asset_AttrReferenceName = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.tabPage3 = new System.Windows.Forms.TabPage();
		this._gridDocuments = new Controls.Controls.Grid5491();
		this._col_Document_DocName = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._col_Document_color = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._col_Document_DocPath = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._col_Document_Bt_ShowDoc = new System.Windows.Forms.DataGridViewButtonColumn();
		this._col_Document_IsHideDoc = new System.Windows.Forms.DataGridViewCheckBoxColumn();
		this._col_Document_pdf = new System.Windows.Forms.DataGridViewCheckBoxColumn();
		this._col_Document_note = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._col_Document_FromFileType = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._col_Document_ShowBreakLine = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._col_Document_FolderTitle = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._col_Document_IsMultiPrint = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._col_Document_MultiPrintAssetCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.tabPage2 = new System.Windows.Forms.TabPage();
		this._gridAttributes = new Controls.Controls.Grid5491();
        //this.tabControl1 = new System.Windows.Forms.TabControl();
        this.tabControl1 = new Sunny.UI.UITabControlMenu();
        this._col_ClientAttribute_Title = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._col_ClientAttribute_DataType = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._col_ClientAttribute_Formular = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._col_ClientAttribute_IsShowRow = new System.Windows.Forms.DataGridViewCheckBoxColumn();
		this._col_ClientAttribute_search = new System.Windows.Forms.DataGridViewCheckBoxColumn();
		this._col_ClientAttribute_color = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._col_ClientAttribute_FontColor = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._col_ClientAttribute_IsPrimary = new System.Windows.Forms.DataGridViewCheckBoxColumn();
		this._col_ClientAttribute_AutoFormular = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._col_ClientAttribute_AttrReferenceName = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.tabPage4.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._gridAssets).BeginInit();
		this.tabPage3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._gridDocuments).BeginInit();
		this.tabPage2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._gridAttributes).BeginInit();
		this.tabControl1.SuspendLayout();
		base.SuspendLayout();
		this._btClose.ButtonType = global::Controls.Controls.ButtonType.Close;
		this._btClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this._btClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btClose.Location = new System.Drawing.Point(773, 475);
		this._btClose.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this._btClose.Name = "_btClose";
		this._btClose.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btClose.Size = new System.Drawing.Size(85, 32);
		this._btClose.TabIndex = 19;
		this._btClose.Text = "Đón&g";
		this._btClose.Click += new System.EventHandler(_btClose_Click);
		this._btSave.ButtonType = global::Controls.Controls.ButtonType.Done;
		this._btSave.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this._btSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btSave.Location = new System.Drawing.Point(690, 475);
		this._btSave.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this._btSave.Name = "_btSave";
		this._btSave.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btSave.Size = new System.Drawing.Size(75, 32);
		this._btSave.TabIndex = 19;
		this._btSave.Text = "&Lưu";
		this._btSave.Click += new System.EventHandler(_btSave_Click);
		this._label1.AutoSize = true;
		this._label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._label1.Location = new System.Drawing.Point(8, 9);
		this._label1.Name = "_label1";
		this._label1.Size = new System.Drawing.Size(79, 20);
		this._label1.TabIndex = 22;
		this._label1.Text = "Tên hồ sơ";
		this._cbFolderShow.Checked = false;
		this._cbFolderShow.Enabled = false;
		this._cbFolderShow.Label = "Hiển thị?";
		this._cbFolderShow.Location = new System.Drawing.Point(12, 466);
		this._cbFolderShow.Margin = new System.Windows.Forms.Padding(2);
		this._cbFolderShow.Name = "_cbFolderShow";
		this._cbFolderShow.Size = new System.Drawing.Size(101, 25);
		this._cbFolderShow.TabIndex = 21;
		this._cbFolderShowProject.Checked = false;
		this._cbFolderShowProject.Enabled = false;
		this._cbFolderShowProject.Label = "Hiển thị nút Mẫu biểu chung?";
		this._cbFolderShowProject.Location = new System.Drawing.Point(327, 466);
		this._cbFolderShowProject.Margin = new System.Windows.Forms.Padding(2);
		this._cbFolderShowProject.Name = "_cbFolderShowProject";
		this._cbFolderShowProject.Size = new System.Drawing.Size(227, 25);
		this._cbFolderShowProject.TabIndex = 21;
		this._cbFolderShowAsset.Checked = false;
		this._cbFolderShowAsset.Enabled = false;
		this._cbFolderShowAsset.Label = "Hiển thị nút danh sách?";
		this._cbFolderShowAsset.Location = new System.Drawing.Point(117, 466);
		this._cbFolderShowAsset.Margin = new System.Windows.Forms.Padding(2);
		this._cbFolderShowAsset.Name = "_cbFolderShowAsset";
		this._cbFolderShowAsset.Size = new System.Drawing.Size(206, 25);
		this._cbFolderShowAsset.TabIndex = 21;
		this._txtTitle.Enabled = false;
		this._txtTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtTitle.Location = new System.Drawing.Point(12, 57);
		this._txtTitle.Name = "_txtTitle";
		this._txtTitle.Size = new System.Drawing.Size(846, 26);
		this._txtTitle.TabIndex = 20;
		this.tabPage4.Controls.Add(this._cbIsShowAsset);
		this.tabPage4.Controls.Add(this._cbAssetType);
		this.tabPage4.Controls.Add(this._label2);
		this.tabPage4.Controls.Add(this._txtAssetTypeCode);
		this.tabPage4.Controls.Add(this._gridAssets);
		this.tabPage4.Location = new System.Drawing.Point(4, 27);
		this.tabPage4.Name = "tabPage4";
		this.tabPage4.Padding = new System.Windows.Forms.Padding(3);
		this.tabPage4.Size = new System.Drawing.Size(838, 326);
		this.tabPage4.TabIndex = 3;
		this.tabPage4.Text = "Danh sách";
		this.tabPage4.BackColor = Color.FromArgb(243, 249, 255);
		//this.tabPage4.UseVisualStyleBackColor = true;
		this._cbIsShowAsset.Checked = false;
		this._cbIsShowAsset.Label = "Hiển thị?";
		this._cbIsShowAsset.Location = new System.Drawing.Point(7, 330);
		this._cbIsShowAsset.Margin = new System.Windows.Forms.Padding(4);
		this._cbIsShowAsset.Name = "_cbIsShowAsset";
		this._cbIsShowAsset.Size = new System.Drawing.Size(104, 24);
		this._cbIsShowAsset.TabIndex = 26;
		this._cbAssetType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cbAssetType.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cbAssetType.FormattingEnabled = true;
		this._cbAssetType.IsUserChange = false;
		this._cbAssetType.Location = new System.Drawing.Point(6, 6);
		this._cbAssetType.Name = "_cbAssetType";
		this._cbAssetType.Optional = null;
		this._cbAssetType.Size = new System.Drawing.Size(311, 28);
		this._cbAssetType.TabIndex = 25;
		this._cbAssetType.SelectedIndexChanged += new System.EventHandler(_cbAssetType_SelectedIndexChanged);
		this._label2.AutoSize = true;
		this._label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._label2.Location = new System.Drawing.Point(400, 9);
		this._label2.Name = "_label2";
		this._label2.Size = new System.Drawing.Size(137, 20);
		this._label2.TabIndex = 24;
		this._label2.Text = "Mã loại danh sách";
		this._txtAssetTypeCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtAssetTypeCode.Location = new System.Drawing.Point(555, 6);
		this._txtAssetTypeCode.Name = "_txtAssetTypeCode";
		this._txtAssetTypeCode.ReadOnly = true;
		this._txtAssetTypeCode.Size = new System.Drawing.Size(176, 26);
		this._txtAssetTypeCode.TabIndex = 23;
		this._gridAssets.AllowUserToAddRows = false;
		this._gridAssets.AllowUserToDeleteRows = false;
		this._gridAssets.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
		this._gridAssets.BackgroundColor = System.Drawing.Color.White;
		this._gridAssets.ColumnHeadersHeight = 32;
		this._gridAssets.Columns.AddRange(this._col_Asset_Name, this._col_Asset_DataType, this._col_Asset_Formular, this._col_Asset_Total, this._col_Asset_Show, this._col_Asset_color, this._col_Asset_FontColor, this._col_Asset_AutoFormular, this._col_Asset_AttrReferenceName);
		this._gridAssets.Location = new System.Drawing.Point(6, 40);
		this._gridAssets.Name = "_gridAssets";
		this._gridAssets.ReadOnly = true;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._gridAssets.RowsDefaultCellStyle = dataGridViewCellStyle;
		this._gridAssets.RowTemplate.Height = 25;
		this._gridAssets.Size = new System.Drawing.Size(726, 288);
		this._gridAssets.TabIndex = 0;
		this._col_Asset_Name.HeaderText = "Tên dữ liệu";
		this._col_Asset_Name.Name = "_col_Asset_Name";
		this._col_Asset_Name.ReadOnly = true;
		this._col_Asset_Name.Width = 300;
		this._col_Asset_DataType.HeaderText = "Loại dữ liệu";
		this._col_Asset_DataType.Name = "_col_Asset_DataType";
		this._col_Asset_DataType.ReadOnly = true;
		this._col_Asset_DataType.Resizable = System.Windows.Forms.DataGridViewTriState.True;
		this._col_Asset_DataType.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this._col_Asset_DataType.Width = 120;
		this._col_Asset_Formular.HeaderText = "Công thức tính";
		this._col_Asset_Formular.Name = "_col_Asset_Formular";
		this._col_Asset_Formular.ReadOnly = true;
		this._col_Asset_Formular.Width = 333;
		this._col_Asset_Total.HeaderText = "Tính tổng?";
		this._col_Asset_Total.Name = "_col_Asset_Total";
		this._col_Asset_Total.ReadOnly = true;
		this._col_Asset_Show.HeaderText = "Hiển thị?";
		this._col_Asset_Show.Name = "_col_Asset_Show";
		this._col_Asset_Show.ReadOnly = true;
		this._col_Asset_Show.Width = 80;
		this._col_Asset_color.HeaderText = "Màu";
		this._col_Asset_color.Name = "_col_Asset_color";
		this._col_Asset_color.ReadOnly = true;
		this._col_Asset_color.Visible = false;
		this._col_Asset_FontColor.HeaderText = "Màu chữ";
		this._col_Asset_FontColor.Name = "_col_Asset_FontColor";
		this._col_Asset_FontColor.ReadOnly = true;
		this._col_Asset_AutoFormular.HeaderText = "Tự dộng định dạng";
		this._col_Asset_AutoFormular.Name = "_col_Asset_AutoFormular";
		this._col_Asset_AutoFormular.ReadOnly = true;
		this._col_Asset_AutoFormular.Width = 150;
		this._col_Asset_AttrReferenceName.HeaderText = "Dữ liệu liên kết";
		this._col_Asset_AttrReferenceName.Name = "_col_Asset_AttrReferenceName";
		this._col_Asset_AttrReferenceName.ReadOnly = true;
		this._col_Asset_AttrReferenceName.Width = 150;
		this.tabPage3.Controls.Add(this._gridDocuments);
		this.tabPage3.Location = new System.Drawing.Point(4, 27);
		this.tabPage3.Name = "tabPage3";
		this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
		this.tabPage3.Size = new System.Drawing.Size(838, 326);
		this.tabPage3.TabIndex = 2;
		this.tabPage3.Text = "Mẫu biểu";
		this.tabPage3.BackColor = Color.FromArgb(243, 249, 255);
        //this.tabPage3.UseVisualStyleBackColor = true;
        this._gridDocuments.AllowUserToAddRows = false;
		this._gridDocuments.AllowUserToDeleteRows = false;
		this._gridDocuments.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
		this._gridDocuments.BackgroundColor = System.Drawing.Color.White;
		this._gridDocuments.ColumnHeadersHeight = 32;
		this._gridDocuments.Columns.AddRange(this._col_Document_DocName, this._col_Document_color, this._col_Document_DocPath, this._col_Document_Bt_ShowDoc, this._col_Document_IsHideDoc, this._col_Document_pdf, this._col_Document_note, this._col_Document_FromFileType, this._col_Document_ShowBreakLine, this._col_Document_FolderTitle, this._col_Document_IsMultiPrint, this._col_Document_MultiPrintAssetCode);
		this._gridDocuments.Location = new System.Drawing.Point(6, 6);
		this._gridDocuments.Name = "_gridDocuments";
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._gridDocuments.RowsDefaultCellStyle = dataGridViewCellStyle2;
		this._gridDocuments.RowTemplate.Height = 25;
		this._gridDocuments.Size = new System.Drawing.Size(726, 350);
		this._gridDocuments.TabIndex = 0;
		this._gridDocuments.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(_gridDocuments_CellContentClick);
		this._col_Document_DocName.HeaderText = "Tên biểu mẫu";
		this._col_Document_DocName.Name = "_col_Document_DocName";
		this._col_Document_DocName.ReadOnly = true;
		this._col_Document_DocName.Width = 220;
		this._col_Document_color.HeaderText = "Color";
		this._col_Document_color.Name = "_col_Document_color";
		this._col_Document_color.Visible = false;
		this._col_Document_DocPath.HeaderText = "Đường dẫn biểu mẫu";
		this._col_Document_DocPath.Name = "_col_Document_DocPath";
		this._col_Document_DocPath.ReadOnly = true;
		this._col_Document_DocPath.Width = 430;
		this._col_Document_Bt_ShowDoc.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this._col_Document_Bt_ShowDoc.HeaderText = "";
		this._col_Document_Bt_ShowDoc.Name = "_col_Document_Bt_ShowDoc";
		this._col_Document_Bt_ShowDoc.ReadOnly = true;
		this._col_Document_Bt_ShowDoc.Resizable = System.Windows.Forms.DataGridViewTriState.True;
		this._col_Document_Bt_ShowDoc.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
		this._col_Document_Bt_ShowDoc.Text = "Xem";
		this._col_Document_Bt_ShowDoc.Width = 80;
		this._col_Document_IsHideDoc.HeaderText = "Hiển thị?";
		this._col_Document_IsHideDoc.Name = "_col_Document_IsHideDoc";
		this._col_Document_IsHideDoc.ReadOnly = true;
		this._col_Document_pdf.HeaderText = "Dạng PDF";
		this._col_Document_pdf.Name = "_col_Document_pdf";
		this._col_Document_note.HeaderText = "Ghi chú";
		this._col_Document_note.Name = "_col_Document_note";
		this._col_Document_note.Visible = false;
		this._col_Document_FromFileType.HeaderText = "Loại";
		this._col_Document_FromFileType.Name = "_col_Document_FromFileType";
		this._col_Document_ShowBreakLine.HeaderText = "Đường kẻ";
		this._col_Document_ShowBreakLine.Name = "_col_Document_ShowBreakLine";
		this._col_Document_ShowBreakLine.Width = 120;
		this._col_Document_FolderTitle.HeaderText = "Tên(ex)";
		this._col_Document_FolderTitle.Name = "_col_Document_FolderTitle";
		this._col_Document_IsMultiPrint.HeaderText = "ex1";
		this._col_Document_IsMultiPrint.Name = "_col_Document_IsMultiPrint";
		this._col_Document_IsMultiPrint.Visible = false;
		this._col_Document_MultiPrintAssetCode.HeaderText = "ex2";
		this._col_Document_MultiPrintAssetCode.Name = "_col_Document_MultiPrintAssetCode";
		this._col_Document_MultiPrintAssetCode.Visible = false;
		this.tabPage2.Controls.Add(this._gridAttributes);
		this.tabPage2.Location = new System.Drawing.Point(4, 27);
		this.tabPage2.Name = "tabPage2";
		this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
		this.tabPage2.Size = new System.Drawing.Size(838, 326);
		this.tabPage2.TabIndex = 1;
		this.tabPage2.Text = "Tên Dữ Liệu";
		this.tabPage2.BackColor = Color.FromArgb(243, 249, 255);
		this._gridAttributes.AllowUserToAddRows = false;
		this._gridAttributes.AllowUserToDeleteRows = false;
		this._gridAttributes.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
        //this._gridAttributes.ColumnHeadersDefaultCellStyle = Color.FromArgb(235, 243, 255);
        this._gridAttributes.BackgroundColor = System.Drawing.Color.White;
		this._gridAttributes.ColumnHeadersHeight = 32;
		this._gridAttributes.Columns.AddRange(this._col_ClientAttribute_Title, this._col_ClientAttribute_DataType, this._col_ClientAttribute_Formular, this._col_ClientAttribute_IsShowRow, this._col_ClientAttribute_search, this._col_ClientAttribute_color, this._col_ClientAttribute_FontColor, this._col_ClientAttribute_IsPrimary, this._col_ClientAttribute_AutoFormular, this._col_ClientAttribute_AttrReferenceName);
		this._gridAttributes.Location = new System.Drawing.Point(6, 6);
		this._gridAttributes.Name = "_gridAttributes";
		this._gridAttributes.ReadOnly = true;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._gridAttributes.RowsDefaultCellStyle = dataGridViewCellStyle3;
        this._gridAttributes.RowsDefaultCellStyle.BackColor = System.Drawing.Color.White;
        this._gridAttributes.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(235, 243, 255);
        this._gridAttributes.RowTemplate.Height = 25;
		this._gridAttributes.Size = new System.Drawing.Size(726, 350);
		this._gridAttributes.TabIndex = 0;
		this.tabControl1.Controls.Add(this.tabPage2);
		this.tabControl1.Controls.Add(this.tabPage3);
		this.tabControl1.Controls.Add(this.tabPage4);
		this.tabControl1.Font = new System.Drawing.Font("Arial", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.tabControl1.Location = new System.Drawing.Point(12, 94);
		this.tabControl1.Name = "tabControl1";
		this.tabControl1.SelectedIndex = 0;
		this.tabControl1.ItemSize = new System.Drawing.Size(110, 30);
        this.tabControl1.Size = new System.Drawing.Size(846, 357);
		this.tabControl1.TabBackColor = Color.FromArgb(243, 249, 255);
		this.tabControl1.TabSelectedColor = Color.FromArgb(80, 160, 255);
		this.tabControl1.TabSelectedForeColor = Color.Black;
		this.tabControl1.TabSelectedHighColor = Color.FromArgb(51, 153, 51);
        this.tabControl1.TabIndex = 18;
		this._col_ClientAttribute_Title.HeaderText = "Tên dữ liệu";
		this._col_ClientAttribute_Title.Name = "_col_ClientAttribute_Title";
		this._col_ClientAttribute_Title.ReadOnly = true;
		this._col_ClientAttribute_Title.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this._col_ClientAttribute_Title.Width = 260;
		this._col_ClientAttribute_DataType.HeaderText = "Loại dữ liệu";
		this._col_ClientAttribute_DataType.Name = "_col_ClientAttribute_DataType";
		this._col_ClientAttribute_DataType.ReadOnly = true;
		this._col_ClientAttribute_DataType.Resizable = System.Windows.Forms.DataGridViewTriState.True;
		this._col_ClientAttribute_DataType.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this._col_ClientAttribute_DataType.Width = 120;
		this._col_ClientAttribute_Formular.HeaderText = "Công thức tính";
		this._col_ClientAttribute_Formular.Name = "_col_ClientAttribute_Formular";
		this._col_ClientAttribute_Formular.ReadOnly = true;
		this._col_ClientAttribute_Formular.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this._col_ClientAttribute_Formular.Width = 360;
		this._col_ClientAttribute_IsShowRow.HeaderText = "Hiển thị";
		this._col_ClientAttribute_IsShowRow.Name = "_col_ClientAttribute_IsShowRow";
		this._col_ClientAttribute_IsShowRow.ReadOnly = true;
		this._col_ClientAttribute_IsShowRow.Width = 73;
		this._col_ClientAttribute_search.HeaderText = "Tìm kiếm?";
		this._col_ClientAttribute_search.Name = "_col_ClientAttribute_search";
		this._col_ClientAttribute_search.ReadOnly = true;
		this._col_ClientAttribute_search.Resizable = System.Windows.Forms.DataGridViewTriState.True;
		this._col_ClientAttribute_search.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
		this._col_ClientAttribute_search.Width = 105;
		this._col_ClientAttribute_color.HeaderText = "Màu";
		this._col_ClientAttribute_color.Name = "_col_ClientAttribute_color";
		this._col_ClientAttribute_color.ReadOnly = true;
		this._col_ClientAttribute_color.Visible = false;
		this._col_ClientAttribute_FontColor.HeaderText = "Màu chữ";
		this._col_ClientAttribute_FontColor.Name = "_col_ClientAttribute_FontColor";
		this._col_ClientAttribute_FontColor.ReadOnly = true;
		this._col_ClientAttribute_IsPrimary.HeaderText = "Bắt buộc nhập";
		this._col_ClientAttribute_IsPrimary.Name = "_col_ClientAttribute_IsPrimary";
		this._col_ClientAttribute_IsPrimary.ReadOnly = true;
		this._col_ClientAttribute_AutoFormular.HeaderText = "Tự động định dạng";
		this._col_ClientAttribute_AutoFormular.Name = "_col_ClientAttribute_AutoFormular";
		this._col_ClientAttribute_AutoFormular.ReadOnly = true;
		this._col_ClientAttribute_AttrReferenceName.HeaderText = "Dữ liệu liên kết";
		this._col_ClientAttribute_AttrReferenceName.Name = "_col_ClientAttribute_AttrReferenceName";
		this._col_ClientAttribute_AttrReferenceName.ReadOnly = true;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this._btClose;
		base.ClientSize = new System.Drawing.Size(871, 521);
		base.Controls.Add(this._cbFolderShow);
		base.Controls.Add(this._label1);
		base.Controls.Add(this._cbFolderShowProject);
		base.Controls.Add(this._cbFolderShowAsset);
		base.Controls.Add(this._btSave);
		base.Controls.Add(this._btClose);
		base.Controls.Add(this._txtTitle);
		base.Controls.Add(this.tabControl1);
		base.Name = "f_template_folder_import";
		this.Text = "Import hồ sơ";
		base.Load += new System.EventHandler(f_template_folder_import_Load);
		this.tabPage4.ResumeLayout(false);
		this.tabPage4.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._gridAssets).EndInit();
		this.tabPage3.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this._gridDocuments).EndInit();
		this.tabPage2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this._gridAttributes).EndInit();
		this.tabControl1.ResumeLayout(false);
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
