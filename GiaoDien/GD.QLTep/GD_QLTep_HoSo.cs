using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Controls.Interfaces;
using Models.Helpers;
using Models.Interfaces.FileManager;
using Models.Models.FileManager;
using Models.ResourceFiles.Client;
using Models.ResourceFiles.FileManager;
using Models.ResourceFiles.Messages;
using Models.ResourceFiles.Profile;
using Sunny.UI;

namespace GD.QLTep;

public class GD_QLTep_HoSo : BaseForm
{
	private IFileManagerBusiness _fileManagerBusiness;

	private IFileManagerService _fileManagerFolder;

	private IDocumentStore _documentStore;

	private IContainer components;

	private ListView _lvDocuments;

	private Button_5491 _btSelect;

	private TextBox_MB _txtKeyFile;

	private Button_5491 _btSearchFile;

	private Button_5491 _btCancel;

	private ColumnHeader _colTitle;

	private ColumnHeader _colDate;

	private ColumnHeader _colExtension;

	private LabelMB lbStatus;

	private Panel panel1;

	public bool ReturnFileId { get; set; }

	public Guid SelectedId { get; set; }

	public string SelectedName { get; set; }

	public Guid SelectedFolderId { get; set; }

	public string SelectedFileId { get; set; }

	public bool HasChange
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public string Code { get; set; }

	public GD_QLTep_HoSo(IFileManagerBusiness fileManagerBusiness, IFileManagerService fileManagerFolder, IDocumentStore documentStore)
	{
		InitializeComponent();
		_fileManagerBusiness = fileManagerBusiness;
		_fileManagerFolder = fileManagerFolder;
		_documentStore = documentStore;
	}

	public new void Show()
	{
		base.Show();
	}

	private void f_file_manager_Load(object sender, EventArgs e)
	{
		SelectNode();
	}

	private void f_file_manager_Shown(object sender, EventArgs e)
	{
	}

