using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using Ninject;
using Ninject.Parameters;
using Models.Enums;
using Models.Helpers;
using Models.Interfaces.Client;
using Models.Interfaces.Core;
using Models.Models.Client.Export;
using Models.Models.Core;
using Models.ResourceFiles.Client;
using Models.ResourceFiles.Messages;

namespace BUS.KhachHang;

public class ClientExportBusiness : IClientExportBusiness
{
	private UserModel _user;

	private IFormOwner _owner;

	private IFileTemplate _fileTemplate;

	private IClientService _clientService;

	public Action<string> ShowMessages { get; set; }

	public ClientExportBusiness(IClientService clientService, IFileTemplate fileTemplate)
	{
		_fileTemplate = fileTemplate;
		_clientService = clientService;
	}

	public void Init(IFormOwner owner, UserModel user)
	{
		_user = user;
		_owner = owner;
	}

	public void Export(List<Guid> clients, Action<int, int> report, Action<ResponseModel<string>> complete)
	{
		ResponseModel<string> result = new ResponseModel<string>();
		if (clients == null || clients.Count == 0)
		{
			result.Status = Status.Fail;
			result.Message = ClientRes.ExportClient_Require;
			complete?.Invoke(result);
			return;
		}
		ISaveFileDialog sfd = MauBieuIoc.Kernel.Get<ISaveFileDialog>(new IParameter[0]).Init("Backup file (*.bk)|*.bk", "bk", true, true);
		sfd.FileName = $"{DateTime.Now.Year}-{DateTime.Now.Month}-{DateTime.Now.Day}-{DateTime.Now.Hour}-{DateTime.Now.Minute}-{DateTime.Now.Second}";
		if (!sfd.ShowDialog())
		{
			return;
		}
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			ResponseModel<string> responseModel = new ResponseModel<string>();
			try
			{
				ClientExportModel clientExportModel = new ClientExportModel
				{
					IsApcEnter = true,
					Clients = new List<ClientInfoModel>()
				};
				int count = clients.Count;
				int num = 0;
				foreach (Guid client in clients)
				{
					ClientInfoModel clientExport = _clientService.GetClientExport(_user, client);
					clientExport.ClientId = client;
					num++;
					report(num, count);
					clientExportModel.Clients.Add(clientExport);
				}
				File.WriteAllText(sfd.FileName, JsonConvert.SerializeObject(clientExportModel));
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
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			result = eLoading.Result as ResponseModel<string>;
			complete?.Invoke(result);
		};
		loading.RunWorkerAsync();
	}

