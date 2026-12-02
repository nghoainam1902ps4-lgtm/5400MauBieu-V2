using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.IO;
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
using Models.Interfaces.Core;
using Models.Interfaces.FileManager;
using Models.Models.Core;
using Models.Models.FileManager;
using Models.ResourceFiles.FileManager;
using Models.ResourceFiles.Messages;
using Models.ResourceFiles.Profile;
using Sunny.UI;
using Sunny.UI.Win32;

namespace GD.QLTep;

public class GD_QLTep_Manager : BaseForm, IDocViewer
{
	private class UploadInfoModel
	{
		public bool Success { get; set; }

		public string[] Errors { get; set; }
	}

	private string _folderName;

	private TreeNode _rootNode;

	private TreeNode _initFolderNode;

	private bool _IsSelectFileMode;

	private bool _IsSelectFoldelMode;

	private IFileManagerBusiness _fileManagerBusiness;

	private IFileManagerService _fileManagerFolder;

	private IDocumentStore _documentStore;

	private TreeNode _oldFolderSelectedNode;

	private GD_QLTep_Document_Edit documentUpdate;

	private IContainer components;

	private ListView _lvDocuments;

	private Button_5491 _btSelect;

	private TextBox_MB _txtKeyFile;

	private Button_5491 _btSearchFile;

	private Button_5491 _btCancel;

	private UITreeView _tvFolders;

	private ColumnHeader _colTitle;

	private ColumnHeader _colDate;

	private TextBox_MB txtKeyFolder;

	private Button_5491 btnSearchFolder;

	private ColumnHeader _colExtension;

	//private ContextMenuStrip ctmnFolder;
	private UIContextMenuStrip ctmnFolder;

	private ToolStripMenuItem menuItemAddFolder;
   

    private ToolStripSeparator toolStripSeparator1;

	private ToolStripMenuItem menuItemDeleteFolder;

	private ToolStripMenuItem menuItemEditFolder;

	private ToolStripMenuItem menuItemShowUsingButtonFolder;

	private UIContextMenuStrip ctmnMain;

	private ToolStripMenuItem menuItemUploadFile;

	private ToolStripSeparator toolStripSeparator2;

	private ToolStripMenuItem menuItemEditFile;

	private ToolStripMenuItem menuItemDeleteFile;

	private ToolStripMenuItem menuItemRename;

	private ToolStripMenuItem menuItemMoveFile;

	private ToolStripMenuItem menuItemShowUsingButton;

	private LabelMB _label1;

	private ToolStripMenuItem menuItemDownloadFile;

	private ToolStripMenuItem menuItemChangeFile;

	private SplitContainer splitContainer1;

	public Guid? OnlyFolderId { get; set; }

	public bool IsSelectFileMode
	{
		get
		{
			return _IsSelectFileMode;
		}
		set
		{
			if (!_IsSelectFoldelMode)
			{
				_btSelect.Visible = value;
			}
			base.MdiParent = null;
			_IsSelectFileMode = value;
		}
	}

	public bool IsSelectFoldelMode
	{
		get
		{
			return _IsSelectFoldelMode;
		}
		set
		{
			if (!_IsSelectFileMode)
			{
				_btSelect.Visible = value;
			}
			base.MdiParent = null;
			_IsSelectFoldelMode = value;
		}
	}

	public Guid? SelectedFolderId { get; set; }

	public string SelectedFolderName { get; set; }

	public Guid SelectedId { get; set; }

	public string SelectedFileId { get; set; }

	public string SelectedName { get; set; }

	public string Filename { get; set; }

	public bool IsRootConnect { get; set; }

	public GD_QLTep_Manager(IFileManagerBusiness fileManagerBusiness, IFileManagerService fileManagerFolder, IDocumentStore documentStore)
	{
		InitializeComponent();
		_btSelect.Visible = false;
		_rootNode = _tvFolders.Nodes["_nodeRoot"];
		_rootNode.Tag = Guid.Empty;
		_fileManagerBusiness = fileManagerBusiness;
		_fileManagerFolder = fileManagerFolder;
		_documentStore = documentStore;
	}

	public new void Show()
	{
		menuItemShowUsingButton.Enabled = IsRootConnect;
		base.Show();
	}

	public DialogResult ShowDialog(string folderName)
	{
		if (folderName != SelectedName)
		{
			_folderName = folderName.ToLower();
		}
		return ShowDialog();
	}

	public void Show(string folderName)
	{
		IsSelectFileMode = true;
		_btSelect.Visible = true;
		base.MdiParent = null;
		if (folderName != SelectedName)
		{
			_folderName = folderName;
		}
		Show();
	}

	private void f_file_manager_Load(object sender, EventArgs e)
	{
		LoadFolder();
		if (IsSelectFoldelMode)
		{
			_lvDocuments.Enabled = false;
		}
	}

	private void f_file_manager_Shown(object sender, EventArgs e)
	{
		SelectNode();
	}

