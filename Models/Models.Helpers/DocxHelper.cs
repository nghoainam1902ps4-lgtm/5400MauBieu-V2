using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using DocxLibrary;
using DocxLibrary.Documents;
using Microsoft.Office.Interop.Word;
using Models.Enums;
using Models.Extensions;
using Models.Interfaces.Core;
using Models.Models.Core;
using Models.ResourceFiles.Messages;

namespace Models.Helpers;

public class DocxHelper
{
    public static List<string> GetAttributes(string filePath)
    {
        List<string> list = null;
        try
        {
            using Docx docx = Docx.Load(filePath);
            MatchCollection matchCollection = Regex.Matches(docx.Text, "\\[.*?\\]");
            if (matchCollection.Count > 0)
            {
                list = new List<string>();
                foreach (Match item in matchCollection)
                {
                    if (!list.Any((string m) => m == item.Value))
                    {
                        list.Add(item.Value);
                    }
                }
            }
        }
        catch (Exception)
        {
        }
        return list;
    }
    public static void UpdateCheckboxes(string filePath, Dictionary<string, bool> checkboxStates)
    {
        using (Docx docx = Docx.Load(filePath))
        {
            foreach (var checkbox in checkboxStates)
            {
                string checkboxName = checkbox.Key; // Ten của checkbox trong tài lieu
                bool isChecked = checkbox.Value; // Trang thai danh dau

                // Tim và cap nhat checkbox trong tài liệu
                foreach (var paragraph in docx.Paragraphs)
                {
                    if (paragraph.Text.Contains(checkboxName))
                    {
                        // Đánh dấu checkbox
                        if (isChecked)
                        {
                            paragraph.ReplaceText(GetReplaceTextOption($"[{checkboxName}]", "☑")); // Checkbox đã đánh dấu
                        }
                        else
                        {
                            paragraph.ReplaceText(GetReplaceTextOption($"[{checkboxName}]", "☐")); // Checkbox trống
                        }
                    }
                }
            }
            docx.Save();
        }
    }
    private static void FindAndReplace(Application wApp, string findText, string replaceWithText)
    {
        Find find = wApp.Selection.Find;
        find.ClearFormatting();
        find.Text = findText;
        find.Replacement.ClearFormatting();
        find.Replacement.Text = replaceWithText;
        object FindText = Missing.Value;
        object Replace = WdReplace.wdReplaceAll;
        find.Execute(ref FindText, ref FindText, ref FindText, ref FindText, ref FindText, ref FindText, ref FindText, ref FindText, ref FindText, ref FindText, ref Replace, ref FindText, ref FindText, ref FindText, ref FindText);
    }

    private static StringReplaceTextOptions GetReplaceTextOption(string oldVal, string newVal, RegexOptions regex = RegexOptions.None)
    {
        return new StringReplaceTextOptions
        {
            SearchValue = oldVal,
            NewValue = newVal,
            RegExOptions = regex
        };
    }

    private static void RemoveRows(Table table, string keyName)
    {
        int num = 0;
        int rowCount = table.RowCount;
        while (num < rowCount)
        {
            Row row = table.Rows[num];
            List<Table> tables = row.Tables;
            if (tables != null && tables.Count > 0)
            {
                int num2 = 0;
                int num3 = row.Tables.Count;
                while (num2 < num3)
                {
                    RemoveRows(row.Tables[num2], keyName);
                    if (num3 != row.Tables.Count)
                    {
                        num3 = row.Tables.Count;
                        num3 = 0;
                    }
                    else
                    {
                        num2++;
                    }
                }
            }
            string text = string.Join("\t", from Paragraph q in row.Paragraphs
                                            select q.Text);
            if (!string.IsNullOrEmpty(text) && text.Contains(keyName))
            {
                table.RemoveRow(num);
            }
            if (rowCount != table.RowCount)
            {
                rowCount = table.RowCount;
            }
            else
            {
                num++;
            }
        }
    }

