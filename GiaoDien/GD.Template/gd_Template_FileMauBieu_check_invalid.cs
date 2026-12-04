using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Ninject;
using Ninject.Parameters;
using Models.Helpers;
using Models.Interfaces.Core;
using Models.Interfaces.FileManager;
using Models.Interfaces.Info;
using Models.Interfaces.PhuongAn;
using Models.Interfaces.Template;
using Models.Models.Info;
using Models.Models.Template;
using Models.PhuongAn;
using Models.ResourceFiles.Profile;
using Models.ResourceFiles.Messages;
using Sunny.UI;

namespace GD.Template;

public class gd_Template_FileMauBieu_check_invalid : BaseForm
{
	private ITemplateAttributeService _templateAttributeService;

	private IFileManagerService _fileManagerService;

	private ITemplateDocumentService _templateDocumentService;

	private ITemplateAssetService _templateAssetService;

	private IInfoService _infoService;

	private Guid _folderId;

	private List<DocumentListItemModel> _files;

	private List<CheckInvalidAttribueModel> validModels = new List<CheckInvalidAttribueModel>();

	// Khoá bảng của các mẫu phương án dùng được cho loại hồ sơ này: hợp lệ nhưng chỉ hiện khi có trong file.
	// Khoá ô của phương án ([Tên], [Tên bằng chữ]) phải có dòng hồ sơ cùng tên mới điền được, thiếu thì báo đỏ như khoá lạ.
	private HashSet<string> _phuongAnKeys = new HashSet<string>(StringComparer.Ordinal);

	private IContainer components;

	private Grid5491 _grid;

	private LabelMB _label1;

	private Button_5491 btnClose;

	private Button_5491 btnCheck;

	private DataGridViewTextBoxColumn colFormProp;

	public gd_Template_FileMauBieu_check_invalid(ITemplateAttributeService templateAttributeService, IFileManagerService fileManagerService, ITemplateDocumentService templateDocumentService, ITemplateAssetService templateAssetService, IInfoService infoService)
	{
		InitializeComponent();
		_templateAttributeService = templateAttributeService;
		_fileManagerService = fileManagerService;
		_templateDocumentService = templateDocumentService;
		_templateAssetService = templateAssetService;
		_infoService = infoService;
	}

	public void Init(Guid folderId, List<DocumentListItemModel> files)
	{
		_folderId = folderId;
		_files = files;
	}

