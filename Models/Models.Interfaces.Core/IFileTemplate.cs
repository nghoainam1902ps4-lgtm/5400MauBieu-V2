namespace Models.Interfaces.Core;

public interface IFileTemplate
{
	string SheetName { get; }

	byte[] FileExcel { get; }
}
