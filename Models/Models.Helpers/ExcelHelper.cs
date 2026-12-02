using System;
using System.Data;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using ExcelDataReader;
using Microsoft.Office.Interop.Excel;
using Models.Enums;
using Models.Interfaces.Core;
using Models.Models.Core;
using Models.ResourceFiles.Messages;

namespace Models.Helpers;

public class ExcelHelper
{
	private static bool isDateValue(object obj)
	{
		if (!(obj.GetType() == typeof(DateTime)))
		{
			return obj.GetType() == typeof(DateTime?);
		}
		return true;
	}

	private static bool isNumber(object obj)
	{
		if (!(obj.GetType() == typeof(int)) && !(obj.GetType() == typeof(int?)) && !(obj.GetType() == typeof(long)) && !(obj.GetType() == typeof(long?)) && !(obj.GetType() == typeof(double)) && !(obj.GetType() == typeof(double?)) && !(obj.GetType() == typeof(decimal)))
		{
			return obj.GetType() == typeof(decimal?);
		}
		return true;
	}

	public static ResponseModel<string> Create(ExcelGenerateInfo excelModel, bool columnAutoFit = false, bool rawText = false)
	{
		ResponseModel<string> responseModel = new ResponseModel<string>();
		responseModel.Status = Status.Success;
		if (excelModel != null)
		{
			if (excelModel.Sheets != null && excelModel.Sheets.Count > 0)
			{
				try
				{
					Application obj = (Application)Activator.CreateInstance(Type.GetTypeFromCLSID(new Guid("00024500-0000-0000-C000-000000000046")));
					obj.Visible = false;
					obj.DisplayAlerts = false;
					Application application = obj;
					Workbook workbook = application.Workbooks.Add(XlWBATemplate.xlWBATWorksheet);
					for (int i = 0; i < excelModel.Sheets.Count; i++)
					{
						ExcelSheetModel excelSheetModel = excelModel.Sheets[i];
						Worksheet worksheet = (Worksheet)(dynamic)workbook.Worksheets[i + 1];
						worksheet.Name = excelSheetModel.Name;
						if (rawText)
						{
							worksheet.Columns.NumberFormat = "@";
						}
						int num = 1;
						if (excelSheetModel.ColumnNames != null && excelSheetModel.ColumnNames.Count > 0)
						{
							for (int j = 0; j < excelSheetModel.ColumnNames.Count; j++)
							{
								worksheet.Cells[1, j + num] = excelSheetModel.ColumnNames[j];
							}
							num = 2;
						}
						if (excelSheetModel.Rows != null && excelSheetModel.Rows.Count > 0)
						{
							for (int k = 0; k < excelSheetModel.Rows.Count; k++)
							{
								if (excelSheetModel.Rows[k] != null && excelSheetModel.Rows[k].Values != null && excelSheetModel.Rows[k].Values.Count > 0)
								{
									int num2 = Math.Min(excelSheetModel.ColumnNames.Count, excelSheetModel.Rows[k].Values.Count);
									for (int l = 0; l < num2; l++)
									{
										worksheet.Cells[k + num, l + 1] = excelSheetModel.Rows[k].Values[l];
									}
								}
							}
						}
						if (columnAutoFit)
						{
							worksheet.Columns.AutoFit();
						}
						Marshal.ReleaseComObject(worksheet);
					}
                    //workbook.SaveAs(excelModel.FilePath, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing, XlSaveAsAccessMode.xlNoChange, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing);
                    workbook.SaveAs(excelModel.FilePath, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing, XlSaveAsAccessMode.xlNoChange);

                    GC.Collect();
					GC.WaitForPendingFinalizers();
					workbook.Close(Type.Missing, Type.Missing, Type.Missing);
					Marshal.ReleaseComObject(workbook);
					application.Quit();
					Marshal.ReleaseComObject(application);
					responseModel.Data = excelModel.FilePath;
					responseModel.Status = Status.Success;
				}
				catch (Exception ex)
				{
					ApcLog.Logger.Error(ex);
					responseModel.Message = ex.Message;
					responseModel.Status = Status.Fail;
				}
			}
			else
			{
				responseModel.Status = Status.Fail;
				responseModel.Message = "Lỗi! ExcelModel.Sheets null";
			}
		}
		else
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = "Lỗi! ExcelModel null";
		}
		return responseModel;
	}

	public static ResponseModel<string[][]> Read(string filePath, int wsheet = 1, bool thousandFormat = false, bool keepRawText = false)
	{
		ResponseModel<string[][]> responseModel = new ResponseModel<string[][]>();
		responseModel.Status = Status.Success;
		try
		{
			if (File.Exists(filePath))
			{
				using FileStream fileStream = File.Open(filePath, FileMode.Open, FileAccess.Read);
				using IExcelDataReader self = ExcelReaderFactory.CreateReader(fileStream);
				try
				{
					DataSet dataSet = self.AsDataSet();
					if (dataSet.Tables.Count < wsheet)
					{
						responseModel.Status = Status.Fail;
						responseModel.Message = "Không tìm thấy dữ liệu ở sheet " + wsheet;
						return responseModel;
					}
					DataTable dataTable = dataSet.Tables[wsheet - 1];
					int num = 0;
					bool flag = true;
					int num2 = dataTable.Rows.Count + num;
					int num3 = dataTable.Columns.Count + num;
					string[][] array = new string[num2][];
					for (int i = num; i < num2; i++)
					{
						array[i - num] = new string[num3 - num];
						if (flag)
						{
							for (int j = num; j < num3; j++)
							{
								string text = dataTable.Rows[i][j]?.ToString();
								if (text != null)
								{
									array[i - num][j - num] = text?.ToString();
								}
								if (array[i - num][j - num] == null)
								{
									array[i - num][j - num] = string.Empty;
								}
							}
							flag = false;
							continue;
						}
						for (int k = num; k < num3; k++)
						{
							object obj = dataTable.Rows[i][k];
							if (obj != null)
							{
								string text2 = obj?.ToString();
								bool flag2 = false;
								if (isDateValue(obj))
								{
									text2 = ((DateTime)obj).ToString("dd/MM/yyyy");
									flag2 = true;
								}
								else if (isNumber(obj))
								{
									try
									{
										text2 = ConvertHelper.GroupDecimal((double)obj, isSmallestOrMaxDefault: false);
										flag2 = true;
									}
									catch
									{
									}
								}
								if (keepRawText)
								{
									array[i - num][k - num] = text2;
								}
								else
								{
									try
									{
										if (!flag2)
										{
											string text3 = DateHelper.ReformatDateString(text2);
											if (!string.IsNullOrWhiteSpace(text3))
											{
												text2 = text3;
											}
											else if (Regex.IsMatch(text2.Trim(), "^[0-9,\\.]+"))
											{
												if (decimal.TryParse(text2, NumberStyles.Number, CultureHelper.En, out var result))
												{
													array[i - num][k - num] = ConvertHelper.GroupDecimal(result, isSmallestOrMaxDefault: false);
												}
												else
												{
													array[i - num][k - num] = text2;
												}
											}
											else
											{
												array[i - num][k - num] = text2;
											}
										}
										else
										{
											array[i - num][k - num] = text2;
										}
									}
									catch
									{
										array[i - num][k - num] = text2;
									}
								}
							}
							if (array[i - num][k - num] == null)
							{
								array[i - num][k - num] = string.Empty;
							}
						}
					}
					responseModel.Data = array;
				}
				catch (Exception ex)
				{
					responseModel.Status = Status.Fail;
					responseModel.Message = "try catch error:\r" + ex.ToString();
				}
			}
			else
			{
				responseModel.Status = Status.NotFound;
				responseModel.Message = Res_ValidationMessage.NotFoundData + ":" + filePath;
			}
		}
		catch (Exception ex2)
		{
			if (!ex2.Message.Contains("being used by another process"))
			{
				throw;
			}
			responseModel.Status = Status.Fail;
			responseModel.Message = "Không thể nhập từ excel, phải thoát file excel đang mở trước khi nhập!\n" + filePath;
		}
		return responseModel;
	}

	public static ResponseModel<string> WriteExcel(byte[] fileTemplate, ExcelGenerateInfo info)
	{
		ResponseModel<string> responseModel = new ResponseModel<string>();
		responseModel.Status = Status.Success;
		if (fileTemplate == null || fileTemplate.Length == 0)
		{
			responseModel.Status = Status.NotFound;
			responseModel.Message = Res_Messages.NoData;
		}
		else if (info != null && info.Sheets != null && info.Sheets.Count > 0)
		{
			object missing = Type.Missing;
			Application application = null;
			Workbook workbook = null;
			try
			{
				application = (Application)Activator.CreateInstance(Type.GetTypeFromCLSID(new Guid("00024500-0000-0000-C000-000000000046")));
				application.Visible = false;
				application.DisplayAlerts = false;
				workbook = application.Workbooks.Add(missing);
				for (int i = 0; i < info.Sheets.Count; i++)
				{
					Worksheet worksheet = null;
					worksheet = ((i != 0) ? ((Worksheet)(dynamic)workbook.Sheets.Add(missing, missing, 1, missing)) : ((Worksheet)(dynamic)workbook.ActiveSheet));
					worksheet.Name = info.Sheets[i].Name;
					// Định dạng Text cho cả sheet một lần (trước đây đặt lại ở mỗi dòng).
					worksheet.Cells.NumberFormat = "@";
					for (int j = 0; j < info.Sheets[i].ColumnNames.Count; j++)
					{
						int num = 1;
						int num2 = j + 1;
						worksheet.Cells[num, num2] = info.Sheets[i].ColumnNames[j];
						((dynamic)worksheet.Cells[num, num2]).Font.Bold = true;
					}
					for (int k = 0; k < info.Sheets[i].Rows.Count; k++)
					{
						int num3 = k + 2;
						ExcelRowModel excelRowModel = info.Sheets[i].Rows[k];
						for (int l = 0; l < info.Sheets[i].ColumnNames.Count; l++)
						{
							int num4 = l + 1;
							string text = excelRowModel.Values[l];
							if (!string.IsNullOrEmpty(text))
							{
								worksheet.Cells[num3, num4] = text;
							}
						}
					}
					worksheet.Columns.AutoFit();
					Marshal.ReleaseComObject(worksheet);
				}
				workbook.SaveAs(info.FilePath, XlFileFormat.xlOpenXMLWorkbook, missing, missing, missing, missing, XlSaveAsAccessMode.xlNoChange, missing, missing, missing, missing);
			}
			finally
			{
				// Luôn đóng Excel: nếu lỗi giữa chừng, EXCEL.EXE ẩn chứa dữ liệu khách hàng không còn treo lại.
				if (workbook != null)
				{
					try
					{
						workbook.Close(false, missing, missing);
					}
					catch
					{
					}
					Marshal.ReleaseComObject(workbook);
				}
				if (application != null)
				{
					try
					{
						application.Quit();
					}
					catch
					{
					}
					Marshal.ReleaseComObject(application);
				}
				GC.Collect();
				GC.WaitForPendingFinalizers();
			}
		}
		else
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = "info object or info.Sheets null!";
		}
		return responseModel;
	}
}
