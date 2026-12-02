using System;
using System.Collections.Generic;
using System.IO;
using Models.Interfaces.Core;
using Models.Models.Core;
using Models.Models.Update;

namespace Models.Interfaces.Main;

public interface IMainImportBusiness
{
	Action<string> ShowMessage { get; set; }

	void Init(IFormOwner owner, UserModel user);

	void CheckFileRequire(string folderApp, Action<IEnumerable<UpdateFreeItemModel>> complete, Action<ResponseModel> success);

	void Import(string fileApp, FileInfo[] fileDatas, Action complete, Action<UpdateFreeItemModel, UpdateFreeItemModel> report);

	void UploadFileDuAn(string folderProject, Action<int, object> report);

	void DeleteAll(UserModel user, Action<ResponseModel> complete);
}