	private void _txtKey_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			if (_txtKeyFile.Text.Length == 0)
			{
				SelectNode();
			}
			else
			{
				SearchFile();
			}
		}
	}

	private void _btSearch_Click(object sender, EventArgs e)
	{
		if (_txtKeyFile.Text.Length == 0)
		{
			SelectNode();
		}
		else
		{
			SearchFile();
		}
	}

	private void _lvDocuments_DoubleClick(object sender, EventArgs e)
	{
		SelectFile();
	}

	private void _btSelect_Click(object sender, EventArgs e)
	{
		SelectFile();
	}

	private void _btCancel_Click(object sender, EventArgs e)
	{
		if (base.Parent == null)
		{
			Close();
		}
		else
		{
			FormCore.MainForm.CloseSelectedTab();
		}
	}

	private void SelectNode()
	{
		_lvDocuments.Items.Clear();
		FileCollectionInfoModel fileByFolderId = _fileManagerBusiness.GetFileByFolderId(FormCore.User, SelectedFolderId);
		if (fileByFolderId == null)
		{
			return;
		}
		foreach (FileInfoModel file in fileByFolderId.Files)
		{
			ListViewItem listViewItem = new ListViewItem(new string[3]
			{
				Path.GetFileNameWithoutExtension(file.Title),
				Path.GetExtension(file.Title).Replace(".", ""),
				file.Modified.ToShortDateString()
			});
			listViewItem.Tag = file;
			_lvDocuments.Items.Add(listViewItem);
		}
	}

	private void SearchFile()
	{
		int num = 3;
		if (_txtKeyFile.Text.Length < num)
		{
            //ShowMessage(FileManagerRes.KeySearchLengthInvalid, num);
            this.ShowWarningDialog(Res_Warning.ConfirmTitle, string.Format(FileManagerRes.KeySearchLengthInvalid, num), UIStyle.Orange, true, 3000);
            return;
		}
		_lvDocuments.Items.Clear();
		foreach (FileInfoModel file in _fileManagerBusiness.SearchFiles(FormCore.User, SelectedFolderId, _txtKeyFile.Text).Files)
		{
			ListViewItem listViewItem = new ListViewItem(new string[3]
			{
				Path.GetFileNameWithoutExtension(file.Title),
				Path.GetExtension(file.Title).Replace(".", ""),
				file.Modified.ToShortDateString()
			});
			listViewItem.Tag = file;
			_lvDocuments.Items.Add(listViewItem);
		}
	}

	private void SelectFile()
	{
		if (_lvDocuments.SelectedItems.Count > 0)
		{
			if (_lvDocuments.SelectedItems[0].Tag is FileInfoModel fileInfoModel && !string.IsNullOrWhiteSpace(fileInfoModel.FileId))
			{
				if (ReturnFileId)
				{
					SelectedId = fileInfoModel.Id.Value;
					SelectedFileId = fileInfoModel.FileId;
					SelectedName = fileInfoModel.Title;
					base.DialogResult = DialogResult.OK;
					Close();
				}
				else
				{
					GenerateFile(Guid.Parse(fileInfoModel.FileId), fileInfoModel.Title, fileInfoModel.Title);
				}
			}
			else
			{
                //ShowMessage(FileManagerRes.NoFileSelected);
                this.ShowErrorTip(FileManagerRes.NoFileSelected);
            }
		}
		else
		{
			//ShowMessage(FileManagerRes.NoFileSelected);
			this.ShowErrorTip(FileManagerRes.NoFileSelected);
		}
	}

	private void GenerateFile(Guid remoteFileId, string title, string fileName)
	{
		string extension = Path.GetExtension(fileName);
		string text = FileHelper.CombineSafe(PathHelper.MapPath("Temp"), title + extension);
		byte[] array = _fileManagerFolder.Download(FormCore.User, remoteFileId);
		if (array.Length != 0)
		{
			if (!Directory.Exists(PathHelper.MapPath("Temp")))
			{
				Directory.CreateDirectory(PathHelper.MapPath("Temp"));
			}
			File.WriteAllBytes(text, array);
			if (FileHelper.IsSafeToOpen(text))
			{
				Process.Start(text);
			}
		}
		if (!new FileInfo(text).Exists)
		{
			//ShowMessage();
            this.ShowWarningDialog(Res_Warning.ConfirmTitle, ProfileRes.DocumentNotFound, UIStyle.Orange, true, 3000);

        }
    }

	private void F_File_Profile_SizeChanged(object sender, EventArgs e)
	{
		if (base.WindowState == FormWindowState.Maximized && !ReturnFileId)
		{
			FormCore.AppSetting.IsShowTab = true;
			FormCore.MainForm.ShowWithTab(this);
		}
	}

	public void SaveData()
	{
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.QLTep.GD_QLTep_HoSo));
		this._lvDocuments = new System.Windows.Forms.ListView();
		this._colTitle = new System.Windows.Forms.ColumnHeader();
		this._colExtension = new System.Windows.Forms.ColumnHeader();
		this._colDate = new System.Windows.Forms.ColumnHeader();
		this._btSelect = new Controls.Controls.Button_5491();
		this._txtKeyFile = new Controls.Controls.TextBox_MB();
		//this._btSearchFile = new System.Windows.Forms.Button();
		this._btSearchFile = new Controls.Controls.Button_5491();
		this._btCancel = new Controls.Controls.Button_5491();
		this.lbStatus = new Controls.Controls.LabelMB();
		this.panel1 = new System.Windows.Forms.Panel();
		this.panel1.SuspendLayout();
		base.SuspendLayout();
		this._lvDocuments.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._lvDocuments.Columns.AddRange(new System.Windows.Forms.ColumnHeader[3] { this._colTitle, this._colExtension, this._colDate });
		this._lvDocuments.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f);
		this._lvDocuments.FullRowSelect = true;
		this._lvDocuments.HideSelection = false;
		this._lvDocuments.Location = new System.Drawing.Point(8, 38);
		this._lvDocuments.Margin = new System.Windows.Forms.Padding(4);
		this._lvDocuments.Name = "_lvDocuments";
		this._lvDocuments.Size = new System.Drawing.Size(753, 440);
		this._lvDocuments.TabIndex = 1;
		this._lvDocuments.UseCompatibleStateImageBehavior = false;
		this._lvDocuments.BackColor = Color.FromArgb(243, 249, 255);
		this._lvDocuments.View = System.Windows.Forms.View.Details;
		this._lvDocuments.DoubleClick += new System.EventHandler(_lvDocuments_DoubleClick);
		this._colTitle.Text = "Tên file";
		this._colTitle.Width = 518;
		this._colExtension.Text = "Loại file";
		this._colExtension.Width = 68;
		this._colDate.Text = "Ngày cập nhật";
		this._colDate.Width = 122;
		this._btSelect.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btSelect.ButtonType = global::Controls.Controls.ButtonType.Done;
		this._btSelect.DialogResult = System.Windows.Forms.DialogResult.OK;
		this._btSelect.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f);
		this._btSelect.Text = "Chọn";
		this._btSelect.Location = new System.Drawing.Point(574, 487);
		this._btSelect.Margin = new System.Windows.Forms.Padding(5);
		this._btSelect.Name = "_btSelect";
		this._btSelect.Size = new System.Drawing.Size(85, 32);
		this._btSelect.TabIndex = 2;
		//this._btSelect.UseVisualStyleBackColor = true;
		this._btSelect.Click += new System.EventHandler(_btSelect_Click);
		this._txtKeyFile.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._txtKeyFile.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtKeyFile.Label = null;
		this._txtKeyFile.Location = new System.Drawing.Point(8, 5);
		this._txtKeyFile.Margin = new System.Windows.Forms.Padding(4);
		this._txtKeyFile.Name = "_txtKeyFile";
		this._txtKeyFile.Size = new System.Drawing.Size(681, 26);
		this._txtKeyFile.TabIndex = 3;
		this._txtKeyFile.KeyDown += new System.Windows.Forms.KeyEventHandler(_txtKey_KeyDown);
		this._btSearchFile.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this._btSearchFile.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f);
		this._btSearchFile.ButtonType = ButtonType.Search;
		this._btSearchFile.Location = new System.Drawing.Point(697, 4);
		this._btSearchFile.Margin = new System.Windows.Forms.Padding(4);
		this._btSearchFile.Name = "_btSearchFile";
		this._btSearchFile.Size = new System.Drawing.Size(65, 28);
		this._btSearchFile.TabIndex = 4;
		this._btSearchFile.Text = "Tìm";
		//this._btSearchFile.UseVisualStyleBackColor = true;
		this._btSearchFile.Click += new System.EventHandler(_btSearch_Click);
		this._btCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btCancel.ButtonType = global::Controls.Controls.ButtonType.Close;
		this._btCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this._btCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f);
		this._btCancel.Text = "Đóng";
		this._btCancel.Location = new System.Drawing.Point(669, 487);
		this._btCancel.Margin = new System.Windows.Forms.Padding(5);
		this._btCancel.Name = "_btCancel";
		this._btCancel.Size = new System.Drawing.Size(85, 32);
		this._btCancel.TabIndex = 2;
		this._btCancel.Click += new System.EventHandler(_btCancel_Click);
		this.lbStatus.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.lbStatus.AutoSize = true;
		this.lbStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lbStatus.ForeColor = System.Drawing.Color.Red;
		this.lbStatus.Location = new System.Drawing.Point(5, 497);
		this.lbStatus.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.lbStatus.Name = "lbStatus";
		this.lbStatus.Size = new System.Drawing.Size(256, 16);
		this.lbStatus.TabIndex = 5;
		this.lbStatus.Text = "Bấm \"Chọn\" hoặc click đúp vào file để mở";
		this.panel1.Controls.Add(this._btSearchFile);
		this.panel1.Controls.Add(this.lbStatus);
		this.panel1.Controls.Add(this._txtKeyFile);
		this.panel1.Controls.Add(this._btCancel);
		this.panel1.Controls.Add(this._btSelect);
		this.panel1.Controls.Add(this._lvDocuments);
		this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		this.panel1.Location = new System.Drawing.Point(0, 0);
		this.panel1.Margin = new System.Windows.Forms.Padding(4);
		this.panel1.Name = "panel1";
		this.panel1.Size = new System.Drawing.Size(766, 530);
		this.panel1.TabIndex = 6;
		base.AllowShowTitle = false;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
		base.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
		base.CancelButton = this._btCancel;
		base.ClientSize = new System.Drawing.Size(766, 530);
		base.Controls.Add(this.panel1);
		this.DoubleBuffered = true;
		this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.Margin = new System.Windows.Forms.Padding(4);
		base.Name = "F_File_Profile";
		this.Text = "Thư mục hồ sơ";
		base.Load += new System.EventHandler(f_file_manager_Load);
		base.Shown += new System.EventHandler(f_file_manager_Shown);
		base.SizeChanged += new System.EventHandler(F_File_Profile_SizeChanged);
		this.panel1.ResumeLayout(false);
		this.panel1.PerformLayout();
		base.ResumeLayout(false);
	}
}
