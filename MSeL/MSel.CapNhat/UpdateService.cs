using System;
using System.Collections.Generic;
using Models.Entities;
using Models.Enums;
using Models.Interfaces.Server;
using Models.Interfaces.Update;
using Models.Models.Core;
using Models.Models.Update;

namespace MSel.CapNhat;

public class UpdateService : SecurityService, IUpdateService
{
	private IFileStore _fileStore;

	private IUpdateRepository _updateRepository;

	public UpdateService(IUpdateRepository updateRepository, IFileStore fileStore)
	{
		_fileStore = fileStore;
		_updateRepository = updateRepository;
	}

	public ResponseModel<CheckingUpdateModel> CheckUpdate(UserModel user)
	{
		return _updateRepository.CheckUpdate(user);
	}

	public ResponseModel RunScript(UserModel user, string script)
	{
		ResponseModel responseModel = new ResponseModel();
		if (!string.IsNullOrEmpty(script))
		{
			responseModel = _updateRepository.RunScript(user, script);
		}
		else
		{
			responseModel.Status = Status.Success;
		}
		return responseModel;
	}

	public ResponseModel RunScript(UserModel user, string currentVersion, string typeName, string filePath)
	{
		return _updateRepository.RunScript(user, currentVersion, typeName, filePath);
	}

	public ResponseModel<ProcessUpdateModel> ProcessUpdate(UserModel user, Action<string> report)
	{
		return _updateRepository.ProcessUpdate(user, report);
	}

	public void EnsurePerformanceIndexes()
	{
		_updateRepository.EnsurePerformanceIndexes();
	}

	public IEnumerable<RecentUpdateDocumentModel> GetRecentUpdateDocuments(UserModel user, DateTime lastTime)
	{
		return _updateRepository.GetRecentUpdateDocuments(user, lastTime);
	}

	public byte[] GetUpdateDb(UserModel user, CreateUpdateModel createUpdate)
	{
		return _updateRepository.GetUpdateDb(user, createUpdate);
	}

	public byte[] GetDocument(UserModel user, string fileId)
	{
		if (Guid.TryParse(fileId, out var result))
		{
			return _fileStore.GetFile(result);
		}
		return null;
	}

	public string GetDocFolderPath()
	{
		return _fileStore.GetFolderPath();
	}

	public ResponseModel UpdateFile(UserModel user, string fileId, byte[] fileData)
	{
		ResponseModel responseModel = new ResponseModel();
		if (Guid.TryParse(fileId, out var result))
		{
			_fileStore.Save(fileData, result);
			responseModel.Status = Status.Success;
		}
		return responseModel;
	}

	public ResponseModel UpdateData<T>(UserModel user, string table, List<T> data) where T : class
	{
		return _updateRepository.UpdateData(user, table, data);
	}

	public DateTime? GetLastUpdate(UserModel user)
	{
		return _updateRepository.GetLastUpdate(user);
	}

	public void ChangeLastUpdate(UserModel user, DateTime now)
	{
		_updateRepository.ChangeLastUpdate(user, now);
	}

	public void UpdateFolderPath(UserModel user, string updateFolderPath)
	{
		_updateRepository.UpdateFolderPath(user, updateFolderPath);
	}

	public ResponseModel UpdateDataForPersonalRef(UserModel user, string table, IEnumerable<Info_Ref_PersonalEntity> data)
	{
		return _updateRepository.UpdateDataForPersonalRef(user, table, data);
	}

	public ResponseModel UpdateDataForPersonal(UserModel user, string table, IEnumerable<Info_PersonalEntity> data)
	{
		return _updateRepository.UpdateDataForPersonal(user, table, data);
	}
}
