using System;

namespace Models.Interfaces.Server;

public interface IFileStore
{
	byte[] GetFile(Guid fileId);

	Guid? Save(byte[] file, out string error);

	bool Save(byte[] file, Guid id);

	bool CopyTo(Guid fileId, Guid newFileId);

	bool Replace(Guid fileId, byte[] fileData);

	bool Delete(Guid fileId);

	string GetFilePath(string fileId);

	string GetFolderPath();

	void DeleteAll();
}
