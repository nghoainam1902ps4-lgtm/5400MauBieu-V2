using System;
using System.Collections.Generic;
using System.ServiceModel;
using Models.Models.Core;
using Models.Models.Template;
using Models.Models.Utility;

namespace Models.Interfaces.Utility;

[ServiceContract]
public interface IUtilityService
{
	[OperationContract]
	ResponseModel UpdateAppUtility(UserModel user, UtilityModel model);

	[OperationContract]
	UtilityModel GetContentUtility(UserModel user);

	[OperationContract]
	List<TemplateGroupListItemModel> GetGroups(UserModel user);

	[OperationContract]
	List<CategoryListItemModel> GetCategories(UserModel user, Guid groupId);

	[OperationContract]
	List<FolderListItemModel> GetFolders(UserModel user, Guid groupId, Guid categoryId);

	[OperationContract]
	IEnumerable<string> GetReplacementFileIds(UserModel user, Guid? groupId, Guid? categoryId, Guid? folderId);

	[OperationContract]
	Replacement_PreviewModel SearchText(UserModel user, Guid? groupId, Guid? categoryId, Guid? folderId, string fileId, string textSearch);

	[OperationContract]
	void ReplaceText(UserModel user, string fileId, string oldText, string newText);

	[OperationContract]
	ResponseModel CreateLetter(UserModel user, LetterCreateModel model);

	[OperationContract]
	List<LetterListItemModel> GetLetters(UserModel user);

	[OperationContract]
	ResponseModel DeleteLetter(UserModel user, Guid id);

	[OperationContract]
	LetterEditModel GetUpdateLetter(UserModel user, Guid letterId);

	[OperationContract]
	ResponseModel UpdateLetter(UserModel user, LetterEditModel model);

	[OperationContract]
	byte[] Download(UserModel user, Guid remoteFileId);

	[OperationContract]
	string CreateFileId(UserModel user, byte[] fileData);

	[OperationContract]
	ResponseModel CreateClientMoney(UserModel user, ClientMoneyModel model);

	[OperationContract]
	ResponseModel UpdateClientMoney(UserModel user, ClientMoneyModel model);

	[OperationContract]
	ResponseModel DeleteClientMoney(UserModel user, Guid clientMoneyId);

	[OperationContract]
	List<ClientMoneyModel> SearchClientMoney(UserModel user, bool searchAll);

	[OperationContract]
	List<ClientMoneyModel> SearchClientMoneyKey(UserModel user, DateTime date, string keyword);

	[OperationContract]
	ResponseModel ClearData(UserModel user, bool keep30days);

	[OperationContract]
	ResponseModel<List<ClipboardGroupConfigModel>> GetClipboardGroups(UserModel user);

	[OperationContract]
	ResponseModel<List<QRCodeGroupConfigModel>> GetQRCodeGroups(UserModel user);

	[OperationContract]
	ResponseModel<List<ClipboardConfigModel>> GetClipboards(UserModel user, int groupId);

	[OperationContract]
	ResponseModel<List<QRCodeConfigModel>> GetQRCodes(UserModel user, int groupId);

	[OperationContract]
	ResponseModel<List<ClipboardConfigModel>> SaveClipboards(UserModel user, int groupId, List<ClipboardConfigModel> clipboards);

	[OperationContract]
	ResponseModel<List<QRCodeConfigModel>> SaveQRCodes(UserModel user, int groupId, List<QRCodeConfigModel> qrCodes);

	[OperationContract]
	ResponseModel SaveQRCodeGroup(UserModel user, QRCodeGroupConfigModel model);

	[OperationContract]
	ResponseModel DeleteQRCodeGroup(UserModel user, int id);
}
