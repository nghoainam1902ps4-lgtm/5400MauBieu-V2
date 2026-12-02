using System.ComponentModel;

namespace Models.Interfaces.Core;

public interface IProcessForm
{
	event DoWorkEventHandler DoWork;

	event ProgressChangedEventHandler ProgressChanged;

	event RunWorkerCompletedEventHandler RunWorkerCompleted;

	IProcessForm Init(IFormOwner owner, bool reportStatus = false);

	void RunWorkerAsync();

	void ReportStatus(string message, int percentProgress = 0);
}
