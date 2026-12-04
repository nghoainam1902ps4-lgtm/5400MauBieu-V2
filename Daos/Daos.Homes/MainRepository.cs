using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;
using Dapper.Contrib.Extensions;
using Models.Entities;
using Models.Enums;
using Models.Extensions;
using Models.Helpers;
using Models.Interfaces.Main;
using Models.Interfaces.Server;
using Models.Models.Core;
using Models.Models.Main;
using Models.ResourceFiles.Main;
using Models.ResourceFiles.Messages;

namespace Daos.Homes;

public class MainRepository : BaseRepository, IMainRepository
{
	public MainRepository(IConnection connection)
		: base(connection)
	{
	}

	public ResponseModel UpdateAppSetting(UserModel user, HanlderSettingModel model)
	{
		ResponseModel responseModel = new ResponseModel();
		UpdateEntity(user, MainRes.AppSetting_UpdateTime, model.UpdateTime);
		UpdateEntity(user, MainRes.AppSetting_CheckUpdateInternal, model.CheckUpdateInternal);
		UpdateEntity(user, MainRes.AppSetting_HideMenuSync, model.HideMenuSync ? "1" : "0");
		UpdateEntity(user, MainRes.AppSetting_ReadTextSpecial, model.ReadTextSpecial ? "1" : "0");
		UpdateEntity(user, MainRes.AppSetting_ReadTextSpecial1, model.ReadTextSpecial1 ? "1" : "0");
		UpdateEntity(user, MainRes.AppSetting_IsSetupFileName, model.IsSetupFileName ? "1" : "0");
		UpdateEntity(user, MainRes.AppSetting_SetupFileName, model.SetupFileName);
		responseModel.Status = Status.Success;
		responseModel.Message = Res_Messages.UpdateSuccess;
		return responseModel;
	}

	public ResponseModel UpdateAppName(UserModel user, string appName)
	{
		ResponseModel responseModel = new ResponseModel();
		if (!string.IsNullOrWhiteSpace(appName))
		{
			UpdateEntity(user, MainRes.AppSetting_AppTitle, appName);
		}
		responseModel.Status = Status.Success;
		responseModel.Message = Res_Messages.UpdateSuccess;
		return responseModel;
	}

