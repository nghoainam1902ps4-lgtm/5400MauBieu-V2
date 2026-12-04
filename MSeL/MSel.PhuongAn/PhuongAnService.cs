using System;
using System.Collections.Generic;
using System.Linq;
using Models.Entities;
using Models.Enums;
using Models.Interfaces.PhuongAn;
using Models.Models.Core;
using Models.PhuongAn;

namespace MSel.PhuongAn;

public class PhuongAnService : SecurityService, IPhuongAnService
{
	private readonly IPhuongAnRepository _repository;

	public PhuongAnService(IPhuongAnRepository repository)
	{
		_repository = repository;
	}

	public List<PaTemplateModel> GetTemplates(UserModel user, bool includeHidden)
	{
		return _repository.GetTemplates(user, includeHidden);
	}

	public PaTemplateModel GetTemplate(UserModel user, Guid id)
	{
		return _repository.GetTemplate(user, id);
	}

	public List<PaTemplateModel> GetTemplatesForFolder(UserModel user, Guid folderId)
	{
		return _repository.GetTemplatesForFolder(user, folderId);
	}

	public bool ExistsTemplateCode(UserModel user, string code, Guid exceptId)
	{
		return _repository.ExistsTemplateCode(user, code, exceptId);
	}

	public ResponseModel<PaTemplateModel> SaveTemplate(UserModel user, PaTemplateModel model)
	{
		ResponseModel<PaTemplateModel> response = new ResponseModel<PaTemplateModel>();
		List<string> errors = new List<string>();
		if (string.IsNullOrWhiteSpace(model.Title))
		{
			errors.Add("Chưa nhập tên mẫu phương án.");
		}
		if (string.IsNullOrWhiteSpace(model.Code))
		{
			errors.Add("Chưa nhập mã mẫu phương án.");
		}
		else if (_repository.ExistsTemplateCode(user, model.Code.Trim(), model.Id))
		{
			errors.Add("Mã mẫu \"" + model.Code.Trim() + "\" đã có.");
		}
		try
		{
			if (PaSheet.IsSheet(model.Definition))
			{
				errors.AddRange(PaSheetDocx.Validate(PaSheet.Deserialize(model.Definition)));
			}
			else
			{
				errors.Add("Mẫu phương án không phải bảng tính.");
			}
		}
		catch (PaFormulaException ex)
		{
			errors.Add(ex.Message);
		}
		if (errors.Count > 0)
		{
			response.Status = Status.Fail;
			response.Message = string.Join(Environment.NewLine, errors.Distinct().ToArray());
			return response;
		}
		return _repository.SaveTemplate(user, model);
	}

	public ResponseModel DeleteTemplate(UserModel user, Guid id)
	{
		return _repository.DeleteTemplate(user, id);
	}

	public ResponseModel SetTemplateVisible(UserModel user, Guid id, bool isShow)
	{
		return _repository.SetTemplateVisible(user, id, isShow);
	}

	public List<PaFolderOption> GetFolderOptions(UserModel user)
	{
		return _repository.GetFolderOptions(user);
	}

	public List<string> GetDataNames(UserModel user, List<Guid> folderIds)
	{
		return _repository.GetDataNames(user, folderIds);
	}

	public List<PaInstanceModel> GetInstances(UserModel user, Guid clientId, Guid? assetId)
	{
		return _repository.GetInstances(user, clientId, assetId);
	}

	public List<PaInstanceSource> GetInstanceSources(UserModel user)
	{
		return _repository.GetInstanceSources(user);
	}

	public PaInstanceModel GetInstance(UserModel user, Guid id)
	{
		return _repository.GetInstance(user, id);
	}

	public PaInstanceModel GetActiveInstance(UserModel user, Guid clientId, Guid? assetId)
	{
		return _repository.GetActiveInstance(user, clientId, assetId);
	}

	public ResponseModel<PaInstanceModel> SaveInstance(UserModel user, PaInstanceModel model)
	{
		if (model.ClientId == Guid.Empty)
		{
			return new ResponseModel<PaInstanceModel> { Message = "Hồ sơ chưa được lưu, hãy lưu hồ sơ trước khi lập phương án." };
		}
		if (string.IsNullOrWhiteSpace(model.Title))
		{
			return new ResponseModel<PaInstanceModel> { Message = "Chưa nhập tên phương án." };
		}
		return _repository.SaveInstance(user, model);
	}

	public ResponseModel DeleteInstance(UserModel user, Guid id)
	{
		return _repository.DeleteInstance(user, id);
	}

	public ResponseModel<PaMergeReport> MergeSynced(UserModel user, List<PA_TemplateEntity> templates, List<PA_TemplateFolderEntity> folders)
	{
		return _repository.MergeSynced(user, templates, folders);
	}
}
