using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Common;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Dapper;
using Newtonsoft.Json;
using Ninject;
using Ninject.Parameters;
using Models.Enums;
using Models.Extensions;
using Models.Helpers;
using Models.Interfaces.Client;
using Models.Interfaces.Core;
using Models.Interfaces.Template;
using Models.Models.Client;
using Models.Models.Client.Export;
using Models.Models.Client.ImportFree;
using Models.Models.Core;
using Models.Models.Template;
using Models.ResourceFiles.Client;
using Models.ResourceFiles.Messages;

namespace BUS.KhachHang;

public class ClientImportBusiness : IClientImportBusiness
{
	private UserModel _user;

	private IFormOwner _owner;

	private ILoading _loadingUpdateProcess;

	private IClientService _clientService;

	private ITemplateAssetService _templateAssetService;

	private static DateTime? _AttributeLastTime;

	private static DateTime? _AssetCategoryLastTime;

	private static List<ImportAppClientAttribute> _AppGeneralAttributes;

	private static List<ImportInAppAssetCategoryListItemModel> _AppAssetCategories;

	public static bool IsImportLoading { get; set; }

	private Guid _ClientIdAttrKey => Guid.Empty;

	private string _ClientIdColumnKey => "ID";

	private string _ClientIdColumnText => "[Id Khách hàng]";

	public List<ImportAppClientAttribute> AppGeneralAttributes
	{
		get
		{
			return _AppGeneralAttributes;
		}
		set
		{
			_AppGeneralAttributes = value;
		}
	}

	public static List<ClientImportAttributeModel> ImportAttributes { get; set; }

	public List<ImportInAppAssetCategoryListItemModel> AppAssetCategories
	{
		get
		{
			return _AppAssetCategories;
		}
		set
		{
			_AppAssetCategories = value;
		}
	}

	public Action<ImportAttributeInfo> AddGeneralRowAction { get; set; }

	public Action<ImportRowAssetCategoryInfo> AddAssetCategoryRowAction { get; set; }

	public Action<ImportRowAssetInfo> AddAssetRowAction { get; set; }

	public Action<string> ShowMessage { get; set; }

	public Action ClearRows { get; set; }

	public Action<string> ShowStatus { get; set; }

	public Action ScrollBarHandler { get; set; }

	public ClientImportBusiness(ITemplateAssetService templateAssetService, IClientService clientService)
	{
		_clientService = clientService;
		_templateAssetService = templateAssetService;
	}

	public void Init(IFormOwner owner)
	{
		_owner = owner;
	}

	public static void ClearImportCache()
	{
		_AppAssetCategories = null;
		_AppGeneralAttributes = null;
		ImportAttributes = null;
		_AttributeLastTime = null;
		_AssetCategoryLastTime = null;
	}

