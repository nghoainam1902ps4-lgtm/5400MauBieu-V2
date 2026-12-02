using Models.Interfaces.Core;
using Models.ResourceFiles.Main;

namespace Models.Models.Main;

public class FileTemplate : IFileTemplate
{
	public string SheetName => "khach hang";

	public byte[] FileExcel => Resources.Export_Template;
}
