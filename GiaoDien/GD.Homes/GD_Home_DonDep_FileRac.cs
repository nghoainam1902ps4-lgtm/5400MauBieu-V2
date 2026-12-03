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
using Models.Enums;
using Models.Helpers;
using Models.Interfaces.Core;
using Models.Interfaces.FileManager;
using Models.Models.Core;
using Models.Models.FileManager;
using Models.Models.Main;
using Models.ResourceFiles.FileManager;
using Sunny.UI;

namespace GD.Homes;

public class GD_Home_DonDep_FileRac : BaseForm
{
	private IFileManagerService _fileManagerService;

	private string CurrentDir;

	private List<CleanFileModel> CurrentData = new List<CleanFileModel>();

	private IContainer components;

    //private DataGridView gridMain;
    private UIDataGridView gridMain;

    private Button_5491 btnClose;

	private Button_5491 btnStart;

	private Btn_Switch cbSelectAll;

	private Button_5491 btnRefresh;

	private Label label1;

	private LabelMB lbStatus;

	public GD_Home_DonDep_FileRac(IFileManagerService fileManagerService)
	{
		InitializeComponent();
		_fileManagerService = fileManagerService;
		CurrentDir = Directory.GetCurrentDirectory() + "\\";
	}

	private void btnRefresh_Click(object sender, EventArgs e)
	{
		if (sender != null)
		{
			lbStatus.Text = "";
		}
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(this);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			List<CleanFileModel> list = new List<CleanFileModel>();
			list.AddRange(CleanRootFiles());
			list.AddRange(CleanRootFolder());
			list.AddRange(Clean_Backup());
			list.AddRange(Clean_Data());
			list.AddRange(Clean_Docs());
			list.AddRange(Clean_Imports());
			list.AddRange(Clean_Log());
			list.AddRange(Clean_Temp());
			list.AddRange(Clean_Updates());
			// ===== BEGIN ADDED: include ThuVien folder cleanup =====
			list.AddRange(Clean_ThuVien());
			// ===== END ADDED: include ThuVien folder cleanup =====
			List<FileInfoModel> list2 = _fileManagerService.CheckingFile();
			if (list2.Count > 0)
			{
				foreach (FileInfoModel item2 in list2)
				{
					CleanFileModel item = new CleanFileModel
					{
						FileName = item2.FileId,
						FullPath = CurrentDir + "MauHoSo",
						ObjectType = CleanType.SystemFile
					};
					list.Add(item);
				}
			}
			eLoading.Result = list;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			if (eLoading.Error != null)
			{
				ShowMessage(eLoading.Error.Message);
			}
			else
			{
				CurrentData = eLoading.Result as List<CleanFileModel>;
				if (CurrentData.Count == 0)
				{
					lbStatus.Text = FileManagerRes.NotFileClean;
				}
				gridMain.DataSource = CurrentData;
				for (int i = 1; i < gridMain.ColumnCount; i++)
				{
					gridMain.Columns[i].ReadOnly = true;
				}
			}
		};
		loading.RunWorkerAsync();
	}

	public List<CleanFileModel> CleanRootFiles()
	{
		string[] files = Directory.GetFiles(CurrentDir, "*.*", SearchOption.TopDirectoryOnly);
		string[] topFiles = SystemFile.DLLFiles();
		return (from q in files.Select((string q) => new CleanFileModel
			{
				FileName = q.Replace(CurrentDir, ""),
				FullPath = q
			}).ToList()
			where !topFiles.Contains(q.FileName)
			select q).ToList();
	}

	public List<CleanFileModel> CleanRootFolder()
	{
		string[] directories = Directory.GetDirectories(CurrentDir);
		string[] source = new string[11]
		{
			CurrentDir + "Backup",
			CurrentDir + "Data",
			CurrentDir + "MauHoSo",
			//CurrentDir + "ThuVien",
			CurrentDir + "HoSoKH",
            CurrentDir + "Imports",
			CurrentDir + "Log",
			CurrentDir + "Temp",
			CurrentDir + "Updates",
			CurrentDir + "Help",
			CurrentDir + "Images",
			CurrentDir + "Language"
		};
		List<CleanFileModel> list = new List<CleanFileModel>();
		string[] array = directories;
		foreach (string text in array)
		{
			if (!source.Contains(text))
			{
				CleanFileModel item = new CleanFileModel
				{
					FileName = text.Replace(CurrentDir, ""),
					FullPath = text,
					ObjectType = CleanType.Folder
				};
				list.Add(item);
			}
		}
		return list;
	}

	public List<CleanFileModel> Clean_Backup()
	{
		List<CleanFileModel> list = new List<CleanFileModel>();
		DirectoryInfo directoryInfo = new DirectoryInfo(CurrentDir + "Backup\\");
		if (!directoryInfo.Exists)
		{
			return list;
		}
		List<FileInfo> list2 = (from f in directoryInfo.GetFiles("*.*", SearchOption.TopDirectoryOnly)
			orderby f.LastWriteTime descending
			select f).ToList();
		int num = 0;
		foreach (FileInfo item4 in list2)
		{
			if (string.IsNullOrEmpty(Regex.Match(Path.GetFileName(item4.Name), "-[\\d]{1,2}-[\\w]{1,2}-[\\w]{4}\\.db").Value))
			{
				CleanFileModel item = new CleanFileModel
				{
					FileName = item4.FullName.Replace(CurrentDir, ""),
					FullPath = item4.FullName,
					ObjectType = CleanType.File
				};
				list.Add(item);
			}
			else if (num >= 2)
			{
				CleanFileModel item2 = new CleanFileModel
				{
					FileName = item4.FullName.Replace(CurrentDir, ""),
					FullPath = item4.FullName,
					ObjectType = CleanType.File
				};
				list.Add(item2);
			}
			else
			{
				num++;
			}
		}
		string[] directories = Directory.GetDirectories(directoryInfo.FullName);
		foreach (string text in directories)
		{
			CleanFileModel item3 = new CleanFileModel
			{
				FileName = text.Replace(CurrentDir, ""),
				FullPath = text,
				ObjectType = CleanType.Folder
			};
			list.Add(item3);
		}
		return list;
	}

	public List<CleanFileModel> Clean_Data()
	{
		List<CleanFileModel> list = new List<CleanFileModel>();
		string path = CurrentDir + "Data\\";
		if (!Directory.Exists(path))
		{
			return list;
		}
		string[] source = new string[3]
		{
			CurrentDir + "Data\\DuLieu.db",
			CurrentDir + "Data\\DB.sdf",
			CurrentDir + "Data\\BackUp"
		};
		string[] files = Directory.GetFiles(path, "*.*", SearchOption.TopDirectoryOnly);
		string[] directories = Directory.GetDirectories(path);
		foreach (string text in directories)
		{
			if (!source.Contains(text))
			{
				CleanFileModel item = new CleanFileModel
				{
					FileName = text.Replace(CurrentDir, ""),
					FullPath = text,
					ObjectType = CleanType.Folder
				};
				list.Add(item);
			}
		}
		directories = files;
		foreach (string text2 in directories)
		{
			if (!source.Contains(text2))
			{
				CleanFileModel item2 = new CleanFileModel
				{
					FileName = text2.Replace(CurrentDir, ""),
					FullPath = text2,
					ObjectType = CleanType.File
				};
				list.Add(item2);
			}
		}
		return list;
	}

	public List<CleanFileModel> Clean_Docs()
	{
		List<CleanFileModel> list = new List<CleanFileModel>();
		string path = CurrentDir + "MauHoSo\\";
		if (!Directory.Exists(path))
		{
			return list;
		}
		string[] files = Directory.GetFiles(path, "*.*", SearchOption.TopDirectoryOnly);
		string[] directories = Directory.GetDirectories(path);
		string[] array = files;
		foreach (string text in array)
		{
			if (string.IsNullOrEmpty(Regex.Match(Path.GetFileName(text), "^[\\w]{8}-[\\w]{4}-[\\w]{4}-[\\w]{4}-[\\w]{12}$").Value))
			{
				CleanFileModel item = new CleanFileModel
				{
					FileName = text.Replace(CurrentDir, ""),
					FullPath = text,
					ObjectType = CleanType.File
				};
				list.Add(item);
			}
		}
		array = directories;
		foreach (string text2 in array)
		{
			CleanFileModel item2 = new CleanFileModel
			{
				FileName = text2.Replace(CurrentDir, ""),
				FullPath = text2,
				ObjectType = CleanType.Folder
			};
			list.Add(item2);
		}
		return list;
	}

	public List<CleanFileModel> Clean_Documents()
	{
		List<CleanFileModel> list = new List<CleanFileModel>();
        //string path = CurrentDir + "Documents\\";
        string path = CurrentDir + "HoSoKH\\";
        if (!Directory.Exists(path))
		{
			return list;
		}
		_ = new string[0];
		string[] directories = Directory.GetDirectories(path);
		foreach (string text in directories)
		{
			CleanFileModel item = new CleanFileModel
			{
				FileName = text.Replace(CurrentDir, ""),
				FullPath = text,
				ObjectType = CleanType.Folder
			};
			list.Add(item);
		}
		return list;
	}

	public List<CleanFileModel> Clean_Imports()
	{
		List<CleanFileModel> list = new List<CleanFileModel>();
		string path = CurrentDir + "Imports\\";
		if (!Directory.Exists(path))
		{
			return list;
		}
		string[] source = new string[0];
		string[] files = Directory.GetFiles(path, "*.*", SearchOption.TopDirectoryOnly);
		string[] directories = Directory.GetDirectories(path);
		foreach (string text in directories)
		{
			CleanFileModel item = new CleanFileModel
			{
				FileName = text.Replace(CurrentDir, ""),
				FullPath = text,
				ObjectType = CleanType.Folder
			};
			list.Add(item);
		}
		directories = files;
		foreach (string text2 in directories)
		{
			if (!source.Contains(text2))
			{
				CleanFileModel item2 = new CleanFileModel
				{
					FileName = text2.Replace(CurrentDir, ""),
					FullPath = text2,
					ObjectType = CleanType.File
				};
				list.Add(item2);
			}
		}
		return list;
	}

	public List<CleanFileModel> Clean_Log()
	{
		List<CleanFileModel> list = new List<CleanFileModel>();
		string text = CurrentDir + "Log\\";
		if (!Directory.Exists(text))
		{
			return list;
		}
		string[] source = new string[2]
		{
			text + "Log.txt",
			text + "UpdateLog.txt"
		};
		string[] files = Directory.GetFiles(text, "*.*", SearchOption.TopDirectoryOnly);
		string[] directories = Directory.GetDirectories(text);
		foreach (string text2 in directories)
		{
			CleanFileModel item = new CleanFileModel
			{
				FileName = text2.Replace(CurrentDir, ""),
				FullPath = text2,
				ObjectType = CleanType.Folder
			};
			list.Add(item);
		}
		directories = files;
		foreach (string text3 in directories)
		{
			if (!source.Contains(text3))
			{
				CleanFileModel item2 = new CleanFileModel
				{
					FileName = text3.Replace(CurrentDir, ""),
					FullPath = text3,
					ObjectType = CleanType.File
				};
				list.Add(item2);
			}
		}
		return list;
	}

	public List<CleanFileModel> Clean_Temp()
	{
		List<CleanFileModel> list = new List<CleanFileModel>();
		string path = CurrentDir + "Temp\\";
		if (!Directory.Exists(path))
		{
			return list;
		}
		string[] source = new string[0];
		string[] files = Directory.GetFiles(path, "*.*", SearchOption.TopDirectoryOnly);
		string[] directories = Directory.GetDirectories(path);
		foreach (string text in directories)
		{
			CleanFileModel item = new CleanFileModel
			{
				FileName = text.Replace(CurrentDir, ""),
				FullPath = text,
				ObjectType = CleanType.Folder
			};
			list.Add(item);
		}
		directories = files;
		foreach (string text2 in directories)
		{
			if (!source.Contains(text2))
			{
				CleanFileModel item2 = new CleanFileModel
				{
					FileName = text2.Replace(CurrentDir, ""),
					FullPath = text2,
					ObjectType = CleanType.File
				};
				list.Add(item2);
			}
		}
		return list;
	}

	public List<CleanFileModel> Clean_Updates()
	{
		List<CleanFileModel> list = new List<CleanFileModel>();
		string path = CurrentDir + "Updates\\";
		if (!Directory.Exists(path))
		{
			return list;
		}
		string[] source = new string[0];
		string[] files = Directory.GetFiles(path, "*.*", SearchOption.TopDirectoryOnly);
		string[] directories = Directory.GetDirectories(path);
		foreach (string text in directories)
		{
			CleanFileModel item = new CleanFileModel
			{
				FileName = text.Replace(CurrentDir, ""),
				FullPath = text,
				ObjectType = CleanType.Folder
			};
			list.Add(item);
		}
		directories = files;
		foreach (string text2 in directories)
		{
			if (!source.Contains(text2))
			{
				CleanFileModel item2 = new CleanFileModel
				{
					FileName = text2.Replace(CurrentDir, ""),
					FullPath = text2,
					ObjectType = CleanType.File
				};
				list.Add(item2);
			}
		}
		return list;
	}

	// ===== BEGIN ADDED: Clean up unused files inside ThuVien folder =====
	public List<CleanFileModel> Clean_ThuVien()
	{
		List<CleanFileModel> list = new List<CleanFileModel>();
		string path = CurrentDir + "ThuVien\\"; // support both "ThuVien" and "thuvien" by checking two cases
		if (!Directory.Exists(path))
		{
			string pathLower = CurrentDir + "thuvien\\";
			if (!Directory.Exists(pathLower))
			{
				return list;
			}
			path = pathLower;
		}

		// ===== BEGIN ADDED: Whitelist system files to KEEP (do not delete) =====
		// Sử dụng danh sách file hệ thống đã định nghĩa trong SystemFile.DLLFiles()
		// so khớp theo TÊN FILE (không bao gồm đường dẫn) và không phân biệt hoa thường
		var keepFileNames = new HashSet<string>(SystemFile.DLLFiles(), StringComparer.OrdinalIgnoreCase);
		// ===== END ADDED: Whitelist system files to KEEP (do not delete) =====

		// Files directly under ThuVien
		string[] files = Directory.GetFiles(path, "*.*", SearchOption.TopDirectoryOnly);
		foreach (string file in files)
		{
			// Bỏ qua nếu là file hệ thống (trùng tên trong whitelist)
			var fileNameOnly = Path.GetFileName(file);
			if (keepFileNames.Contains(fileNameOnly))
			{
				continue;
			}
			else
			{
				list.Add(new CleanFileModel
				{
					FileName = file.Replace(CurrentDir, ""),
					FullPath = file,
					ObjectType = CleanType.File
				});
			}
		}

		// Ghi chú: KHÔNG tự động liệt kê/xóa các thư mục con trong ThuVien để tránh xóa nhầm
		// các gói/thư viện phụ thuộc. Nếu cần, có thể mở rộng sau với whitelist/blacklist cho thư mục.

		return list;
	}
	// ===== END ADDED: Clean up unused files inside ThuVien folder =====

	private void cbSelectAll_CheckedChanged(object sender, EventArgs e)
	{
		CurrentData.ForEach(delegate(CleanFileModel q)
		{
			q.Checked = cbSelectAll.Checked;
		});
		gridMain.EndEdit();
		gridMain.Refresh();
	}

	private void btnClose_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void gridMain_KeyPress(object sender, KeyPressEventArgs e)
	{
	}

	private void gridMain_KeyDown(object sender, KeyEventArgs e)
	{
		if (gridMain.CurrentCell != null && e.KeyCode == Keys.Space)
		{
			if (gridMain.CurrentRow.DataBoundItem is CleanFileModel cleanFileModel)
			{
				cleanFileModel.Checked = !cleanFileModel.Checked;
			}
			gridMain.EndEdit();
			gridMain.Refresh();
		}
	}

	private void btnStart_Click(object sender, EventArgs e)
	{
		gridMain.EndEdit();
		List<CleanFileModel> delFiles = CurrentData.Where((CleanFileModel q) => q.Checked).ToList();
		int count = delFiles.Count;
		int success = 0;
		int error = 0;
		if (ShowDeleteConfirm(delFiles.Count) != DialogResult.Yes)
		{
			return;
		}
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(this);
		loading.DoWork += delegate
		{
			foreach (CleanFileModel item in delFiles.Where((CleanFileModel q) => q.ObjectType != CleanType.SystemFile).ToList())
			{
				try
				{
					if (item.ObjectType == CleanType.File)
					{
						File.Delete(item.FullPath);
					}
					else
					{
						Directory.Delete(item.FullPath, recursive: true);
					}
					success++;
					loading.ReportProgress((success + error) * 100 / count, new { success, error, count });
				}
				catch
				{
					error++;
					loading.ReportProgress((success + error) * 100 / count, new { success, error, count });
				}
			}
			List<Guid> list = (from q in delFiles.Where((CleanFileModel q) => q.ObjectType == CleanType.SystemFile).ToList()
				select new Guid(q.FileName)).ToList();
			if (list.Count > 0)
			{
				ResponseModel<int> responseModel = _fileManagerService.DeleteFiles(list);
				if (responseModel.Status == Status.Success)
				{
					success += responseModel.Data;
				}
				else
				{
					error += delFiles.Count;
				}
				loading.ReportProgress((success + error) * 100 / count, new { success, error, count });
			}
		};
		loading.ProgressChanged += delegate(object loadingSender, ProgressChangedEventArgs eLoading)
		{
			dynamic userState = eLoading.UserState;
			lbStatus.Text = $"Đã xử lý {(object)(userState.success + userState.error)}/ {(object)userState.count} file, lỗi: {(object)userState.error}";
		};
		loading.RunWorkerCompleted += delegate
		{
			btnRefresh_Click(null, null);
		};
		loading.RunWorkerAsync();
	}

	private void F_Main_Clean_File_Shown(object sender, EventArgs e)
	{
		btnRefresh_Click(null, null);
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle13 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle14 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle15 = new System.Windows.Forms.DataGridViewCellStyle();
            this.gridMain = new Sunny.UI.UIDataGridView();
            this.btnClose = new Controls.Controls.Button_5491();
        this.btnStart = new Controls.Controls.Button_5491();
        this.cbSelectAll = new Controls.Controls.Btn_Switch();
        this.btnRefresh = new Controls.Controls.Button_5491();
            this.label1 = new System.Windows.Forms.Label();
            this.lbStatus = new Controls.Controls.LabelMB();
            ((System.ComponentModel.ISupportInitialize)(this.gridMain)).BeginInit();
            this.SuspendLayout();
            // 
            // gridMain
            // 
            this.gridMain.AllowUserToAddRows = false;
            this.gridMain.AllowUserToDeleteRows = false;
            dataGridViewCellStyle11.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.gridMain.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle11;
            this.gridMain.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gridMain.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.gridMain.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.gridMain.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle12.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle12.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle12.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle12.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle12.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridMain.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle12;
            this.gridMain.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle13.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle13.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle13.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            dataGridViewCellStyle13.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle13.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle13.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridMain.DefaultCellStyle = dataGridViewCellStyle13;
            this.gridMain.EnableHeadersVisualStyles = false;
            this.gridMain.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.gridMain.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
            this.gridMain.Location = new System.Drawing.Point(12, 77);
            this.gridMain.Name = "gridMain";
            dataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle14.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle14.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            dataGridViewCellStyle14.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            dataGridViewCellStyle14.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle14.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle14.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridMain.RowHeadersDefaultCellStyle = dataGridViewCellStyle14;
            dataGridViewCellStyle15.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle15.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.gridMain.RowsDefaultCellStyle = dataGridViewCellStyle15;
            this.gridMain.SelectedIndex = -1;
            this.gridMain.Size = new System.Drawing.Size(641, 378);
            this.gridMain.StripeOddColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.gridMain.TabIndex = 0;
            this.gridMain.KeyDown += new System.Windows.Forms.KeyEventHandler(this.gridMain_KeyDown);
            this.gridMain.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.gridMain_KeyPress);
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
		this.btnClose.ButtonType = global::Controls.Controls.ButtonType.Close;
        this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Location = new System.Drawing.Point(568, 471);
            this.btnClose.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnClose.Name = "btnClose";
            this.btnClose.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.btnClose.Size = new System.Drawing.Size(85, 32);
            this.btnClose.TabIndex = 4;
            this.btnClose.Text = "&Đóng";
            this.btnClose.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnStart
            // 
            this.btnStart.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnStart.Cursor = System.Windows.Forms.Cursors.Hand;
			this.btnStart.ButtonType = global::Controls.Controls.ButtonType.Delete;
            this.btnStart.Location = new System.Drawing.Point(155, 471);
            this.btnStart.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnStart.Name = "btnStart";
            this.btnStart.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.btnStart.Size = new System.Drawing.Size(82, 32);
            this.btnStart.TabIndex = 3;
            this.btnStart.Text = "Xóa";
            this.btnStart.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // cbSelectAll
            // 
            this.cbSelectAll.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            //this.cbSelectAll.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cbSelectAll.Checked = true;
            this.cbSelectAll.Label = "Chọn tất cả";
            this.cbSelectAll.Location = new System.Drawing.Point(12, 471);
            this.cbSelectAll.Name = "cbSelectAll";
            this.cbSelectAll.Padding = new System.Windows.Forms.Padding(3);
            this.cbSelectAll.Size = new System.Drawing.Size(137, 32);
            this.cbSelectAll.TabIndex = 5;
            this.cbSelectAll.CheckedChanged += new System.EventHandler(this.cbSelectAll_CheckedChanged);
            // 
            // btnRefresh
            // 
            this.btnRefresh.ButtonType = global::Controls.Controls.ButtonType.Check;
            this.btnRefresh.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            //this.btnRefresh.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRefresh.Location = new System.Drawing.Point(12, 35);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.btnRefresh.Size = new System.Drawing.Size(110, 32);
            this.btnRefresh.TabIndex = 6;
            this.btnRefresh.Text = "Kiểm tra";
            //this.btnRefresh.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Blue;
            this.label1.Location = new System.Drawing.Point(128, 42);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(510, 18);
            this.label1.TabIndex = 7;
            this.label1.Text = "Các file, thư mục liệt kê ở dưới đây chương trình không sử dụng và có thể xóa";
            // 
            // lbStatus
            // 
            this.lbStatus.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lbStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbStatus.Location = new System.Drawing.Point(243, 471);
            this.lbStatus.Name = "lbStatus";
            this.lbStatus.Size = new System.Drawing.Size(164, 31);
            this.lbStatus.TabIndex = 8;
            this.lbStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // F_Main_Clean_File
            // 
            // Scale theo DPI màn hình (trước đây None: không scale). Ở 100% hệ số = 1, không đổi gì.
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.ClientSize = new System.Drawing.Size(665, 511);
            this.Controls.Add(this.lbStatus);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.cbSelectAll);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.gridMain);
            this.Name = "F_Main_Clean_File";
            this.Text = "Dọn dẹp file rác";
            this.ZoomScaleRect = new System.Drawing.Rectangle(15, 15, 665, 511);
            this.Shown += new System.EventHandler(this.F_Main_Clean_File_Shown);
            ((System.ComponentModel.ISupportInitialize)(this.gridMain)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

	}
}