	public void InitForImport(IFormOwner owner, UserModel user)
	{
		_user = user;
		_owner = owner;
		if (IsImportLoading)
		{
			return;
		}
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(null);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			try
			{
				IsImportLoading = true;
				DateTime assetAttributeLastedTime = _clientService.GetAssetAttributeLastedTime();
				DateTime? assetCategoryLastTime = _AssetCategoryLastTime;
				if (assetAttributeLastedTime != assetCategoryLastTime)
				{
					List<ImportInAppAssetCategoryListItemModel> list = new List<ImportInAppAssetCategoryListItemModel>
					{
						new ImportInAppAssetCategoryListItemModel
						{
							Title = ClientRes.ImportNotImport,
							IsNotImport = true
						}
					};
					foreach (AssetCategoryListItemModel assetCategory in _templateAssetService.GetAssetCategories(_user))
					{
						ImportInAppAssetCategoryListItemModel inAppCategory = new ImportInAppAssetCategoryListItemModel
						{
							Id = assetCategory.Id,
							Code = assetCategory.Code,
							Title = assetCategory.Title,
							AssetAttributes = new List<ImportInAppAssetAttributeModel>
							{
								new ImportInAppAssetAttributeModel
								{
									IsNotImport = true,
									Title = assetCategory.Title + "." + ClientRes.ImportNotImport
								}
							}
						};
						IEnumerable<ImportInAppAssetAttributeModel> collection = from m in _clientService.GetAssetAttributes(_user, assetCategory.Id)
							select new ImportInAppAssetAttributeModel
							{
								Id = m.Id,
								Title = inAppCategory.Title + "." + m.Title,
								DataType = m.DataType
							};
						inAppCategory.AssetAttributes.AddRange(collection);
						list.Add(inAppCategory);
					}
					AppAssetCategories = list;
					_AssetCategoryLastTime = _clientService.GetAssetAttributeLastedTime();
				}
				assetAttributeLastedTime = _clientService.GetAttributeLastedTime();
				assetCategoryLastTime = _AttributeLastTime;
				if (assetAttributeLastedTime != assetCategoryLastTime)
				{
					List<ClientImportAttributeModel> importAttributes = _clientService.GetImportAttributes(_user);
					List<ImportAppClientAttribute> list2 = (from m in _clientService.GetAttributes(_user)
						select new ImportAppClientAttribute
						{
							Id = m.Id,
							Title = m.Title,
							DataType = m.DataType
						}).ToList();
					list2.Insert(0, new ImportAppClientAttribute
					{
						IsNotImport = true,
						Title = ClientRes.ImportNotImport
					});
					AppGeneralAttributes = list2;
					ImportAttributes = importAttributes;
					_AttributeLastTime = _clientService.GetAttributeLastedTime();
				}
				eLoading.Result = "Success";
			}
			catch (Exception ex)
			{
				IsImportLoading = false;
				throw ex;
			}
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			IsImportLoading = false;
			if (eLoading.Error != null)
			{
				ShowMessage?.Invoke(eLoading.Error.Message);
			}
			else
			{
				_ = eLoading.Result;
			}
		};
		loading.RunWorkerAsync();
	}

	public void StopImport()
	{
		_loadingUpdateProcess?.CancelAsync();
	}

	public ImportInAppAssetCategoryListItemModel GetAppAssetCategory(Guid id)
	{
		return AppAssetCategories.FirstOrDefault((ImportInAppAssetCategoryListItemModel m) => m.Id == id);
	}

	public ImportInAppAssetCategoryListItemModel GetAppAssetCategory(string title)
	{
		return AppAssetCategories.FirstOrDefault((ImportInAppAssetCategoryListItemModel m) => m.Title.Equals(title, StringComparison.OrdinalIgnoreCase));
	}

	private List<ImportRowAssetInfo> GetImportAssets(ImportRowAssetCategoryInfo rowCateInfo, ImportInAppAssetCategoryListItemModel category, Guid? folderId = null)
	{
		List<ImportRowAssetInfo> list = new List<ImportRowAssetInfo>();
		List<ImportInAppAssetAttributeModel> source = new List<ImportInAppAssetAttributeModel>();
		if (folderId.HasValue)
		{
			source = (from m in _clientService.GetAssetAttributesWithFolderId(_user, category.Id, folderId.Value)
				select new ImportInAppAssetAttributeModel
				{
					Id = m.Id,
					Title = category.Title + "." + m.Title,
					DataType = m.DataType
				}).ToList();
		}
		string[] importAssetNames = rowCateInfo.ImportAssetNames;
		foreach (string text in importAssetNames)
		{
			ImportRowAssetInfo importRowAssetInfo = new ImportRowAssetInfo
			{
				Category = rowCateInfo,
				ImportAssetName = text
			};
			string cellValue = rowCateInfo.ImportAssetCategoryName + "." + text;
			ImportInAppAssetAttributeModel importInAppAssetAttributeModel = source.FirstOrDefault((ImportInAppAssetAttributeModel m) => m.Title.Equals(cellValue, StringComparison.OrdinalIgnoreCase));
			if (importInAppAssetAttributeModel == null)
			{
				importInAppAssetAttributeModel = category.AssetAttributes.FirstOrDefault((ImportInAppAssetAttributeModel m) => m.Title.Equals(cellValue, StringComparison.OrdinalIgnoreCase));
			}
			if (importInAppAssetAttributeModel != null)
			{
				importRowAssetInfo.InAppAssetId = importInAppAssetAttributeModel.Id;
				importRowAssetInfo.InAppAssetName = importInAppAssetAttributeModel.Title;
				importRowAssetInfo.InAppAssetDataType = importInAppAssetAttributeModel.DataType;
			}
			else
			{
				importRowAssetInfo.InAppAssetId = Guid.Empty;
				importRowAssetInfo.InAppAssetName = rowCateInfo.InAppAssetCategoryName + "." + ClientRes.ImportNotImport;
			}
			list.Add(importRowAssetInfo);
			if (importRowAssetInfo.InAppAssetId != Guid.Empty)
			{
				importInAppAssetAttributeModel.IsSelected = true;
			}
		}
		return list;
	}

	public void AddAsset(ImportRowAssetCategoryInfo rowCateInfo, ImportInAppAssetCategoryListItemModel category)
	{
		foreach (ImportRowAssetInfo importAsset in GetImportAssets(rowCateInfo, category, null))
		{
			AddAssetRowAction?.Invoke(importAsset);
		}
	}

	public ResponseModel<ImportMappingModel> GetImportMapping(string filePath, Guid? folderId = null)
	{
		ResponseModel<ImportMappingModel> responseModel = new ResponseModel<ImportMappingModel>();
		if (IsImportLoading)
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = "Đang tải dữ liệu cơ bản, vui lòng đợi trong giây lát và thử lại!";
			return responseModel;
		}
		ResponseModel<ImportPreviewModel> responseModel2 = null;
		string extension = Path.GetExtension(filePath);
		ImportFileType importFileType = ImportFileType.None;
		switch (extension)
		{
		case ".xlsx":
			importFileType = ImportFileType.Excel;
			responseModel2 = GetImportPreviewExcel(filePath);
			break;
		case ".dom":
			importFileType = ImportFileType.Dom;
			responseModel2 = GetImportPreviewDom(filePath);
			break;
		case ".bk":
			importFileType = ImportFileType.Bk;
			responseModel2 = GetImportPreviewBk(filePath);
			break;
		case ".db":
			importFileType = ImportFileType.Db3;
			responseModel2 = GetImportPreviewDb3(filePath);
			break;
		default:
			responseModel.Status = Status.Fail;
			responseModel.Message = "Kiểu tập tin không hợp lệ!";
			return responseModel;
		}
		if (responseModel2.IsSuccess)
		{
			ResponseModel<ImportMappingModel> importMappingFromPreview = GetImportMappingFromPreview(responseModel2.Data, folderId);
			if (importMappingFromPreview.IsSuccess)
			{
				importMappingFromPreview.Data.FileType = importFileType;
				responseModel.Status = Status.Success;
				responseModel.Data = importMappingFromPreview.Data;
				return responseModel;
			}
			responseModel.Status = importMappingFromPreview.Status;
			responseModel.Message = importMappingFromPreview.Message;
			return responseModel;
		}
		responseModel.Status = responseModel2.Status;
		responseModel.Message = responseModel2.Message;
		return responseModel;
	}

	public ResponseModel<List<ImportClientItemModel>> GetImportClients(string filePath, ImportMappingModel mappingModel)
	{
		return Path.GetExtension(filePath) switch
		{
			".xlsx" => GetImportClientExcel(filePath, mappingModel), 
			".dom" => GetImportClientDom(filePath, mappingModel), 
			".bk" => GetImportClientBk(filePath, mappingModel), 
			".db" => GetImportClientDb3(filePath, mappingModel), 
			_ => new ResponseModel<List<ImportClientItemModel>>
			{
				Status = Status.Fail,
				Message = "Kiểu tập tin không hợp lệ!"
			}, 
		};
	}

	private bool importClient(ILoading loading, ImportClientItemModel clientItem, string reportSuccess)
	{
		ResponseModel responseModel = _clientService.ImportClient(_user, clientItem);
		if (responseModel.IsSuccess)
		{
			loading.ReportProgress(0, reportSuccess);
		}
		return responseModel.IsSuccess;
	}

	public void Import(string filePath, ImportMappingModel mappingModel, Action start, Action<string> report, Action complete)
	{
		start?.Invoke();
		_loadingUpdateProcess = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		_loadingUpdateProcess.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			ResponseModel responseModel = new ResponseModel();
			BackgroundWorker backgroundWorker = loadingSender as BackgroundWorker;
			string extension = Path.GetExtension(filePath);
			ResponseModel<List<ImportClientItemModel>> responseModel2 = null;
			switch (extension)
			{
			case ".xlsx":
				responseModel2 = GetImportClientExcel(filePath, mappingModel);
				break;
			case ".dom":
				responseModel2 = GetImportClientDom(filePath, mappingModel);
				break;
			case ".bk":
				responseModel2 = GetImportClientBk(filePath, mappingModel);
				break;
			case ".db":
				responseModel2 = GetImportClientDb3(filePath, mappingModel, importClient, _loadingUpdateProcess);
				break;
			default:
				responseModel.Status = Status.Fail;
				responseModel.Message = "Không đúng cấu trúc file có thể import";
				eLoading.Result = responseModel;
				return;
			}
			if (responseModel2.IsSuccess)
			{
				int num = 0;
				int num2 = 0;
				string text2 = null;
				foreach (ImportClientItemModel datum in responseModel2.Data)
				{
					ResponseModel responseModel3 = _clientService.ImportClient(_user, datum);
					if (responseModel3.IsSuccess)
					{
						num++;
					}
					else
					{
						num2++;
						text2 = text2 ?? responseModel3.Message;
					}
					_loadingUpdateProcess.ReportProgress(num);
					if (backgroundWorker.CancellationPending)
					{
						eLoading.Cancel = true;
						break;
					}
				}
				if (num2 == 0)
				{
					responseModel.Status = Status.Success;
					responseModel.Message = Res_Messages.UpdateSuccess;
				}
				else
				{
					// Trước đây luôn báo thành công kể cả khi mọi bản ghi đều lỗi.
					responseModel.Status = ((num > 0) ? Status.Success : Status.Fail);
					responseModel.Message = $"Đã nhập {num} khách hàng, lỗi {num2} khách hàng." + (string.IsNullOrEmpty(text2) ? "" : ("\r\n" + text2));
				}
			}
			else
			{
				responseModel.Status = Status.Fail;
				responseModel.Message = responseModel2.Message;
			}
			eLoading.Result = responseModel;
		};
		_loadingUpdateProcess.ProgressChanged += delegate(object loadingSender, ProgressChangedEventArgs eLoading)
		{
			report?.Invoke(eLoading.UserState?.ToString());
		};
		_loadingUpdateProcess.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			complete?.Invoke();
			if (!eLoading.Cancelled)
			{
				ResponseModel responseModel3 = eLoading.Result as ResponseModel;
				ShowMessage(responseModel3.Message);
			}
		};
		_loadingUpdateProcess.RunWorkerAsync();
	}

	private ResponseModel<List<ImportClientItemModel>> GetImportClientDom(string filePath, ImportMappingModel mappingModel)
	{
		ResponseModel<List<ImportClientItemModel>> responseModel = new ResponseModel<List<ImportClientItemModel>>();
		try
		{
			if (mappingModel == null || mappingModel.ClientInfoProperties == null || mappingModel.ClientInfoProperties.Count == 0)
			{
				responseModel.Status = Status.Fail;
				responseModel.Message = Res_Warning.SystemError;
			}
			else
			{
				string value = string.Empty;
				using (StreamReader streamReader = new StreamReader(filePath))
				{
					value = streamReader.ReadToEnd();
				}
				if (!string.IsNullOrEmpty(value))
				{
					List<ImportClientItemModel> list = new List<ImportClientItemModel>();
					List<ImportClientFree_Client> list2 = JsonConvert.DeserializeObject<List<ImportClientFree_Client>>(value);
					if (list2 != null && list2.Count > 0)
					{
						foreach (ImportClientFree_Client item in list2)
						{
							ImportClientItemModel importClientItemModel = new ImportClientItemModel
							{
								Assets = new List<ImportClientAssetModel>(),
								AttributeValues = new List<ImportClientAttributeValueModel>()
							};
							if (item.Properties != null)
							{
								foreach (string[] property in item.Properties)
								{
									if (property == null || property.Length <= 1 || string.IsNullOrEmpty(property[0]))
									{
										continue;
									}
									string key = property[0];
									string text = property[1];
									if (!string.IsNullOrEmpty(key) && !string.IsNullOrEmpty(text) && mappingModel.ClientInfoProperties.Exists((ImportMappingAttribute q) => q.Name == key))
									{
										ImportMappingAttribute importMappingAttribute = mappingModel.ClientInfoProperties.First((ImportMappingAttribute q) => q.Name == key);
										ImportClientAttributeValueModel importClientAttributeValueModel = new ImportClientAttributeValueModel
										{
											AttributeValue = text,
											AttributeId = importMappingAttribute.Id,
											DataType = importMappingAttribute.DataType
										};
										importClientItemModel.AttributeValues.Add(importClientAttributeValueModel);
										if (importMappingAttribute.DataType == 1)
										{
											Tuple<decimal?, bool> tuple = NumberHelper.ParseDecimal(importClientAttributeValueModel.AttributeValue);
											importClientAttributeValueModel.AttributeValue = ConvertHelper.GroupDecimal(tuple?.Item1, tuple?.Item2 == true);
										}
										else if (importMappingAttribute.DataType == 3)
										{
											importClientAttributeValueModel.AttributeValue = DateHelper.ReformatDateString(importClientAttributeValueModel.AttributeValue);
										}
									}
								}
								if (item.PayInSlips != null)
								{
									foreach (ImportClientFree_PayInSlip asset in item.PayInSlips)
									{
										ImportClientAssetModel importClientAssetModel = new ImportClientAssetModel
										{
											AssetAttributes = new List<ImportClientAssetAttributeModel>()
										};
										if (!string.IsNullOrEmpty(asset.TypeName) && asset.Properties != null)
										{
											ImportMappingAsset importMappingAsset = mappingModel.MappingAssets.FirstOrDefault((ImportMappingAsset m) => m.ImportAssetCategoryName.Equals(asset.TypeName, StringComparison.OrdinalIgnoreCase));
											if (importMappingAsset != null)
											{
												importClientAssetModel.AssetCategoryId = importMappingAsset.InAppAssetCategoryId;
												if (asset.Properties != null)
												{
													foreach (ImportClientFree_KeyValue keyValue in asset.Properties)
													{
														if (importMappingAsset.AssetAttributes.Exists((ImportMappingAttribute q) => q.Name == keyValue.Key) && !string.IsNullOrEmpty(keyValue.Value))
														{
															importClientAssetModel.AssetAttributes.Add(new ImportClientAssetAttributeModel
															{
																Key = keyValue.Key,
																Value = keyValue.Value,
																AssetAttributeId = importMappingAsset.AssetAttributes.First((ImportMappingAttribute q) => q.Name == keyValue.Key).Id
															});
														}
													}
												}
											}
										}
										_ = importClientAssetModel.AssetCategoryId;
										if (importClientAssetModel.AssetCategoryId != Guid.Empty && importClientAssetModel.AssetAttributes.Count > 0)
										{
											importClientItemModel.Assets.Add(importClientAssetModel);
										}
									}
								}
							}
							if (importClientItemModel.AttributeValues.Count > 0)
							{
								list.Add(importClientItemModel);
							}
						}
						responseModel.Status = Status.Success;
						responseModel.Data = list;
					}
					else
					{
						responseModel.Status = Status.Fail;
						responseModel.Message = Res_Warning.SystemError;
					}
				}
				else
				{
					responseModel.Status = Status.Fail;
					responseModel.Message = Res_Warning.SystemError;
				}
			}
			return responseModel;
		}
		catch (Exception ex)
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = ex.Message;
			return responseModel;
		}
	}

	private ResponseModel<List<ImportClientItemModel>> GetImportClientBk(string filePath, ImportMappingModel mappingModel)
	{
		ResponseModel<List<ImportClientItemModel>> responseModel = new ResponseModel<List<ImportClientItemModel>>();
		try
		{
			List<ImportClientItemModel> list = new List<ImportClientItemModel>();
			if (mappingModel != null && mappingModel.ClientInfoProperties != null && mappingModel.ClientInfoProperties.Count > 0)
			{
				string text = string.Empty;
				using (StreamReader streamReader = new StreamReader(filePath))
				{
					text = streamReader.ReadToEnd();
				}
				if (!string.IsNullOrEmpty(text))
				{
					if (text.StartsWith("["))
					{
						List<ImportFreeModel> list2 = JsonConvert.DeserializeObject<List<ImportFreeModel>>(text);
						if (list2 != null && list2.Count > 0)
						{
							foreach (ImportFreeModel item in list2)
							{
								ImportClientItemModel importClientItemModel = new ImportClientItemModel
								{
									Assets = new List<ImportClientAssetModel>(),
									AttributeValues = new List<ImportClientAttributeValueModel>()
								};
								if (item.Properties != null)
								{
									foreach (string[] property2 in item.Properties)
									{
										if (property2 == null || property2.Length <= 1)
										{
											continue;
										}
										string key = property2[0];
										string text2 = property2[1];
										if (!string.IsNullOrEmpty(key) && !string.IsNullOrEmpty(text2) && mappingModel.ClientInfoProperties.Exists((ImportMappingAttribute q) => q.Name == key))
										{
											ImportMappingAttribute importMappingAttribute = mappingModel.ClientInfoProperties.First((ImportMappingAttribute q) => q.Name == key);
											ImportClientAttributeValueModel importClientAttributeValueModel = new ImportClientAttributeValueModel
											{
												AttributeValue = text2,
												AttributeId = importMappingAttribute.Id,
												DataType = importMappingAttribute.DataType
											};
											importClientItemModel.AttributeValues.Add(importClientAttributeValueModel);
											if (importMappingAttribute.DataType == 1)
											{
												Tuple<decimal?, bool> tuple = NumberHelper.ParseDecimal(importClientAttributeValueModel.AttributeValue);
												importClientAttributeValueModel.AttributeValue = ConvertHelper.GroupDecimal(tuple?.Item1, tuple?.Item2 == true);
											}
											else if (importMappingAttribute.DataType == 3)
											{
												importClientAttributeValueModel.AttributeValue = DateHelper.ReformatDateString(importClientAttributeValueModel.AttributeValue);
											}
										}
									}
									if (item.PayInSlips != null)
									{
										foreach (ImportFreeAssetModel asset in item.PayInSlips)
										{
											ImportClientAssetModel importClientAssetModel = new ImportClientAssetModel
											{
												AssetAttributes = new List<ImportClientAssetAttributeModel>()
											};
											if (!string.IsNullOrEmpty(asset.TypeName) && asset.Properties != null)
											{
												ImportMappingAsset importMappingAsset = mappingModel.MappingAssets.FirstOrDefault((ImportMappingAsset m) => m.ImportAssetCategoryName.Equals(asset.TypeName, StringComparison.OrdinalIgnoreCase));
												if (importMappingAsset != null)
												{
													importClientAssetModel.AssetCategoryId = importMappingAsset.InAppAssetCategoryId;
													if (asset.Properties != null)
													{
														foreach (ImportFreeAssetValueModel keyValue in asset.Properties)
														{
															if (importMappingAsset.AssetAttributes.Exists((ImportMappingAttribute q) => q.Name == keyValue.Key) && !string.IsNullOrEmpty(keyValue.Value))
															{
																importClientAssetModel.AssetAttributes.Add(new ImportClientAssetAttributeModel
																{
																	Key = keyValue.Key,
																	Value = keyValue.Value,
																	AssetAttributeId = importMappingAsset.AssetAttributes.First((ImportMappingAttribute q) => q.Name == keyValue.Key).Id
																});
															}
														}
													}
												}
											}
											_ = importClientAssetModel.AssetCategoryId;
											if (importClientAssetModel.AssetCategoryId != Guid.Empty && importClientAssetModel.AssetAttributes.Count > 0)
											{
												importClientItemModel.Assets.Add(importClientAssetModel);
											}
										}
									}
								}
								if (importClientItemModel.AttributeValues.Count > 0)
								{
									list.Add(importClientItemModel);
								}
							}
						}
					}
					else if (text.StartsWith("{"))
					{
						ClientExportModel clientExportModel = JsonConvert.DeserializeObject<ClientExportModel>(text);
						if (clientExportModel != null && clientExportModel.IsApcEnter && clientExportModel.Clients != null && clientExportModel.Clients.Count > 0)
						{
							_ = string.Empty;
							foreach (ClientInfoModel client in clientExportModel.Clients)
							{
								ImportClientItemModel importClientItemModel2 = new ImportClientItemModel
								{
									Assets = new List<ImportClientAssetModel>(),
									AttributeValues = new List<ImportClientAttributeValueModel>()
								};
								if (mappingModel.IsCheckClientId)
								{
									importClientItemModel2.ClientId = client.ClientId;
								}
								if (client.ClientAttributes != null)
								{
									foreach (ClientPropertyValue property in client.ClientAttributes)
									{
										if (!string.IsNullOrEmpty(property.Key) && !string.IsNullOrEmpty(property.Key) && !string.IsNullOrEmpty(property.Value) && mappingModel.ClientInfoProperties.Exists((ImportMappingAttribute q) => q.Name == property.Key))
										{
											ImportMappingAttribute importMappingAttribute2 = mappingModel.ClientInfoProperties.First((ImportMappingAttribute q) => q.Name == property.Key);
											ImportClientAttributeValueModel importClientAttributeValueModel2 = new ImportClientAttributeValueModel
											{
												AttributeValue = property.Value,
												AttributeId = importMappingAttribute2.Id,
												DataType = importMappingAttribute2.DataType
											};
											importClientItemModel2.AttributeValues.Add(importClientAttributeValueModel2);
											if (importMappingAttribute2.DataType == 1)
											{
												Tuple<decimal?, bool> tuple2 = NumberHelper.ParseDecimal(importClientAttributeValueModel2.AttributeValue);
												importClientAttributeValueModel2.AttributeValue = ConvertHelper.GroupDecimal(tuple2?.Item1, tuple2?.Item2 == true);
											}
											else if (importMappingAttribute2.DataType == 3)
											{
												importClientAttributeValueModel2.AttributeValue = DateHelper.ReformatDateString(importClientAttributeValueModel2.AttributeValue);
											}
										}
									}
									if (client.ClientAssets != null)
									{
										foreach (ClientAsset asset2 in client.ClientAssets)
										{
											ImportClientAssetModel importClientAssetModel2 = new ImportClientAssetModel
											{
												AssetAttributes = new List<ImportClientAssetAttributeModel>()
											};
											if (!string.IsNullOrEmpty(asset2.Title) && asset2.AssetProperties != null)
											{
												ImportMappingAsset importMappingAsset2 = mappingModel.MappingAssets.FirstOrDefault((ImportMappingAsset m) => m.ImportAssetCategoryName.Equals(asset2.Title, StringComparison.OrdinalIgnoreCase));
												if (importMappingAsset2 != null)
												{
													importClientAssetModel2.AssetCategoryId = importMappingAsset2.InAppAssetCategoryId;
													if (asset2.AssetProperties != null)
													{
														foreach (ClientPropertyValue keyValue2 in asset2.AssetProperties)
														{
															if (importMappingAsset2.AssetAttributes.Exists((ImportMappingAttribute q) => q.Name == keyValue2.Key) && !string.IsNullOrEmpty(keyValue2.Value))
															{
																importClientAssetModel2.AssetAttributes.Add(new ImportClientAssetAttributeModel
																{
																	Key = keyValue2.Key,
																	Value = keyValue2.Value,
																	AssetAttributeId = importMappingAsset2.AssetAttributes.First((ImportMappingAttribute q) => q.Name == keyValue2.Key).Id
																});
															}
														}
													}
												}
											}
											_ = importClientAssetModel2.AssetCategoryId;
											if (importClientAssetModel2.AssetCategoryId != Guid.Empty && importClientAssetModel2.AssetAttributes.Count > 0)
											{
												importClientItemModel2.Assets.Add(importClientAssetModel2);
											}
										}
									}
								}
								if (importClientItemModel2.AttributeValues.Count > 0)
								{
									list.Add(importClientItemModel2);
								}
							}
						}
					}
					else
					{
						responseModel.Status = Status.Fail;
						responseModel.Message = "Không đúng cấu trúc file .bk";
					}
				}
			}
			responseModel.Data = list;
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

	private ResponseModel<List<ImportClientItemModel>> GetImportClientExcel(string filePath, ImportMappingModel mappingModel)
	{
		ResponseModel<List<ImportClientItemModel>> responseModel = new ResponseModel<List<ImportClientItemModel>>();
		try
		{
			List<ImportClientItemModel> list = new List<ImportClientItemModel>();
			ResponseModel<string[][]> responseModel2 = ExcelHelper.Read(filePath, 1, thousandFormat: false, keepRawText: true);
			if (responseModel2.Status == Status.Success)
			{
				string[][] data = responseModel2.Data;
				if (data != null && data.Length > 1)
				{
					List<string> list2 = responseModel2.Data[0].ToList();
					for (int i = 1; i < responseModel2.Data.Length; i++)
					{
						string[] array = responseModel2.Data[i];
						ImportClientItemModel importClientItemModel = new ImportClientItemModel
						{
							Assets = new List<ImportClientAssetModel>(),
							AttributeValues = new List<ImportClientAttributeValueModel>()
						};
						foreach (ImportMappingAttribute clientInfoProperty in mappingModel.ClientInfoProperties)
						{
							int num = list2.IndexOf(clientInfoProperty.Name);
							if (num < 0)
							{
								continue;
							}
							string text = array[num];
							if (!text.IsNotNullAndWhiteSpace())
							{
								continue;
							}
							if (clientInfoProperty.Id == _ClientIdAttrKey && clientInfoProperty.Name == _ClientIdColumnKey)
							{
								if (mappingModel.IsCheckClientId && Guid.TryParse(text, out var result))
								{
									importClientItemModel.ClientId = result;
								}
								continue;
							}
							ImportClientAttributeValueModel importClientAttributeValueModel = new ImportClientAttributeValueModel
							{
								AttributeId = clientInfoProperty.Id,
								AttributeValue = text,
								DataType = clientInfoProperty.DataType
							};
							importClientItemModel.AttributeValues.Add(importClientAttributeValueModel);
							if (clientInfoProperty.DataType == 1)
							{
								Tuple<decimal?, bool> tuple = NumberHelper.ParseDecimal(importClientAttributeValueModel.AttributeValue);
								importClientAttributeValueModel.AttributeValue = ConvertHelper.GroupDecimal(tuple?.Item1, tuple?.Item2 == true);
							}
							else if (clientInfoProperty.DataType == 3)
							{
								importClientAttributeValueModel.AttributeValue = DateHelper.ReformatDateString(importClientAttributeValueModel.AttributeValue);
							}
						}
						List<ImportMappingAsset> mappingAssets = mappingModel.MappingAssets;
						if (mappingAssets != null && mappingAssets.Count > 0)
						{
							foreach (ImportMappingAsset mappingAsset in mappingModel.MappingAssets)
							{
								foreach (ImportMappingAttribute assetAttr in mappingAsset.AssetAttributes)
								{
									string seachKey = mappingAsset.ImportAssetCategoryCode + "." + assetAttr.Name;
									foreach (string item in list2.Where((string q) => Regex.IsMatch(q, "^" + Regex.Escape(seachKey) + "[ ]*\\d*$")).ToList())
									{
										int num2 = list2.IndexOf(item);
										if (num2 < 0)
										{
											continue;
										}
										string text2 = array[num2];
										if (!text2.IsNotNullAndWhiteSpace())
										{
											continue;
										}
										string assetTitle = Regex.Match(item, "\\d+$").Value;
										if (assetTitle.IsNullOrWhiteSpace())
										{
											assetTitle = "1";
										}
										assetTitle = mappingAsset.ImportAssetCategoryName + " " + assetTitle;
										ImportClientAssetModel importClientAssetModel = importClientItemModel.Assets.FirstOrDefault((ImportClientAssetModel q) => q.Title == assetTitle);
										if (importClientAssetModel == null)
										{
											importClientAssetModel = new ImportClientAssetModel
											{
												Title = assetTitle,
												AssetCategoryId = mappingAsset.InAppAssetCategoryId,
												AssetAttributes = new List<ImportClientAssetAttributeModel>()
											};
											importClientItemModel.Assets.Add(importClientAssetModel);
										}
										if (importClientAssetModel.AssetAttributes.Exists((ImportClientAssetAttributeModel q) => q.AssetAttributeId == assetAttr.Id))
										{
											continue;
										}
										ImportClientAssetAttributeModel importClientAssetAttributeModel = new ImportClientAssetAttributeModel
										{
											Key = assetAttr.Name,
											AssetAttributeId = assetAttr.Id,
											Value = text2
										};
										importClientAssetModel.AssetAttributes.Add(importClientAssetAttributeModel);
										if (assetAttr.DataType == 1)
										{
											Tuple<decimal?, bool> tuple2 = NumberHelper.ParseDecimal(importClientAssetAttributeModel.Value);
											if (tuple2 == null || !tuple2.Item1.HasValue)
											{
												throw new Exception(seachKey + " đang được cấu hình là Kiểu số\r\nkhông thể chuyển đổi dữ liệu '" + importClientAssetAttributeModel.Value + "'");
											}
											importClientAssetAttributeModel.Value = ConvertHelper.GroupDecimal(tuple2?.Item1, tuple2?.Item2 == true);
										}
										else if (assetAttr.DataType == 3)
										{
											string value = DateHelper.ReformatDateString(importClientAssetAttributeModel.Value);
											if (string.IsNullOrWhiteSpace(value))
											{
												throw new Exception(seachKey + " đang được cấu hình là kiểu Ngày tháng, không thể chuyển đổi dữ liệu '" + importClientAssetAttributeModel.Value + "'");
											}
											importClientAssetAttributeModel.Value = value;
										}
									}
								}
							}
						}
						list.Add(importClientItemModel);
					}
					responseModel.Status = Status.Success;
					responseModel.Data = list;
					goto IL_056c;
				}
			}
			responseModel.Status = Status.Fail;
			responseModel.Message = responseModel2.Message;
			goto IL_056c;
			IL_056c:
			return responseModel;
		}
		catch (Exception ex)
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = ex.Message;
			return responseModel;
		}
	}

	private ResponseModel<List<ImportClientItemModel>> GetImportClientDb3(string filePath, ImportMappingModel mappingModel, Func<ILoading, ImportClientItemModel, string, bool> importAction = null, ILoading loading = null)
	{
		ResponseModel<List<ImportClientItemModel>> responseModel = new ResponseModel<List<ImportClientItemModel>>();
		try
		{
			List<ImportClientItemModel> list = new List<ImportClientItemModel>();
			int num = 0;
			using (DbConnection cnn = OpenDb(filePath))
			{
				List<Guid> list2 = cnn.Query<Guid>("SELECT Id FROM Client_ClientInfo cci ORDER BY CreatedTime", null, null, buffered: true, null, null).ToList();
				foreach (Guid item2 in list2)
				{
					ImportClientItemModel importClientItemModel = new ImportClientItemModel
					{
						Assets = new List<ImportClientAssetModel>(),
						AttributeValues = new List<ImportClientAttributeValueModel>()
					};
					List<ClientPropertyValue> source = cnn.Query<ClientPropertyValue>("SELECT ca.Id\r\n                        , ca.Title AS 'Key'\r\n                        , cav.Value \r\n                        FROM \r\n                        Client_AttributeValues cav \r\n                        INNER JOIN Client_Attributes ca ON cav.AttributeId = ca.Id \r\n                        WHERE \r\n                        cav.ClientId = @p0\r\n                        ", new
					{
						p0 = item2
					}, null, buffered: true, null, null).ToList();
					foreach (ImportMappingAttribute mapping in mappingModel.ClientInfoProperties)
					{
						if (mapping.Id == _ClientIdAttrKey && mapping.Name == _ClientIdColumnKey)
						{
							if (mappingModel.IsCheckClientId)
							{
								importClientItemModel.ClientId = item2;
							}
							continue;
						}
						ClientPropertyValue clientPropertyValue = source.FirstOrDefault((ClientPropertyValue q) => q.Key?.ToLower() == mapping.Name?.ToLower());
						if (clientPropertyValue != null)
						{
							ImportClientAttributeValueModel item = new ImportClientAttributeValueModel
							{
								AttributeValue = clientPropertyValue.Value,
								AttributeId = mapping.Id,
								DataType = mapping.DataType
							};
							importClientItemModel.AttributeValues.Add(item);
						}
					}
					List<ImportMappingAsset> mappingAssets = mappingModel.MappingAssets;
					if (mappingAssets != null && mappingAssets.Count > 0)
					{
						List<BindResultModel> source2 = cnn.Query<BindResultModel>("\r\n                                SELECT \r\n                                tac.Code CategoryCode\r\n                                , tac.Title CategoryTitle\r\n                                , ca.\"Position\" AssetPosition\r\n                                , ca.Title AssetTitle\r\n                                , caav.AssetId\r\n                                , caa.Title AssetAttribute\r\n                                , caav.Value AssetAttributeValue\r\n                                FROM Client_AssetAttributeValues caav\r\n                                INNER JOIN Client_AssetAttributes caa ON caa.Id = caav.AttributeId\r\n                                INNER JOIN Client_Assets ca ON ca.Id = caav.AssetId \r\n                                INNER JOIN Template_AssetCategories tac ON ca.CategoryId=tac.Id\r\n                                WHERE ca.ClientId=@p0\r\n                                \r\n                            ", new
						{
							p0 = item2
						}, null, buffered: true, null, null).ToList();
						foreach (ImportMappingAsset mappingAsset in mappingModel.MappingAssets)
						{
							var list3 = (from q in (from q in source2
									where q.CategoryCode == mappingAsset.ImportAssetCategoryCode
									orderby q.AssetPosition
									select q).ToList()
								group q by new { q.CategoryCode, q.CategoryTitle, q.AssetId, q.AssetTitle, q.AssetPosition } into q
								orderby q.Key.AssetPosition
								select q).ToList();
							if (list3 == null || list3.Count <= 0)
							{
								continue;
							}
							int num2 = 1;
							foreach (var item3 in list3)
							{
								ImportClientAssetModel importClientAssetModel = new ImportClientAssetModel
								{
									Title = (item3.Key.AssetTitle.IsNotNullAndWhiteSpace() ? item3.Key.AssetTitle : $"{item3.Key.CategoryTitle} {num2}"),
									AssetCategoryId = mappingAsset.InAppAssetCategoryId,
									AssetAttributes = new List<ImportClientAssetAttributeModel>()
								};
								num2++;
								List<ImportMappingAttribute> assetAttributes = mappingAsset.AssetAttributes;
								if (assetAttributes == null || assetAttributes.Count <= 0)
								{
									continue;
								}
								foreach (ImportMappingAttribute mappingAssetAttr in mappingAsset.AssetAttributes)
								{
									BindResultModel bindResultModel = item3.FirstOrDefault((BindResultModel q) => q.AssetAttribute == mappingAssetAttr.Name);
									if (bindResultModel != null && !importClientAssetModel.AssetAttributes.Exists((ImportClientAssetAttributeModel q) => q.AssetAttributeId == mappingAssetAttr.Id))
									{
										importClientAssetModel.AssetAttributes.Add(new ImportClientAssetAttributeModel
										{
											Key = mappingAssetAttr.Name,
											AssetAttributeId = mappingAssetAttr.Id,
											Value = bindResultModel.AssetAttributeValue
										});
									}
								}
								importClientItemModel.Assets.Add(importClientAssetModel);
							}
						}
					}
					if (importClientItemModel.AttributeValues.Count <= 0)
					{
						continue;
					}
					if (importAction != null && loading != null)
					{
						if (importAction(loading, importClientItemModel, $"{num}/{list2.Count}"))
						{
							num++;
						}
					}
					else
					{
						list.Add(importClientItemModel);
					}
				}
			}
			responseModel.Status = Status.Success;
			responseModel.Data = list;
			return responseModel;
		}
		catch (Exception ex)
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = ex.Message;
			return responseModel;
		}
	}

	private DbConnection OpenDb(string filePath)
	{
		SQLiteConnection sQLiteConnection = new SQLiteConnection("Data Source=" + filePath + ";Version=3");
		sQLiteConnection.Open();
		return sQLiteConnection;
	}

	private ResponseModel<ImportPreviewModel> GetImportPreviewBk(string filePath)
	{
		ResponseModel<ImportPreviewModel> responseModel = new ResponseModel<ImportPreviewModel>();
		try
		{
			string text = string.Empty;
			using (StreamReader streamReader = new StreamReader(filePath))
			{
				text = streamReader.ReadToEnd();
			}
			responseModel.Status = Status.Fail;
			responseModel.Message = ClientRes.ImportClient_NoData;
			if (!string.IsNullOrEmpty(text))
			{
				if (text.StartsWith("["))
				{
					List<ImportFreeModel> list = JsonConvert.DeserializeObject<List<ImportFreeModel>>(text);
					if (list != null && list.Count > 0)
					{
						responseModel.Data = new ImportPreviewModel
						{
							ClientCount = list.Count,
							ImportGeneralColumns = new List<string>(),
							ImportAssetAttributes = new List<string>(),
							ImportAssetCategories = new List<ImportAssetCategory>()
						};
						foreach (ImportFreeModel item in list)
						{
							if (item.Properties != null)
							{
								foreach (string[] property in item.Properties)
								{
									if (property != null && property.Length != 0 && !string.IsNullOrEmpty(property[0]) && !responseModel.Data.ImportGeneralColumns.Any((string m) => property[0].Equals(m, StringComparison.OrdinalIgnoreCase)))
									{
										responseModel.Data.ImportGeneralColumns.Add(property[0]);
									}
								}
							}
							if (item.PayInSlips == null)
							{
								continue;
							}
							foreach (ImportFreeAssetModel asset in item.PayInSlips)
							{
								if (string.IsNullOrEmpty(asset.Title))
								{
									continue;
								}
								ImportAssetCategory importAssetCategory = responseModel.Data.ImportAssetCategories.FirstOrDefault((ImportAssetCategory m) => m.Title.Equals(asset.TypeName, StringComparison.OrdinalIgnoreCase));
								if (importAssetCategory == null)
								{
									importAssetCategory = new ImportAssetCategory
									{
										Title = asset.TypeName,
										Code = "",
										Attributes = new List<string>()
									};
									responseModel.Data.ImportAssetCategories.Add(importAssetCategory);
								}
								if (asset.Properties == null)
								{
									continue;
								}
								foreach (ImportFreeAssetValueModel property2 in asset.Properties)
								{
									if (!string.IsNullOrEmpty(property2.Key) && !importAssetCategory.Attributes.Any((string m) => m.Equals(property2.Key, StringComparison.OrdinalIgnoreCase)))
									{
										importAssetCategory.Attributes.Add(property2.Key);
										importAssetCategory.Attributes = importAssetCategory.Attributes.OrderBy((string m) => m).ToList();
									}
								}
							}
						}
						responseModel.Message = null;
						responseModel.Status = Status.Success;
					}
				}
				else if (text.StartsWith("{"))
				{
					ClientExportModel clientExportModel = JsonConvert.DeserializeObject<ClientExportModel>(text);
					if (clientExportModel != null && clientExportModel.IsApcEnter)
					{
						responseModel.Data = new ImportPreviewModel
						{
							ClientCount = clientExportModel.Clients.Count,
							ImportGeneralColumns = new List<string>(),
							ImportAssetAttributes = new List<string>(),
							ImportAssetCategories = new List<ImportAssetCategory>()
						};
						foreach (string attrName in clientExportModel.Clients.SelectMany((ClientInfoModel q) => q.ClientAttributes?.Select((ClientPropertyValue w) => w.Key) ?? Enumerable.Empty<string>()).Distinct().ToList())
						{
							if (attrName.IsNotNullAndWhiteSpace() && !responseModel.Data.ImportGeneralColumns.Any((string m) => attrName.Equals(m, StringComparison.OrdinalIgnoreCase)))
							{
								responseModel.Data.ImportGeneralColumns.Add(attrName);
							}
						}
						if (clientExportModel.Clients.Exists((ClientInfoModel q) => q.ClientId.HasValue))
						{
							responseModel.Data.ImportGeneralColumns.Add(_ClientIdColumnKey);
						}
						foreach (string item2 in clientExportModel.Clients.SelectMany((ClientInfoModel q) => q.ClientAssets?.SelectMany((ClientAsset w) => w.AssetProperties?.Select((ClientPropertyValue e) => w.Code + "||" + w.Title + "||" + e.Key) ?? Enumerable.Empty<string>()) ?? Enumerable.Empty<string>()).Distinct().ToList())
						{
							if (!item2.IsNotNullAndWhiteSpace())
							{
								continue;
							}
							// Tách theo chuỗi "||" (không phải từng ký tự '|'), giữ phần rỗng để Code trống không làm lệch cột.
							string[] array = item2.Split(new string[1] { "||" }, StringSplitOptions.None);
							if (array.Length != 3)
							{
								continue;
							}
							string code = array[0];
							string catName = array[1];
							string assetName = array[2];
							ImportAssetCategory importAssetCategory2 = responseModel.Data.ImportAssetCategories.FirstOrDefault((ImportAssetCategory m) => m.Title.Equals(catName, StringComparison.OrdinalIgnoreCase));
							if (importAssetCategory2 == null)
							{
								importAssetCategory2 = new ImportAssetCategory
								{
									Title = catName,
									Code = code,
									Attributes = new List<string>()
								};
								responseModel.Data.ImportAssetCategories.Add(importAssetCategory2);
							}
							if (assetName.IsNotNullAndWhiteSpace() && !importAssetCategory2.Attributes.Any((string m) => m.Equals(assetName, StringComparison.OrdinalIgnoreCase)))
							{
								importAssetCategory2.Attributes.Add(assetName);
								importAssetCategory2.Attributes = importAssetCategory2.Attributes.OrderBy((string m) => m).ToList();
							}
						}
						responseModel.Message = null;
						responseModel.Status = Status.Success;
					}
				}
			}
		}
		catch (Exception ex)
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = ex.Message;
		}
		return responseModel;
	}

	private ResponseModel<ImportPreviewModel> GetImportPreviewExcel(string filePath)
	{
		ResponseModel<ImportPreviewModel> responseModel = new ResponseModel<ImportPreviewModel>();
		try
		{
			ResponseModel<string[][]> responseModel2 = ExcelHelper.Read(filePath, 1, thousandFormat: false, keepRawText: true);
			if (responseModel2.Status != Status.Success)
			{
				goto IL_02f7;
			}
			string[][] data = responseModel2.Data;
			if (data == null || data.Length == 0)
			{
				goto IL_02f7;
			}
			responseModel.Status = Status.Success;
			responseModel.Data = new ImportPreviewModel
			{
				ClientCount = responseModel2.Data.Length - 1,
				ImportGeneralColumns = new List<string>(),
				ImportAssetAttributes = new List<string>(),
				ImportAssetCategories = new List<ImportAssetCategory>()
			};
			List<string> assetCats = AppAssetCategories.Select((ImportInAppAssetCategoryListItemModel q) => q.Code + ".").ToList();
			List<string> collection = responseModel2.Data[0].Where((string q) => !assetCats.Exists((string w) => q.StartsWith(w))).ToList();
			responseModel.Data.ImportGeneralColumns.AddRange(collection);
			List<string> list = responseModel2.Data[0].Where((string q) => assetCats.Exists((string w) => q.StartsWith(w))).ToList();
			if (list.Count > 0)
			{
				foreach (string assetColumn in list)
				{
					foreach (ImportInAppAssetCategoryListItemModel asset in AppAssetCategories.Where((ImportInAppAssetCategoryListItemModel q) => assetColumn.StartsWith(q.Code + ".")).ToList())
					{
						ImportAssetCategory importAssetCategory = responseModel.Data.ImportAssetCategories.FirstOrDefault((ImportAssetCategory m) => m.Title.Equals(asset.Title, StringComparison.OrdinalIgnoreCase));
						if (importAssetCategory == null)
						{
							importAssetCategory = new ImportAssetCategory
							{
								Id = asset.Id,
								Title = asset.Title,
								Code = asset.Code,
								Attributes = new List<string>()
							};
							responseModel.Data.ImportAssetCategories.Add(importAssetCategory);
						}
						string assetKey = Regex.Replace(assetColumn, "^" + Regex.Escape(asset.Code + "."), "");
						assetKey = Regex.Replace(assetKey, " [\\d]*$", "");
						if (!string.IsNullOrEmpty(assetKey) && !importAssetCategory.Attributes.Any((string m) => m.Equals(assetKey, StringComparison.OrdinalIgnoreCase)))
						{
							importAssetCategory.Attributes.Add(assetKey);
							importAssetCategory.Attributes = importAssetCategory.Attributes.OrderBy((string m) => m).ToList();
						}
					}
				}
			}
			goto end_IL_0006;
			IL_02f7:
			responseModel.Status = Status.Fail;
			responseModel.Message = responseModel2.Message;
			end_IL_0006:;
		}
		catch (Exception ex)
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = ex.Message;
		}
		return responseModel;
	}

	private ResponseModel<ImportPreviewModel> GetImportPreviewDom(string filePath)
	{
		ResponseModel<ImportPreviewModel> responseModel = new ResponseModel<ImportPreviewModel>();
		try
		{
			string value = string.Empty;
			using (StreamReader streamReader = new StreamReader(filePath))
			{
				value = streamReader.ReadToEnd();
			}
			if (!string.IsNullOrEmpty(value))
			{
				List<ImportClientFree_Client> list = JsonConvert.DeserializeObject<List<ImportClientFree_Client>>(value);
				if (list != null && list.Count > 0)
				{
					responseModel.Data = new ImportPreviewModel
					{
						ClientCount = list.Count,
						ImportGeneralColumns = new List<string>(),
						ImportAssetAttributes = new List<string>(),
						ImportAssetCategories = new List<ImportAssetCategory>()
					};
					foreach (ImportClientFree_Client item in list)
					{
						if (item.Properties != null)
						{
							foreach (string[] property2 in item.Properties)
							{
								if (property2 != null && property2.Length > 1 && !string.IsNullOrEmpty(property2[0]))
								{
									string key = property2[0];
									_ = property2[1];
									if (!string.IsNullOrEmpty(key) && !responseModel.Data.ImportGeneralColumns.Any((string m) => key.Equals(m, StringComparison.OrdinalIgnoreCase)))
									{
										responseModel.Data.ImportGeneralColumns.Add(key);
									}
								}
							}
						}
						if (item.PayInSlips == null)
						{
							continue;
						}
						foreach (ImportClientFree_PayInSlip asset in item.PayInSlips)
						{
							if (string.IsNullOrEmpty(asset.TypeName))
							{
								continue;
							}
							ImportAssetCategory importAssetCategory = responseModel.Data.ImportAssetCategories.FirstOrDefault((ImportAssetCategory m) => m.Title.Equals(asset.TypeName, StringComparison.OrdinalIgnoreCase));
							if (importAssetCategory == null)
							{
								importAssetCategory = new ImportAssetCategory
								{
									Title = asset.TypeName,
									Code = "",
									Attributes = new List<string>()
								};
								responseModel.Data.ImportAssetCategories.Add(importAssetCategory);
							}
							if (asset.Properties == null)
							{
								continue;
							}
							foreach (ImportClientFree_KeyValue property in asset.Properties)
							{
								if (property != null && !string.IsNullOrEmpty(property.Key) && !importAssetCategory.Attributes.Any((string m) => m.Equals(property.Key, StringComparison.OrdinalIgnoreCase)))
								{
									importAssetCategory.Attributes.Add(property.Key);
									importAssetCategory.Attributes = importAssetCategory.Attributes.OrderBy((string m) => m).ToList();
								}
							}
						}
					}
					responseModel.Status = Status.Success;
				}
			}
			else
			{
				responseModel.Status = Status.Fail;
				responseModel.Message = Res_Warning.SystemError;
			}
		}
		catch (Exception ex)
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = ex.Message;
		}
		return responseModel;
	}

	private ResponseModel<ImportPreviewModel> GetImportPreviewDb3(string filePath)
	{
		ResponseModel<ImportPreviewModel> responseModel = new ResponseModel<ImportPreviewModel>();
		try
		{
			using (DbConnection cnn = OpenDb(filePath))
			{
				int clientCount = cnn.QueryFirst<int>("SELECT COUNT(*) FROM Client_ClientInfo cci ORDER BY CreatedTime", null, null, null, null);
				responseModel.Data = new ImportPreviewModel
				{
					ClientCount = clientCount,
					ImportGeneralColumns = new List<string>(),
					ImportAssetAttributes = new List<string>(),
					ImportAssetCategories = new List<ImportAssetCategory>()
				};
				List<string> list = cnn.Query<string>("\r\n                        SELECT\r\n                         ca.Title\r\n                        FROM Client_Attributes ca \r\n                        LEFT JOIN Template_Attributes ta on ca.Id = ta.AttributeId\r\n                        WHERE ca.Title != @p0\r\n                        GROUP BY ca.Title\r\n                        ORDER BY ca.Title ASC\r\n                    ", new
				{
					p0 = _ClientIdColumnKey
				}, null, buffered: true, null, null).ToList();
				list.Add(_ClientIdColumnKey);
				responseModel.Data.ImportGeneralColumns.AddRange(list);
				List<string> list2 = cnn.Query<string>("SELECT Code FROM Template_AssetCategories", null, null, buffered: true, null, null).ToList();
				if (list2.Count > 0)
				{
					foreach (string assetCat in list2)
					{
						ImportInAppAssetCategoryListItemModel importInAppAssetCategoryListItemModel = AppAssetCategories.FirstOrDefault((ImportInAppAssetCategoryListItemModel q) => assetCat == q.Code);
						if (importInAppAssetCategoryListItemModel != null)
						{
							ImportAssetCategory importAssetCategory = responseModel.Data.ImportAssetCategories.FirstOrDefault((ImportAssetCategory m) => m.Code.Equals(assetCat, StringComparison.OrdinalIgnoreCase));
							if (importAssetCategory == null)
							{
								importAssetCategory = new ImportAssetCategory
								{
									Id = importInAppAssetCategoryListItemModel.Id,
									Title = importInAppAssetCategoryListItemModel.Title,
									Code = importInAppAssetCategoryListItemModel.Code,
									Attributes = new List<string>()
								};
								List<string> collection = cnn.Query<string>("\r\n                                    SELECT  \r\n                                    caa.Title\r\n                                    FROM\r\n                                    Client_AssetAttributes caa\r\n                                    LEFT JOIN Template_AssetCategories tac ON caa.AssetCategoryId = tac.Id \r\n                                    WHERE  tac.Code = @p0\r\n                                    GROUP BY caa.Title\r\n                                    ORDER BY caa.Title ASC", new
								{
									p0 = assetCat
								}, null, buffered: true, null, null).ToList();
								importAssetCategory.Attributes.AddRange(collection);
								responseModel.Data.ImportAssetCategories.Add(importAssetCategory);
							}
						}
					}
				}
			}
			responseModel.Status = Status.Success;
			return responseModel;
		}
		catch (Exception ex)
		{
			responseModel.Message = ex.Message;
			responseModel.Status = Status.Fail;
			return responseModel;
		}
	}

	public void ReviewImport(string filePath)
	{
		if (!string.IsNullOrEmpty(filePath))
		{
			if (new FileInfo(filePath).Exists)
			{
				string ext = Path.GetExtension(filePath)?.ToLower();
				ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
				loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
				{
					ResponseModel<ImportPreviewModel> responseModel = new ResponseModel<ImportPreviewModel>();
					if (ext == ".xlsx")
					{
						responseModel = GetImportPreviewExcel(filePath);
					}
					else if (ext == ".dom")
					{
						responseModel = GetImportPreviewDom(filePath);
					}
					else if (ext == ".bk")
					{
						responseModel = GetImportPreviewBk(filePath);
					}
					else if (ext == ".db")
					{
						responseModel = GetImportPreviewDb3(filePath);
					}
					else
					{
						responseModel.Status = Status.Fail;
						responseModel.Message = "Kiểu tập tin không hợp lệ!";
					}
					eLoading.Result = responseModel;
				};
				loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
				{
					if (eLoading.Error != null)
					{
						ShowMessage?.Invoke(eLoading.Error.Message);
					}
					else
					{
						ClearRows?.Invoke();
						ShowStatus?.Invoke(string.Empty);
						ResponseModel<ImportPreviewModel> responseModel2 = eLoading.Result as ResponseModel<ImportPreviewModel>;
						if (responseModel2.IsSuccess)
						{
							ShowStatus?.Invoke($"Có tổng {responseModel2.Data.ClientCount} Khách hàng");
							AddGeneralInfo(responseModel2.Data.ImportGeneralColumns);
							AddAssetCategories(responseModel2.Data.ImportAssetCategories);
							ScrollBarHandler?.Invoke();
						}
						else
						{
							ShowMessage?.Invoke(responseModel2.Message);
						}
					}
				};
				loading.RunWorkerAsync();
			}
			else
			{
				ShowMessage?.Invoke(Res_Messages.NoData);
			}
		}
		else
		{
			ShowMessage?.Invoke(ClientRes.RequireSelectFile);
		}
	}

	private ResponseModel<ImportMappingModel> GetImportMappingFromPreview(ImportPreviewModel previewModel, Guid? folderId = null)
	{
		ResponseModel<ImportMappingModel> responseModel = new ResponseModel<ImportMappingModel>();
		try
		{
			ImportMappingModel importMappingModel = new ImportMappingModel
			{
				ClientCount = previewModel.ClientCount,
				MappingAssets = new List<ImportMappingAsset>(),
				ClientInfoProperties = new List<ImportMappingAttribute>()
			};
			List<ImportAttributeInfo> importAttributes = GetImportAttributes(previewModel.ImportGeneralColumns, folderId);
			List<ImportRowAssetCategoryInfo> importAssetCategories = GetImportAssetCategories(previewModel.ImportAssetCategories, folderId);
			foreach (ImportAttributeInfo rowInfo in importAttributes)
			{
				if (!importMappingModel.ClientInfoProperties.Exists((ImportMappingAttribute q) => q.Name == rowInfo.ImportColumnName))
				{
					importMappingModel.ClientInfoProperties.Add(new ImportMappingAttribute
					{
						Name = rowInfo.ImportColumnName,
						Id = rowInfo.InAppAttributeId,
						DataType = rowInfo.DataType
					});
				}
			}
			foreach (ImportRowAssetCategoryInfo rowInfo2 in importAssetCategories)
			{
				if (importMappingModel.MappingAssets.Exists((ImportMappingAsset m) => m.ImportAssetCategoryName == rowInfo2.ImportAssetCategoryName))
				{
					continue;
				}
				ImportMappingAsset importMappingAsset = new ImportMappingAsset
				{
					AssetAttributes = new List<ImportMappingAttribute>(),
					InAppAssetCategoryId = rowInfo2.InAppAssetCategoryId,
					ImportAssetCategoryCode = rowInfo2.ImportAssetCategoryCode,
					ImportAssetCategoryName = rowInfo2.ImportAssetCategoryName
				};
				foreach (ImportRowAssetInfo rowAssetInfo in rowInfo2.ImportAssetAttributes)
				{
					if (rowAssetInfo.Category != null && rowAssetInfo.Category.InAppAssetCategoryId == rowInfo2.InAppAssetCategoryId && !importMappingAsset.AssetAttributes.Exists((ImportMappingAttribute q) => q.Name == rowAssetInfo.ImportAssetName))
					{
						importMappingAsset.AssetAttributes.Add(new ImportMappingAttribute
						{
							Name = rowAssetInfo.ImportAssetName,
							Id = rowAssetInfo.InAppAssetId,
							DataType = rowAssetInfo.InAppAssetDataType
						});
					}
				}
				importMappingModel.MappingAssets.Add(importMappingAsset);
			}
			responseModel.Status = Status.Success;
			responseModel.Data = importMappingModel;
			return responseModel;
		}
		catch (Exception ex)
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = ex.Message;
			return responseModel;
		}
	}

	private List<ImportAttributeInfo> GetImportAttributes(List<string> importColumns, Guid? folderId = null)
	{
		List<ImportAttributeInfo> list = new List<ImportAttributeInfo>();
		importColumns = importColumns.OrderByDescending((string q) => q == _ClientIdColumnKey).ThenBy((string m) => m).ToList();
		List<ImportAppClientAttribute> source = new List<ImportAppClientAttribute>();
		if (folderId.HasValue)
		{
			source = (from m in _clientService.GetAttributesWithFolderId(_user, folderId.Value)
				select new ImportAppClientAttribute
				{
					Id = m.Id,
					Title = m.Title,
					DataType = m.DataType
				}).ToList();
		}
		foreach (string colName in importColumns)
		{
			ImportAttributeInfo importAttributeInfo = new ImportAttributeInfo
			{
				ImportColumnName = colName
			};
			ImportAppClientAttribute importAppClientAttribute = source.FirstOrDefault((ImportAppClientAttribute m) => m.Title.Equals(colName, StringComparison.OrdinalIgnoreCase));
			if (importAppClientAttribute == null)
			{
				importAppClientAttribute = AppGeneralAttributes.FirstOrDefault((ImportAppClientAttribute m) => m.Title.Equals(colName, StringComparison.OrdinalIgnoreCase));
			}
			if (importAppClientAttribute != null)
			{
				importAppClientAttribute.IsSelected = true;
				importAttributeInfo.InAppAttributeId = importAppClientAttribute.Id;
				importAttributeInfo.InAppAttributeName = importAppClientAttribute.Title;
				importAttributeInfo.DataType = importAppClientAttribute.DataType;
			}
			else if (colName == _ClientIdColumnKey)
			{
				importAttributeInfo.InAppAttributeId = Guid.Empty;
				importAttributeInfo.InAppAttributeName = _ClientIdColumnText;
				importAttributeInfo.DataType = 0;
			}
			else
			{
				ClientImportAttributeModel attributeSearch = ImportAttributes.FirstOrDefault((ClientImportAttributeModel m) => m.ColumnName == colName);
				if (attributeSearch != null)
				{
					ImportAppClientAttribute importAppClientAttribute2 = AppGeneralAttributes.FirstOrDefault((ImportAppClientAttribute m) => m.Title == attributeSearch.AttributeTitle);
					if (importAppClientAttribute2 != null)
					{
						importAppClientAttribute2.IsSelected = true;
						importAttributeInfo.InAppAttributeId = importAppClientAttribute2.Id;
						importAttributeInfo.InAppAttributeName = importAppClientAttribute2.Title;
					}
					else
					{
						importAttributeInfo.InAppAttributeId = Guid.Empty;
						importAttributeInfo.InAppAttributeName = AppGeneralAttributes[0].Title;
					}
				}
				else
				{
					importAttributeInfo.InAppAttributeId = Guid.Empty;
					importAttributeInfo.InAppAttributeName = AppGeneralAttributes[0].Title;
				}
			}
			list.Add(importAttributeInfo);
		}
		return list;
	}

	private void AddGeneralInfo(List<string> importColumns)
	{
		foreach (ImportAttributeInfo importAttribute in GetImportAttributes(importColumns, null))
		{
			AddGeneralRowAction?.Invoke(importAttribute);
		}
	}

	private List<ImportRowAssetCategoryInfo> GetImportAssetCategories(List<ImportAssetCategory> importCategories, Guid? folderId = null)
	{
		List<ImportRowAssetCategoryInfo> list = new List<ImportRowAssetCategoryInfo>();
		foreach (ImportAssetCategory importCategory in importCategories.OrderBy((ImportAssetCategory m) => m.Title))
		{
			ImportRowAssetCategoryInfo importRowAssetCategoryInfo = new ImportRowAssetCategoryInfo
			{
				ImportAssetCategoryCode = importCategory.Code,
				ImportAssetCategoryName = importCategory.Title,
				ImportAssetAttributes = new List<ImportRowAssetInfo>()
			};
			ImportInAppAssetCategoryListItemModel importInAppAssetCategoryListItemModel = AppAssetCategories.FirstOrDefault((ImportInAppAssetCategoryListItemModel m) => m.Title.Equals(importCategory.Title, StringComparison.OrdinalIgnoreCase));
			if (importInAppAssetCategoryListItemModel != null)
			{
				importRowAssetCategoryInfo.InAppAssetCategoryId = importInAppAssetCategoryListItemModel.Id;
				importRowAssetCategoryInfo.InAppAssetCategoryName = importInAppAssetCategoryListItemModel.Title;
			}
			else
			{
				importRowAssetCategoryInfo.InAppAssetCategoryId = Guid.Empty;
				importRowAssetCategoryInfo.InAppAssetCategoryName = AppAssetCategories[0].Title;
			}
			if (importRowAssetCategoryInfo.InAppAssetCategoryId != Guid.Empty)
			{
				importInAppAssetCategoryListItemModel.IsSelected = true;
			}
			if (importCategory.Attributes != null)
			{
				importRowAssetCategoryInfo.ImportAssetNames = importCategory.Attributes.ToArray();
				if (importInAppAssetCategoryListItemModel != null)
				{
					importRowAssetCategoryInfo.ImportAssetAttributes = GetImportAssets(importRowAssetCategoryInfo, importInAppAssetCategoryListItemModel, folderId);
				}
			}
			list.Add(importRowAssetCategoryInfo);
		}
		return list;
	}

	private void AddAssetCategories(List<ImportAssetCategory> importCategories)
	{
		foreach (ImportRowAssetCategoryInfo importAssetCategory in GetImportAssetCategories(importCategories, null))
		{
			AddAssetCategoryRowAction?.Invoke(importAssetCategory);
			foreach (ImportRowAssetInfo importAssetAttribute in importAssetCategory.ImportAssetAttributes)
			{
				AddAssetRowAction?.Invoke(importAssetAttribute);
			}
		}
	}

	public void SaveImportAttribute(UserModel user, List<ClientImportAttributeModel> data, Action complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			ResponseModel result = _clientService.SaveImportAttribute(user, data);
			eLoading.Result = result;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			if (!eLoading.Cancelled && (eLoading.Result as ResponseModel).Status == Status.Success)
			{
				complete?.Invoke();
			}
		};
		loading.RunWorkerAsync();
	}

	public void DeleteAttributeImport(IEnumerable<Guid> listId, Action complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			ResponseModel responseModel = new ResponseModel();
			responseModel = _clientService.DeleteAttributeImport(_user, listId);
			eLoading.Result = responseModel;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			ResponseModel responseModel2 = eLoading.Result as ResponseModel;
			if (responseModel2.Status != Status.Success)
			{
				ShowMessage(responseModel2.Message);
			}
			else
			{
				complete?.Invoke();
			}
		};
		loading.RunWorkerAsync();
	}

	public void GetImportAttributes(Action<List<ClientImportAttributeModel>> complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			eLoading.Result = _clientService.GetImportAttributes(_user);
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			List<ClientImportAttributeModel> obj = eLoading.Result as List<ClientImportAttributeModel>;
			complete?.Invoke(obj);
		};
		loading.RunWorkerAsync();
	}

	public void LoadClientTitles(UserModel user, Action<string[]> complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			string[] suggestAttributes = _clientService.GetSuggestAttributes(user);
			eLoading.Result = suggestAttributes;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			complete?.Invoke(eLoading.Result as string[]);
		};
		loading.RunWorkerAsync();
	}

	public void UploadImportExcelTemplate(UserModel user, int startPosition, string[] filePaths, Action complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			ResponseModel responseModel = new ResponseModel();
			for (int i = 0; i < filePaths.Length; i++)
			{
				FileInfo fileInfo = new FileInfo(filePaths[i]);
				ResponseModel<byte[]> responseModel2 = FileHelper.ReadFile(filePaths[i]);
				if (responseModel2.Status != Status.Success)
				{
					responseModel.Status = Status.Fail;
					responseModel.Message = responseModel2.Message;
					break;
				}
				responseModel = _clientService.UploadImportExcelFileTemplate(user, fileInfo.Name, startPosition + i, responseModel2.Data);
			}
			eLoading.Result = responseModel;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			ResponseModel responseModel3 = eLoading.Result as ResponseModel;
			if (responseModel3.Status != Status.Success)
			{
				ShowMessage(responseModel3.Message);
			}
			else
			{
				complete?.Invoke();
			}
		};
		loading.RunWorkerAsync();
	}

	public void LoadImportExcelTemplates(UserModel user, Action<List<ImportExcelTemplateListItemModel>> complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			eLoading.Result = _clientService.GetImportExcelTemplates(user);
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			List<ImportExcelTemplateListItemModel> obj = eLoading.Result as List<ImportExcelTemplateListItemModel>;
			complete?.Invoke(obj);
		};
		loading.RunWorkerAsync();
	}

	public void DeleteImportExcelTemplate(UserModel user, IEnumerable<Guid> ids, Action complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			ResponseModel responseModel = new ResponseModel();
			responseModel = _clientService.DeleteImportExcelTemplate(_user, ids);
			eLoading.Result = responseModel;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			ResponseModel responseModel2 = eLoading.Result as ResponseModel;
			if (responseModel2.Status != Status.Success)
			{
				ShowMessage(responseModel2.Message);
			}
			else
			{
				complete?.Invoke();
			}
		};
		loading.RunWorkerAsync();
	}

	public List<ClientImportAttributeModel> ChangeImportAttributes(UserModel user)
	{
		ImportAttributes = _clientService.GetImportAttributes(user);
		return ImportAttributes;
	}
}