	public ResponseModel<List<ObjectModel>> ExecureQuery(UserModel user, string query)
	{
		ResponseModel<List<ObjectModel>> responseModel = new ResponseModel<List<ObjectModel>>();
		try
		{
			List<object> list = new List<object>();
			if (BaseRepository.IsProcessing)
			{
				responseModel.Status = Status.Existed;
				responseModel.Message = "Có một luồng khác đang thực thi dữ liệu, câu lệnh tạm hoãn thực thi!";
				return responseModel;
			}
			using (IDbConnection cnn = OpenDb())
			{
				if (query.Trim().ToUpper().StartsWith("INSERT") || query.Trim().ToUpper().StartsWith("UPDATE") || query.Trim().ToUpper().StartsWith("DELETE"))
				{
					int num = cnn.Execute(query, null, null, null, null);
					responseModel.Status = Status.Success;
					responseModel.Data = new List<ObjectModel>
					{
						new ObjectModel { ["Số dòng ảnh hưởng"] = num.ToString() }
					};
					return responseModel;
				}
				list = cnn.Query<object>(query, null, null, buffered: true, null, null).ToList();
			}
			if (list != null && list.Count > 0)
			{
				string json = JsonHelper.Serialize(list);
				responseModel.Data = JsonHelper.Deserialize<List<ObjectModel>>(json);
				responseModel.Status = Status.Success;
				return responseModel;
			}
			responseModel.Data = new List<ObjectModel>();
			ObjectModel item = new ObjectModel { ["Message"] = "Thực thi thành công (không có dữ liệu trả về)!" };
			responseModel.Status = Status.Success;
			responseModel.Data.Add(item);
			return responseModel;
		}
		catch (Exception ex)
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = ex.Message;
			return responseModel;
		}
	}

	public string GetApptitle(UserModel user)
	{
		return GetSettingValue(MainRes.AppSetting_AppTitle);
	}

	public string GetLinkUpdate(UserModel user)
	{
		return GetSettingValue(MainRes.AppSetting_LinkUpdate);
	}

	public int GetSiteIdSelected(UserModel user)
	{
		int.TryParse(GetSettingValue(MainRes.AppSetting_SiteIdSelected), out var result);
		return result;
	}

	public bool SetSiteIdSelected(UserModel user, int siteIdSelected)
	{
		UpdateEntity(user, MainRes.AppSetting_SiteIdSelected, siteIdSelected.ToString());
		return true;
	}

	public HanlderSettingModel GetAppSetting(UserModel user)
	{
		return new HanlderSettingModel
		{
			BranchName = GetSettingValue(MainRes.AppSetting_AppTitle),
			UpdateTime = GetSettingValue(MainRes.AppSetting_UpdateTime),
			CheckUpdateInternal = GetSettingValue(MainRes.AppSetting_CheckUpdateInternal),
			CheckUpdateTimer = GetCheckUpdateTimer(user),
			HideMenuSync = GetHideMenuSync(user),
			ReadTextSpecial = GetReadTextSpecial(user),
			ReadTextSpecial1 = GetReadTextSpecial1(user),
			IsSetupFileName = GetIsSetupFileName(user),
			SetupFileName = GetSetupFileName(user)
		};
	}

	public LicenceInfoModel GetKey(UserModel user, string clientId)
	{
		try
		{
			LicenceInfoModel result = null;
			using IDbConnection cnn = OpenDb();
			Licence_LicenceEntity licence_LicenceEntity = cnn.QueryFirstOrDefault<Licence_LicenceEntity>("\r\n                    select *\r\n                    from Licence_Licences\r\n                    where ClientId = @p0\r\n                    order by CreatedTime desc limit 1\r\n                ", new
			{
				p0 = clientId
			}, null, null, null);
			if (licence_LicenceEntity != null)
			{
				result = new LicenceInfoModel
				{
					ClientId = licence_LicenceEntity.ClientId,
					Key = licence_LicenceEntity.Key,
					Checksum = licence_LicenceEntity.Checksum,
					CreatedTime = licence_LicenceEntity.CreatedTime
				};
			}
			return result;
		}
		catch
		{
			return null;
		}
	}

	public ResponseModel SetKey(string clientId, string keyData)
	{
		ResponseModel responseModel = new ResponseModel();
		try
		{
			using IDbConnection dbConnection = OpenDb();
			Licence_LicenceEntity licence_LicenceEntity = dbConnection.QueryFirstOrDefault<Licence_LicenceEntity>("\r\n                    select *\r\n                    from Licence_Licences\r\n                    where ClientId = @p0\r\n                    order by CreatedTime desc limit 1\r\n                ", new
			{
				p0 = clientId
			}, null, null, null);
			if (licence_LicenceEntity == null)
			{
				dbConnection.Execute("DELETE FROM Licence_Licences", null, null, null, null);
				licence_LicenceEntity = new Licence_LicenceEntity
				{
					Id = Guid.NewGuid(),
					Checksum = null,
					ClientId = clientId,
					CreatedTime = DateTime.Now,
					UpdatedTime = DateTime.Now,
					Key = keyData
				};
				dbConnection.Insert(licence_LicenceEntity, null, null);
			}
			else
			{
				licence_LicenceEntity.Key = keyData;
				licence_LicenceEntity.UpdatedTime = DateTime.Now;
				dbConnection.Update(licence_LicenceEntity, null, null);
			}
			responseModel.Status = Status.Success;
			return responseModel;
		}
		catch (Exception ex)
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = ex.Message;
			return responseModel;
		}
	}

	public string GetTimeUpdate(UserModel user)
	{
		return GetSettingValue(MainRes.AppSetting_UpdateTime);
	}

	public void SetupUpdate(UserModel user, string text, bool autoUpdate)
	{
		UpdateEntity(user, MainRes.AppSetting_LinkUpdate, text);
		UpdateEntity(user, MainRes.AppSetting_AutoUpdate, autoUpdate ? "1" : "0");
	}

	public bool? GetAutoUpdate(UserModel user)
	{
		string settingValue = GetSettingValue(MainRes.AppSetting_AutoUpdate);
		if (!string.IsNullOrEmpty(settingValue))
		{
			return settingValue == "1";
		}
		return null;
	}

	public float? GetProfileFontSize(UserModel user)
	{
		string settingValue = GetSettingValue(MainRes.AppSetting_ProfileSize);
		if (!string.IsNullOrEmpty(settingValue) && float.TryParse(settingValue, out var result))
		{
			return result;
		}
		return null;
	}

	public void UpdateProfileFontSize(UserModel user, float fontSize)
	{
		UpdateEntity(user, MainRes.AppSetting_ProfileSize, fontSize.ToString());
	}

	public bool GetProfileIsAutoPrint(UserModel user)
	{
		string settingValue = GetSettingValue(MainRes.AppSetting_IsAutoPrint);
		if (!string.IsNullOrEmpty(settingValue) && bool.TryParse(settingValue, out var result))
		{
			return result;
		}
		return false;
	}

	public void UpdateProfileIsAutoPrint(UserModel user, bool isAutoPrint)
	{
		UpdateEntity(user, MainRes.AppSetting_IsAutoPrint, isAutoPrint.ToString());
	}

	public List<PrinterConfigModel> GetPrinterListConfig(UserModel user)
	{
		string settingValue = GetSettingValue(MainRes.AppSetting_PrinterListConfig);
		if (settingValue.IsNotNullAndWhiteSpace())
		{
			return JsonHelper.Deserialize<List<PrinterConfigModel>>(settingValue);
		}
		return null;
	}

	public void UpdatePrinterListConfig(UserModel user, List<PrinterConfigModel> models)
	{
		UpdateEntity(user, MainRes.AppSetting_PrinterListConfig, JsonHelper.Serialize(models));
	}

	private void UpdateEntity(UserModel user, string key, string value)
	{
		using IDbConnection dbConnection = OpenDb();
		App_SettingEnity app_SettingEnity = dbConnection.QueryFirstOrDefault<App_SettingEnity>("\r\n                select * from App_Settings where [Key] = @p0 limit 1\r\n            ", new
		{
			p0 = key
		}, null, null, null);
		if (app_SettingEnity == null)
		{
			app_SettingEnity = new App_SettingEnity
			{
				Id = Guid.NewGuid(),
				SiteId = user.SiteId,
				Key = key,
				Value = value,
				CreatedBy = user.Id,
				CreatedTime = DateTime.Now
			};
			dbConnection.Insert(app_SettingEnity, null, null);
		}
		else
		{
			app_SettingEnity.Value = value;
			app_SettingEnity.UpdatedTime = DateTime.Now;
			dbConnection.Update(app_SettingEnity, null, null);
		}
	}

	private string GetSettingValue(string key)
	{
		try
		{
			using IDbConnection cnn = OpenDb();
			App_SettingEnity app_SettingEnity = cnn.QueryFirstOrDefault<App_SettingEnity>("\r\n                    select * from App_Settings where [Key] = @key limit 1\r\n                ", new { key }, null, null, null);
			string result = null;
			if (app_SettingEnity != null)
			{
				result = app_SettingEnity.Value;
			}
			return result;
		}
		catch
		{
			return null;
		}
	}

	public void UpdateLastAccess(UserModel user, string apcCode)
	{
		try
		{
			using IDbConnection dbConnection = OpenDb();
			bool flag = false;
			App_SettingEnity app_SettingEnity = dbConnection.QueryFirstOrDefault<App_SettingEnity>("\r\n                select * from App_Settings where [Key] = @p0 \r\n                AND Value like @p1\r\n                limit 1\r\n            ", new
			{
				p0 = MainRes.AppSetting_LastAccess,
				p1 = "%" + apcCode + "%"
			}, null, null, null);
			if (app_SettingEnity != null)
			{
				if (app_SettingEnity.Value != null)
				{
					if (long.TryParse(app_SettingEnity.Value.Replace(apcCode, ""), out var result))
					{
						if (DateTime.Now > DateTime.FromFileTimeUtc(result).AddHours(-1.0))
						{
							app_SettingEnity.Value = apcCode + DateTime.Now.ToFileTimeUtc();
							app_SettingEnity.UpdatedTime = DateTime.Now;
							dbConnection.Update(app_SettingEnity, null, null);
						}
					}
					else
					{
						flag = true;
						dbConnection.Delete(app_SettingEnity, null, null);
					}
				}
			}
			else
			{
				dbConnection.Execute("DELETE FROM App_Settings WHERE Key = @p0", new
				{
					p0 = MainRes.AppSetting_LastAccess
				}, null, null, null);
				flag = true;
			}
			if (flag)
			{
				app_SettingEnity = new App_SettingEnity
				{
					CreatedBy = user.Id,
					CreatedTime = DateTime.Now,
					Id = Guid.NewGuid(),
					Key = MainRes.AppSetting_LastAccess,
					Value = apcCode + DateTime.Now.ToFileTimeUtc()
				};
				dbConnection.Insert(app_SettingEnity, null, null);
			}
		}
		catch
		{
		}
	}

	public ResponseModel ManualUpdateLassAccess(UserModel user, string apcCode, DateTime time)
	{
		ResponseModel responseModel = new ResponseModel();
		try
		{
			using IDbConnection dbConnection = OpenDb();
			if (DateTime.Now.AddHours(4.0) > time && DateTime.Now.AddMinutes(-5.0) < time)
			{
				App_SettingEnity app_SettingEnity = dbConnection.QueryFirstOrDefault<App_SettingEnity>("\r\n                            select * from App_Settings where [Key] = @p0 \r\n                            AND Value like @p1\r\n                            limit 1\r\n                            ", new
				{
					p0 = MainRes.AppSetting_LastAccess,
					p1 = "%" + apcCode + "%"
				}, null, null, null);
				bool flag = false;
				if (app_SettingEnity != null)
				{
					if (app_SettingEnity.Value != null)
					{
						if (long.TryParse(app_SettingEnity.Value.Replace(apcCode, ""), out var _))
						{
							app_SettingEnity.Value = apcCode + DateTime.Now.ToFileTimeUtc();
							app_SettingEnity.UpdatedTime = DateTime.Now;
							dbConnection.Update(app_SettingEnity, null, null);
						}
						else
						{
							flag = true;
							dbConnection.Delete(app_SettingEnity, null, null);
						}
					}
				}
				else
				{
					dbConnection.Execute("DELETE FROM App_Settings WHERE Key = @p0", new
					{
						p0 = MainRes.AppSetting_LastAccess
					}, null, null, null);
					flag = true;
				}
				if (flag)
				{
					app_SettingEnity = new App_SettingEnity
					{
						CreatedBy = user.Id,
						CreatedTime = DateTime.Now,
						Id = Guid.NewGuid(),
						Key = MainRes.AppSetting_LastAccess,
						Value = apcCode + DateTime.Now.ToFileTimeUtc()
					};
					dbConnection.Insert(app_SettingEnity, null, null);
				}
				responseModel.Status = Status.Success;
				return responseModel;
			}
			responseModel.Status = Status.Fail;
			responseModel.Message = "Đã quá thời gian thực hiện, vui lòng thực hiện lại với mã mới!";
			return responseModel;
		}
		catch (Exception ex)
		{
			responseModel.Status = Status.Fail;
			responseModel.Message += ex.Message;
			return responseModel;
		}
	}

	public ResponseModel CheckLastAccess(UserModel user, string apcCode)
	{
		ResponseModel responseModel = new ResponseModel();
		using (IDbConnection dbConnection = OpenDb())
		{
			bool flag = false;
			App_SettingEnity app_SettingEnity = null;
			try
			{
				app_SettingEnity = dbConnection.QueryFirstOrDefault<App_SettingEnity>("\r\n                        select * from App_Settings where [Key] = @p0 \r\n                        AND Value like @p1\r\n                        limit 1\r\n                    ", new
				{
					p0 = MainRes.AppSetting_LastAccess,
					p1 = "%" + apcCode + "%"
				}, null, null, null);
			}
			catch
			{
				return null;
			}
			if (app_SettingEnity != null)
			{
				if (app_SettingEnity.Value != null)
				{
					if (app_SettingEnity.Value.StartsWith(apcCode))
					{
						DateTime dateTime = DateTime.FromFileTimeUtc(long.Parse(app_SettingEnity.Value.Replace(apcCode, "")));
						if (DateTime.Now < dateTime.AddHours(-5.0))
						{
							responseModel.Status = Status.Fail;
							responseModel.Message = MainRes.ErrorTime;
						}
						else
						{
							responseModel.Status = Status.Success;
						}
					}
					else
					{
						flag = true;
						dbConnection.Delete(app_SettingEnity, null, null);
					}
				}
				else
				{
					responseModel.Status = Status.Fail;
					responseModel.Message = MainRes.ErrorTime;
				}
			}
			else
			{
				flag = true;
			}
			if (flag)
			{
				dbConnection.Insert(new App_SettingEnity
				{
					Id = Guid.NewGuid(),
					SiteId = user.SiteId,
					CreatedBy = user.Id,
					CreatedTime = DateTime.Now,
					Key = MainRes.AppSetting_LastAccess,
					Value = apcCode + DateTime.Now.ToFileTimeUtc()
				}, null, null);
				responseModel.Status = Status.Success;
			}
		}
		return responseModel;
	}

	public ResponseModel DeleteData(DeleteDataModel model)
	{
		ResponseModel responseModel = new ResponseModel();
		using (IDbConnection cnn = OpenDb())
		{
			if (model.DeleteCustomer)
			{
				cnn.Execute("\r\n                    Delete from Client_ClientInfo;\r\n                    Delete from Client_AttributeValues;\r\n                    Delete from Client_Assets;\r\n                    Delete from Client_AssetAttributeValues;\r\n                ", null, null, null, null);
				Daos.PhuongAn.PhuongAnSchema.DeleteOrphanInstances(cnn);
			}
			if (model.DeleteFolder)
			{
				cnn.Execute("\r\n                    Delete from Template_Groups;\r\n                    Delete from Template_Folders;\r\n                    Delete from Template_Assets;\r\n                    Delete from Template_Attributes;\r\n                    Delete from Template_Documents;\r\n                    Delete from Template_Categories;\r\n                    Delete from Template_AssetCategories;\r\n                    Delete from Template_AssetAttributes;\r\n                    Delete from File_Folders;\r\n                    Delete from File_Files;\r\n                    Delete from Client_AssetAttributes;\r\n                    Delete from Client_Attributes;\r\n                    Delete from Client_AttributeSearchs;\r\n                    Delete from Client_Import_Attributes;\r\n                ", null, null, null, null);
			}
			if (model.DeleteGeneral)
			{
				cnn.Execute("\r\n                    Delete from Info_Generals;\r\n                    Delete from Info_Ref_Generals;\r\n                ", null, null, null, null);
			}
			if (model.DeleteBranche)
			{
				cnn.Execute("\r\n                    Delete from Info_Branches;\r\n                    Delete from Info_Ref_Branches;\r\n                    ", null, null, null, null);
			}
			if (model.DeletePersonal)
			{
				cnn.Execute("\r\n                    Delete from Info_Personals;\r\n                    Delete from Info_Ref_Personals;\r\n                    ", null, null, null, null);
			}
			if (model.DeleteNote)
			{
				cnn.Execute("Delete from Utility_Notes", null, null, null, null);
			}
			cnn.Execute("vacuum", null, null, null, null);
		}
		responseModel.Status = Status.Success;
		responseModel.Message = Res_Messages.DeleteSuccess;
		return responseModel;
	}

	public void UpdateShowType(UserModel user, int showType)
	{
		UpdateEntity(user, MainRes.AppSetting_ShowTab, showType.ToString());
	}

	public bool GetShowType(UserModel user)
	{
		string settingValue = GetSettingValue(MainRes.AppSetting_ShowTab);
		if (!string.IsNullOrEmpty(settingValue) && int.TryParse(settingValue, out var result))
		{
			return result == 1;
		}
		return false;
	}

	public bool GetCheckUpdateInternal(UserModel user)
	{
		string settingValue = GetSettingValue(MainRes.AppSetting_CheckUpdateInternal);
		if (!string.IsNullOrEmpty(settingValue) && int.TryParse(settingValue, out var result))
		{
			return result == 1;
		}
		return false;
	}

	public void Clean(UserModel user)
	{
		using IDbConnection cnn = OpenDb();
		cnn.Execute("vacuum", null, null, null, null);
	}

	public void ShowAgreementForm(UserModel user, int value)
	{
		UpdateEntity(user, MainRes.AppSetting_ShowAgreementForm, value.ToString());
	}

	public bool GetShowAgreementForm(UserModel user)
	{
		string settingValue = GetSettingValue(MainRes.AppSetting_ShowAgreementForm);
		if (!string.IsNullOrEmpty(settingValue) && int.TryParse(settingValue, out var result))
		{
			return result == 1;
		}
		return false;
	}

	public void UpdateCheckTimer(UserModel user, int timer)
	{
		UpdateEntity(user, MainRes.AppSetting_CheckUpdateTimer, timer.ToString());
	}

	public int GetCheckUpdateTimer(UserModel user)
	{
		string settingValue = GetSettingValue(MainRes.AppSetting_CheckUpdateTimer);
		if (!string.IsNullOrEmpty(settingValue) && int.TryParse(settingValue, out var result))
		{
			return result;
		}
		return 3600000;
	}

	public int GetTimeForClean(UserModel user)
	{
		string settingValue = GetSettingValue(MainRes.AppSetting_TimeForClean);
		if (!string.IsNullOrEmpty(settingValue))
		{
			return int.Parse(settingValue);
		}
		return -1;
	}

	public bool GetHideMenuSync(UserModel user)
	{
		string settingValue = GetSettingValue(MainRes.AppSetting_HideMenuSync);
		if (!string.IsNullOrEmpty(settingValue))
		{
			return settingValue == "1";
		}
		return false;
	}

	public bool GetReadTextSpecial(UserModel user)
	{
		string settingValue = GetSettingValue(MainRes.AppSetting_ReadTextSpecial);
		if (!string.IsNullOrEmpty(settingValue))
		{
			return settingValue == "1";
		}
		return false;
	}

	public bool GetReadTextSpecial1(UserModel user)
	{
		string settingValue = GetSettingValue(MainRes.AppSetting_ReadTextSpecial1);
		if (!string.IsNullOrEmpty(settingValue))
		{
			return settingValue == "1";
		}
		return false;
	}

	public bool GetIsSetupFileName(UserModel user)
	{
		string settingValue = GetSettingValue(MainRes.AppSetting_IsSetupFileName);
		if (!string.IsNullOrEmpty(settingValue))
		{
			return settingValue == "1";
		}
		return false;
	}

	public string GetSetupFileName(UserModel user)
	{
		return GetSettingValue(MainRes.AppSetting_SetupFileName);
	}

	public string GetChatConfig(UserModel user)
	{
		return GetSettingValue(MainRes.AppSetting_ChatConfig);
	}

	public bool SetChatConfig(UserModel user, string jsonConfig)
	{
		UpdateEntity(user, MainRes.AppSetting_ChatConfig, jsonConfig);
		return true;
	}

	public List<ClipboardConfigModel> GetClipboardConfig(UserModel user)
	{
		using IDbConnection cnn = OpenDb();
		return cnn.Query<ClipboardConfigModel>("\r\n                SELECT \r\n                CLIP.Id\r\n                , CLIPGROUP.GroupCode\r\n                , CLIP.OutSiteCode\r\n                , CLIP.InsiteCode\r\n                FROM \r\n                App_ClipboardOption CLIP\r\n                INNER JOIN App_ClipboardGroupOption CLIPGROUP ON CLIP.GroupId = CLIPGROUP.Id\r\n                ", null, null, buffered: true, null, null).ToList();
	}

	public List<QRCodeConfigModel> GetQRCodeConfig(UserModel user)
	{
		using IDbConnection cnn = OpenDb();
		List<QRCodeConfigModel> source = cnn.Query<QRCodeConfigModel>("\r\n                SELECT \r\n                QR.Id\r\n                , QRGROUP.Id GroupId\r\n                , QRGROUP.GroupName\r\n                , QR.OutSiteCode\r\n                , QR.InsiteCode\r\n                FROM \r\n                App_QRCodeOption QR\r\n                INNER JOIN App_QRCodeGroupOption QRGROUP ON QR.GroupId = QRGROUP.Id\r\n                ", null, null, buffered: true, null, null).ToList();
		foreach (IGrouping<int, QRCodeConfigModel> item in (from q in source
			group q by q.GroupId).ToList())
		{
			List<QRCodeConfigModel> list = item.OrderBy((QRCodeConfigModel q) => q.Id).ToList();
			int num = 0;
			foreach (QRCodeConfigModel item2 in list)
			{
				item2.Index = num;
				num++;
			}
		}
		return (from q in source
			orderby q.GroupId, q.Index
			select q).ToList();
	}

	public ResponseModel FixClientAttributes(UserModel user)
	{
		ResponseModel result = new ResponseModel(Status.Success);
		using IDbConnection dbConnection = OpenDb();
		List<string> list = dbConnection.Query<string>("SELECT Title FROM Client_Attributes ca GROUP BY Title HAVING COUNT(Title) > 1  ORDER BY TITLE", null, null, buffered: true, null, null).ToList();
		List<ClientAttributeSearchEntity> list2 = dbConnection.Query<ClientAttributeSearchEntity>("SELECT * FROM Client_AttributeSearchs cas", null, null, buffered: true, null, null).ToList();
		if (list != null && list.Count > 0)
		{
			foreach (string item in list)
			{
				List<ClientAttributeEntity> list3 = dbConnection.Query<ClientAttributeEntity>("SELECT  * FROM Client_Attributes ca WHERE Title = @p0 ORDER BY CreatedTime DESC", new DataParam(item), null, buffered: true, null, null).ToList();
				ClientAttributeEntity clientAttributeEntity = null;
				int num = 0;
				foreach (ClientAttributeEntity attr in list3)
				{
					if (list2.Exists((ClientAttributeSearchEntity q) => q.AttributeId == attr.Id))
					{
						clientAttributeEntity = attr;
						break;
					}
					int num2 = dbConnection.QueryFirst<int>("SELECT COUNT(*)  FROM Client_AttributeValues cav  WHERE AttributeId = @p0", new DataParam(attr.Id), null, null, null);
					if (num2 > num)
					{
						num = num2;
						clientAttributeEntity = attr;
					}
				}
				if (clientAttributeEntity == null)
				{
					clientAttributeEntity = list3[0];
				}
				foreach (ClientAttributeEntity item2 in list3)
				{
					if (item2.Id != clientAttributeEntity.Id)
					{
						dbConnection.Execute("UPDATE Client_AttributeValues SET AttributeId = @p0 WHERE AttributeId = @p1", new DataParam(clientAttributeEntity.Id, item2.Id), null, null, null);
						dbConnection.Delete(item2, null, null);
					}
				}
			}
			return result;
		}
		return result;
	}

	public ResponseModel FixClientAttributesSearch(UserModel user)
	{
		ResponseModel result = new ResponseModel(Status.Success);
		using IDbConnection cnn = OpenDb();
		List<ClientAttributeEntity> list = cnn.Query<ClientAttributeEntity>("SELECT ca.* \r\n                            FROM \r\n                            Client_AttributeSearchs cas \r\n                            INNER JOIN Client_Attributes ca ON ca.Title = cas.Title \r\n                            WHERE\r\n                            cas.AttributeId != ca.Id ", null, null, buffered: true, null, null).ToList();
		if (list != null && list.Count > 0)
		{
			foreach (ClientAttributeEntity item in list)
			{
				cnn.Execute("UPDATE Client_AttributeSearchs SET AttributeId = @p0 WHERE Title = @p1", new DataParam(item.Id, item.Title), null, null, null);
			}
		}
		return result;
	}

	public ResponseModel FixCreateByInfo(UserModel user)
	{
		ResponseModel result = new ResponseModel(Status.Success);
		using IDbConnection cnn = OpenDb();
		cnn.Execute("UPDATE Client_ClientInfo SET CreatedBy = @p0, SiteId = @p1", new DataParam(user.Id, user.SiteId), null, null, null);
		cnn.Execute("UPDATE Client_Attributes SET CreatedBy = @p0, SiteId = @p1", new DataParam(user.Id, user.SiteId), null, null, null);
		cnn.Execute("UPDATE Template_Attributes SET CreatedBy = @p0, SiteId = @p1", new DataParam(user.Id, user.SiteId), null, null, null);
		cnn.Execute("UPDATE Client_AttributeValues SET CreatedBy = @p0, SiteId = @p1", new DataParam(user.Id, user.SiteId), null, null, null);
		cnn.Execute("UPDATE Client_Assets SET CreatedBy = @p0, SiteId = @p1", new DataParam(user.Id, user.SiteId), null, null, null);
		cnn.Execute("UPDATE Client_AssetAttributes SET CreatedBy = @p0, SiteId = @p1", new DataParam(user.Id, user.SiteId), null, null, null);
		cnn.Execute("UPDATE Client_AssetAttributeValues SET CreatedBy = @p0, SiteId = @p1", new DataParam(user.Id, user.SiteId), null, null, null);
		cnn.Execute("UPDATE Info_Generals SET CreatedBy = @p0, SiteId = @p1", new DataParam(user.Id, user.SiteId), null, null, null);
		cnn.Execute("UPDATE Info_Branches SET CreatedBy = @p0, SiteId = @p1", new DataParam(user.Id, user.SiteId), null, null, null);
		cnn.Execute("UPDATE Info_Personals SET CreatedBy = @p0, SiteId = @p1", new DataParam(user.Id, user.SiteId), null, null, null);
		cnn.Execute("UPDATE Info_Ref_Branches SET CreatedBy = @p0, SiteId = @p1", new DataParam(user.Id, user.SiteId), null, null, null);
		cnn.Execute("UPDATE Info_Ref_Generals SET CreatedBy = @p0, SiteId = @p1", new DataParam(user.Id, user.SiteId), null, null, null);
		cnn.Execute("UPDATE Info_Ref_Personals SET CreatedBy = @p0, SiteId = @p1", new DataParam(user.Id, user.SiteId), null, null, null);
		return result;
	}

	public ResponseModel<int> QueryUpdateAsset(UserModel user, QueryUpdateAssetOptionModel optionModel)
	{
		ResponseModel<int> responseModel = new ResponseModel<int>(Status.Success);
		using IDbConnection cnn = OpenDb();
		if (optionModel.QueryType == 0)
		{
			string text = "\r\n                    INSERT INTO Client_Assets (Id, SiteId, CategoryId, Position, CreatedTime, CreatedBy, ClientId, IsSelected, Title)\r\n                    SELECT \r\n                    hex(randomblob(16)) AS Id\r\n                    , cli.SiteId\r\n                    , tacat.Id AS CategoryId\r\n                    , 0 AS \"Position\"\r\n                    , DATE('now','localtime')\r\n                    , cli.CreatedBy\r\n                    , cli.Id AS ClientId\r\n                    , 1 AS IsSelected\r\n                    , tacat.Title || ' 1' AS Tilte\r\n                    FROM \r\n                    Template_AssetCategories tacat \r\n                    INNER JOIN Client_ClientInfo cli ON 1 = 1\r\n                    LEFT JOIN Client_Assets cas ON tacat.Id = cas.CategoryId AND cli.Id = cas.ClientId\r\n                    WHERE\r\n                    cas.Id IS NULL \r\n                    ";
			if (optionModel.AssetCategoryId.HasValue)
			{
				text += "AND tacat.Id = @p0\r\n";
			}
			if (optionModel.ClientId.HasValue)
			{
				text += "AND cli.Id = @p1";
			}
			int data = cnn.Execute(text, new
			{
				p0 = optionModel.AssetCategoryId.GetValueOrDefault(),
				p1 = optionModel.ClientId.GetValueOrDefault()
			}, null, null, null);
			responseModel.Data = data;
			return responseModel;
		}
		if (optionModel.QueryType == 1)
		{
			string text2 = "\r\n                        INSERT INTO Client_AssetAttributeValues (Id, SiteId, Value, CreatedTime, CreatedBy, AttributeId, AssetId)\r\n                        SELECT\r\n                        hex(randomblob(16)) AS Id\r\n                        , cav.SiteId\r\n                        , cav.Value\r\n                        , DATETIME('now','localtime')\r\n                        , cav.CreatedBy\r\n                        , caa.Id AS AttributeId\r\n                        , cas.Id AS AssetId\r\n                        FROM \r\n                        Client_Attributes ca\r\n                        INNER JOIN Client_AttributeValues cav ON ca.Id = cav.AttributeId\r\n                        INNER JOIN Client_AssetAttributes caa ON  ca.Title = caa.Title\r\n                        INNER JOIN Client_Assets cas ON caa.AssetCategoryId = cas.CategoryId AND cas.ClientId = cav.ClientId\r\n                        INNER JOIN Template_AssetCategories tacat ON cas.CategoryId = tacat.Id\r\n                        LEFT JOIN Client_AssetAttributeValues caav ON cas.Id = caav.AssetId AND caa.Id = caav.AttributeId\r\n                        WHERE caav.Id IS NULL\r\n                        ";
			if (optionModel.AssetCategoryId.HasValue)
			{
				text2 += "AND tacat.Id = @p0\r\n";
			}
			if (optionModel.ClientId.HasValue)
			{
				text2 += "AND cav.ClientId = @p1";
			}
			int data2 = cnn.Execute(text2, new
			{
				p0 = optionModel.AssetCategoryId.GetValueOrDefault(),
				p1 = optionModel.ClientId.GetValueOrDefault()
			}, null, null, null);
			responseModel.Data = data2;
			return responseModel;
		}
		return responseModel;
	}

	public ResponseModel CheckDatahealth(UserModel user)
	{
		ResponseModel responseModel = new ResponseModel(Status.Success);
		try
		{
			if (BaseRepository.IsProcessing)
			{
				responseModel.Status = Status.Existed;
				responseModel.Message = "Có một luồng khác đang thực thi dữ liệu, câu lệnh tạm hoãn thực thi!";
				return responseModel;
			}
			using IDbConnection cnn = OpenDb();
			if (cnn.QueryFirst<string>("SELECT integrity_check FROM pragma_integrity_check()", null, null, null, null).ToLower() == "ok")
			{
				return responseModel;
			}
			responseModel.Status = Status.Fail;
			responseModel.Message = "Dữ liệu đã bị hỏng!";
			return responseModel;
		}
		catch (Exception ex)
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = "Dữ liệu đã bị hỏng: " + ex.Message;
			return responseModel;
		}
	}
}
