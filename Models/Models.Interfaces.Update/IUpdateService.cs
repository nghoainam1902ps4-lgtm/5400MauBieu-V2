using System;
using System.Collections.Generic;
using System.ServiceModel;
using Models.Entities;
using Models.Models.Core;
using Models.Models.Update;

namespace Models.Interfaces.Update;

[ServiceContract]
public interface IUpdateService
{
	[OperationContract]
	ResponseModel<CheckingUpdateModel> CheckUpdate(UserModel user);

	[OperationContract]
	ResponseModel RunScript(UserModel user, string script);

	[OperationContract]
	ResponseModel RunScript(UserModel user, string currentVersion, string typeName, string filePath);

	[OperationContract]
	ResponseModel<ProcessUpdateModel> ProcessUpdate(UserModel user, Action<string> report);

	void EnsurePerformanceIndexes();

	[OperationContract]
	IEnumerable<RecentUpdateDocumentModel> GetRecentUpdateDocuments(UserModel user, DateTime lastTime);

	[OperationContract]
	byte[] GetUpdateDb(UserModel user, CreateUpdateModel createUpdate);

	[OperationContract]
	byte[] GetDocument(UserModel user, string fileId);

	[OperationContract]
	string GetDocFolderPath();

	[OperationContract]
	ResponseModel UpdateFile(UserModel user, string fileId, byte[] fileData);

	[OperationContract]
	ResponseModel UpdateData<T>(UserModel user, string table, List<T> datas) where T : class;

	[OperationContract]
	DateTime? GetLastUpdate(UserModel user);

	[OperationContract]
	void ChangeLastUpdate(UserModel user, DateTime now);

	[OperationContract]
	void UpdateFolderPath(UserModel user, string updateFolderPath);

	[OperationContract]
	ResponseModel UpdateDataForPersonalRef(UserModel user, string table, IEnumerable<Info_Ref_PersonalEntity> data);

	[OperationContract]
	ResponseModel UpdateDataForPersonal(UserModel user, string table, IEnumerable<Info_PersonalEntity> data);
}
