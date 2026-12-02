using System;
using Models.Interfaces.Core;
using Models.Interfaces.Server;

namespace MSel.QLTep;

public class FileService : SecurityService, IFileService
{
	private IFileStore _fileStore;

	public FileService(IFileStore fileStore)
	{
		_fileStore = fileStore;
	}

	public byte[] Download(Guid guid)
	{
		return _fileStore.GetFile(guid);
	}
}
