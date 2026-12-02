using System;
using System.Collections.Generic;
using System.ServiceModel;
using Models.Models.Core;
using Models.Models.Template;
using Models.Models.Template.ExportModels;

namespace Models.Interfaces.Template;

[ServiceContract]
public interface ITemplateAttributeService
{
	[OperationContract]
	ResponseModel CreateAttribute(UserModel user, AttributeCreateModel model);

	[OperationContract]
	AttributeEditModel GetUpdateAttribute(UserModel user, Guid attributeId);

	[OperationContract]
	ResponseModel UpdateAttribute(UserModel user, AttributeEditModel model);

	[OperationContract]
	ResponseModel DeleteAttributes(UserModel user, IEnumerable<Guid> ids);

	[OperationContract]
	List<AttributeListItemModel> GetAttributes(UserModel user, Guid id);

	[OperationContract]
	List<AttributeByNameModel> GetAttributesByName(UserModel user, string attributeName);

	[OperationContract]
	ResponseModel CopyAttributeToFolder(UserModel user, Guid forFolderId, List<Guid> attributeIds, int nextPosition);

	[OperationContract]
	ResponseModel UpdateAttributeColor(UserModel user, FontAndColorUpdateModel model);

	[OperationContract]
	List<AllColumnsExportViewModel> GetAllColumns(UserModel user);

	[OperationContract]
	ResponseModel SaveCreatedGroup(UserModel user, ExportExcelTemplateModel model);

	[OperationContract]
	List<ExportCreatedGroupModel> GetCreatedGroup(UserModel user);

	[OperationContract]
	ExportUpdateGroupBindModel GetUpdateGroup(UserModel user, Guid selectedGroupId);

	[OperationContract]
	ResponseModel UpdateGroup(UserModel user, ExportUpdateGroupModel model);

	[OperationContract]
	ResponseModel DeleteGroup(UserModel user, List<Guid> listIds);

	[OperationContract]
	List<AttributeMoneyModel> GetMoneyAttributes(UserModel user, Guid folderId);
}
