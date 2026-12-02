using System;
using System.Collections.Generic;
using Models.Models.Core;
using Models.Models.Template;
using Models.Models.Utility;

namespace Models.Interfaces.Utility;

public interface IUtilityRepository
{
	ResponseModel UpdateAppUtility(UserModel user, UtilityModel model);

	UtilityModel GetContent(UserModel user);

	IEnumerable<string> GetReplacementFileIds(UserModel user, Guid? groupId, Guid? categoryId, Guid? folderId);

	Replacement_PreviewModel GetFileInfo(UserModel user, Guid? groupId, Guid? categoryId, Guid? folderId, string fileId);

	ResponseModel CreateLetter(UserModel user, LetterCreateModel model);

	List<LetterListItemModel> GetLetter(UserModel user);

	ResponseModel DeleteLetter(UserModel user, Guid id);

	LetterEditModel GetUpdateLetter(UserModel user, Guid letterId);

	ResponseModel UpdateLetter(UserModel user, LetterEditModel model);

	ResponseModel CreateClientMoney(UserModel user, ClientMoneyModel model);

	ResponseModel UpdateClientMoney(UserModel user, ClientMoneyModel model);

	ResponseModel DeleteClientMoney(UserModel user, Guid clientMoneyId);

	List<ClientMoneyModel> SearchClientMoney(UserModel user, bool searchAll);

	List<ClientMoneyModel> SearchClientMoneyKey(UserModel user, DateTime date, string keyword);

	ResponseModel ClearData(UserModel user, bool keep30days);

	ResponseModel<List<ClipboardGroupConfigModel>> GetClipboardGroups(UserModel user);

	ResponseModel<List<QRCodeGroupConfigModel>> GetQRCodeGroups(UserModel user);

	ResponseModel<List<ClipboardConfigModel>> GetClipboards(UserModel user, int groupId);

	ResponseModel<List<QRCodeConfigModel>> GetQRCodes(UserModel user, int groupId);

	ResponseModel<List<ClipboardConfigModel>> SaveClipboards(UserModel user, int groupId, List<ClipboardConfigModel> clipboards);

	ResponseModel<List<QRCodeConfigModel>> SaveQRCodes(UserModel user, int groupId, List<QRCodeConfigModel> clipboards);

	ResponseModel SaveQRCodeGroup(UserModel user, QRCodeGroupConfigModel model);

	ResponseModel DeleteQRCodeGroup(UserModel user, int id);

	List<TemplateGroupListItemModel> GetGroups(UserModel user);

	List<CategoryListItemModel> GetCategories(UserModel user, Guid groupId);

	List<FolderListItemModel> GetFolders(UserModel user, Guid groupId, Guid categoryId);
}
