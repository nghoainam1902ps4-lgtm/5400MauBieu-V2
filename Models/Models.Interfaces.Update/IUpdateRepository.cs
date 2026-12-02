using System;
using System.Collections.Generic;
using Models.Entities;
using Models.Models.Core;
using Models.Models.Update;

namespace Models.Interfaces.Update;

public interface IUpdateRepository
{
	ResponseModel<CheckingUpdateModel> CheckUpdate(UserModel user);

	ResponseModel RunScript(UserModel user, string script);

	ResponseModel RunScript(UserModel user, string currentVersion, string typeName, string filePath);

	ResponseModel<ProcessUpdateModel> ProcessUpdate(UserModel user, Action<string> report);

	IEnumerable<RecentUpdateDocumentModel> GetRecentUpdateDocuments(UserModel user, DateTime lastTime);

	byte[] GetUpdateDb(UserModel user, CreateUpdateModel createUpdate);

	ResponseModel UpdateData<T>(UserModel user, string table, List<T> data) where T : class;

	DateTime? GetLastUpdate(UserModel user);

	void ChangeLastUpdate(UserModel user, DateTime now);

	void UpdateFolderPath(UserModel user, string updateFolderPath);

	ResponseModel UpdateDataForPersonalRef(UserModel user, string table, IEnumerable<Info_Ref_PersonalEntity> data);

	ResponseModel UpdateDataForPersonal(UserModel user, string table, IEnumerable<Info_PersonalEntity> data);

	void ScriptUpdate(string appVersion = null);

	void EnsurePerformanceIndexes();
}
