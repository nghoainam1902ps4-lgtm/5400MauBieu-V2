namespace Models.Interfaces.Core;

public interface ISaveFileDialog
{
	string FileName { get; set; }

	ISaveFileDialog Init(string filter = null, string defaultExt = null, bool? addExtension = null, bool? restoreDirectory = true, string initialDirectory = null);

	bool ShowDialog();
}
