using System;
using System.Collections.Generic;
using Models.Models.Core;
using Models.Models.Template;
using Models.Models.Template.ExportModels;

namespace Models.Interfaces.Template;

public interface ITemplateAttributeRepository
{
	List<AttributeListItemModel> GetAttributes(UserModel user, Guid folderId);

	List<AttributeByNameModel> GetAttributesByName(UserModel user, string attributeName);

	ResponseModel CreateAttribute(UserModel user, AttributeCreateModel model);

	AttributeEditModel GetUpdateAttribute(UserModel user, Guid id);

	ResponseModel UpdateAttribute(UserModel user, AttributeEditModel model);

	ResponseModel DeleteAttributes(UserModel user, IEnumerable<Guid> ids);

	ResponseModel CopyAttributeToFolder(UserModel user, Guid forFolderId, List<Guid> attributeIds, int nextPosition);

	ResponseModel UpdateAttributeColor(UserModel user, FontAndColorUpdateModel model);

	List<AllColumnsExportViewModel> GetAllColumns(UserModel user);

	ResponseModel SaveCreatedGroup(UserModel user, ExportExcelTemplateModel model);

	List<ExportCreatedGroupModel> GetCreatedGroup(UserModel user);

	ExportUpdateGroupBindModel GetUpdateGroup(UserModel user, Guid id);

	ResponseModel UpdateGroup(UserModel user, ExportUpdateGroupModel model);

	ResponseModel DeleteGroup(UserModel user, List<Guid> listIds);

	List<AttributeMoneyModel> GetMoneyAttributes(UserModel user, Guid folderId);
}
