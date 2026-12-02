using System;

namespace Controls.Interfaces;

public interface IManageExportColumnForm
{
	bool? ShowDialog(Action callback);
}
