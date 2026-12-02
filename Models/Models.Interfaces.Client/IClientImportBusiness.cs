using System;
using System.Collections.Generic;
using Models.Interfaces.Core;
using Models.Models.Client;
using Models.Models.Client.Export;
using Models.Models.Core;

namespace Models.Interfaces.Client;

public interface IClientImportBusiness
{
	List<ImportAppClientAttribute> AppGeneralAttributes { get; set; }

	List<ImportInAppAssetCategoryListItemModel> AppAssetCategories { get; set; }

	Action<ImportAttributeInfo> AddGeneralRowAction { get; set; }

	Action<ImportRowAssetCategoryInfo> AddAssetCategoryRowAction { get; set; }

	Action<ImportRowAssetInfo> AddAssetRowAction { get; set; }

	Action<string> ShowMessage { get; set; }

	Action<string> ShowStatus { get; set; }

	Action ClearRows { get; set; }

	Action ScrollBarHandler { get; set; }

	void Init(IFormOwner owner);

	void InitForImport(IFormOwner owner, UserModel user);

	void ReviewImport(string filePath);

	void StopImport();

	ResponseModel<ImportMappingModel> GetImportMapping(string filePath, Guid? folderId = null);

	ResponseModel<List<ImportClientItemModel>> GetImportClients(string filePath, ImportMappingModel mappingModel);

	void Import(string filePath, ImportMappingModel mappingModel, Action start, Action<string> report, Action complete);

	ImportInAppAssetCategoryListItemModel GetAppAssetCategory(Guid id);

	ImportInAppAssetCategoryListItemModel GetAppAssetCategory(string title);

	void AddAsset(ImportRowAssetCategoryInfo rowCateInfo, ImportInAppAssetCategoryListItemModel category);

	void SaveImportAttribute(UserModel user, List<ClientImportAttributeModel> data, Action complete);

	void DeleteAttributeImport(IEnumerable<Guid> listId, Action complete);

	void LoadClientTitles(UserModel user, Action<string[]> complete);

	void GetImportAttributes(Action<List<ClientImportAttributeModel>> complete);

	void LoadImportExcelTemplates(UserModel user, Action<List<ImportExcelTemplateListItemModel>> complete);

	void UploadImportExcelTemplate(UserModel user, int startPosition, string[] filePaths, Action complete);

	void DeleteImportExcelTemplate(UserModel user, IEnumerable<Guid> ids, Action complete);

	List<ClientImportAttributeModel> ChangeImportAttributes(UserModel user);
}
