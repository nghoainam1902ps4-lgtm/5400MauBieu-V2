using System;
using log4net;
using Models.Interfaces.Core;

namespace Models.Models.Core;

public class LogModel : ILogger
{
	private ILog _log;

	public bool IsDebug { get; set; }

	public LogModel()
	{
		Init();
	}

	public void Debug(object obj)
	{
		_log.Debug(obj);
	}

	public void Error(string message)
	{
		_log.Error(message);
	}

	public void Error(Exception ex)
	{
		_log.Error(ex);
	}

	private void Init()
	{
		_log = LogManager.GetLogger("APC");
	}
}