	public void GetGroupExport(Action<List<GroupExportExcelModel>> complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			List<GroupExportExcelModel> groupExport = _clientService.GetGroupExport(_user);
			eLoading.Result = groupExport;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			List<GroupExportExcelModel> obj = eLoading.Result as List<GroupExportExcelModel>;
			complete?.Invoke(obj);
		};
		loading.RunWorkerAsync();
	}

	public void GetColumnInGroup(Guid id, Action<List<ColumnExportModel>> complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			List<ColumnExportModel> columnInGroup = _clientService.GetColumnInGroup(_user, id);
			eLoading.Result = columnInGroup;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			List<ColumnExportModel> obj = eLoading.Result as List<ColumnExportModel>;
			complete?.Invoke(obj);
		};
		loading.RunWorkerAsync();
	}

	public void ExportToExcel(List<ColumnExportModel> columnHeaders, List<AssetExportItem> assetAttributes, List<Guid> clientIds, Action<int, int> reportAction, Action completeAction)
	{
		ISaveFileDialog sfd = MauBieuIoc.Kernel.Get<ISaveFileDialog>(new IParameter[0]).Init("Backup file (*.xlsx)|*.xlsx", "xlsx", true, true);
		sfd.FileName = "KhachHang_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx";
		if (!sfd.ShowDialog())
		{
			return;
		}
		_ = sfd.FileName;
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			List<ClientExportList> allAttributeValueExport = _clientService.GetAllAttributeValueExport(_user, clientIds);
			ExcelGenerateInfo excelGenerateInfo = new ExcelGenerateInfo
			{
				FilePath = sfd.FileName,
				Sheets = new List<ExcelSheetModel>()
			};
			ExcelSheetModel excelSheetModel = new ExcelSheetModel
			{
				Name = _fileTemplate.SheetName,
				ColumnNames = new List<string>(),
				Rows = new List<ExcelRowModel>()
			};
			ExcelRowModel excelRowModel = new ExcelRowModel
			{
				Values = new List<string>()
			};
			if (columnHeaders != null)
			{
				foreach (ColumnExportModel columnHeader2 in columnHeaders)
				{
					excelSheetModel.ColumnNames.Add(columnHeader2.Title);
					excelRowModel.Values.Add(string.Empty);
				}
			}
			List<string> list = new List<string>();
			// Tra cứu O(1) thay cho list.Contains/IndexOf và lọc list2 theo từng KH (trước đây O(n²) khi xuất nhiều KH).
			Dictionary<string, int> assetColumnIndex = new Dictionary<string, int>();
			ILookup<Guid, ClientAssetValueItem> assetValuesByClient = null;
			List<ClientAssetValueItem> list2 = null;
			if (assetAttributes != null && assetAttributes.Count > 0)
			{
				list2 = _clientService.GetClientAssetValues(_user, assetAttributes, clientIds);
				foreach (var item3 in (from m in list2
					group m by new { m.CategoryId, m.CategoryCode, m.CategoryPosition } into q
					orderby q.Key.CategoryPosition
					select q).ToList())
				{
					long num = 0L;
					if (item3.Count() > 0)
					{
						num = item3.Max((ClientAssetValueItem q) => q.RowNumber);
					}
					for (int i = 1; i <= num; i++)
					{
						foreach (AssetExportItem assetAttribute in assetAttributes)
						{
							string item = $"{assetAttribute.CategoryCode}.{assetAttribute.AttributeTitle} {i}";
							if (!assetColumnIndex.ContainsKey(item))
							{
								assetColumnIndex[item] = list.Count;
								list.Add(item);
							}
						}
					}
				}
				foreach (string item4 in list)
				{
					excelSheetModel.ColumnNames.Add(item4);
					excelRowModel.Values.Add(string.Empty);
				}
				assetValuesByClient = list2.ToLookup((ClientAssetValueItem q) => q.ClientId);
			}
			if (allAttributeValueExport.Count > 0)
			{
				int num2 = 0;
				foreach (ClientExportList clientAttribute in allAttributeValueExport)
				{
					ExcelRowModel excelRowModel2 = excelRowModel.Clone();
					if (columnHeaders != null)
					{
						Dictionary<Guid, AttributeExport> valueById = new Dictionary<Guid, AttributeExport>();
						foreach (AttributeExport value in clientAttribute.Values)
						{
							if (!valueById.ContainsKey(value.Id))
							{
								valueById[value.Id] = value;
							}
						}
						foreach (ColumnExportModel columnHeader in columnHeaders)
						{
							valueById.TryGetValue(columnHeader.Id, out AttributeExport attributeExport);
							if (attributeExport != null)
							{
								excelRowModel2.Values[columnHeaders.IndexOf(columnHeader)] = attributeExport.Value;
							}
						}
					}
					if (list2 != null && list2.Count > 0)
					{
						foreach (var item5 in (from m in assetValuesByClient[clientAttribute.ClientId]
							group m by new { m.CategoryId, m.CategoryCode, m.CategoryPosition } into q
							orderby q.Key.CategoryPosition
							select q).ToList())
						{
							foreach (AssetExportItem assetAtt in assetAttributes)
							{
								foreach (ClientAssetValueItem item6 in item5.Where((ClientAssetValueItem q) => q.AttributeId == assetAtt.Id).ToList())
								{
									string item2 = $"{item5.Key.CategoryCode}.{assetAtt.AttributeTitle} {item6.RowNumber}";
									if (assetColumnIndex.TryGetValue(item2, out int num3))
									{
										num3 += columnHeaders?.Count ?? 0;
										excelRowModel2.Values[num3] = item6.Value;
									}
								}
							}
						}
						excelSheetModel.Rows.Add(excelRowModel2);
					}
					else
					{
						excelSheetModel.Rows.Add(excelRowModel2);
					}
					num2++;
					loading.ReportProgress(num2 * 100 / allAttributeValueExport.Count, (dynamic)new
					{
						Finish = num2,
						Count = allAttributeValueExport.Count
					});
				}
			}
			excelGenerateInfo.Sheets.Add(excelSheetModel);
			eLoading.Result = ExcelHelper.WriteExcel(_fileTemplate.FileExcel, excelGenerateInfo);
		};
		loading.ProgressChanged += delegate(object loadingSender, ProgressChangedEventArgs eLoading)
		{
			dynamic userState = eLoading.UserState;
			reportAction((int)userState.Finish, (int)userState.Count);
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			if (eLoading.Error != null)
			{
				_owner.ShowError(eLoading.Error.Message);
			}
			else if (eLoading.Result is ResponseModel<string> { IsSuccess: not false })
			{
				Process.Start(Path.GetDirectoryName(sfd.FileName));
				completeAction?.Invoke();
			}
			else
			{
				_owner.ShowError("Đã xãy ra lỗi trong quá trình thực hiện: WriteExcelResult is null");
			}
		};
		loading.RunWorkerAsync();
	}
}
