using System;
using System.Collections.Generic;
using Models.Interfaces.Core;
using Models.Models.Core;
using Models.Models.Info;
using Models.Models.Utility;

namespace Models.Interfaces.Utility;

public interface IUtilityLetterBusiness
{
	Action<string> ShowMessage { get; set; }

	void Init(IFormOwner owner);

	void CreateLetter(UserModel user, LetterCreateModel model, string filePath, Action complete);

	void DeleteLetter(UserModel user, List<LetterListItemModel> deleteList, Action complete);

	void UpdateLetter(UserModel user, LetterEditModel model, string filePath, Action complete);

	void DownloadFile(string filePath, LetterEditModel model, Action<string> complete);

	List<LetterListItemModel> GetLetters(UserModel user);

	LetterEditModel GetUpdateLetter(UserModel user, Guid letterId);

	ResponseModel<string[][]> LoadExcelData(string filePath);

	byte[] Download(UserModel user, Guid remoteFileId);

	List<LetterButtonModel> GetButtonLetters(UserModel user);

	List<InfoBranchModel> GetBranchInfos(UserModel user);

	List<InfoPersonalModel> GetPersonalInfos(UserModel user);

	void GenerateDocument(UserModel user, LetterButtonModel letterButton, DocxGenerateList generateList, Action<bool> complete, Action<string> lbReportText);

	void CancelLoading();

	void CreateButtonTemplate(UserModel user, LetterCreateModel buttonCreate, Action<LetterButtonModel> result);
}