	private void btnCheck_Click(object sender, EventArgs e)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(this);
		loading.DoWork += delegate
		{
			validModels.ForEach(delegate(CheckInvalidAttribueModel q)
			{
				q.IsMatched = false;
			});
			foreach (DocumentListItemModel item in _files)
			{
				try
				{
					string text = PathHelper.MapPath("Temp");
					string extension = Path.GetExtension(item.FileName);
					string text2 = text + "\\" + item.FileId + extension;
					byte[] array = _fileManagerService.Download(FormCore.User, Guid.Parse(item.FileId));
					if (array.Length != 0)
					{
						if (!Directory.Exists(text))
						{
							Directory.CreateDirectory(text);
						}
						File.WriteAllBytes(text2, array);
						goto IL_00f5;
					}
					if (array.Length != 0)
					{
						goto IL_00f5;
					}
                    this.ShowErrorDialog(Res_Warning.ErrorTitle, ProfileRes.DocumentNotFound, UIStyle.Red, true, 3000);
                    goto end_IL_0062;
					IL_00f5:
					if (!new FileInfo(text2).Exists)
					{
                        this.ShowErrorDialog(Res_Warning.ErrorTitle, ProfileRes.DocumentNotFound, UIStyle.Red, true, 3000);
                    }
					else if (extension.ToLower() != ".doc" && extension.ToLower() != ".docx" && extension.ToLower() != ".docm")
					{
                        this.ShowErrorDialog(Res_Warning.ErrorTitle, "Không thể đọc dịnh dạng file " + extension, UIStyle.Red, true, 3000);

                    }
					else
					{
						string fullText = DocxHelper.GetFullText(text2);
						List<string> matchedList = (from Match q in Regex.Matches(fullText, "\\[.+?\\]")
							select q.Value).ToList().Distinct().ToList();
						matchedList.Sort();
						_grid.Invoke((MethodInvoker)delegate
						{
							foreach (string matchedItem in matchedList)
							{
								CheckInvalidAttribueModel checkInvalidAttribueModel = validModels.FirstOrDefault((CheckInvalidAttribueModel q) => q.AttributeTitle == matchedItem);
								string matchedItemAlias = StringHelper.MakeAlias(matchedItem, removeSpecialChar: false, KeepUpper: true, KeepSpace: true);
								if (checkInvalidAttribueModel != null)
								{
									checkInvalidAttribueModel.IsMatched = true;
									if (checkInvalidAttribueModel.IsInvalid)
									{
										_grid.Rows[checkInvalidAttribueModel.RowIndex].Cells[_files.IndexOf(item) + 1].Style.ForeColor = Color.Red;
									}
									_grid.Rows[checkInvalidAttribueModel.RowIndex].Cells[_files.IndexOf(item) + 1].Value = matchedItem;
								}
								else
								{
									checkInvalidAttribueModel = validModels.FirstOrDefault((CheckInvalidAttribueModel q) => q.AttributeTitle.Trim().ToLower() == matchedItem.Trim().ToLower() || q.AttributeTitleAlias.Trim().ToLower() == matchedItemAlias.Trim().ToLower());
									if (checkInvalidAttribueModel != null)
									{
										_grid.Rows[checkInvalidAttribueModel.RowIndex].Cells[_files.IndexOf(item) + 1].Style.ForeColor = Color.Red;
										_grid.Rows[checkInvalidAttribueModel.RowIndex].Cells[_files.IndexOf(item) + 1].Value = matchedItem;
									}
									else if (_phuongAnKeys.Contains(matchedItem))
									{
										DataGridViewRow paRow = _grid.AddRow();
										paRow.Cells[colFormProp.Index].Value = matchedItem;
										paRow.Cells[colFormProp.Index].ToolTipText = "Khoá bảng của phương án / dự án";
										paRow.Cells[colFormProp.Index].Style.ForeColor = Color.FromArgb(0, 112, 192);
										_grid.Rows[paRow.Index].Cells[_files.IndexOf(item) + 1].Value = matchedItem;
										validModels.Add(new CheckInvalidAttribueModel
										{
											RowIndex = paRow.Index,
											AttributeTitle = matchedItem,
											AttributeTitleAlias = StringHelper.MakeAlias(matchedItem, removeSpecialChar: false, KeepUpper: true, KeepSpace: true),
											IsInvalid = false,
											IsMatched = true
										});
									}
									else
									{
										DataGridViewRow dataGridViewRow = _grid.AddRow();
										dataGridViewRow.Cells[colFormProp.Index].Value = string.Empty;
										dataGridViewRow.Cells[colFormProp.Index].Style.ForeColor = Color.Red;
										_grid.Rows[dataGridViewRow.Index].Cells[_files.IndexOf(item) + 1].Value = matchedItem;
										_grid.Rows[dataGridViewRow.Index].Cells[_files.IndexOf(item) + 1].Style.ForeColor = Color.Red;
										validModels.Add(new CheckInvalidAttribueModel
										{
											RowIndex = dataGridViewRow.Index,
											AttributeTitle = matchedItem,
											AttributeTitleAlias = matchedItem,
											IsInvalid = true,
											IsMatched = true
										});
									}
								}
							}
						});
					}
					end_IL_0062:;
				}
				catch (Exception ex)
				{
                    this.ShowErrorDialog(Res_Warning.ErrorTitle, ex.Message, UIStyle.Red, true, 3000);
                }
			}
			List<CheckInvalidAttribueModel> notMatchedItems = validModels.Where((CheckInvalidAttribueModel q) => !q.IsMatched).ToList();
			_grid.Invoke((MethodInvoker)delegate
			{
				foreach (CheckInvalidAttribueModel item2 in notMatchedItems)
				{
					_grid.Rows[item2.RowIndex].Cells[colFormProp.Index].Style.ForeColor = Color.DarkOrange;
				}
			});
		};
		loading.RunWorkerCompleted += delegate
		{
			//ShowMessage($"Hoàn thành kiểm tra {_files.Count} file!");
            this.ShowSuccessDialog("Thành công", $"Hoàn thành kiểm tra {_files.Count} file!", UIStyle.Green, true, 3000);
        };
		loading.RunWorkerAsync();
	}

	private void f_template_document_check_invalid_Shown(object sender, EventArgs e)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(this);
		loading.DoWork += delegate
		{
			Invoke((MethodInvoker)delegate
			{
				List<string> list = (from q in _infoService.GetBranchInfo(FormCore.User, -1)
					select q.Key).Distinct().ToList();
				List<string> list2 = (from q in _infoService.GetPersonalInfo(FormCore.User)
					select q.Key).Distinct().ToList();
				list.Sort();
				list2.Sort();
				foreach (DocumentListItemModel file in _files)
				{
					_grid.Columns.Add($"col{_files.IndexOf(file)}", file.Title + "\r\n" + file.FileName);
				}
				List<string> list3 = (from q in _templateAttributeService.GetAttributes(FormCore.User, _folderId)
					select q.AttributeName).ToList();
				list3.Sort();
				foreach (string item in list3)
				{
					DataGridViewRow dataGridViewRow = _grid.AddRow();
					dataGridViewRow.Cells[colFormProp.Index].Value = "[" + item + "]";
					validModels.Add(new CheckInvalidAttribueModel
					{
						RowIndex = dataGridViewRow.Index,
						AttributeTitle = "[" + item + "]",
						AttributeTitleAlias = StringHelper.MakeAlias("[" + item + "]", removeSpecialChar: false, KeepUpper: true, KeepSpace: true),
						IsInvalid = false
					});
				}
				foreach (string item2 in list2)
				{
					DataGridViewRow dataGridViewRow2 = _grid.AddRow();
					dataGridViewRow2.Cells[colFormProp.Index].Value = "[" + item2 + "]";
					validModels.Add(new CheckInvalidAttribueModel
					{
						RowIndex = dataGridViewRow2.Index,
						AttributeTitle = "[" + item2 + "]",
						AttributeTitleAlias = StringHelper.MakeAlias("[" + item2 + "]", removeSpecialChar: false, KeepUpper: true, KeepSpace: true),
						IsInvalid = false
					});
				}
				foreach (string item3 in list)
				{
					DataGridViewRow dataGridViewRow3 = _grid.AddRow();
					dataGridViewRow3.Cells[colFormProp.Index].Value = "[" + item3 + "]";
					validModels.Add(new CheckInvalidAttribueModel
					{
						RowIndex = dataGridViewRow3.Index,
						AttributeTitle = "[" + item3 + "]",
						AttributeTitleAlias = StringHelper.MakeAlias("[" + item3 + "]", removeSpecialChar: false, KeepUpper: true, KeepSpace: true),
						IsInvalid = false
					});
				}
				foreach (AssetCategoryListItemModel item4 in (from q in _templateDocumentService.GetAssetCategoryFromFolderId(FormCore.User, _folderId)
					orderby q.Code
					select q).ToList())
				{
					List<TemplateAssetAttributeListItemModel> templateAssets = _templateAssetService.GetTemplateAssets(FormCore.User, _folderId, item4.Id);
					List<string> list4 = (from q in _templateAssetService.GetTemplateAssets(FormCore.User, _folderId, item4.Id)
						select q.AttributeName).ToList();
					list4.Add("STT");
					foreach (string item5 in (from q in templateAssets
						where q.ShowTotal
						select q.AttributeName).ToList())
					{
						list4.Add("Tổng " + item5);
						list4.Add("Tổng " + item5 + " bằng chữ");
					}
					list4.Sort();
					foreach (string item6 in list4)
					{
						DataGridViewRow dataGridViewRow4 = _grid.AddRow();
						string text = $"[{item4.Code}.{item6}]";
						dataGridViewRow4.Cells[colFormProp.Index].Value = text;
						validModels.Add(new CheckInvalidAttribueModel
						{
							RowIndex = dataGridViewRow4.Index,
							AttributeTitle = text,
							AttributeTitleAlias = StringHelper.MakeAlias(text, removeSpecialChar: false, KeepUpper: true, KeepSpace: true),
							IsInvalid = false
						});
					}
				}
				_grid.AutoResizeColumns();
			});
			LoadPhuongAnKeys();
		};
		loading.RunWorkerAsync();
	}

	private void LoadPhuongAnKeys()
	{
		try
		{
			IPhuongAnBusiness business = MauBieuIoc.Kernel.Get<IPhuongAnBusiness>(new IParameter[0]);
			foreach (PaTemplateModel template in business.GetTemplatesForFolder(FormCore.User, _folderId))
			{
				try
				{
					_phuongAnKeys.UnionWith(PaKeys.List(template.Definition));
				}
				catch (Exception ex)
				{
					// Một mẫu hỏng không được làm mất khoá của các mẫu còn lại.
					ApcLog.Logger?.Error(ex);
				}
			}
		}
		catch (Exception ex)
		{
			ApcLog.Logger?.Error(ex);
		}
	}

	private void btnClose_Click(object sender, EventArgs e)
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.Template.gd_Template_FileMauBieu_check_invalid));
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
		this.btnCheck = new Controls.Controls.Button_5491();
		this.btnClose = new Controls.Controls.Button_5491();
		this._label1 = new Controls.Controls.LabelMB();
		this._grid = new Controls.Controls.Grid5491();
		this.colFormProp = new System.Windows.Forms.DataGridViewTextBoxColumn();
		((System.ComponentModel.ISupportInitialize)this._grid).BeginInit();
		base.SuspendLayout();
		this.btnCheck.ButtonType = global::Controls.Controls.ButtonType.Check;
		this.btnCheck.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnCheck.Location = new System.Drawing.Point(12, 37);
		this.btnCheck.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this.btnCheck.Name = "btnCheck";
		this.btnCheck.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this.btnCheck.Size = new System.Drawing.Size(109, 32);
		this.btnCheck.TabIndex = 9;
		this.btnCheck.Text = "Kiểm tra";
		this.btnCheck.Click += new System.EventHandler(btnCheck_Click);
		this.btnClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnClose.ButtonType = global::Controls.Controls.ButtonType.Close;
		this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnClose.Location = new System.Drawing.Point(809, 475);
		this.btnClose.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this.btnClose.Name = "btnClose";
		this.btnClose.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this.btnClose.Size = new System.Drawing.Size(87, 32);
		this.btnClose.TabIndex = 2;
		this.btnClose.Text = "Đóng";
		this.btnClose.Click += new System.EventHandler(btnClose_Click);
		this._label1.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._label1.Location = new System.Drawing.Point(9, 475);
		this._label1.Name = "_label1";
		this._label1.Size = new System.Drawing.Size(768, 37);
		this._label1.TabIndex = 1;
		this._label1.Text = "Lưu ý: Tên dữ liệu có ở hồ sơ mà không có ở file mẫu biểu sẽ có màu cam, và ngược lại nếu tên dữ liệu có ở file mẫu biểu mà không có ở trong hồ sơ thì sẽ có màu đỏ";
		this._grid.AllowUserToAddRows = false;
		this._grid.AllowUserToDeleteRows = false;
		this._grid.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._grid.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
		this._grid.BackgroundColor = System.Drawing.Color.White;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = Color.FromArgb(235, 243, 255);
        dataGridViewCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		this._grid.ColumnHeadersHeight = 45;
		this._grid.Columns.AddRange(this.colFormProp);
		this._grid.Location = new System.Drawing.Point(12, 74);
		this._grid.Name = "_grid";
		this._grid.ReadOnly = true;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
        this._grid.RowsDefaultCellStyle = dataGridViewCellStyle2;
        this._grid.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(235, 243, 255);
        this._grid.RowTemplate.Height = 25;
		this._grid.Size = new System.Drawing.Size(884, 390);
		this._grid.TabIndex = 0;
		this.colFormProp.HeaderText = "Tên Dữ Liệu trong form";
		this.colFormProp.Name = "colFormProp";
		this.colFormProp.ReadOnly = true;
		this.colFormProp.Width = 169;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
		base.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
		base.ClientSize = new System.Drawing.Size(909, 521);
		base.Controls.Add(this.btnCheck);
		base.Controls.Add(this.btnClose);
		base.Controls.Add(this._label1);
		base.Controls.Add(this._grid);
		base.Name = "f_template_document_check_invalid";
		this.Text = "Kiểm tra Tên dữ liệu";
		base.Shown += new System.EventHandler(f_template_document_check_invalid_Shown);
		((System.ComponentModel.ISupportInitialize)this._grid).EndInit();
		base.ResumeLayout(false);
	}
}
