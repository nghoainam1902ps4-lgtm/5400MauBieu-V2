using System;

namespace Models.Interfaces.Core;

public interface ILogger
{
	bool IsDebug { get; set; }

	void Error(Exception ex);

	void Error(string message);

	void Debug(object obj);
}
