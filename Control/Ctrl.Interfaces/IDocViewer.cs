using System;
using System.Windows.Forms;

namespace Controls.Interfaces;

public interface IDocViewer
{
	Guid? OnlyFolderId { get; set; }

	Guid? SelectedFolderId { get; set; }

	string SelectedFolderName { get; set; }

	Guid SelectedId { get; set; }

	string SelectedName { get; set; }

	string SelectedFileId { get; set; }

	bool IsRootConnect { get; set; }

	bool IsSelectFoldelMode { get; set; }

	bool IsSelectFileMode { get; set; }

	DialogResult ShowDialog(string projectName);

	void Show(string folderName);
}
