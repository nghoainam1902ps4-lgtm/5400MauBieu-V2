namespace Models.Interfaces.Core;

public interface IUpdateStore
{
	byte[] GetFileByte(string fileName);

	void UpdateFile(string fileName, byte[] fileData);
}
