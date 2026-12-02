using Models.Models.Core;

namespace Models.Interfaces.Core;

public class ApcLog
{
	private static ILogger _logger;

	public static ILogger Logger
	{
		get
		{
			if (_logger == null)
			{
				_logger = new LogModel();
				return _logger;
			}
			return _logger;
		}
	}
}