	private void _tvFolders_AfterSelect(object sender, TreeViewEventArgs e)
	{
		if (_tvFolders.SelectedNode != null)
		{
			if (_oldFolderSelectedNode != null)
			{
				_oldFolderSelectedNode.ForeColor = SystemColors.WindowText;
			}
			_tvFolders.SelectedNode.ForeColor = Color.Blue;
			_oldFolderSelectedNode = _tvFolders.SelectedNode;
		}
		SelectNode();
		_tvFolders.Refresh();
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

	private void btnSearchFolder_Click(object sender, EventArgs e)
	{
		if (txtKeyFolder.Text.Length == 0)
		{
			LoadFolder();
		}
		else
		{
			SeachFolder();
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
		if (IsSelectFileMode)
		{
			SelectFile();
		}
	}

	private void _tvDocumentFolder(object sender, EventArgs e)
	{
		if (IsSelectFoldelMode)
		{
			SelectFolder();
		}
	}

	private void _btSelect_Click(object sender, EventArgs e)
	{
		if (IsSelectFileMode)
		{
			SelectFile();
		}
		else if (IsSelectFoldelMode)
		{
			SelectFolder();
		}
	}

	private void _btCancel_Click(object sender, EventArgs e)
	{
		base.DialogResult = DialogResult.Cancel;
		Close();
	}

	private TreeNode AddTreeNode(FolderModel item)
	{
		TreeNode treeNode = new TreeNode();
		if (item != null)
		{
			treeNode.Tag = item.Id;
			treeNode.Text = item.Title;
			if (item.Title.ToLower() == _folderName || item.Id == SelectedFolderId)
			{
				_initFolderNode = treeNode;
			}
			if (item.Folders != null && item.Folders.Count > 0)
			{
				foreach (FolderModel folder in item.Folders)
				{
					TreeNode node = AddTreeNode(folder);
					treeNode.Nodes.Add(node);
				}
			}
		}
		return treeNode;
	}

	private void SelectNode()
	{
		_lvDocuments.Items.Clear();
		_ = _rootNode.Text;
		if (_tvFolders.SelectedNode == null)
		{
			return;
		}
		_ = _tvFolders.SelectedNode.Text;
		SelectedFolderId = (Guid?)_tvFolders.SelectedNode.Tag;
		if (_tvFolders.SelectedNode.Tag == null || !SelectedFolderId.HasValue || !(SelectedFolderId.Value != Guid.Empty))
		{
			return;
		}
		FileCollectionInfoModel fileByFolderId = _fileManagerBusiness.GetFileByFolderId(FormCore.User, SelectedFolderId.Value);
		if (fileByFolderId == null)
		{
			return;
		}
		_ = fileByFolderId.Count;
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

	private void SeachFolder()
	{
		int num = 3;
		if (txtKeyFolder.Text.Length < num)
		{
			//ShowMessage(FileManagerRes.KeySearchLengthInvalid, num);
            this.ShowWarningDialog(Res_Warning.ConfirmTitle, string.Format(FileManagerRes.KeySearchLengthInvalid, num), UIStyle.Orange, true, 3000);
            return;
		}
		_rootNode.Nodes.Clear();
		_lvDocuments.Items.Clear();
		foreach (FolderModel item in _fileManagerBusiness.SearchFolder(FormCore.User, txtKeyFolder.Text))
		{
			TreeNode node = AddTreeNode(item);
			_rootNode.Nodes.Add(node);
		}
		_rootNode.ExpandAll();
		if (_initFolderNode != null)
		{
			_tvFolders.SelectedNode = _initFolderNode;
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
		Guid? folderId = null;
		_lvDocuments.Items.Clear();
		_ = _rootNode.Text;
		if (_tvFolders.SelectedNode != null)
		{
			_ = _tvFolders.SelectedNode.Text;
			folderId = _tvFolders.SelectedNode.Tag as Guid?;
		}
		foreach (FileInfoModel file in _fileManagerBusiness.SearchFiles(FormCore.User, folderId, _txtKeyFile.Text).Files)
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
			if (_lvDocuments.SelectedItems[0].Tag is FileInfoModel { Id: var id } fileInfoModel && id != Guid.Empty)
			{
				SelectedName = fileInfoModel.Title;
				SelectedId = fileInfoModel.Id.Value;
				SelectedFileId = fileInfoModel.FileId;
				base.DialogResult = DialogResult.OK;
				Close();
			}
			else
			{
                this.ShowErrorDialog(Res_Warning.ErrorTitle, FileManagerRes.NoFileSelected, UIStyle.Red, true, 10000);
            }
		}
		else
		{
            this.ShowErrorDialog(Res_Warning.ErrorTitle, FileManagerRes.NoFileSelected, UIStyle.Red, true, 10000);
        }
	}

	private void SelectFolder()
	{
		if (_tvFolders.SelectedNode != null)
		{
			SelectedFolderName = _tvFolders.SelectedNode.Text;
			SelectedFolderId = _tvFolders.SelectedNode.Tag as Guid?;
			base.DialogResult = DialogResult.OK;
			Close();
		}
		else
		{
            this.ShowErrorDialog(Res_Warning.ErrorTitle, FileManagerRes.NoFolderSelected, UIStyle.Red, true, 10000);
        }
	}

	private void LoadFolder()
	{
		_rootNode.Nodes.Clear();
		foreach (FolderModel folder in _fileManagerBusiness.GetFolders(FormCore.User))
		{
			if (!OnlyFolderId.HasValue || !(folder.Id != OnlyFolderId.Value))
			{
				TreeNode node = AddTreeNode(folder);
				_rootNode.Nodes.Add(node);
			}
		}
		_rootNode.ExpandAll();
		if (_initFolderNode != null)
		{
			_tvFolders.SelectedNode = _initFolderNode;
		}
	}

	private Guid? GetSelectedFolder()
	{
		if (_tvFolders.SelectedNode == null)
		{
			return null;
		}
		return _tvFolders.SelectedNode.Tag as Guid?;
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
            this.ShowErrorDialog(Res_Warning.ErrorTitle, ProfileRes.DocumentNotFound, UIStyle.Red, true, 10000);
        }
	}

	private void _tvFolders_MouseDown(object sender, MouseEventArgs e)
	{
		if (e.Button == MouseButtons.Right && !IsSelectFileMode && !IsSelectFoldelMode)
		{
			_tvFolders.SelectedNode = _tvFolders.GetNodeAt(e.X, e.Y);
			if (_tvFolders.SelectedNode == null || _tvFolders.SelectedNode.Tag == null)
			{
				menuItemDeleteFolder.Enabled = false;
				menuItemEditFolder.Enabled = false;
				menuItemShowUsingButtonFolder.Enabled = false;
			}
			else
			{
				menuItemDeleteFolder.Enabled = true;
				menuItemEditFolder.Enabled = true;
				menuItemShowUsingButtonFolder.Enabled = true;
			}
			ctmnFolder.Show(Cursor.Position);
		}
	}

	private void _lvDocuments_MouseDown(object sender, MouseEventArgs e)
	{
		if (e.Button == MouseButtons.Right && !IsSelectFileMode && !IsSelectFoldelMode)
		{
			if (_lvDocuments.GetItemAt(e.X, e.Y) == null)
			{
				menuItemEditFile.Enabled = false;
				menuItemDeleteFile.Enabled = false;
				menuItemRename.Enabled = false;
				menuItemMoveFile.Enabled = false;
				menuItemShowUsingButton.Enabled = false;
			}
			else
			{
				menuItemEditFile.Enabled = true;
				menuItemDeleteFile.Enabled = true;
				menuItemRename.Enabled = true;
				menuItemMoveFile.Enabled = true;
				menuItemShowUsingButton.Enabled = true;
			}
			ctmnMain.Show(Cursor.Position);
		}
	}

	private void menuItemAddFolder_Click(object sender, EventArgs e)
	{
		GD_QLTep_ThuMuc_Add f_File_Folder_Add = MauBieuIoc.Kernel.Get<GD_QLTep_ThuMuc_Add>(new IParameter[0]);
		f_File_Folder_Add.UpdateSuccessHandler = delegate
		{
			LoadFolder();
		};
		f_File_Folder_Add.Show();
	}

	private void menuItemDeleteFolder_Click(object sender, EventArgs e)
	{
		if (_tvFolders.SelectedNode == null)
		{
			return;
		}
		if (_tvFolders.SelectedNode.Tag == null)
		{
			ShowMessage(FileManagerRes.DeleteFolderNotFound);
			return;
		}
		Guid id = (Guid)_tvFolders.SelectedNode.Tag;
		if (_tvFolders.SelectedNode.Text == "Dự Án" || _tvFolders.SelectedNode.Text == "Hướng Dẫn")
		{
			ShowMessage(FileManagerRes.DeleteFolder);
			return;
		}
		foreach (ListViewItem item in _lvDocuments.Items)
		{
			if (!(item.Tag is FileInfoModel fileInfoModel))
			{
				continue;
			}
			List<FileButtonInUseViewModel> buttonInUses = _fileManagerFolder.GetButtonInUses(FormCore.User, fileInfoModel.FileId, 1);
			if (buttonInUses.Count > 0)
			{
				string empty = string.Empty;
				ShowError(string.Concat(str2: (buttonInUses.Count <= 10) ? string.Join("\r\n", buttonInUses.Select((FileButtonInUseViewModel q) => q.ButtonName)) : (string.Join("\r\n", (from q in buttonInUses.Take(10)
					select q.ButtonName).ToList()) + "\r\n..."), str0: fileInfoModel.Title, str1: "\r\nđang được liên kết với các hồ sơ:\r\n"));
				return;
			}
		}
		List<FileButtonInUseViewModel> buttonInUses2 = _fileManagerFolder.GetButtonInUses(FormCore.User, id.ToString(), 2);
		if (buttonInUses2.Count > 0)
		{
			string empty2 = string.Empty;
			empty2 = ((buttonInUses2.Count <= 10) ? string.Join("\r\n", buttonInUses2.Select((FileButtonInUseViewModel q) => q.ButtonName)) : (string.Join("\r\n", (from q in buttonInUses2.Take(10)
				select q.ButtonName).ToList()) + "\r\n..."));
			//ShowError();
            this.ShowErrorDialog(Res_Warning.ErrorTitle, "Thư mục đang được liên kết với các hồ sơ:\r\n" + empty2, UIStyle.Red, true, 10000);
        }
		//else if (ShowDeleteConfirm(_tvFolders.SelectedNode.Text) == DialogResult.Yes)
		else if (this.ShowAskDialog(Res_Warning.ConfirmTitle, string.Format(Res_Warning.DeleteMessageTheField, _tvFolders.SelectedNode.Text), UIStyle.Orange, false))
		{
			ResponseModel responseModel = _fileManagerFolder.DeleteFolder(FormCore.User, id);
			if (responseModel.Status == Status.Success)
			{
				SelectNode();
				this.ShowSuccessTip(Res_Messages.DeleteSuccess);
				LoadFolder();
			}
			else
			{
                this.ShowErrorDialog(Res_Warning.ErrorTitle, responseModel.Message, UIStyle.Red, true, 10000);
            }
		}
	}

	private void menuItemEditFolder_Click(object sender, EventArgs e)
	{
		if (_tvFolders.SelectedNode != null)
		{
			if (_tvFolders.SelectedNode.Tag == null)
			{
				//ShowMessage(FileManagerRes.EditFolderNotFound);
				this.ShowWarningTip(FileManagerRes.EditFolderNotFound);
				return;
			}
			Guid id = (Guid)_tvFolders.SelectedNode.Tag;
			GD_QLTep_ThuMuc_Update f_File_Folder_Update = MauBieuIoc.Kernel.Get<GD_QLTep_ThuMuc_Update>(new IParameter[0]);
			f_File_Folder_Update.Init(id);
			f_File_Folder_Update.UpdateSuccessHandler = delegate
			{
				LoadFolder();
			};
			f_File_Folder_Update.Show();
		}
		else
		{
			//ShowMessage(Res_Messages.NoDataSelected);
            this.ShowWarningTip(Res_Messages.NoDataSelected);
        }
	}

	private void menuItemShowUsingButtonFolder_Click(object sender, EventArgs e)
	{
		if (_tvFolders.SelectedNode != null)
		{
			if (_tvFolders.SelectedNode.Tag == null)
			{
				//ShowMessage(FileManagerRes.EditFolderNotFound);
                this.ShowWarningTip(FileManagerRes.EditFolderNotFound);
                return;
			}
			Guid guid = (Guid)_tvFolders.SelectedNode.Tag;
			GD_QLTep_Hoso_Details f_File_Button_Details = MauBieuIoc.Kernel.Get<GD_QLTep_Hoso_Details>(new IParameter[0]);
			f_File_Button_Details.Init(guid.ToString(), 2);
			f_File_Button_Details.ShowDialog();
		}
		else
		{
			//ShowMessage(Res_Messages.NoDataSelected);
            this.ShowWarningTip(Res_Messages.NoDataSelected);
        }
	}

	private void menuItemUploadFile_Click(object sender, EventArgs e)
	{
		Guid? folderId = GetSelectedFolder();
		if (folderId.HasValue)
		{
			OpenFileDialog fileOpen = new OpenFileDialog
			{
				Multiselect = true,
				RestoreDirectory = true
			};
			if (fileOpen.ShowDialog() != DialogResult.OK)
			{
				return;
			}
			ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(this);
			loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
			{
				string[] errors;
				int num = _fileManagerBusiness.Upload(FormCore.User, folderId.Value, fileOpen.FileNames, out errors);
				eLoading.Result = new UploadInfoModel
				{
					Success = (num > 0),
					Errors = errors
				};
			};
			loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
			{
				UploadInfoModel uploadInfoModel = eLoading.Result as UploadInfoModel;
				if (uploadInfoModel.Success)
				{
					SelectNode();
				}
				if (uploadInfoModel.Errors.Length != 0)
				{
					ShowMessage(string.Join("\n", uploadInfoModel.Errors));
				}
			};
			loading.RunWorkerAsync();
		}
		else
		{
			//ShowMessage();
            this.ShowErrorDialog(Res_Warning.ErrorTitle, FileManagerRes.NoFolderSelected, UIStyle.Red, true, 10000);
        }
	}

	private void menuItemEditFile_Click(object sender, EventArgs e)
	{
		if (_lvDocuments.SelectedItems != null)
		{
			if (_lvDocuments.SelectedItems.Count == 0)
			{
                this.ShowErrorDialog(Res_Warning.ErrorTitle, Res_Messages.NoDataSelected, UIStyle.Red, true, 10000);
            }
			else if (_lvDocuments.SelectedItems[0].Tag is FileInfoModel fileInfoModel)
			{
				// Giữ tham chiếu item: form sửa không modal, khi đóng lựa chọn có thể đã đổi/rỗng.
				ListViewItem editedItem = _lvDocuments.SelectedItems[0];
				documentUpdate = MauBieuIoc.Kernel.Get<GD_QLTep_Document_Edit>(new IParameter[0]);
				documentUpdate.Init(new FileDocumentEdit
				{
					Id = fileInfoModel.Id,
					FileId = fileInfoModel.FileId,
					FileName = fileInfoModel.Title
				});
				documentUpdate.ClosedFunc = delegate
				{
					documentUpdate = null;
					if (_lvDocuments.IsDisposed || editedItem.ListView != _lvDocuments)
					{
						return;
					}
					_lvDocuments.Focus();
					editedItem.Focused = true;
					editedItem.Selected = true;
					editedItem.EnsureVisible();
				};
				documentUpdate.Show();
			}
			else
			{
                this.ShowErrorDialog(Res_Warning.ErrorTitle, Res_ValidationMessage.NotFoundData, UIStyle.Red, true, 10000);
            }
		}
		else
		{
            this.ShowErrorDialog(Res_Warning.ErrorTitle, Res_Messages.NoDataSelected, UIStyle.Red, true, 10000);
        }
	}

	private void menuItemDeleteFile_Click(object sender, EventArgs e)
	{
		List<Guid> list = new List<Guid>();
		List<string> list2 = new List<string>();
		foreach (ListViewItem selectedItem in _lvDocuments.SelectedItems)
		{
			if (!(selectedItem.Tag is FileInfoModel fileInfoModel))
			{
				continue;
			}
			List<FileButtonInUseViewModel> buttonInUses = _fileManagerFolder.GetButtonInUses(FormCore.User, fileInfoModel.FileId, 1);
			if (buttonInUses.Count > 0)
			{
				list2.AddRange(buttonInUses.Select((FileButtonInUseViewModel q) => q.FolderName).ToList());
			}
			if (fileInfoModel != null)
			{
				list.Add(fileInfoModel.Id.Value);
			}
		}
		if (list.Count == 0)
		{
			//ShowMessage();
            this.ShowErrorDialog(Res_Warning.ErrorTitle, Res_Messages.NoDataSelected, UIStyle.Red, true, 10000);
            return;
		}
		DialogResult dialogResult = DialogResult.None;
		if (list2.Count > 0)
		{
			list2 = list2.Distinct().ToList();
			string empty = string.Empty;
			empty = ((list2.Count <= 5) ? string.Join("\r\n", list2) : (string.Join("\r\n", list2.Take(5).ToList()) + $"\r\n....\r\n(Tổng {list2.Count} form hồ sơ)"));
			dialogResult = ShowConfirm("Các form hồ sơ đang sử dụng file mẫu này:\r\n" + empty + "\r\nXóa file này sẽ xóa luôn cả mẫu biểu ở các form hồ sơ đó, bạn có chắc chắn muốn thực hiện?");
		}
		else
		{
			dialogResult = ShowDeleteConfirm(list.Count);
		}
		if (dialogResult == DialogResult.Yes)
		{
			if (_fileManagerBusiness.Delete(FormCore.User, list, out var errors) > 0)
			{
				SelectNode();
			}
			if (errors.Length != 0)
			{
                this.ShowErrorDialog(Res_Warning.ErrorTitle, string.Join("\n", errors), UIStyle.Red, true, 10000);
            }
		}
	}

	private void menuItemRename_Click(object sender, EventArgs e)
	{
		if (_lvDocuments.SelectedItems != null)
		{
			if (_lvDocuments.SelectedItems.Count == 0)
			{
                this.ShowErrorDialog(Res_Warning.ErrorTitle, Res_Messages.NoDataSelected, UIStyle.Red, true, 10000);
                return;
			}
			FileInfoModel fileInfo = _lvDocuments.SelectedItems[0].Tag as FileInfoModel;
			if (fileInfo != null)
			{
				GD_QLTep_ChangeName f_File_ChangeName = MauBieuIoc.Kernel.Get<GD_QLTep_ChangeName>(new IParameter[0]);
				f_File_ChangeName.Init(fileInfo);
				f_File_ChangeName.SavedAction = delegate(string txt)
				{
					fileInfo.Title = txt;
				};
				f_File_ChangeName.ShowDialog();
				_lvDocuments.Items[_lvDocuments.SelectedItems[0].Index].Text = Path.GetFileNameWithoutExtension(fileInfo.Title);
				_lvDocuments.Focus();
				_lvDocuments.Items[_lvDocuments.SelectedItems[0].Index].Focused = true;
				_lvDocuments.Items[_lvDocuments.SelectedItems[0].Index].Selected = true;
				_lvDocuments.Items[_lvDocuments.SelectedItems[0].Index].EnsureVisible();
			}
			else
			{
                this.ShowErrorDialog(Res_Warning.ErrorTitle, Res_ValidationMessage.NotFoundData, UIStyle.Red, true, 10000);
            }
		}
		else
		{
            this.ShowErrorDialog(Res_Warning.ErrorTitle, Res_Messages.NoDataSelected, UIStyle.Red, true, 10000);
        }
	}

	private void menuItemMoveFile_Click(object sender, EventArgs e)
	{
		if (_lvDocuments.SelectedItems != null)
		{
			if (_lvDocuments.SelectedItems.Count == 0)
			{
                this.ShowErrorDialog(Res_Warning.ErrorTitle, Res_Messages.NoDataSelected, UIStyle.Red, true, 10000);
                return;
			}
			Guid? selectedFolder = GetSelectedFolder();
			if (selectedFolder.HasValue)
			{
				List<ChangeFileFolderModel> list = new List<ChangeFileFolderModel>();
				for (int i = 0; i < _lvDocuments.SelectedItems.Count; i++)
				{
					FileInfoModel fileInfoModel = _lvDocuments.SelectedItems[i].Tag as FileInfoModel;
					ChangeFileFolderModel item = new ChangeFileFolderModel
					{
						FileId = fileInfoModel.Id.Value,
						FileTitle = fileInfoModel.Title,
						OldFolderId = selectedFolder.Value
					};
					list.Add(item);
				}
				if (list.Count == 0)
				{
                    this.ShowErrorDialog(Res_Warning.ErrorTitle, Res_ValidationMessage.NotFoundData, UIStyle.Red, true, 10000);
                    return;
				}
				bool changed = false;
				GD_QLTep_DiChuyenFile f_File_ChangeFolder = MauBieuIoc.Kernel.Get<GD_QLTep_DiChuyenFile>(new IParameter[0]);
				f_File_ChangeFolder.Init(list);
				f_File_ChangeFolder.SavedAction = delegate
				{
					changed = true;
					SelectNode();
				};
				f_File_ChangeFolder.ShowDialog();
				if (changed)
				{
					_lvDocuments.Focus();
					_lvDocuments.Items[0].Focused = true;
					_lvDocuments.Items[0].Selected = true;
					_lvDocuments.Items[0].EnsureVisible();
				}
			}
			else
			{
                this.ShowErrorDialog(Res_Warning.ErrorTitle, Res_ValidationMessage.NotFoundData, UIStyle.Red, true, 10000);
            }
		}
		else
		{
			this.ShowErrorDialog(Res_Warning.ErrorTitle, Res_Messages.NoDataSelected, UIStyle.Red, true, 10000);
		}
	}

	private void menuItemShowUsingButton_Click(object sender, EventArgs e)
	{
		if (_lvDocuments.SelectedItems != null && _lvDocuments.SelectedItems.Count > 0)
		{
			if (_lvDocuments.SelectedItems[0].Tag is FileInfoModel fileInfoModel)
			{
				GD_QLTep_Hoso_Details f_File_Button_Details = MauBieuIoc.Kernel.Get<GD_QLTep_Hoso_Details>(new IParameter[0]);
				f_File_Button_Details.Init(fileInfoModel.FileId, 1);
				f_File_Button_Details.ShowDialog();
			}
			else
			{
				this.ShowErrorDialog(Res_Warning.ErrorTitle, Res_ValidationMessage.NotFoundData, UIStyle.Red, true, 10000);
			}
		}
		else
		{
			this.ShowErrorDialog(Res_Warning.ErrorTitle, Res_Messages.NoDataSelected, UIStyle.Red, true, 10000);
		}
	}

	private void menuItemDownloadFile_Click(object sender, EventArgs e)
	{
		if (_lvDocuments.SelectedItems != null)
		{
			if (_lvDocuments.SelectedItems.Count == 0)
			{
				this.ShowErrorDialog(Res_Warning.ErrorTitle, Res_Messages.NoDataSelected, UIStyle.Red, true, 10000);
				return;
			}
			if (_lvDocuments.SelectedItems.Count == 1)
			{
				FileInfoModel fileInfo = _lvDocuments.SelectedItems[0].Tag as FileInfoModel;
				if (fileInfo != null)
				{
					SaveFileDialog saveFileDialog = new SaveFileDialog();
					saveFileDialog.Filter = "|*" + Path.GetExtension(fileInfo.Title);
					saveFileDialog.FileName = fileInfo.Title;
					saveFileDialog.FileOk += delegate
					{
						_documentStore.Download(FolderName.Customize, Guid.Parse(fileInfo.FileId), saveFileDialog.FileName, out var errorMessage);
						if (errorMessage.IsNotNullAndWhiteSpace())
						{
                            this.ShowErrorDialog(Res_Warning.ErrorTitle, errorMessage, UIStyle.Red, true, 10000);
                        }
					};
					saveFileDialog.ShowDialog();
				}
				else
				{
					this.ShowErrorDialog(Res_Warning.ErrorTitle, Res_ValidationMessage.NotFoundData, UIStyle.Red, true, 10000);
				}
				return;
			}
			int num = 0;
			FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
			folderBrowserDialog.RootFolder = Environment.SpecialFolder.MyComputer;
			if (folderBrowserDialog.ShowDialog() != DialogResult.OK)
			{
				return;
			}
			for (int i = 0; i < _lvDocuments.SelectedItems.Count; i++)
			{
				if (_lvDocuments.SelectedItems[i].Tag is FileInfoModel fileInfoModel)
				{
					string fileName = folderBrowserDialog.SelectedPath + "\\" + fileInfoModel.Title;
					_documentStore.Download(FolderName.Customize, Guid.Parse(fileInfoModel.FileId), fileName, out var errorMessage2);
					if (errorMessage2.IsNotNullAndWhiteSpace())
					{
                        this.ShowErrorDialog(Res_Warning.ErrorTitle, errorMessage2, UIStyle.Red, true, 10000);
                    }
					else
					{
						num++;
					}
				}
			}
            this.ShowSuccessDialog("Thành công", $"Tải xuống thành công {num}/{_lvDocuments.SelectedItems.Count}", UIStyle.Green, true, 3000);
        }
		else
		{
            this.ShowErrorDialog(Res_Warning.ErrorTitle, Res_Messages.NoDataSelected, UIStyle.Red, true, 10000);
        }
	}

	private void menuItemChangeFile_Click(object sender, EventArgs e)
	{
		if (_lvDocuments.SelectedItems != null)
		{
			if (_lvDocuments.SelectedItems.Count == 0)
			{
				this.ShowErrorDialog(Res_Warning.ErrorTitle, Res_Messages.NoDataSelected, UIStyle.Red, true, 10000);

				return;
			}
			FileInfoModel fileInfo = _lvDocuments.SelectedItems[0].Tag as FileInfoModel;
			if (fileInfo != null)
			{
				OpenFileDialog fileOpen = new OpenFileDialog
				{
					Multiselect = false,
					RestoreDirectory = true
				};
				if (fileOpen.ShowDialog() != DialogResult.OK)
				{
					return;
				}
				ListViewItem replacedItem = _lvDocuments.SelectedItems[0];
				ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(this);
				loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
				{
					ResponseModel result = _fileManagerBusiness.Replace(FormCore.User, fileInfo.Id.GetValueOrDefault(), fileOpen.FileName);
					eLoading.Result = result;
				};
				loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
				{
					ResponseModel responseModel = eLoading.Result as ResponseModel;
					if (responseModel.IsSuccess)
					{
						if (replacedItem.ListView == _lvDocuments)
						{
							replacedItem.Text = Path.GetFileNameWithoutExtension(fileOpen.FileName);
							_lvDocuments.Focus();
							replacedItem.Focused = true;
							replacedItem.Selected = true;
							replacedItem.EnsureVisible();
						}
					}
					else
					{
                        this.ShowErrorDialog(Res_Warning.ErrorTitle, responseModel.Message, UIStyle.Red, true, 10000);
                    }
				};
				loading.RunWorkerAsync();
			}
			else
			{
				this.ShowErrorDialog(Res_Warning.ErrorTitle, Res_ValidationMessage.NotFoundData, UIStyle.Red, true, 10000);
			}
		}
		else
		{
			this.ShowErrorDialog(Res_Warning.ErrorTitle, Res_Messages.NoDataSelected, UIStyle.Red, true, 10000);
		}
	}

	private void F_File_Manager_Activated(object sender, EventArgs e)
	{
		if (documentUpdate != null && !documentUpdate.IsDisposed)
		{
			documentUpdate.Activate();
		}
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.QLTep.GD_QLTep_Manager));
		System.Windows.Forms.TreeNode treeNode = new System.Windows.Forms.TreeNode("Tất cả thư mục");
		//this.ctmnFolder = new System.Windows.Forms.ContextMenuStrip(this.components);
		this.ctmnFolder = new Sunny.UI.UIContextMenuStrip();
		this.menuItemAddFolder = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
		this.menuItemDeleteFolder = new System.Windows.Forms.ToolStripMenuItem();
		this.menuItemEditFolder = new System.Windows.Forms.ToolStripMenuItem();
		this.menuItemShowUsingButtonFolder = new System.Windows.Forms.ToolStripMenuItem();
		//this.ctmnMain = new System.Windows.Forms.ContextMenuStrip(this.components);
		this.ctmnMain = new Sunny.UI.UIContextMenuStrip();
        this.menuItemUploadFile = new System.Windows.Forms.ToolStripMenuItem();
		this.menuItemDownloadFile = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
		this.menuItemEditFile = new System.Windows.Forms.ToolStripMenuItem();
		this.menuItemDeleteFile = new System.Windows.Forms.ToolStripMenuItem();
		this.menuItemRename = new System.Windows.Forms.ToolStripMenuItem();
		this.menuItemChangeFile = new System.Windows.Forms.ToolStripMenuItem();
		this.menuItemMoveFile = new System.Windows.Forms.ToolStripMenuItem();
		this.menuItemShowUsingButton = new System.Windows.Forms.ToolStripMenuItem();
		this._btCancel = new Controls.Controls.Button_5491();
		this._label1 = new Controls.Controls.LabelMB();
		this.btnSearchFolder = new Controls.Controls.Button_5491();
		this.txtKeyFolder = new Controls.Controls.TextBox_MB();
		//this._tvFolders = new System.Windows.Forms.TreeView();
		this._tvFolders = new Sunny.UI.UITreeView();
		this._btSearchFile = new Controls.Controls.Button_5491();
		this._txtKeyFile = new Controls.Controls.TextBox_MB();
		this._btSelect = new Controls.Controls.Button_5491();
		this._lvDocuments = new System.Windows.Forms.ListView();
		this._colTitle = new System.Windows.Forms.ColumnHeader();
		this._colExtension = new System.Windows.Forms.ColumnHeader();
		this._colDate = new System.Windows.Forms.ColumnHeader();
		this.splitContainer1 = new System.Windows.Forms.SplitContainer();
		this.ctmnFolder.SuspendLayout();
		this.ctmnMain.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.splitContainer1).BeginInit();
		this.splitContainer1.Panel1.SuspendLayout();
		this.splitContainer1.Panel2.SuspendLayout();
		this.splitContainer1.SuspendLayout();
		base.SuspendLayout();
		this.ctmnFolder.Items.AddRange(new System.Windows.Forms.ToolStripItem[5] { this.menuItemAddFolder, this.toolStripSeparator1, this.menuItemDeleteFolder, this.menuItemEditFolder, this.menuItemShowUsingButtonFolder });
		this.ctmnFolder.Name = "ctmnFolder";
		this.ctmnFolder.Size = new System.Drawing.Size(208, 98);
		this.menuItemAddFolder.Name = "menuItemAddFolder";
		this.menuItemAddFolder.Size = new System.Drawing.Size(207, 22);
		this.menuItemAddFolder.Text = "Tạo thư mục mới";
        this.menuItemAddFolder.Image = ((System.Drawing.Bitmap)(resources.GetObject("_btfolder.Image")));
        this.menuItemAddFolder.Click += new System.EventHandler(menuItemAddFolder_Click);
		this.toolStripSeparator1.Name = "toolStripSeparator1";
		this.toolStripSeparator1.Size = new System.Drawing.Size(204, 6);
		this.menuItemDeleteFolder.Image = ((System.Drawing.Bitmap)(resources.GetObject("_btcut.Image")));
		this.menuItemDeleteFolder.ImageTransparentColor = System.Drawing.Color.Magenta;
        this.menuItemDeleteFolder.Name = "menuItemDeleteFolder";
		this.menuItemDeleteFolder.Size = new System.Drawing.Size(207, 22);
		this.menuItemDeleteFolder.Text = "Xóa thư mục";
		this.menuItemDeleteFolder.Click += new System.EventHandler(menuItemDeleteFolder_Click);
		this.menuItemEditFolder.Image = ((System.Drawing.Bitmap)(resources.GetObject("_btSearchFile.Image")));
        this.menuItemEditFolder.Name = "menuItemEditFolder";
		this.menuItemEditFolder.Size = new System.Drawing.Size(207, 22);
		this.menuItemEditFolder.Text = "Đổi tên";
		this.menuItemEditFolder.Click += new System.EventHandler(menuItemEditFolder_Click);
		this.menuItemShowUsingButtonFolder.Image = ((System.Drawing.Bitmap)(resources.GetObject("btnSearchFolder.Image")));
        this.menuItemShowUsingButtonFolder.Name = "menuItemShowUsingButtonFolder";
		this.menuItemShowUsingButtonFolder.Size = new System.Drawing.Size(207, 22);
		this.menuItemShowUsingButtonFolder.Text = "Xem mẫu biểu đang dùng";
		this.menuItemShowUsingButtonFolder.Click += new System.EventHandler(menuItemShowUsingButtonFolder_Click);
		this.ctmnMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[9] { this.menuItemUploadFile, this.menuItemDownloadFile, this.toolStripSeparator2, this.menuItemEditFile, this.menuItemDeleteFile, this.menuItemRename, this.menuItemChangeFile, this.menuItemMoveFile, this.menuItemShowUsingButton });
		this.ctmnMain.Name = "ctmnMain";
		this.ctmnMain.Size = new System.Drawing.Size(227, 186);
        this.menuItemUploadFile.Image = ((System.Drawing.Bitmap)(resources.GetObject("_upload.Image")));
        this.menuItemUploadFile.Name = "menuItemUploadFile";
		this.menuItemUploadFile.Size = new System.Drawing.Size(226, 22);
		this.menuItemUploadFile.Text = "Tải file mẫu mới lên";
		this.menuItemUploadFile.Click += new System.EventHandler(menuItemUploadFile_Click);
		this.menuItemDownloadFile.Image = ((System.Drawing.Bitmap)(resources.GetObject("_download.Image")));
        this.menuItemDownloadFile.Name = "menuItemDownloadFile";
		this.menuItemDownloadFile.Size = new System.Drawing.Size(226, 22);
		this.menuItemDownloadFile.Text = "Tải file mẫu xuống";
		this.menuItemDownloadFile.Click += new System.EventHandler(menuItemDownloadFile_Click);
		this.toolStripSeparator2.Name = "toolStripSeparator2";
		this.toolStripSeparator2.Size = new System.Drawing.Size(223, 6);
        this.menuItemEditFile.Image = ((System.Drawing.Bitmap)(resources.GetObject("_edit.Image")));
        this.menuItemEditFile.Name = "menuItemEditFile";
		this.menuItemEditFile.Size = new System.Drawing.Size(226, 22);
		this.menuItemEditFile.Text = "Sửa file";
		this.menuItemEditFile.Click += new System.EventHandler(menuItemEditFile_Click);
        this.menuItemDeleteFile.Image = ((System.Drawing.Bitmap)(resources.GetObject("_detele.Image")));
        this.menuItemDeleteFile.Name = "menuItemDeleteFile";
		this.menuItemDeleteFile.Size = new System.Drawing.Size(226, 22);
		this.menuItemDeleteFile.Text = "Xóa file";
		this.menuItemDeleteFile.Click += new System.EventHandler(menuItemDeleteFile_Click);
        this.menuItemRename.Image = ((System.Drawing.Bitmap)(resources.GetObject("_btSearchFile.Image")));
        this.menuItemRename.Name = "menuItemRename";
		this.menuItemRename.Size = new System.Drawing.Size(226, 22);
		this.menuItemRename.Text = "Đổi tên";
		this.menuItemRename.Click += new System.EventHandler(menuItemRename_Click);
        this.menuItemChangeFile.Image = ((System.Drawing.Bitmap)(resources.GetObject("_change.Image")));
        this.menuItemChangeFile.Name = "menuItemChangeFile";
		this.menuItemChangeFile.Size = new System.Drawing.Size(226, 22);
		this.menuItemChangeFile.Text = "Thay thế bằng file khác";
		this.menuItemChangeFile.Click += new System.EventHandler(menuItemChangeFile_Click);
		this.menuItemMoveFile.Image = ((System.Drawing.Bitmap)(resources.GetObject("_btfolder.Image")));
        this.menuItemMoveFile.Name = "menuItemMoveFile";
		this.menuItemMoveFile.Size = new System.Drawing.Size(226, 22);
		this.menuItemMoveFile.Text = "Di chuyển đến thư mục khác";
		this.menuItemMoveFile.Click += new System.EventHandler(menuItemMoveFile_Click);
        this.menuItemShowUsingButton.Image = ((System.Drawing.Bitmap)(resources.GetObject("btnSearchFolder.Image")));
        this.menuItemShowUsingButton.Name = "menuItemShowUsingButton";
		this.menuItemShowUsingButton.Size = new System.Drawing.Size(226, 22);
		this.menuItemShowUsingButton.Text = "Xem mẫu biểu đang dùng";
		this.menuItemShowUsingButton.Click += new System.EventHandler(menuItemShowUsingButton_Click);
		this._btCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btCancel.ButtonType = global::Controls.Controls.ButtonType.Close;
		this._btCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this._btCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btCancel.Location = new System.Drawing.Point(767, 527);
		this._btCancel.Name = "_btCancel";
		this._btCancel.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btCancel.Size = new System.Drawing.Size(85, 32);
		this._btCancel.TabIndex = 2;
		this._btCancel.Text = "Đóng";
		this._btCancel.Click += new System.EventHandler(_btCancel_Click);
		this._label1.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this._label1.AutoSize = true;
		this._label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._label1.ForeColor = System.Drawing.Color.Red;
		this._label1.Location = new System.Drawing.Point(12, 534);
		this._label1.Name = "_label1";
		this._label1.Size = new System.Drawing.Size(340, 18);
		this._label1.TabIndex = 13;
		this._label1.Text = "Phải chuột để hiện menu chức năng";
		this.btnSearchFolder.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btnSearchFolder.ButtonType = global::Controls.Controls.ButtonType.Search;
		this.btnSearchFolder.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnSearchFolder.Location = new System.Drawing.Point(191, 4);
		this.btnSearchFolder.Margin = new System.Windows.Forms.Padding(4);
		this.btnSearchFolder.Name = "btnSearchFolder";
		this.btnSearchFolder.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this.btnSearchFolder.Size = new System.Drawing.Size(35, 28);
		this.btnSearchFolder.TabIndex = 12;
		this.btnSearchFolder.Click += new System.EventHandler(btnSearchFolder_Click);
		this.txtKeyFolder.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtKeyFolder.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtKeyFolder.Label = null;
		this.txtKeyFolder.Location = new System.Drawing.Point(9, 5);
		this.txtKeyFolder.Name = "txtKeyFolder";
		this.txtKeyFolder.Size = new System.Drawing.Size(179, 26);
		this.txtKeyFolder.TabIndex = 11;
		this._tvFolders.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._tvFolders.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._tvFolders.Location = new System.Drawing.Point(9, 35);
		this._tvFolders.FillColor = Color.FromArgb(243, 249, 255);
        this._tvFolders.Name = "_tvFolders";
		treeNode.Name = "_nodeRoot";
		treeNode.Text = "Tất cả thư mục";
		this._tvFolders.Nodes.AddRange(new System.Windows.Forms.TreeNode[1] { treeNode });
		this._tvFolders.Size = new System.Drawing.Size(218, 445);
		this._tvFolders.TabIndex = 6;
		this._tvFolders.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(_tvFolders_AfterSelect);
		this._tvFolders.DoubleClick += new System.EventHandler(_tvDocumentFolder);
		this._tvFolders.MouseDown += new System.Windows.Forms.MouseEventHandler(_tvFolders_MouseDown);
		this._btSearchFile.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this._btSearchFile.ButtonType = global::Controls.Controls.ButtonType.Search;
		this._btSearchFile.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btSearchFile.Location = new System.Drawing.Point(555, 4);
		this._btSearchFile.Margin = new System.Windows.Forms.Padding(4);
		this._btSearchFile.Name = "_btSearchFile";
		this._btSearchFile.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btSearchFile.Size = new System.Drawing.Size(60, 28);
		this._btSearchFile.TabIndex = 4;
		this._btSearchFile.Text = "Tìm";
		this._btSearchFile.Click += new System.EventHandler(_btSearch_Click);
		this._txtKeyFile.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._txtKeyFile.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtKeyFile.Label = null;
		this._txtKeyFile.Location = new System.Drawing.Point(3, 5);
		this._txtKeyFile.Name = "_txtKeyFile";
		this._txtKeyFile.Size = new System.Drawing.Size(545, 26);
		this._txtKeyFile.TabIndex = 3;
		this._txtKeyFile.KeyDown += new System.Windows.Forms.KeyEventHandler(_txtKey_KeyDown);
		this._btSelect.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btSelect.ButtonType = global::Controls.Controls.ButtonType.Done;
		this._btSelect.DialogResult = System.Windows.Forms.DialogResult.OK;
		this._btSelect.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btSelect.Location = new System.Drawing.Point(675, 527);
		this._btSelect.Name = "_btSelect";
		this._btSelect.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btSelect.Size = new System.Drawing.Size(86, 32);
		this._btSelect.TabIndex = 2;
		this._btSelect.Text = "Chọn";
		this._btSelect.Click += new System.EventHandler(_btSelect_Click);
		this._lvDocuments.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._lvDocuments.Columns.AddRange(new System.Windows.Forms.ColumnHeader[3] { this._colTitle, this._colExtension, this._colDate });
		this._lvDocuments.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lvDocuments.FullRowSelect = true;
		this._lvDocuments.HideSelection = false;
		this._lvDocuments.Location = new System.Drawing.Point(3, 35);
		this._lvDocuments.Name = "_lvDocuments";
		this._lvDocuments.Size = new System.Drawing.Size(612, 445);
		this._lvDocuments.TabIndex = 1;
		this._lvDocuments.BackColor = Color.FromArgb(243, 249, 255);
		this._lvDocuments.UseCompatibleStateImageBehavior = false;
		this._lvDocuments.View = System.Windows.Forms.View.Details;
		this._lvDocuments.DoubleClick += new System.EventHandler(_lvDocuments_DoubleClick);
		this._lvDocuments.MouseDown += new System.Windows.Forms.MouseEventHandler(_lvDocuments_MouseDown);
		this._colTitle.Text = "Tên file";
		this._colTitle.Width = 400;
		this._colExtension.Text = "Loại file";
		this._colExtension.Width = 68;
		this._colDate.Text = "Ngày cập nhật";
		this._colDate.Width = 122;
		this.splitContainer1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
		this.splitContainer1.Location = new System.Drawing.Point(3, 3);
		this.splitContainer1.Name = "splitContainer1";
		this.splitContainer1.Panel1.Controls.Add(this._tvFolders);
		this.splitContainer1.Panel1.Controls.Add(this.txtKeyFolder);
		this.splitContainer1.Panel1.Controls.Add(this.btnSearchFolder);
		this.splitContainer1.Panel2.Controls.Add(this._lvDocuments);
		this.splitContainer1.Panel2.Controls.Add(this._txtKeyFile);
		this.splitContainer1.Panel2.Controls.Add(this._btSearchFile);
		this.splitContainer1.Size = new System.Drawing.Size(857, 486);
		this.splitContainer1.SplitterDistance = 230;
		this.splitContainer1.TabIndex = 14;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this._btCancel;
		base.ClientSize = new System.Drawing.Size(864, 571);
		base.Controls.Add(this.splitContainer1);
		base.Controls.Add(this._label1);
		base.Controls.Add(this._btCancel);
		base.Controls.Add(this._btSelect);
		base.Name = "F_File_Manager";
		this.Text = "Quản lý mẫu biểu chung";
		base.Activated += new System.EventHandler(F_File_Manager_Activated);
		base.Load += new System.EventHandler(f_file_manager_Load);
		base.Shown += new System.EventHandler(f_file_manager_Shown);
		this.ctmnFolder.ResumeLayout(false);
		this.ctmnMain.ResumeLayout(false);
		this.splitContainer1.Panel1.ResumeLayout(false);
		this.splitContainer1.Panel1.PerformLayout();
		this.splitContainer1.Panel2.ResumeLayout(false);
		this.splitContainer1.Panel2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.splitContainer1).EndInit();
		this.splitContainer1.ResumeLayout(false);
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
