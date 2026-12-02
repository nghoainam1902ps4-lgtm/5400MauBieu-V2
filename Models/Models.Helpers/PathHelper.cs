using System;

namespace Models.Helpers;

public class PathHelper
{
	public static string AppPath => AppDomain.CurrentDomain.BaseDirectory;

	public static string MapPath(string path)
	{
		return AppDomain.CurrentDomain.BaseDirectory + "\\" + path;
	}
}
