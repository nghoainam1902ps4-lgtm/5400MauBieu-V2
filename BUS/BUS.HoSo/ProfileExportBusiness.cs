using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using Newtonsoft.Json;
using Ninject;
using Ninject.Parameters;
using Models.Enums;
using Models.Helpers;
using Models.Interfaces.Core;
using Models.Interfaces.Profile;
using Models.Models.Client.Export;
using Models.Models.Core;
using Models.ResourceFiles.Messages;
using Models.ResourceFiles.Profile;

namespace BUS.HoSo;

public class ProfileExportBusiness : IProfileExportBusiness
{
	private IProfileService _profileService;

	public ProfileExportBusiness(IProfileService profileService)
	{
		_profileService = profileService;
	}

	public void Export(IFormOwner owner, UserModel user, Guid? clientId, Action<ResponseModel<string>> completed)
	{
		if (!clientId.HasValue || clientId == Guid.Empty)
		{
			completed?.Invoke(new ResponseModel<string>
			{
				Status = Status.Fail,
				Message = ProfileRes.Export_MustSave
			});
			return;
		}
		ISaveFileDialog sfd = MauBieuIoc.Kernel.Get<ISaveFileDialog>(new IParameter[0]).Init("Backup file (*.bk)|*.bk", "bk", true, true);
		sfd.FileName = $"{DateTime.Now.Year}-{DateTime.Now.Month}-{DateTime.Now.Day}-{DateTime.Now.Hour}-{DateTime.Now.Minute}-{DateTime.Now.Second}";
		if (!sfd.ShowDialog())
		{
			return;
		}
		IProcessForm processForm = MauBieuIoc.Kernel.Get<IProcessForm>(new IParameter[0]).Init(owner);
		processForm.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			ResponseModel<string> responseModel = new ResponseModel<string>();
			try
			{
				ClientInfoModel clientExport = _profileService.GetClientExport(user, clientId.Value);
				ClientExportModel value = new ClientExportModel
				{
					IsApcEnter = true,
					Clients = new List<ClientInfoModel> { clientExport }
				};
				using (StreamWriter streamWriter = new StreamWriter(sfd.FileName, append: false))
				{
					streamWriter.Write(JsonConvert.SerializeObject(value, Formatting.Indented));
				}
				responseModel.Data = sfd.FileName;
				responseModel.Status = Status.Success;
			}
			catch (Exception ex)
			{
				responseModel.Status = Status.Fail;
				responseModel.Message = Res_Warning.SystemError + Environment.NewLine + ex.Message;
			}
			eLoading.Result = responseModel;
		};
		processForm.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			ResponseModel<string> obj = eLoading.Result as ResponseModel<string>;
			completed?.Invoke(obj);
		};
		processForm.RunWorkerAsync();
	}
}
