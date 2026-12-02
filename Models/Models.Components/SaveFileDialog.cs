using System.Windows.Forms;
using Models.Interfaces.Core;

namespace Models.Components;

public class SaveFileDialog : ISaveFileDialog
{
	private System.Windows.Forms.SaveFileDialog _dialog;

	public string FileName
	{
		get
		{
			return _dialog.FileName;
		}
		set
		{
			_dialog.FileName = value;
		}
	}

	public ISaveFileDialog Init(string filter = null, string defaultExt = null, bool? addExtension = null, bool? restoreDirectory = true, string initialDirectory = null)
	{
		_dialog = new System.Windows.Forms.SaveFileDialog();
		if (filter != null)
		{
			_dialog.Filter = filter;
		}
		if (defaultExt != null)
		{
			_dialog.DefaultExt = defaultExt;
		}
		if (addExtension.HasValue)
		{
			_dialog.AddExtension = addExtension.Value;
		}
		if (restoreDirectory.HasValue)
		{
			_dialog.RestoreDirectory = restoreDirectory.Value;
		}
		if (initialDirectory != null)
		{
			_dialog.InitialDirectory = initialDirectory;
		}
		return this;
	}

	public bool ShowDialog()
	{
		return _dialog.ShowDialog() == DialogResult.OK;
	}
}