    public static ResponseModel Generate(FileGenerateInfo<DocxKeyValue> generateInfo)
    {
        string text = string.Empty;
        string text2 = string.Empty;
        try
        {
            _ = string.Empty;
            using Docx docx = Docx.Load(generateInfo.FilePath);
            if (docx.IsPasswordProtected)
            {
                docx.DisablePasswordProtection();
            }
            foreach (FileTableInfo<DocxKeyValue> table2 in generateInfo.Tables)
            {
                int num = 0;
                int count = docx.Tables.Count;
                while (num < count)
                {
                    Table table = docx.Tables[num];
                    int num2 = table.Rows.Count;
                    int num3 = 0;
                    if (!table2.NeedToKeep)
                    {
                        foreach (string name in table2.Names)
                        {
                            RemoveRows(table, name);
                        }
                    }
                    else
                    {
                        while (num3 < num2)
                        {
                            string text3 = table.Rows[num3].Cells[0].Paragraphs[0].Text;
                            if (!string.IsNullOrEmpty(text3) && table2.Names.Exists((string q) => text3.Contains(q)))
                            {
                                List<Row> list = new List<Row>();
                                if (num3 > int.MaxValue)
                                {
                                    string title = table.Rows[num3 - 1].Xml.Value;
                                    if (!string.IsNullOrEmpty(title) && table2.Names.Exists((string q) => title.Contains(q)))
                                    {
                                        list.Add(table.Rows[num3 - 1]);
                                    }
                                }
                                list.Add(table.Rows[num3]);
                                for (int i = 0; i < table2.Rows.Count - 1; i++)
                                {
                                    for (int j = 0; j < list.Count; j++)
                                    {
                                        int index = num3 + i * list.Count + j + 1;
                                        table.InsertRow(list[j], index);
                                    }
                                }
                                num3 = num3 + 1 - list.Count;
                                for (int k = 0; k < table2.Rows.Count; k++)
                                {
                                    for (int l = 0; l < list.Count; l++)
                                    {
                                        int index2 = num3 + k * list.Count + l;
                                        foreach (DocxKeyValue property in table2.Rows[k].Properties)
                                        {
                                            text = property.Key;
                                            table.Rows[index2].ReplaceText(GetReplaceTextOption(property.Key, property.Value, RegexOptions.IgnoreCase));
                                        }
                                    }
                                }
                                num3 += table2.Rows.Count * list.Count;
                                num2 += (table2.Rows.Count - 1) * list.Count;
                            }
                            else
                            {
                                num3++;
                            }
                        }
                    }
                    if (count != docx.Tables.Count)
                    {
                        num = 0;
                        count = docx.Tables.Count;
                    }
                    else
                    {
                        num++;
                    }
                }
            }
            // Bảng nguyên khối [Bảng.Tên] (phương án kiểu bảng tính).
            DocxBlockWriter.Insert(docx, generateInfo.Blocks);
            foreach (DocxKeyValue property2 in generateInfo.Properties)
            {
                text = property2.Key;
                XmlConvert.VerifyXmlChars(property2.Value ?? string.Empty);
                docx.ReplaceText(GetReplaceTextOption(property2.Key, property2.Value, RegexOptions.IgnoreCase));
            }
            docx.EnablePasswordProtection();
            docx.Save();
        }
        catch (Exception ex)
        {
            string text4 = ex.Message;
            if (ex.Message.Contains("is an invalid character"))
            {
                text4 = "Nội dung có chứa ký tự không hợp lệ!";
            }
            text2 = text + ": " + text4;
        }
        return new ResponseModel
        {
            Message = text2,
            Status = (text2.IsNullOrWhiteSpace() ? Status.Success : Status.Fail)
        };
    }

