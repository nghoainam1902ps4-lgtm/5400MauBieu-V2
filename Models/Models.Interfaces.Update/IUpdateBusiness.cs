using System;
using System.Collections.Generic;
using Models.Enums;
using Models.Interfaces.Core;
using Models.Models.Core;
using Models.Models.Update;

namespace Models.Interfaces.Update;

public interface IUpdateBusiness
{
	void SetupUpdate(UserModel user, string text, bool autoUpdate);

	void CheckUpdate(IFormOwner owner, UserModel user, string linkUpdate, string client, string currentVersion, Action<ResponseModel<UpdateInfoModel>> complete);

	void GetInfo(UserModel user, string linkUpdate, string client, string currentVersion, Action<PackageInfoModel> complete);

	void SelectPackage(IFormOwner owner, string packageFilePath, Action<ResponseModel<ZipPackageModel, string>> complete);

	void UpdateFromZip(IFormOwner owner, UserModel user, string fileName, string appVersion, Action<ResponseModel<string>> processComplete);

	void ProcessUpdate(IFormOwner owner, UserModel user, Action<string> report, Action<ResponseModel<ProcessUpdateModel>> complete);

	void LoadRecentUpdateDocument(IFormOwner owner, UserModel user, RecentUpdateTime time, Action<IEnumerable<RecentUpdateDocumentModel>> complete);

	void CreateUpdatePackage(IFormOwner owner, UserModel user, string currentVersion, CreateUpdateModel createUpdate, Action<ResponseModel<string>> complete, Action<string> report);

	void CheckInternalUpdate(IFormOwner owner, UserModel user, string currentVersion, string updateFolderPath, Action<ResponseModel<ContentUpdateVersion>> complete);

	void InternalUpdate(IFormOwner owner, UserModel user, string updateFolderPath, DateTime? lastUpdate, Action<string> report, Action<ResponseModel<ProcessUpdateModel>> complete, ILoading loading);

	void UpdateFolderPath(IFormOwner owner, UserModel user, string updateFolderPath);

	void ProcessPackage(IFormOwner owner, UserModel user, CustomUpdateModel model, string currentVersion, string updatePath, Action<ResponseModel<string>> complete);
}
