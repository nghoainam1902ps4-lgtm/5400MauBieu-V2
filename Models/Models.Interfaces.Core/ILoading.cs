using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace Models.Interfaces.Core;

public interface ILoading : IDisposable
{
	bool CancellationPending { get; }

	event DoWorkEventHandler DoWork;

	event ProgressChangedEventHandler ProgressChanged;

	event RunWorkerCompletedEventHandler RunWorkerCompleted;

	ILoading Init(IFormOwner owner);

	ILoading Init(IFormOwner owner, Control controlDetect);

	void RunWorkerAsync();

	void CancelAsync();

	void RunWorkerAsync(object argument);

	void ReportProgress(int percentProgress);

	void ReportProgress(int percentProgress, object userState);
}