    public static ResponseModel Generate(DocxGenerateList info, ILoading loading, Action<DocxGenerateReport> report = null)
    {
        ResponseModel responseModel = new ResponseModel();
        if (info != null && info.Pages != null && info.Pages.Count > 0)
        {
            try
            {
                using (Docx docx = Docx.Load(info.FilePath))
                {
                    report?.Invoke(new DocxGenerateReport
                    {
                        ItemIndex = 1,
                        Total = info.Pages.Count
                    });
                    if (info.GeneralInfo != null && info.GeneralInfo.Count > 0)
                    {
                        foreach (DocxKeyValue item in info.GeneralInfo)
                        {
                            docx.ReplaceText(GetReplaceTextOption(item.Key, item.Value));
                        }
                    }
                    docx.Save();
                }
                using (Docx docx2 = Docx.Load(info.FilePath))
                {
                    FileInfo fileInfo = new FileInfo(info.FilePath);
                    FileInfo fileInfo2 = fileInfo.CopyTo(fileInfo.DirectoryName + "//" + Guid.NewGuid().ToString() + ".docx");
                    foreach (DocxKeyValue property in info.Pages[0].Properties)
                    {
                        docx2.ReplaceText(GetReplaceTextOption(property.Key, property.Value));
                    }
                    for (int i = 1; i < info.Pages.Count; i++)
                    {
                        FileInfo fileInfo3 = fileInfo2.CopyTo(fileInfo2.DirectoryName + "//" + Guid.NewGuid().ToString() + ".docx");
                        report?.Invoke(new DocxGenerateReport
                        {
                            ItemIndex = i + 1,
                            Total = info.Pages.Count
                        });
                        using (Docx docx3 = Docx.Load(fileInfo3.FullName))
                        {
                            foreach (DocxKeyValue property2 in info.Pages[i].Properties)
                            {
                                docx3.ReplaceText(GetReplaceTextOption(property2.Key, property2.Value));
                            }
                            docx3.Save();
                        }
                        docx2.InsertSectionPageBreak();
                        using (Docx remote_document = Docx.Load(fileInfo3.FullName))
                        {
                            docx2.InsertDocument(remote_document);
                        }
                        fileInfo3.Delete();
                        if (loading.CancellationPending)
                        {
                            break;
                        }
                    }
                    docx2.Save();
                    fileInfo2.Delete();
                }
                responseModel.Status = Status.Success;
            }
            catch (Exception ex)
            {
                responseModel.Message = ex.Message;
                responseModel.Status = Status.Fail;
            }
        }
        else
        {
            responseModel.Status = Status.Fail;
            responseModel.Message = Res_Messages.NoDataSelected;
        }
        return responseModel;
    }

    public static List<DocxTableKeyModel> ExistsTables(string filePath, List<string> tableKeys)
    {
        List<DocxTableKeyModel> list = new List<DocxTableKeyModel>();
        using Docx docx = Docx.Load(filePath);
        for (int i = 0; i < docx.Tables.Count; i++)
        {
            Table table = docx.Tables[i];
            foreach (string tableKey in tableKeys)
            {
                for (int j = 0; j < table.Rows.Count; j++)
                {
                    ReadOnlyCollection<Paragraph> paragraphs = table.Rows[j].Cells[0].Paragraphs;
                    if (paragraphs.Count == 0)
                    {
                        continue;
                    }
                    string text = paragraphs[0].Text;
                    string text2 = paragraphs[0].Text;
                    if (table.Rows[j].Cells.Count > 1)
                    {
                        paragraphs = table.Rows[j].Cells[1].Paragraphs;
                        if (paragraphs.Count > 0)
                        {
                            text2 = text2 + "\t" + paragraphs[0].Text;
                        }
                    }
                    if (string.IsNullOrEmpty(text))
                    {
                        continue;
                    }
                    DocxTableKeyModel docxTableKeyModel = null;
                    if (Regex.IsMatch(text, Regex.Escape("[" + tableKey + ".") + "\\S*[\\.]{0,1}" + Regex.Escape("STT]")))
                    {
                        string tableName = Regex.Match(text, Regex.Escape("[" + tableKey + ".") + "\\S*[\\.]{0,1}" + Regex.Escape("STT]")).Value;
                        docxTableKeyModel = list.FirstOrDefault((DocxTableKeyModel q) => q.TableKey == tableName);
                        if (docxTableKeyModel == null)
                        {
                            docxTableKeyModel = new DocxTableKeyModel
                            {
                                TableCode = tableKey,
                                TableKey = tableName,
                                ExtensionKeys = new List<string>()
                            };
                            list.Add(docxTableKeyModel);
                        }
                    }
                    // Khoá [X.STT] chỉ nằm ở ô thứ hai (không có ở ô đầu) thì chưa có model để gắn ExtensionKeys.
                    if (docxTableKeyModel == null || !Regex.IsMatch(text2, Regex.Escape("[" + tableKey + ".") + "\\S*[\\.]{0,1}" + Regex.Escape("STT]")))
                    {
                        continue;
                    }
                    foreach (string item in (from Match q in Regex.Matches(text2, Regex.Escape("[" + tableKey + ".") + ".\\S*[\\.]{0,1}" + Regex.Escape("STT]"))
                                             select q.Value).ToList())
                    {
                        if (!(docxTableKeyModel.TableKey == item) && !docxTableKeyModel.ExtensionKeys.Contains(item))
                        {
                            docxTableKeyModel.ExtensionKeys.Add(item);
                        }
                    }
                }
            }
        }
        for (int k = 0; k < docx.Tables.Count; k++)
        {
            Table table2 = docx.Tables[k];
            string input = string.Join("\t", table2.Paragraphs.Select((Paragraph q) => q.Text).ToList());
            foreach (DocxTableKeyModel item2 in list)
            {
                List<string> collection = (from Match q in Regex.Matches(input, "\\[" + Regex.Escape(item2.TableCode) + "\\.START[-]{0,1}\\d+\\]")
                                           select q.Value).ToList();
                item2.ExtensionKeys.AddRange(collection);
                item2.ExtensionKeys = item2.ExtensionKeys.Distinct().ToList();
            }
        }
        return list;
    }

    public static void ConvertPdf(string input, string output)
    {
        Application obj = null;
        Microsoft.Office.Interop.Word.Document document = null;
        object ConfirmConversions = Missing.Value;
        try
        {
            obj = (Application)Activator.CreateInstance(Type.GetTypeFromCLSID(new Guid("000209FF-0000-0000-C000-000000000046")));
            obj.Visible = false;
            object Visible = true;
            object ReadOnly = false;
            object FileName = input;
            object FileName2 = output;
            object FileFormat = WdSaveFormat.wdFormatPDF;
            document = obj.Documents.Open(ref FileName, ref ConfirmConversions, ref ReadOnly, ref ConfirmConversions, ref ConfirmConversions, ref ConfirmConversions, ref ConfirmConversions, ref ConfirmConversions, ref ConfirmConversions, ref ConfirmConversions, ref ConfirmConversions, ref Visible, ref ConfirmConversions, ref ConfirmConversions, ref ConfirmConversions, ref ConfirmConversions);
            document.Activate();
            document.SaveAs(ref FileName2, ref FileFormat, ref ConfirmConversions, ref ConfirmConversions, ref ConfirmConversions, ref ConfirmConversions, ref ConfirmConversions, ref ConfirmConversions, ref ConfirmConversions, ref ConfirmConversions, ref ConfirmConversions, ref ConfirmConversions, ref ConfirmConversions, ref ConfirmConversions, ref ConfirmConversions, ref ConfirmConversions);
        }
        finally
        {
            // Luôn đóng Word: nếu lỗi giữa chừng, WINWORD.EXE ẩn giữ file hồ sơ khách hàng sẽ không còn treo lại.
            if (document != null)
            {
                object SaveChanges = false;
                object OriginalFormat = Type.Missing;
                object RouteDocument = Type.Missing;
                try
                {
                    document.Close(ref SaveChanges, ref OriginalFormat, ref RouteDocument);
                }
                catch
                {
                }
                System.Runtime.InteropServices.Marshal.ReleaseComObject(document);
            }
            if (obj != null)
            {
                try
                {
                    obj.Quit(ref ConfirmConversions, ref ConfirmConversions, ref ConfirmConversions);
                }
                catch
                {
                }
                System.Runtime.InteropServices.Marshal.ReleaseComObject(obj);
            }
        }
    }

    public static int FindText(string docxFilePath, string text)
    {
        int num = 0;
        using Docx docx = Docx.Load(docxFilePath);
        foreach (Paragraph paragraph in docx.Paragraphs)
        {
            if (paragraph != null && !string.IsNullOrEmpty(paragraph.Text))
            {
                num += Regex.Matches(paragraph.Text, Regex.Escape(text), RegexOptions.IgnoreCase).Count;
            }
        }
        return num;
    }

    public static string GetFullText(string docxFilePath)
    {
        StringBuilder stringBuilder = new StringBuilder();
        using (Docx docx = Docx.Load(docxFilePath))
        {
            foreach (Paragraph paragraph in docx.Paragraphs)
            {
                if (paragraph != null && !string.IsNullOrEmpty(paragraph.Text))
                {
                    stringBuilder.Append(paragraph.Text + "\r\n");
                }
            }
        }
        return stringBuilder.ToString();
    }

    public static void ReplaceText(string filePath, string oldText, string newText)
    {
        using (Docx docx = Docx.Load(filePath))
        {
            foreach (Paragraph paragraph in docx.Paragraphs)
            {
                if (paragraph != null && !string.IsNullOrEmpty(paragraph.Text))
                {
                    paragraph.ReplaceText(GetReplaceTextOption(oldText, newText));
                }
            }
            docx.Save();
        }
        if (Path.GetExtension(filePath.ToLower()) != ".docx" && File.Exists(filePath + ".docx"))
        {
            File.Delete(filePath);
            File.Move(filePath + ".docx", filePath);
        }
    }

    public static bool IsPasswordProtected(string filePath)
    {
        using Docx docx = Docx.Load(filePath);
        return docx.IsPasswordProtected;
    }
}
