using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using System.Reflection;
using Controls.Controls;
using Controls.Forms;
using Controls.Interfaces;
using GD.PhuongAn;
using GD.QLTep;
using GD.Template;
using GD.Tienich;
using Ninject;
using Ninject.Parameters;
using Models.Enums;
using Models.Extensions;
using Models.Helpers;
using Models.Interfaces.Client;
using Models.Interfaces.Core;
using Models.Interfaces.FileManager;
using Models.Interfaces.Info;
using Models.Interfaces.Main;
using Models.Interfaces.PhuongAn;
using Models.Interfaces.Profile;
using Models.Interfaces.Template;
using Models.Models.Client;
using Models.Models.Core;
using Models.Models.Info;
using Models.Models.Profile;
using Models.PhuongAn;
using Models.ResourceFiles.Messages;
using Models.ResourceFiles.Profile;
using Sunny.UI;
using Dpi = Controls.Helpers.DpiHelper;

namespace GD.Hoso;

public class gd_HoSo_TaoHoSo : BaseForm, IFormTracking
{

    private string _primaryName;

    private string _docFolderPath;

    private bool _hasAlertAsset;

    private bool _saveCustomer;

    // Độ rộng thiết kế ở 96 DPI, nhân theo DPI màn hình (nút bên phải đã to theo DPI; để nguyên số cũ
    // thì ở 150% cột nút thứ hai bị cắt).
    private int RightWithDefault = Dpi.Scale(209);

    private int LeftWithDefault = Dpi.Scale(540);

    private int FixWith = Dpi.Scale(33);

    private int FixNoneStyle = Dpi.Scale(16);

    private bool _isAutoPrint;

    private Guid? _onlyFolderId;

    private IInfoService _infoService;

    private Guid _profileFolderTemplateId;

    private IProfileService _profileService;

    private IProfileBusiness _profileBusiness;

    private ProfileClientInfoModel _clientInfo;

    private List<InfoBranchModel> _branchInfo;

    private List<InfoGeneralModel> _generalInfo;

    private List<InfoPersonalModel> _personalInfo;

    private ProfileFolderTemplateModel _profileFolderTemplate;

    private Dictionary<Guid, string> _searchResultColumns;

    private IFileManagerService _fileManagerService;

    private ITemplateAssetService _templateAssetService;

    private IProfileExportBusiness _profileExportBusiness;

    private IClientImportBusiness _clientImportBusiness;

    private IMainService _mainService;

    private IUserSetting _userSetting;

    public int CheckVersion = 10;

    private List<AttributeReferenceRowModel> attributeRows = new List<AttributeReferenceRowModel>();

    private IContainer components;

    private ToolStripMenuItem _menuExportBk;

    private ToolStripMenuItem _menuForm;

    private ToolStripMenuItem _menuTab;

    private ToolStripMenuItem _menuFontDown;

    private ToolStripMenuItem _menuFontUp;

    private ContextMenuStrip _menuSetting;

    private OpenFileDialog openFileLoadExcel;

    private SplitContainer splitContainerMain;

    private FlowLayoutPanel _groupBox;

    private Button _bt_Test;

    private Panel panelLeft;

    private Panel panelButton;

    private Button_5491 _btSaveClient;

    private Button_5491 _btSearch;

    private Button_5491 _btNewData;
    private Button_5491 _btOpenList;

    private Grid5491 _grid;

    private FlowLayoutPanel assetPanel;

    private FlowLayoutPanel pnBottom;

    private Button_5491 btnLoadExcel;

    private Button_5491 btnClipboard;

    private Button_5491 btnScanQR;

    private ToolTip toolTipMain;

    private UIImageButton btnFontUp;

    private UIImageButton btnFontDown;

    private LabelMB label1;

    private UIImageButton btnFontReset;

    private Button_5491 importBKFile;

    private OpenFileDialog openFileBk;

    //private Panel pnMain;
    private UIPanel pnMain;

    private DataGridViewTextBoxColumn _col_Name;

    private DataGridViewTextBoxColumn _col_Value;

    private DataGridViewTextBoxColumn _col_DataType;

    private List<ClipboardConfigModel> ClipboardConfigs { get; set; }

    private List<QRCodeConfigModel> QRCodeConfigs { get; set; }

    private string ClipboardGroup => "Profile";

    private string FormCodeDefault => "000000";

    private string ChangeUserInfoName => "Thay đổi thông tin người dùng";

    private string ChangeBranchName => "Thay đổi thông tin chi nhánh, PGD hiện tại";

    public bool HasChange { get; set; }

    public bool IsClose { get; set; }

    public string FormCode { get; set; }

    private bool isLoaded { get; set; }

    private static Dictionary<string, gd_Hoso_Danhsach> AssetShowingList { get; set; } = new Dictionary<string, gd_Hoso_Danhsach>();

    private static Dictionary<string, ProfileFormTempConfig> FormConfig { get; } = new Dictionary<string, ProfileFormTempConfig>();

    public gd_HoSo_TaoHoSo(IProfileService profileService, IInfoService infoService, IFileManagerService fileManagerService, ITemplateAssetService templateAssetService, IProfileExportBusiness profileExportBusiness, IProfileBusiness profileBusiness, IClientImportBusiness clientImportBusiness, IMainService mainService, string docFolderPath, IUserSetting userSetting)
    {
        InitializeComponent();
        _infoService = infoService;
        _docFolderPath = docFolderPath;
        _profileService = profileService;
        _profileBusiness = profileBusiness;
        _fileManagerService = fileManagerService;
        _templateAssetService = templateAssetService;
        _profileExportBusiness = profileExportBusiness;
        _clientImportBusiness = clientImportBusiness;
        _mainService = mainService;
        _userSetting = userSetting;
        _grid.ExtensionFormulas = new Dictionary<ExtFormulaName, Func<string, DataType, string>>
        {
            [ExtFormulaName.DanhSach] = DanhSach,
            [ExtFormulaName.HoSo] = HoSo,
            [ExtFormulaName.DanhSachTongCong] = DanhSachTongCong,
            [ExtFormulaName.DanhSachNoi] = DanhSachNoi
        };
    }

    private int CalculateLeftWith(int RightColumnCount)
    {
        if (base.Width < Dpi.Scale(766))
        {
            return LeftWithDefault;
        }
        return base.Width - RightWithDefault * RightColumnCount - FixWith + ((base.FormBorderStyle == FormBorderStyle.None) ? FixNoneStyle : 0);
    }

    public string DanhSach(string valueStr, DataType typeMatch)
    {
        string[] item = FormulaHelper.MatchSplit(valueStr, "(?:(\\{\\{;\\}\\}))").Item2;
        if (item.Length != 3)
        {
            item = FormulaHelper.MatchSplit(valueStr.Trim(), "\\][ ]*\\[").Item2;
            if (item.Length != 3)
            {
                return "#ERROR?";
            }
            item[0] = item[0].Trim().TrimStart('[');
            item[2] = item[2].Trim().TrimEnd(']');
        }
        else
        {
            item[0] = item[0].Trim().TrimStart('[').TrimEnd(']');
            item[2] = item[2].Trim().TrimStart('[').TrimEnd(']');
        }
        string dsCode = FormulaHelper.UnMaskDeepChars(item[0]);
        string s = item[1];
        string propName = FormulaHelper.UnMaskDeepChars(item[2]);
        ProfileClientAssetCategoryModel profileClientAssetCategoryModel = _clientInfo.AssetCategories.Where((ProfileClientAssetCategoryModel q) => q.CategoryCode == dsCode).FirstOrDefault();
        if (profileClientAssetCategoryModel != null)
        {
            int index = int.Parse(s);
            if (index > 0)
            {
                string text = profileClientAssetCategoryModel.ClientAssets.Where((ProfileClientAssetModel q) => q.Position == index - 1).FirstOrDefault()?.Properties?.Where((ProfileClientAssetPropertyModel q) => q.Key == propName).FirstOrDefault()?.Value;
                if (text != null)
                {
                    return text;
                }
                text = _profileFolderTemplate.Tables.Where((ProfileTemplateTableModel q) => q.Code == dsCode).FirstOrDefault()?.Properties?.Where((ProfileTemplateTableRowModel q) => q.Key == propName).FirstOrDefault()?.Formula;
                if (text != null)
                {
                    if (text.Contains('|'))
                    {
                        text = text.Split('|')[0];
                    }
                    return text;
                }
                return string.Empty;
            }
            return string.Empty;
        }
        return string.Empty;
    }

    public string HoSo(string valueStr, DataType typeMatch)
    {
        valueStr = valueStr.Trim().TrimStart('[');
        valueStr = valueStr.Trim().TrimEnd(']');
        valueStr = FormulaHelper.UnMaskDeepChars(valueStr);
        ProfileClientPropertyModel profileClientPropertyModel = _clientInfo.Properties.Where((ProfileClientPropertyModel q) => q.Key == valueStr).FirstOrDefault();
        if (profileClientPropertyModel != null)
        {
            int rowIndex = profileClientPropertyModel.RowIndex;
            return _grid.Rows[rowIndex].Cells[_col_Value.Index].Value?.ToString();
        }
        InfoPersonalModel infoPersonalModel = _personalInfo.Where((InfoPersonalModel q) => q.Key == valueStr).FirstOrDefault();
        if (infoPersonalModel != null)
        {
            int rowIndex2 = infoPersonalModel.RowIndex;
            return _grid.Rows[rowIndex2].Cells[_col_Value.Index].Value?.ToString();
        }
        InfoBranchModel infoBranchModel = _branchInfo.Where((InfoBranchModel q) => q.Key == valueStr).FirstOrDefault();
        if (infoBranchModel != null)
        {
            int rowIndex3 = infoBranchModel.RowIndex;
            return _grid.Rows[rowIndex3].Cells[_col_Value.Index].Value?.ToString();
        }
        return "#ERROR?";
    }

    public string DanhSachTongCong(string valueStr, DataType typeMatch)
    {
        string[] item = FormulaHelper.MatchSplit(valueStr, "(?:(\\{\\{;\\}\\}))").Item2;
        if (item != null && item.Length != 0)
        {
            List<decimal> list = new List<decimal>();
            string[] array = item;
            for (int i = 0; i < array.Length; i++)
            {
                string[] array2 = Regex.Replace(Regex.Replace(array[i].Trim(), "^\\[[ ]*", ""), "\\][ ]*$", "").Trim().Split(".".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
                if (array2.Length != 2)
                {
                    continue;
                }
                string dsCode = FormulaHelper.UnMaskDeepChars(array2[0].Trim());
                string propName = FormulaHelper.UnMaskDeepChars("[" + array2[1].Trim() + "]");
                ProfileTemplateAssetTotalModel popTotal = _profileFolderTemplate.Tables.Where((ProfileTemplateTableModel q) => q.Code == dsCode).FirstOrDefault()?.AssetTotals?.Where((ProfileTemplateAssetTotalModel q) => q.TotalName.ToLower() == propName.ToLower()).FirstOrDefault();
                if (popTotal == null)
                {
                    continue;
                }
                ProfileClientAssetCategoryModel profileClientAssetCategoryModel = _clientInfo.AssetCategories.Where((ProfileClientAssetCategoryModel q) => q.CategoryCode == dsCode).FirstOrDefault();
                if (profileClientAssetCategoryModel == null || profileClientAssetCategoryModel.ClientAssets == null)
                {
                    continue;
                }
                foreach (ProfileClientAssetModel clientAsset in profileClientAssetCategoryModel.ClientAssets)
                {
                    if (clientAsset.IsSelected)
                    {
                        ProfileClientAssetPropertyModel profileClientAssetPropertyModel = clientAsset.Properties.FirstOrDefault((ProfileClientAssetPropertyModel m) => m.ClientAssetAttributeId == popTotal.ClientAssetAttributeId);
                        if (profileClientAssetPropertyModel != null && !string.IsNullOrEmpty(profileClientAssetPropertyModel.Value))
                        {
                            decimal valueOrDefault = (NumberHelper.ParseDecimal(profileClientAssetPropertyModel.Value)?.Item1).GetValueOrDefault();
                            list.Add(valueOrDefault);
                        }
                    }
                }
            }
            if (list.Count == 0)
            {
                return string.Empty;
            }
            if (typeMatch == DataType.Number)
            {
                return ConvertHelper.GroupDecimal(list.Sum(), isSmallestOrMaxDefault: false);
            }
            return NumberHelper.ToString(list.Sum());
        }
        return "#ERROR?";
    }

    public string DanhSachNoi(string valueStr, DataType typeMatch)
    {
        string[] item = FormulaHelper.MatchSplit(valueStr, "(?:(\\{\\{;\\}\\}))").Item2;
        if (item.Length < 2)
        {
            return "#ERROR?";
        }
        string text = item[0].Trim();
        string text2 = item[1];
        if (item.Length > 2)
        {
            for (int i = 2; i < item.Length; i++)
            {
                text2 = text2 + "{{;}}" + item[i];
            }
        }
        if (text.IsNotNullAndWhiteSpace())
        {
            if (Regex.IsMatch(text2, "^[ ]*\".*\"[ ]*"))
            {
                text2 = text2.Trim();
                text2 = Regex.Replace(text2, "^\"", "");
                text2 = Regex.Replace(text2, "\"$", "");
            }
            text = Regex.Replace(text, "^\\[[ ]*", "");
            text = Regex.Replace(text, "\\][ ]*", "").Trim();
            string[] array = text.Split(".".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
            if (array.Length != 2)
            {
                return "#ERROR?";
            }
            List<string> list = new List<string>();
            string dsCode = FormulaHelper.UnMaskDeepChars(array[0].Trim());
            string propName = FormulaHelper.UnMaskDeepChars(array[1].Trim());
            ProfileClientAssetCategoryModel profileClientAssetCategoryModel = _clientInfo.AssetCategories.Where((ProfileClientAssetCategoryModel q) => q.CategoryCode == dsCode).FirstOrDefault();
            if (profileClientAssetCategoryModel != null && profileClientAssetCategoryModel.ClientAssets != null)
            {
                foreach (ProfileClientAssetModel clientAsset in profileClientAssetCategoryModel.ClientAssets)
                {
                    if (clientAsset.IsSelected)
                    {
                        ProfileClientAssetPropertyModel profileClientAssetPropertyModel = clientAsset.Properties.FirstOrDefault((ProfileClientAssetPropertyModel m) => m.Key.ToLower() == propName.ToLower());
                        if (profileClientAssetPropertyModel != null && !string.IsNullOrEmpty(profileClientAssetPropertyModel.Value))
                        {
                            list.Add(profileClientAssetPropertyModel.Value);
                        }
                    }
                }
            }
            return string.Join(text2, list);
        }
        return "#ERROR?";
    }

    public void Init(Guid profileFolderTemplateId, Guid? onlyFolderId, List<ClipboardConfigModel> clipboardConfigs, List<QRCodeConfigModel> qrCodeConfigs)
    {
        HasChange = false;
        _onlyFolderId = onlyFolderId;
        _profileBusiness.Init(this);
        _groupBox.Controls.Remove(_bt_Test);
        ChangeGridFontSize(FormCore.AppSetting.ProfileFontSize);
        _profileFolderTemplateId = profileFolderTemplateId;
        _clientInfo = new ProfileClientInfoModel(_profileFolderTemplateId);
        ClipboardConfigs = clipboardConfigs;
        QRCodeConfigs = qrCodeConfigs;
        RenderForm(_profileFolderTemplateId);
        ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(this, pnMain);
        loading.DoWork += delegate
        {
            // Gọi tuần tự trong cùng luồng nền: trước đây 5 worker con + vòng chờ cờ status
            // treo vĩnh viễn (khoá pnMain, tốn một thread) khi chỉ một truy vấn ném lỗi.
            _saveCustomer = false;
            _profileFolderTemplate = _profileService.GetFolderTemplate(FormCore.User, _profileFolderTemplateId);
            _branchInfo = _infoService.GetBranchInfo(FormCore.User, FormCore.User.BranchSiteId);
            _generalInfo = _infoService.GetGeneralInfo(FormCore.User);
            _personalInfo = _infoService.GetPersonalInfo(FormCore.User);
            _isAutoPrint = _profileService.IsAutoPrintFolderTemplate(FormCore.User, _profileFolderTemplateId);
            List<FormulaInputModel> list = _generalInfo?.Select((InfoGeneralModel q) => new FormulaInputModel
            {
                AutoFormula = string.Empty,
                Formula = q.DefaultValue,
                DataType = DataType.Default,
                Name = "[" + q.Key + "]",
                SelectedValue = q.Value,
                SelectedIndex = -1,
                IsFormula = FormulaHelper.IsContainNormalFormula(q.DefaultValue),
                IsExtFormula = FormulaHelper.IsContainExtFormula(q.DefaultValue)
            }).ToList() ?? new List<FormulaInputModel>();
            foreach (FormulaInputModel item3 in list)
            {
                if (item3.IsFormula)
                {
                    string item = FormulaHelper.UpdateOldFormula(item3.Formula).Item1;
                    item = FormulaHelper.MaskExtFormula(item);
                    item3.RefAttributes = FormulaHelper.GetProperties(item).ToArray();
                }
            }
            if (list != null)
            {
                foreach (FormulaOutputModel item2 in FormulaHelper.Execute(list, null))
                {
                    InfoGeneralModel infoGeneralModel = _generalInfo?.FirstOrDefault((InfoGeneralModel q) => "[" + q.Key + "]" == item2.Name);
                    if (infoGeneralModel != null)
                    {
                        infoGeneralModel.ExecutedValues = item2.Values;
                        infoGeneralModel.Value = item2.Value;
                    }
                }
            }
        };
        loading.RunWorkerCompleted += delegate
        {
            if (_profileFolderTemplate == null)
            {
                // Không tải được mẫu hồ sơ (lỗi đã được Loading ghi log/báo).
                return;
            }
            if (_profileFolderTemplate.Tables == null || _profileFolderTemplate.Tables.Count == 0)
            {
                assetPanel.Visible = false;
                _hasAlertAsset = true;
            }
            foreach (ProfileTemplateTableModel table in _profileFolderTemplate.Tables ?? new List<ProfileTemplateTableModel>())
            {
                Button_5491HS apcButton = new Button_5491HS
                {
                    Tag = table,
                    Text = table.Title,
                    //Margin = new Padding(0, 3, 1, 1)
                    TextAlign = ContentAlignment.MiddleCenter,
                };
                int charactersFitted = 0;
                int linesFilled = 0;
                using (Graphics graphics = apcButton.CreateGraphics())
                {
                    apcButton.Size = new Size((int)graphics.MeasureString(apcButton.Text, assetPanel.Font, new SizeF(assetPanel.Width, 133f), StringFormat.GenericDefault, out charactersFitted, out linesFilled).Width + Dpi.Scale(12), Dpi.Scale(30 + (linesFilled - 1) * 20));
                }
                apcButton.Padding = new Padding(0);
                apcButton.Font = new Font("Microsoft Sans Serif", 11f);
                apcButton.Click += _assetButton_Click;
                assetPanel.Controls.Add(apcButton);
            }
            if (assetPanel.Controls.Count == 0)
            {
                panelButton.Visible = false;
                panelLeft.Padding = new Padding(10, 10, 0, 3);
            }
            if (assetPanel.Controls.Cast<Control>().Sum((Control q) => q.Width) > panelButton.Width)
            {
                panelButton.Height = Dpi.Scale(74);
            }
            CreateButtons(_profileFolderTemplate);
            AddRows(_profileFolderTemplate, _generalInfo, _personalInfo, _branchInfo, _clientInfo);
            _searchResultColumns = new Dictionary<Guid, string>();
            for (int i = 0; i < Math.Min(5, _profileFolderTemplate.Properties.Count); i++)
            {
                ProfileTemplatePropertyModel profileTemplatePropertyModel = _profileFolderTemplate.Properties[i];
                if (profileTemplatePropertyModel.IsSearch)
                {
                    _searchResultColumns.Add(profileTemplatePropertyModel.AttributeId, profileTemplatePropertyModel.Name);
                }
            }
            //Them butoon dich vu
            Button_5491HS apcButton3 = new Button_5491HS
            {
                Text = "Dịch vụ",
                Margin = new Padding(0, 3, 1, 1),
                //ButtonType = ButtonType.Done,
                Size = new Size(Dpi.Scale(82), Dpi.Scale(32)),
                //Symbol = 559366,
                //SymbolHoverColor = Color.IndianRed,
                Visible = false,
            };
            int charactersFitted2 = 0;
            int linesFilled2 = 0;
            using (Graphics graphics = apcButton3.CreateGraphics())
            {
                apcButton3.Size = new Size((int)graphics.MeasureString(apcButton3.Text, assetPanel.Font, new SizeF(assetPanel.Width, 133f), StringFormat.GenericDefault, out charactersFitted2, out linesFilled2).Width + Dpi.Scale(12), Dpi.Scale(30 + (linesFilled2 - 1) * 20));
            }
            apcButton3.Padding = new Padding(0);
            apcButton3.Font = new Font("Microsoft Sans Serif", 11f);

            toolTipMain.SetToolTip(apcButton3, "Đăng ký sản phẩm dịch vụ");
            apcButton3.Click += btnDichVu_Click;
            assetPanel.Controls.Add(apcButton3);
            //end button dich vu
            Button_5491 apcButton2 = new Button_5491
            {
                Text = string.Empty,
                Margin = new Padding(0, 3, 1, 1),
                ButtonType = ButtonType.Circle,
                Size = new Size(Dpi.Scale(32), Dpi.Scale(32)),
                Symbol = 559366,
                SymbolHoverColor = Color.IndianRed,
                RectColor = Color.Transparent,
                RectHoverColor = Color.Transparent,

            };
            toolTipMain.SetToolTip(apcButton2, "Tích \"chọn\" tất cả các tab ở tất cả các danh sách");
            apcButton2.Click += checkAllButton_Click;
            assetPanel.Controls.Add(apcButton2);
        };
        loading.RunWorkerAsync();
    }

    public bool SaveData()
    {
        ProfileClientInfoModel clientInfo = GetClientInfo();
        ResponseModel responseModel = new ResponseModel();
        if (clientInfo.Validate.FirstOrDefault((TypeProfileCheckModel m) => m.Value == "") != null)
        {
            IsClose = false;
            string attribute = clientInfo.Validate.FirstOrDefault((TypeProfileCheckModel m) => m.Value == "").Attribute;
            if (!string.IsNullOrEmpty(attribute))
            {
                //ShowMessage(Res_ValidationMessage.MustNotEmpty, attribute);
                this.ShowWarningDialog(Res_Warning.ConfirmTitle, string.Format(Res_ValidationMessage.MustNotEmpty, attribute), UIStyle.Orange, true, 3000);
                return false;
            }
            return false;
        }
        IsClose = true;
        if (FormCore.User.Id != clientInfo.CreatedBy)
        {
            if (!_saveCustomer)
            {
                if (ShowConfirm(ProfileRes.CopyProfile) == DialogResult.Yes)
                {
                    _clientInfo.FolderId = _profileFolderTemplateId;
                    foreach (ProfileClientAssetCategoryModel assetCategory in _clientInfo.AssetCategories)
                    {
                        foreach (ProfileClientAssetModel clientAsset in assetCategory.ClientAssets)
                        {
                            clientAsset.AssetId = Guid.Empty;
                        }
                    }
                    try
                    {
                        Guid guid = Guid.NewGuid();
                        _profileService.CopyClient(FormCore.User, _clientInfo.ClientId.Value, guid);
                        clientInfo.ClientId = guid;
                        responseModel = _profileService.UpdateProfileClient(FormCore.User, clientInfo);
                        if (responseModel.Status == Status.Success)
                        {
                            clientInfo.CreatedBy = FormCore.User.Id;
                            ShowMessage(responseModel.Message);
                            HasChange = false;
                            return true;
                        }
                        //MessageBox.Show(responseModel.Message, "Lỗi!", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                        this.ShowErrorDialog(Res_Warning.ErrorTitle, responseModel.Message, UIStyle.Red, true, 3000);
                        return false;
                    }
                    catch (Exception ex)
                    {
                        ApcLog.Logger.Error(ex);
                        //ShowMessage(ex.Message);
                        this.ShowErrorDialog(Res_Warning.ErrorTitle, ex.Message, UIStyle.Red, true, 3000);
                        return false;
                    }
                }
                return false;
            }
            responseModel = _profileService.UpdateProfileClient(FormCore.User, clientInfo);
            if (responseModel.Status == Status.Success)
            {
                //ShowMessage(responseModel.Message);
                this.ShowSuccessDialog(Res_Messages.Complete, responseModel.Message, UIStyle.Green, true, 3000);
                HasChange = false;
                return true;
            }
            //MessageBox.Show(responseModel.Message, "Lỗi!", MessageBoxButtons.OK, MessageBoxIcon.Hand);
            this.ShowErrorDialog(Res_Warning.ErrorTitle, responseModel.Message, UIStyle.Red, true, 3000);
            return false;
        }
        responseModel = _profileService.UpdateProfileClient(FormCore.User, clientInfo);
        if (responseModel.Status == Status.Success)
        {
            clientInfo.ClientId = (Guid)responseModel.Data;
            //ShowMessage(responseModel.Message);
            this.ShowSuccessDialog(Res_Messages.Complete, responseModel.Message, UIStyle.Green, true, 3000);
            HasChange = false;
            return true;
        }
        //MessageBox.Show(responseModel.Message, "Lỗi!", MessageBoxButtons.OK, MessageBoxIcon.Hand);
        this.ShowErrorDialog(Res_Warning.ErrorTitle, responseModel.Message, UIStyle.Red, true, 3000);
        return false;
    }

    private void f_profile_profile_create_Load(object sender, EventArgs e)
    {
        if (!FormCore.AppSetting.IsShowTab && FormConfig.ContainsKey(FormCodeDefault) && FormCodeDefault != string.Empty)
        {
            base.StartPosition = FormStartPosition.Manual;
            ProfileFormTempConfig profileFormTempConfig = FormConfig[FormCodeDefault];
            base.Size = new Size(profileFormTempConfig.CurrentSize.Width, profileFormTempConfig.CurrentSize.Height);
            base.Location = new Point(profileFormTempConfig.CurrentPoint.X, profileFormTempConfig.CurrentPoint.Y);
            //base.AllowShowTitle = true; //them dong nay2004
            //this.pnMain.Dock = System.Windows.Forms.DockStyle.None;
            //this.pnMain.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Bottom;
            //this.pnMain.Location = new System.Drawing.Point(0, 0);
        }
        _clientImportBusiness.ShowMessage = delegate (string txt)
        {
            //ShowMessage(txt);
            this.ShowSuccessDialog(Res_Messages.Complete, txt, UIStyle.Green, true, 3000);
        };
        _clientImportBusiness.InitForImport(this, FormCore.User);
    }

    public static string GetAssetShowingTitle()
    {
        foreach (string item in AssetShowingList.Keys.ToList())
        {
            if (AssetShowingList.ContainsKey(item))
            {
                gd_Hoso_Danhsach f_profile_asset2 = AssetShowingList[item];
                if (f_profile_asset2 == null || f_profile_asset2.IsDisposed || f_profile_asset2.IsClosed)
                {
                    AssetShowingList.Remove(item);
                }
            }
        }
        if (AssetShowingList.Count > 0)
        {
            return AssetShowingList.Last().Value.Text;
        }
        return null;
    }

    private void _btNewData_Click(object sender, EventArgs e)
    {
        string assetShowingTitle = GetAssetShowingTitle();
        if (assetShowingTitle != null)
        {
            //ShowMessage();
            this.ShowWarningDialog(Res_Warning.ConfirmTitle, "Vui lòng đóng màn hình " + assetShowingTitle + " trước khi thực hiện thao tác này", UIStyle.Orange, true, 3000);
            return;
        }
        if (HasChange)
        {
            ///switch (ShowConfirmOrCancel(ProfileRes.ConfirmSaveData))
            //{
            // case DialogResult.Yes:
            //  if (!SaveData())
            //  {
            //      return;
            //  }
            //  break;
            // case DialogResult.Cancel:
            //   return;
            //}
            if (this.ShowAskDialog2(Res_Warning.ConfirmTitle, ProfileRes.ConfirmSaveData, false))
            {
                if (!SaveData())
                {
                    return;
                }
                //break;
            }
            else
            {
                //return; //neu de return thi se khong luu duoc va tiep tuc mo file moi
            }


        }
        _clientInfo.ClientId = null;
        _clientInfo.Title = string.Empty;
        _clientInfo.Properties.Clear();
        _clientInfo.AssetCategories.Clear();
        _clientInfo.FolderId = _profileFolderTemplateId;
        foreach (Control control in assetPanel.Controls)
        {
            control.ForeColor = SystemColors.ControlText;
        }
        AddRows(_profileFolderTemplate, _generalInfo, _personalInfo, _branchInfo, _clientInfo);
        HasChange = false;
    }

    private void ReloadClient(Guid clientId)
    {
        _clientInfo = _profileService.GetProfileClientInfo(FormCore.User, _profileFolderTemplateId, clientId);
        AddRows(_profileFolderTemplate, _generalInfo, _personalInfo, _branchInfo, _clientInfo);
        foreach (Control control in assetPanel.Controls)
        {
            control.ForeColor = SystemColors.ControlText;
        }
    }

    private void _btSearch_Click(object sender, EventArgs e)
    {
        string assetShowingTitle = GetAssetShowingTitle();
        if (assetShowingTitle != null)
        {
            //ShowMessage("Vui lòng đóng màn hình " + assetShowingTitle + " trước khi thực hiện thao tác này");
            this.ShowWarningTip("Vui lòng đóng màn hình " + assetShowingTitle + " trước khi thực hiện thao tác này", 5000);
            return;
        }
        ISearchClient searchClient = MauBieuIoc.Kernel.Get<ISearchClient>(new IParameter[0]);
        searchClient.Init(_profileFolderTemplateId, _searchResultColumns);
        searchClient.SelectClient += delegate (object clientId, EventArgs eSearch)
        {
            if (clientId != null)
            {
                _ = (Guid)clientId;
                ReloadClient((Guid)clientId);
            }
        };
        searchClient.ShowDialog();
    }

    private void _btOpenList_Click(object sender, EventArgs e)
    {
        try
        {
            var mainForm = Application.OpenForms.OfType<GD.Homes.GD_Homes_Main>().FirstOrDefault();
            if (mainForm == null)
            {
                MessageBox.Show("Không tìm thấy màn hình chính.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var field = typeof(GD.Homes.GD_Homes_Main).GetField("_tab", BindingFlags.NonPublic | BindingFlags.Instance);
            var tab = field?.GetValue(mainForm) as TabControl;
            if (tab == null)
            {
                MessageBox.Show("Không tìm thấy TabControl chính.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var listForm = new GD.Homes.gd_Homes_list_HoSo(tab, mainForm);
            listForm.Show(this);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi khi mở danh sách hồ sơ đang mở: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void _btSaveClient_Click(object sender, EventArgs e)
    {
        string assetShowingTitle = GetAssetShowingTitle();
        if (assetShowingTitle != null)
        {
            //ShowMessage();
            this.ShowWarningDialog(Res_Warning.ConfirmTitle, "Vui lòng đóng màn hình " + assetShowingTitle + " trước khi thực hiện thao tác này", UIStyle.Orange, true, 3000);
        }
        else
        {
            SaveData();
        }
    }

    private void _bt_Setting_Click(object sender, EventArgs e)
    {
        string assetShowingTitle = GetAssetShowingTitle();
        if (assetShowingTitle != null)
        {
            //ShowMessage();
            this.ShowWarningDialog(Res_Warning.ConfirmTitle, "Vui lòng đóng màn hình " + assetShowingTitle + " trước khi thực hiện thao tác này", UIStyle.Orange, true, 3000);
        }
    }

    private void _menuExportBk_Click(object sender, EventArgs e)
    {
        _profileExportBusiness.Export(this, FormCore.User, _clientInfo.ClientId, delegate (ResponseModel<string> response)
        {
            if (response.Status != Status.Success)
            {
                //ShowMessage();
                this.ShowWarningDialog(Res_Warning.ErrorTitle, response.Message, UIStyle.Orange, true, 3000);
            }
            else
            {
                Process.Start(Path.GetDirectoryName(response.Data));
            }
        });
    }

    private void _menuFontUp_Click(object sender, EventArgs e)
    {
        FormCore.AppSetting.ProfileFontSize++;
        ChangeGridFontSize(FormCore.AppSetting.ProfileFontSize);
        _profileBusiness.ChangeFontSize(FormCore.User, FormCore.AppSetting.ProfileFontSize);
    }

    private void _menuFontDown_Click(object sender, EventArgs e)
    {
        FormCore.AppSetting.ProfileFontSize--;
        ChangeGridFontSize(FormCore.AppSetting.ProfileFontSize);
        _profileBusiness.ChangeFontSize(FormCore.User, FormCore.AppSetting.ProfileFontSize);
    }

    private void _menuTab_Click(object sender, EventArgs e)
    {
        FormCore.AppSetting.IsShowTab = true;
        FormCore.MainForm.ShowWithTab(this);
    }

    private void _menuForm_Click(object sender, EventArgs e)
    {
        FormCore.AppSetting.IsShowTab = false;
        FormCore.MainForm.ShowWithoutTab(this);
    }

    private void _grid_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
    {
        if (e.Control is DataGridViewComboBoxEditingControl dataGridViewComboBoxEditingControl)
        {
            dataGridViewComboBoxEditingControl.SelectedIndexChanged -= _comboBox_SelectedIndexChanged;
            dataGridViewComboBoxEditingControl.SelectedIndexChanged += _comboBox_SelectedIndexChanged;
        }
    }

    private void _comboBox_SelectedIndexChanged(object sender, EventArgs e)
    {
        DataGridViewComboBoxEditingControl dataGridViewComboBoxEditingControl = (DataGridViewComboBoxEditingControl)sender;
        if (dataGridViewComboBoxEditingControl != null)
        {
            dataGridViewComboBoxEditingControl.EditingControlDataGridView.Rows[dataGridViewComboBoxEditingControl.EditingControlRowIndex].Cells[_col_Value.Index].Tag = dataGridViewComboBoxEditingControl.SelectedIndex;
        }
    }

    private void LoopCheckToEnd(Grid5491 grid, int colValueIndex, int rowIndex, int comboSelectedIndex)
    {
        AttributeReferenceRowModel attrRow = attributeRows.FirstOrDefault((AttributeReferenceRowModel q) => q.RowIndex == rowIndex);
        if (attrRow == null || comboSelectedIndex < 0)
        {
            return;
        }
        if (attrRow.AttrReference.HasValue)
        {
            _ = grid.Rows[attrRow.RowIndex].Cells[colValueIndex];
            List<AttributeReferenceRowModel> list = attributeRows.Where((AttributeReferenceRowModel q) => q.Id == attrRow.AttrReference.Value).ToList();
            if (list != null && list.Count > 0)
            {
                foreach (AttributeReferenceRowModel item in list)
                {
                    if (grid.Rows[item.RowIndex].Cells[colValueIndex] is DataGridViewComboBoxCell dataGridViewComboBoxCell)
                    {
                        int index = Math.Min(dataGridViewComboBoxCell.Items.Count - 1, comboSelectedIndex);
                        dataGridViewComboBoxCell.Value = dataGridViewComboBoxCell.Items[index];
                        attrRow.IsLooping = true;
                        if (!item.IsLooping)
                        {
                            LoopCheckToEnd(grid, colValueIndex, item.RowIndex, comboSelectedIndex);
                        }
                        attrRow.IsLooping = false;
                    }
                }
            }
        }
        if (!attributeRows.Exists((AttributeReferenceRowModel q) => q.AttrReference == attrRow.Id))
        {
            return;
        }
        _ = grid.Rows[attrRow.RowIndex].Cells[colValueIndex];
        List<AttributeReferenceRowModel> list2 = attributeRows.Where((AttributeReferenceRowModel q) => q.AttrReference == attrRow.Id).ToList();
        if (list2 == null || list2.Count <= 0)
        {
            return;
        }
        foreach (AttributeReferenceRowModel item2 in list2)
        {
            if (grid.Rows[item2.RowIndex].Cells[colValueIndex] is DataGridViewComboBoxCell dataGridViewComboBoxCell2)
            {
                int index2 = Math.Min(dataGridViewComboBoxCell2.Items.Count - 1, comboSelectedIndex);
                dataGridViewComboBoxCell2.Value = dataGridViewComboBoxCell2.Items[index2];
                attrRow.IsLooping = true;
                if (!item2.IsLooping)
                {
                    LoopCheckToEnd(grid, colValueIndex, item2.RowIndex, comboSelectedIndex);
                }
                attrRow.IsLooping = false;
            }
        }
    }

    private void _grid_CellEndEdit(object sender, DataGridViewCellEventArgs e)
    {
        if (e.ColumnIndex == _col_Value.Index)
        {
            if (_grid.Rows[e.RowIndex].Cells[e.ColumnIndex] is DataGridViewComboBoxCell)
            {
                int? num = _grid.Rows[e.RowIndex].Cells[e.ColumnIndex].Tag as int?;
                if (num.HasValue)
                {
                    LoopCheckToEnd(_grid, e.ColumnIndex, e.RowIndex, num.Value);
                }
            }
            _grid.ExcuteMethods(e.RowIndex);
            foreach (KeyValuePair<string, gd_Hoso_Danhsach> assetShowing in AssetShowingList)
            {
                if (assetShowing.Value != null && !assetShowing.Value.IsDisposed && !assetShowing.Value.IsClosed)
                {
                    assetShowing.Value.RefreshGridData(null);
                }
            }
        }
        HasChange = true;
    }

    private void f_profile_profile_create_SizeChanged(object sender, EventArgs e)
    {
        if (base.WindowState == FormWindowState.Maximized)
        {
            FormCore.AppSetting.IsShowTab = true;
            FormCore.MainForm.ShowWithTab(this);
        }
        if (base.WindowState != FormWindowState.Minimized)
        {
            int rightColumnCount = ((_groupBox.PreferredSize.Height <= _groupBox.Height) ? 1 : 2);
            splitContainerMain.SplitterDistance = CalculateLeftWith(rightColumnCount);
            if (assetPanel.Controls.Cast<Control>().Sum((Control q) => q.Width + 6) > panelButton.Width)
            {
                panelButton.Height = Dpi.Scale(74);
            }
            else
            {
                panelButton.Height = Dpi.Scale(36);
            }
            if (!FormCore.AppSetting.IsShowTab && isLoaded)
            {
                ProfileFormTempConfig profileFormTempConfig = new ProfileFormTempConfig();
                profileFormTempConfig.CurrentSize = new Size(base.Size.Width, base.Size.Height);
                profileFormTempConfig.CurrentPoint = new Point(base.Location.X, base.Location.Y);
                FormConfig[FormCodeDefault] = profileFormTempConfig;
            }
        }
    }

    private void ChangeGridFontSize(float fontSize)
    {
        Font font = _grid.RowsDefaultCellStyle.Font;
        Font font2 = new Font(font.FontFamily, fontSize, font.Unit);
        _grid.RowsDefaultCellStyle.Font = font2;
        _grid.Font = font2;
    }

    private void RenderForm(Guid folderTemplateId)
    {
        _profileBusiness.FolderRender(FormCore.User, folderTemplateId, delegate (FolderRenderInfoModel info)
        {
            _grid.Visible = info.IsShowGrid;
            _btNewData.Visible = info.IsShowNewDataButton;
            _btSearch.Visible = info.IsShowSearchButton;
            _btSaveClient.Visible = info.IsShowSaveButton;
            _menuExportBk.Enabled = info.IsShowExportButton;
            btnLoadExcel.Visible = info.IsShowGrid;
            btnClipboard.Visible = info.IsShowGrid;
            pnBottom.Visible = info.IsShowGrid;
            if (!info.IsShowGrid)
            {
                splitContainerMain.Panel1Collapsed = true;
                splitContainerMain.Panel1.Hide();
                _groupBox.Padding = new Padding(10, 6, 0, 0);
            }
        });
    }

    private void CreateButtons(ProfileFolderTemplateModel profileTemplate)
    {
        List<ProfileTemplateButtonModel> templateButtons = profileTemplate.TemplateButtons;
        for (int i = 0; i < templateButtons.Count; i++)
        {
            ProfileTemplateButtonModel profileTemplateButtonModel = templateButtons[i];
            Button_5491MB button = new Button_5491MB
            {
                Text = profileTemplateButtonModel.Title,
                Tag = profileTemplateButtonModel,
                Margin = new Padding(5, 0, 0, 5),
                Font = new Font("Microsoft Sans Serif", 11f, FontStyle.Regular, GraphicsUnit.Point, 0),
                Cursor = System.Windows.Forms.Cursors.Hand
            };
            int charactersFitted = 0;
            int linesFilled = 0;
            using (Graphics graphics = button.CreateGraphics())
            {
                graphics.MeasureString(button.Text, button.Font, new SizeF(Dpi.Scale(199), 133f), StringFormat.GenericDefault, out charactersFitted, out linesFilled);
            }
            button.Size = new Size(Dpi.Scale(205), Dpi.Scale(33 + (linesFilled - 1) * 20));
            if (!string.IsNullOrEmpty(profileTemplateButtonModel.Note))
            {
                new ToolTip().SetToolTip(button, profileTemplateButtonModel.Note);
            }
            ColorHelper.TryApply(profileTemplateButtonModel.Color, delegate (Color color)
            {
                button.ForeColor = color;
            });
            if (profileTemplateButtonModel.IsShowBreakLine)
            {
                Label label = new Label();
                label.Width = button.Width - 10;
                label.BorderStyle = BorderStyle.None;
                //label.BackColor = Color.LightGray;
                label.BackColor = Color.FromArgb(80, 160, 255);
                label.Height = 2;
                label.Margin = new Padding(10, 0, 0, 5);
                _groupBox.Controls.Add(label);
            }
            _groupBox.Controls.Add(button);
            button.Click += button_Click;
        }
        if (profileTemplate.IsShowProjectButton)
        {
            Button button2 = new Button
            {
                Size = new Size(Dpi.Scale(205), Dpi.Scale(33)),
                UseVisualStyleBackColor = true,
                ForeColor = Color.OrangeRed,
                Text = "Mẫu biểu chung",
                Margin = new Padding(0, 0, 2, 2),
                Font = new Font("Microsoft Sans Serif", 11f, FontStyle.Regular, GraphicsUnit.Point, 0)
            };
            button2.Click += buttonOpenProjects_Click;
            _groupBox.Controls.Add(button2);
            if (profileTemplate.IsShowProjectButton)
            {
                button2.Enabled = true;
            }
            else
            {
                button2.Enabled = false;
            }
            _groupBox.Controls.Cast<Control>().Last().Margin = new Padding(0, 0, 2, 15);
        }
        AddPhuongAnButton();
        _ = _groupBox.PreferredSize.Height;
        _ = _groupBox.Height;
        Btn_Switch switchButton = new Btn_Switch
        {
            Label = "In trực tiếp mẫu biểu",
            Checked = _isAutoPrint,
            Size = new Size(Dpi.Scale(205), Dpi.Scale(33))
        };
        switchButton.CheckedChanged += delegate
        {
            if (_profileService.SaveAutoPrintFolderTemplate(FormCore.User, _profileFolderTemplateId, switchButton.Checked).IsSuccess)
            {
                _isAutoPrint = switchButton.Checked;
            }
        };
        _groupBox.Controls.Add(switchButton);
        f_profile_profile_create_SizeChanged(null, null);
        if (base.WindowState != FormWindowState.Maximized && !FormConfig.ContainsKey(FormCodeDefault))
        {
            CenterToScreen();
        }
    }

    private void AddRows(ProfileFolderTemplateModel profileTemplate, List<InfoGeneralModel> generalInfo, List<InfoPersonalModel> personalInfo, List<InfoBranchModel> branchInfo, ProfileClientInfoModel clientInfo)
    {
        try
        {
            _grid.ClearRows();
            attributeRows.Clear();
            if (!profileTemplate.IsHideFolderAttributes)
            {
                foreach (ProfileTemplatePropertyModel property in profileTemplate.Properties)
                {
                    string text = null;
                    GridRowType rowType = GridRowType.Client;
                    if (clientInfo != null && clientInfo.Properties?.Count > 0)
                    {
                        ProfileClientPropertyModel profileClientPropertyModel = clientInfo.Properties.FirstOrDefault((ProfileClientPropertyModel m) => m.Key.ToLower() == property.Name?.ToLower());
                        if (profileClientPropertyModel != null)
                        {
                            text = profileClientPropertyModel.Value;
                        }
                    }
                    InfoGeneralModel infoGeneralModel = generalInfo.SingleOrDefault((InfoGeneralModel m) => m.Key == property.Name);
                    //if (property.Formula.IsNullOrWhiteSpace() && infoGeneralModel != null && text == null)
                    if (Models.Extensions.StringExtension.IsNullOrWhiteSpace(property.Formula) && infoGeneralModel != null && text == null)
                    {
                        text = infoGeneralModel.Value;
                        if (property.Formula.IsNotNullAndWhiteSpace() && !FormulaHelper.IsContainAllFormula(property.Formula))
                        {
                            string formula = property.Formula;
                            if (formula != null && !formula.Contains('|'))
                            {
                                text = property.Formula;
                            }
                        }
                    }
                    GridAttributeRow gridAttributeRow = new GridAttributeRow
                    {
                        Id = property.Id,
                        Data = property,
                        RowType = rowType,
                        DataType = property.DataType,
                        Formula = property.Formula,
                        AutoFormula = property.AutoFormula,
                        AttrReference = property.AttrReference
                    };
                    DataGridViewRow row = _grid.AddFormulaRow(property.Name, new FormulaAttributeRow
                    {
                        RowType = rowType,
                        DataType = property.DataType,
                        Formula = property.Formula,
                        AutoFormula = property.AutoFormula
                    });
                    property.RowIndex = row.Index;
                    gridAttributeRow.RowIndex = row.Index;
                    row.Tag = gridAttributeRow;
                    attributeRows.Add(new AttributeReferenceRowModel
                    {
                        Id = property.Id,
                        AttrReference = property.AttrReference,
                        RowIndex = row.Index,
                        RowType = rowType
                    });
                    if (clientInfo != null && clientInfo.Properties?.Count > 0)
                    {
                        ProfileClientPropertyModel profileClientPropertyModel2 = clientInfo.Properties.FirstOrDefault((ProfileClientPropertyModel m) => m.Key.ToLower() == property.Name?.ToLower());
                        if (profileClientPropertyModel2 != null)
                        {
                            profileClientPropertyModel2.RowIndex = row.Index;
                        }
                    }
                    row.Visible = !property.IsHideRow;
                    row.Cells[_col_DataType.Index].Value = property.DataType;
                    row.Cells[_col_Name.Index].Value = property.Name;
                    //if (infoGeneralModel != null && property.Formula.IsNullOrEmpty())
                    if (infoGeneralModel != null && Models.Extensions.StringExtension.IsNullOrEmpty(property.Formula))
                    {
                        _grid.CreateComboboxCell(row.Index, infoGeneralModel.ExecutedValues);
                        string[] executedValues = infoGeneralModel.ExecutedValues;
                        if (executedValues != null && executedValues.Length > 1 && !infoGeneralModel.ExecutedValues.Contains(text))
                        {
                            text = infoGeneralModel.Value;
                        }
                    }
                    _grid.ShowEditorCellNew(row.Index, text, property.Formula, property.AutoFormula, property.DataType, rowType);
                    if (property.IsPrimary)
                    {
                        _primaryName = property.Name;
                        row.Cells[_col_Name.Index].Style.ForeColor = Color.Red;
                    }
                    ColorHelper.TryApply(property.Color, delegate (Color color)
                    {
                        row.DefaultCellStyle.BackColor = color;
                    });
                    ColorHelper.TryApply(property.FontColor, delegate (Color color)
                    {
                        row.DefaultCellStyle.ForeColor = color;
                    });
                }
            }
            if (!profileTemplate.IsHidePersonalAttributes)
            {
                DataGridViewRow userButtonRow = _grid.Rows[_grid.Rows.Add()];
                DataGridViewButtonCell userButtonCell = new DataGridViewButtonCell
                {
                    Value = ChangeUserInfoName
                };
                userButtonRow.DefaultCellStyle.Font = new Font(_grid.Font.FontFamily, _grid.Font.Size + 1f, _grid.Font.Unit);
                userButtonRow.Cells[_col_Name.Index].Value = "";
                userButtonRow.Cells[_col_Value.Index] = userButtonCell;
                userButtonCell.Style.BackColor = Color.FromArgb(174, 28, 63);
                foreach (InfoPersonalModel item in personalInfo)
                {
                    DataGridViewRow dataGridViewRow = _grid.AddFormulaRow(item.Key, new FormulaAttributeRow
                    {
                        RowType = GridRowType.Personal,
                        DataType = DataType.Default,
                        Formula = item.Value,
                        AutoFormula = string.Empty,
                        IsAllowEditSpecialInfo = item.IsAllowEditInProfile
                    });
                    GridAttributeRow tag = new GridAttributeRow
                    {
                        RowIndex = dataGridViewRow.Index,
                        Id = item.Id,
                        Data = item,
                        RowType = GridRowType.Personal,
                        AttrReference = item.AttrReference,
                        IsAllowEditSpecialInfo = item.IsAllowEditInProfile
                    };
                    dataGridViewRow.Tag = tag;
                    attributeRows.Add(new AttributeReferenceRowModel
                    {
                        Id = item.Id,
                        RowIndex = dataGridViewRow.Index,
                        AttrReference = item.AttrReference,
                        RowType = GridRowType.Personal
                    });
                    dataGridViewRow.DefaultCellStyle.ForeColor = Color.FromArgb(174, 28, 63);
                    dataGridViewRow.Cells[_col_Name.Index].Value = item.Key;
                    dataGridViewRow.Cells[_col_Value.Index].Value = item.Value;
                    string selectedValue = item.SelectedValue;
                    _grid.ShowEditorCellNew(dataGridViewRow.Index, selectedValue, item.Value, null, DataType.Default, GridRowType.Personal);
                    item.RowIndex = dataGridViewRow.Index;
                }
            }
            if (!profileTemplate.IsHideBranchAttributes)
            {
                DataGridViewRow dataGridViewRow2 = _grid.Rows[_grid.Rows.Add()];
                DataGridViewButtonCell dataGridViewButtonCell = new DataGridViewButtonCell
                {
                    Value = ChangeBranchName
                };
                dataGridViewRow2.DefaultCellStyle.Font = new Font(_grid.Font.FontFamily, _grid.Font.Size + 1f, _grid.Font.Unit);
                dataGridViewRow2.Cells[_col_Name.Index].Value = "";
                dataGridViewRow2.Cells[_col_Value.Index] = dataGridViewButtonCell;
                dataGridViewButtonCell.Style.BackColor = Color.FromArgb(174, 28, 63);
                //dataGridViewButtonCell.Style.BackColor = Color.FromArgb(243, 249, 255);
                foreach (InfoBranchModel item2 in branchInfo)
                {
                    DataGridViewRow dataGridViewRow3 = _grid.AddFormulaRow(item2.Key, new FormulaAttributeRow
                    {
                        RowType = GridRowType.Branch,
                        DataType = DataType.Default,
                        Formula = item2.DefaultValue,
                        AutoFormula = string.Empty,
                        IsAllowEditSpecialInfo = item2.IsAllowEditInProfile
                    });
                    GridAttributeRow tag2 = new GridAttributeRow
                    {
                        Id = item2.Id,
                        RowIndex = dataGridViewRow3.Index,
                        Data = item2,
                        RowType = GridRowType.Branch,
                        AttrReference = item2.AttrReference,
                        IsAllowEditSpecialInfo = item2.IsAllowEditInProfile
                    };
                    dataGridViewRow3.Tag = tag2;
                    attributeRows.Add(new AttributeReferenceRowModel
                    {
                        Id = item2.Id,
                        AttrReference = item2.AttrReference,
                        RowIndex = dataGridViewRow3.Index,
                        RowType = GridRowType.Branch
                    });
                    dataGridViewRow3.DefaultCellStyle.ForeColor = Color.FromArgb(174, 28, 63);
                    dataGridViewRow3.Cells[_col_Name.Index].Value = item2.Key;
                    dataGridViewRow3.Cells[_col_Value.Index].Value = item2.Value;
                    string value = item2.Value;
                    _grid.ShowEditorCellNew(dataGridViewRow3.Index, value, item2.DefaultValue, null, DataType.Default, GridRowType.Branch);
                    item2.RowIndex = dataGridViewRow3.Index;
                }
            }
            _grid.ClearSelection();
            _grid.ExcuteMethods(null);
        }
        catch (Exception ex)
        {
            ApcLog.Logger.Error(ex);
            //ShowError();
            this.ShowErrorDialog(Res_Warning.ErrorTitle, ex.Message, UIStyle.Red, true, 3000);
        }
    }

    private void buttonOpenProjects_Click(object sender, EventArgs e)
    {
        string assetShowingTitle = GetAssetShowingTitle();
        if (assetShowingTitle != null)
        {
            //ShowMessage();
            this.ShowWarningDialog(Res_Warning.ConfirmTitle, "Vui lòng đóng màn hình " + assetShowingTitle + " trước khi thực hiện thao tác này", UIStyle.Orange, true, 3000);
        }
        else
        {
            //Code check key
            //if (FormCore.ApcInfoModel.Days <= 0 && MauBieuIoc.Kernel.Get<IActiveForm>(new IParameter[0]).ShowDialog(this) != DialogResult.OK)
            //{
            //   return;
            //}
            //end code check
            DialogResult dialogResult = DialogResult.None;
            string projectName = "Mẫu biểu chung";
            string text = null;
            string text2 = null;
            if (!_onlyFolderId.HasValue)
            {
                IDocViewer docViewer = MauBieuIoc.Kernel.Get<IDocViewer>(new IParameter[0]);
                docViewer.IsSelectFileMode = true;
                docViewer.OnlyFolderId = _onlyFolderId;
                dialogResult = docViewer.ShowDialog(projectName);
                text = docViewer.SelectedFileId;
                text2 = docViewer.SelectedName;
            }
            else
            {
                GD_QLTep_HoSo f_File_Profile = MauBieuIoc.Kernel.Get<GD_QLTep_HoSo>(new IParameter[0]);
                f_File_Profile.SelectedFolderId = _onlyFolderId.Value;
                f_File_Profile.Text = projectName;
                f_File_Profile.ReturnFileId = true;
                f_File_Profile.ShowDialog();
                dialogResult = f_File_Profile.DialogResult;
                text = f_File_Profile.SelectedFileId;
                text2 = f_File_Profile.SelectedName;
            }
            if (dialogResult == DialogResult.OK)
            {
                if (Guid.TryParse(text, out var result))
                {
                    string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(text2);
                    GenerateFile(result, fileNameWithoutExtension, text2, isPdf: false, null);
                }
                else
                {
                    //ShowMessage(Res_Messages.NotFound, text);
                    this.ShowErrorDialog(Res_Warning.ErrorTitle, string.Format(Res_Messages.NotFound, text), UIStyle.Red, true, 3000);
                }
            }
        }
    }

    private void button_Click(object sender, EventArgs e)
    {
        string assetShowingTitle = GetAssetShowingTitle();
        if (assetShowingTitle != null)
        {
            this.ShowWarningDialog(Res_Warning.ConfirmTitle, "Vui lòng đóng màn hình " + assetShowingTitle + " trước khi thực hiện thao tác này", UIStyle.Orange, true, 3000);
        }
        else
        {
            // Kiểm tra dữ liệu đã được lưu chưa
            ProfileClientInfoModel clientInfo = GetClientInfo();
            bool isValid = true; // Biến cờ để kiểm tra hợp lệ

            TypeProfileCheckModel invalidModel = clientInfo.Validate.FirstOrDefault((TypeProfileCheckModel m) => m.Value == "");
            if (invalidModel != null)
            {
                IsClose = false;
                string attribute = invalidModel.Attribute;
                if (!string.IsNullOrEmpty(attribute))
                {
                    this.ShowWarningDialog(Res_Warning.ConfirmTitle, string.Format(Res_ValidationMessage.MustNotEmpty, attribute), UIStyle.Orange, true, 3000);
                    isValid = false; // Đánh dấu không hợp lệ
                }
            }

            // Nếu dữ liệu không hợp lệ, kết thúc phương thức
            if (!isValid)
            {
                return;
            }

            // Dữ liệu hợp lệ, tiếp tục xử lý
            ProfileTemplateButtonModel template = (sender as Button_5491MB)?.Tag as ProfileTemplateButtonModel;
            if (!_hasAlertAsset && _clientInfo.AssetCategories.Count == 0)
            {
                if (this.ShowAskDialog(Res_Warning.ConfirmTitle, ProfileRes.ConfirmContinuesOpenButtonTemplate, UIStyle.Orange, false))
                {
                    OpenButtonTemplate(sender, template);
                    _hasAlertAsset = true;
                }
            }
            else
            {
                OpenButtonTemplate(sender, template);
            }
        }
    }

    private void GenerateFile(Guid remoteFileId, string title, string fileName, bool isPdf, ProfileTemplateButtonModel template)
    {
        ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(this, pnMain);
        _groupBox.Enabled = false;
        // Chụp dữ liệu giao diện trên UI thread; trước đây DoWork đọc _grid/Text và gọi GetClientInfo()
        // (có _grid.EndEdit()) từ luồng nền -> lỗi cross-thread hoặc mất giá trị ô đang sửa.
        // GetClientInfo() gọi _grid.EndEdit(): chạy trước để ô đang sửa được ghi vào grid rồi mới chụp.
        ProfileClientInfoModel snapshotClientInfo = GetClientInfo();
        string formText = Text;
        List<KeyValuePair<string, string>> gridRows = _grid.Rows.Cast<DataGridViewRow>().Select((DataGridViewRow q) => new KeyValuePair<string, string>(q.Cells[_col_Name.Index].Value?.ToString() ?? string.Empty, q.Cells[_col_Value.Index].Value?.ToString())).ToList();
        string firstRowValue = ((_grid.Rows.Count > 0) ? ((_grid.Rows[0].Cells[_col_Value.Index].Value as string) ?? string.Empty) : string.Empty);
        // Thuộc tính điền Word cũng phải chụp trên UI thread (GetGenerateProperties đọc _grid).
        List<DocxKeyValue> snapshotProperties = GetGenerateProperties<DocxKeyValue>();
        PaDocxData phuongAnData = BuildPhuongAnDocxData(snapshotClientInfo);
        loading.DoWork += delegate (object loadingSender, DoWorkEventArgs eLoading)
        {
            try
            {
                ResponseModel<List<string>> responseModel = new ResponseModel<List<string>>
                {
                    Data = new List<string>()
                };
                //string text = PathHelper.MapPath("Documents");
                string text = PathHelper.MapPath("HoSoKH");
                if (_userSetting.DocsPath.IsNotNullAndWhiteSpace())
                {
                    text = _userSetting.DocsPath;
                }
                if (!Directory.Exists(text))
                {
                    Directory.CreateDirectory(text);
                }
                string text2 = PathHelper.MapPath("Temp");
                string extension = Path.GetExtension(fileName);
                Guid guid = remoteFileId;
                string text3 = text2 + "\\" + guid.ToString() + extension;
                byte[] array = _fileManagerService.Download(FormCore.User, remoteFileId);
                if (array.Length != 0)
                {
                    if (!Directory.Exists(text2))
                    {
                        Directory.CreateDirectory(text2);
                    }
                    File.WriteAllBytes(text3, array);
                }
                else if (array.Length == 0)
                {
                    responseModel.Status = Status.NotFound;
                    responseModel.Message = ProfileRes.DocumentNotFound;
                    goto IL_08f4;
                }
                FileInfo fileInfo = new FileInfo(text3);
                ProfileClientInfoModel clientInfo;
                Dictionary<int, FileInfo> dictionary;
                List<int> list2;
                Guid multiPrintAssetCateId;
                if (!fileInfo.Exists)
                {
                    responseModel.Status = Status.NotFound;
                    responseModel.Message = ProfileRes.DocumentNotFound;
                }
                else
                {
                    bool isSetupFileName = _mainService.GetIsSetupFileName(FormCore.User);
                    string text4 = _mainService.GetSetupFileName(FormCore.User);
                    if (isSetupFileName)
                    {
                        if (string.IsNullOrWhiteSpace(text4))
                        {
                            text4 = "[TenNutBam]_[TenHoSo]_[ThoiGianTick]";
                        }
                        text4 = text4.Replace("[TenNutBam]", title);
                        text4 = text4.Replace("[TenHoSo]", formText);
                        text4 = text4.Replace("[ThoiGianTick]", DateTime.Now.Ticks.ToString());
                        text4 = text4.Replace("[NamThangNgay]", DateTime.Today.ToString("yyyy-MM-dd"));
                        text4 = text4.Replace("[NgayThangNam]", DateTime.Today.ToString("dd-MM-yyyy"));
                        text4 = text4.Replace("[GioPhutGiay]", DateTime.Now.ToString("HH-mm-ss"));
                        List<string> list = (from q in Regex.Matches(text4, "\\[.*?\\]").Cast<Match>().ToList()
                                             select q.Value).ToList();
                        Dictionary<string, string> valueData = new Dictionary<string, string>();
                        Dictionary<string, string> valueDataTrim = new Dictionary<string, string>();
                        if (list.Count > 0 && gridRows.Count > 0)
                        {
                            foreach (KeyValuePair<string, string> q in gridRows)
                            {
                                valueData["[" + q.Key.ToLower().Trim() + "]"] = q.Value;
                                valueDataTrim["[" + q.Key.ToLower().Trim().Replace(" ", "") + "]"] = q.Value;
                            }
                            foreach (string item in list)
                            {
                                if (valueData.ContainsKey(item.ToLower()) || valueDataTrim.ContainsKey(item.ToLower()))
                                {
                                    string empty = string.Empty;
                                    empty = ((!valueData.ContainsKey(item.ToLower())) ? valueDataTrim[item.ToLower()]?.Replace(" ", "") : valueData[item.ToLower()]);
                                    if (!string.IsNullOrWhiteSpace(empty))
                                    {
                                        text4 = text4.Replace(item, empty);
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        text4 = "[TenKhachHang]_[TenNutBam]";
                        text4 = text4.Replace("[TenNutBam]", title);
                        text4 = text4.Replace("[TenKhachHang]", firstRowValue);
                    }
                    if (text4.Length > 200)
                    {
                        text4 = text4.Substring(0, 200);
                    }
                    title = StringHelper.MakeAlias(text4, removeSpecialChar: true, KeepUpper: true, KeepSpace: true);
                    if (title.IndexOfAny(Path.GetInvalidFileNameChars()) < 0)
                    {
                        clientInfo = snapshotClientInfo;
                        dictionary = new Dictionary<int, FileInfo>();
                        list2 = new List<int>();
                        multiPrintAssetCateId = Guid.Empty;
                        ProfileTemplateButtonModel profileTemplateButtonModel = template;
                        if (profileTemplateButtonModel != null && profileTemplateButtonModel.IsMultiPrint)
                        {
                            ProfileClientAssetCategoryModel profileClientAssetCategoryModel = clientInfo.AssetCategories?.FirstOrDefault((ProfileClientAssetCategoryModel m) => m.CategoryCode.ToLower() == template.MultiPrintAssetCode.ToLower());
                            if (profileClientAssetCategoryModel != null)
                            {
                                List<ProfileClientAssetModel> clientAssets = profileClientAssetCategoryModel.ClientAssets;
                                if (clientAssets != null && clientAssets.Count > 0 && profileClientAssetCategoryModel.ClientAssets.Exists((ProfileClientAssetModel q) => q.IsSelected))
                                {
                                    multiPrintAssetCateId = profileClientAssetCategoryModel.CategoryId;
                                    profileClientAssetCategoryModel.ClientAssets = profileClientAssetCategoryModel.ClientAssets.OrderBy((ProfileClientAssetModel q) => q.Position).ToList();
                                    foreach (ProfileClientAssetModel clientAsset in profileClientAssetCategoryModel.ClientAssets)
                                    {
                                        if (clientAsset.IsSelected)
                                        {
                                            list2.Add(clientAsset.Position);
                                        }
                                    }
                                    goto IL_0616;
                                }
                            }
                            list2.Add(-1);
                        }
                        else
                        {
                            list2.Add(-1);
                        }
                        goto IL_0616;
                    }
                    responseModel.Status = Status.Fail;
                    responseModel.Message = ProfileRes.FileNameInvalid;
                }
                goto IL_08f4;
            IL_0616:
                string text6 = $"{text}\\{title}{extension}";
                int num = 1;
                for (int i = 0; i < list2.Count; i++)
                {
                    while (File.Exists(text6))
                    {
                        text6 = $"{text}\\{title}({num++}){extension}";
                        if (num == 10000000)
                        {
                            text6 = $"{text}\\{title}-{DateTime.Now.ToFileTime()}{extension}";
                            break;
                        }
                    }
                    FileInfo value = fileInfo.CopyTo(text6, overwrite: true);
                    dictionary[list2[i]] = value;
                }
                FileType fileType = FileType.Unknown;
                if (extension.ToLower() == ".doc" || extension.ToLower() == ".docx" || extension.ToLower() == ".docm")
                {
                    fileType = FileType.Word;
                }
                else if (extension.ToLower() == ".xlsx" || extension.ToLower() == ".xls")
                {
                    fileType = FileType.Excel;
                }
                else if (extension.ToLower() == ".pdf")
                {
                    fileType = FileType.Pdf;
                }
                switch (fileType)
                {
                    case FileType.Word:
                        foreach (int item2 in list2)
                        {
                            FileInfo fileInfo2 = dictionary[item2];
                            FileGenerateInfo<DocxKeyValue> fileGenerateInfo = GetFileGenerateInfo(fileInfo2.FullName, fileType, clientInfo.AssetCategories, (item2 == -1) ? ((int?)null) : new int?(item2), multiPrintAssetCateId, snapshotProperties.Select((DocxKeyValue q) => new DocxKeyValue(q.Key, q.Value)).ToList());
                            MergePhuongAn(fileGenerateInfo, phuongAnData);
                            try
                            {
                                ResponseModel responseModel2 = DocxHelper.Generate(fileGenerateInfo);
                                if (!responseModel2.IsSuccess)
                                {
                                    responseModel.Status = Status.Fail;
                                    responseModel.Message = responseModel2.Message;
                                    break;
                                }
                            }
                            catch (Exception ex)
                            {
                                responseModel.Status = Status.Fail;
                                responseModel.Message = ex.Message;
                                break;
                            }
                            if (isPdf)
                            {
                                string text7 = fileInfo2.FullName.Replace(fileInfo2.Extension, ".pdf");
                                try
                                {
                                    DocxHelper.ConvertPdf(fileInfo2.FullName, text7);
                                    responseModel.Data.Add(text7);
                                    responseModel.Status = Status.Success;
                                    fileInfo2.Delete();
                                }
                                catch (Exception)
                                {
                                    responseModel.Status = Status.Fail;
                                    responseModel.Message = ProfileRes.ConvertPdfError;
                                }
                            }
                            else
                            {
                                responseModel.Status = Status.Success;
                                responseModel.Data.Add(fileInfo2.FullName);
                            }
                        }
                        break;
                    case FileType.Excel:
                        responseModel.Status = Status.Success;
                        responseModel.Data.Add(dictionary.First().Value.FullName);
                        break;
                    default:
                        responseModel.Status = Status.Success;
                        responseModel.Data.Add(dictionary.First().Value.FullName);
                        break;
                }
                goto IL_08f4;
            IL_08f4:
                eLoading.Result = responseModel;
            }
            catch (Exception)
            {
                throw; // giữ stack trace; Loading ghi log và báo lỗi
            }
        };
        loading.RunWorkerCompleted += delegate (object loadingSender, RunWorkerCompletedEventArgs eLoading)
        {
            if (eLoading.Error != null)
            {
                ApcLog.Logger.Error(eLoading.Error);
                //ShowMessage();
                this.ShowErrorDialog(Res_Warning.ErrorTitle, eLoading.Error.Message, UIStyle.Red, true, 3000);
            }
            else if (eLoading.Result is ResponseModel<List<string>> responseModel3)
            {
                if (responseModel3.Status != Status.Success)
                {
                    //ShowMessage();
                    this.ShowErrorDialog(Res_Warning.ErrorTitle, responseModel3.Message, UIStyle.Red, true, 3000);
                }
                else
                {
                    for (int j = 0; j < responseModel3.Data.Count; j++)
                    {
                        FileInfo fileInfo3 = new FileInfo(responseModel3.Data[j]);
                        if (fileInfo3.Exists)
                        {
                            if (_isAutoPrint)
                            {
                                Process.Start(new ProcessStartInfo(fileInfo3.FullName)
                                {
                                    Verb = "Print",
                                    CreateNoWindow = true,
                                    WindowStyle = ProcessWindowStyle.Hidden
                                });
                            }
                            else
                            {
                                Process.Start(fileInfo3.FullName);
                            }
                            Thread.Sleep(800);
                        }
                        else
                        {
                            //ShowMessage();
                            this.ShowErrorDialog(Res_Warning.ErrorTitle, Res_ValidationMessage.NotFoundData, UIStyle.Red, true, 3000);
                        }
                    }
                }
            }
            else
            {
                //ShowMessage();
                this.ShowErrorDialog(Res_Warning.ErrorTitle, Res_Warning.SystemError, UIStyle.Red, true, 3000);
            }
            _groupBox.Enabled = true;
        };
        loading.RunWorkerAsync();
    }

    private void _assetButton_Click(object sender, EventArgs e)
    {
        if (sender != null && ((Control)sender).ForeColor == SystemColors.ControlText)
        {
            ((Control)sender).ForeColor = Color.Green;
        }
        ProfileClientInfoModel clientInfo = GetClientInfo();
        ProfileTemplateTableModel profileTemplateTableModel = (ProfileTemplateTableModel)((Control)sender).Tag;
        string key = FormCode + "_" + profileTemplateTableModel.Code;
        if (AssetShowingList.ContainsKey(key))
        {
            gd_Hoso_Danhsach f_profile_asset2 = AssetShowingList[key];
            if (f_profile_asset2 != null && !f_profile_asset2.IsDisposed && !f_profile_asset2.IsClosed)
            {
                f_profile_asset2.Activate();
                return;
            }
        }
        if (QRCodeConfigs == null || QRCodeConfigs.Count == 0 || !QRCodeConfigs.Exists((QRCodeConfigModel q) => q.InsiteCode.IsNotNullAndWhiteSpace()))
        {
            QRCodeConfigs = _mainService.GetQRCodeConfig(FormCore.User);
            if (QRCodeConfigs != null && QRCodeConfigs.Count != 0)
            {
                QRCodeConfigs.Exists((QRCodeConfigModel q) => q.InsiteCode.IsNotNullAndWhiteSpace());
            }
        }
        gd_Hoso_Danhsach f_profile_asset3 = MauBieuIoc.Kernel.Get<gd_Hoso_Danhsach>(new IParameter[0]);
        f_profile_asset3.ProfileFormulas = new Dictionary<ExtFormulaName, Func<string, DataType, string>>
        {
            [ExtFormulaName.DanhSach] = DanhSach,
            [ExtFormulaName.HoSo] = HoSo,
            [ExtFormulaName.DanhSachTongCong] = DanhSachTongCong,
            [ExtFormulaName.DanhSachNoi] = DanhSachNoi
        };
        f_profile_asset3.ReloadClientAction = ReloadClient;
        // Phương án / Dự án theo tab danh sách: cần mã khách hàng hiện tại (hồ sơ có thể vừa được lưu sau khi mở danh sách).
        f_profile_asset3.ClientIdProvider = () => _clientInfo?.ClientId;
        f_profile_asset3.ClientTitleProvider = () => string.IsNullOrWhiteSpace(_clientInfo?.Title) ? Text : _clientInfo.Title.Trim();
        f_profile_asset3.Init(clientInfo, profileTemplateTableModel, _profileFolderTemplateId, ClipboardConfigs, QRCodeConfigs, _generalInfo);
        f_profile_asset3.UpdateClientAssetCategoryHandler = delegate (ProfileClientAssetCategoryModel category, bool changed)
        {
            HasChange = changed;
            if (sender != null && changed)
            {
                ((Control)sender).ForeColor = Color.Blue;
            }
            ProfileClientAssetCategoryModel profileClientAssetCategoryModel = clientInfo.AssetCategories.FirstOrDefault((ProfileClientAssetCategoryModel m) => m.CategoryId == category.CategoryId);
            if (profileClientAssetCategoryModel != null)
            {
                clientInfo.AssetCategories.Remove(profileClientAssetCategoryModel);
            }
            clientInfo.AssetCategories.Add(category);
            _grid.ExcuteMethods(null);
        };
        AssetShowingList[key] = f_profile_asset3;
        f_profile_asset3.BaseHashCode = GetHashCode();
        f_profile_asset3.Show();
    }

    private FileGenerateInfo<T> GetFileGenerateInfo<T>(string pathFile, FileType fileType, List<ProfileClientAssetCategoryModel> clientAssetCategories, int? position, Guid multiPrintAssetCateId, List<T> baseProperties) where T : IKeyValue, new()
    {
        FileGenerateInfo<T> fileGenerateInfo = new FileGenerateInfo<T>
        {
            FilePath = pathFile,
            Properties = baseProperties,
            Tables = new List<FileTableInfo<T>>()
        };
        string input = string.Empty;
        if (_profileFolderTemplate.Tables.Count > 0)
        {
            T val;
            if (fileType == FileType.Word)
            {
                List<string> tableKeys = _profileFolderTemplate.Tables.Select((ProfileTemplateTableModel m) => m.Code).ToList();
                List<DocxTableKeyModel> list = DocxHelper.ExistsTables(pathFile, tableKeys);
                input = DocxHelper.GetFullText(pathFile);
                foreach (DocxTableKeyModel tableModel in list)
                {
                    ProfileTemplateTableModel profileTable = _profileFolderTemplate.Tables.FirstOrDefault((ProfileTemplateTableModel m) => m.Code == tableModel.TableCode);
                    if (profileTable == null)
                    {
                        continue;
                    }
                    FileTableInfo<T> fileTableInfo = new FileTableInfo<T>
                    {
                        Rows = new List<FileTableRowInfo<T>>(),
                        Names = new List<string> { tableModel.TableKey }
                    };
                    ProfileClientAssetCategoryModel profileClientAssetCategoryModel = clientAssetCategories.FirstOrDefault((ProfileClientAssetCategoryModel m) => m.CategoryId == profileTable.CategoryId);
                    if (profileClientAssetCategoryModel != null && profileClientAssetCategoryModel.ClientAssets != null)
                    {
                        int num = 0;
                        int num2 = 0;
                        foreach (ProfileClientAssetModel item5 in profileClientAssetCategoryModel.ClientAssets.Where((ProfileClientAssetModel m) => m.IsSelected).ToList())
                        {
                            FileTableRowInfo<T> fileTableRowInfo = new FileTableRowInfo<T>
                            {
                                Properties = new List<T>()
                            };
                            List<string> list2 = new List<string>();
                            list2.Add(tableModel.TableKey);
                            list2.AddRange(tableModel.ExtensionKeys);
                            foreach (string item6 in list2)
                            {
                                if (item6 == $"[{profileTable.Code}.STT]")
                                {
                                    List<T> properties = fileTableRowInfo.Properties;
                                    val = new T
                                    {
                                        Key = item6,
                                        Value = (num + 1).ToString()
                                    };
                                    properties.Add(val);
                                }
                                else if (item6.Contains("[" + profileTable.Code + ".START"))
                                {
                                    string s = item6.Replace("[" + profileTable.Code + ".START", "").Replace("]", "");
                                    List<T> properties2 = fileTableRowInfo.Properties;
                                    val = new T
                                    {
                                        Key = item6,
                                        Value = (num + int.Parse(s)).ToString()
                                    };
                                    properties2.Add(val);
                                }
                                else
                                {
                                    if (!Regex.IsMatch(item6, Regex.Escape("[" + profileTable.Code + ".") + "\\S+" + Regex.Escape(".STT]")))
                                    {
                                        continue;
                                    }
                                    string text = item6.Replace("[" + profileTable.Code + ".", "").Replace("STT]", "");
                                    string[] tableCodes = text.Split('.');
                                    List<Guid> categoryIds = (from q in _profileFolderTemplate.Tables
                                                              where tableCodes.Contains(q.Code)
                                                              select q.CategoryId).ToList();
                                    List<int> list3 = (from q in clientAssetCategories
                                                       where categoryIds.Contains(q.CategoryId)
                                                       select (q.ClientAssets?.Where((ProfileClientAssetModel w) => w.IsSelected)?.Count()).GetValueOrDefault()).ToList();
                                    if (list3 != null && list3.Count > 0)
                                    {
                                        num2 = list3.Sum();
                                    }
                                    List<T> properties3 = fileTableRowInfo.Properties;
                                    val = new T
                                    {
                                        Key = item6,
                                        Value = (num + num2 + 1).ToString()
                                    };
                                    properties3.Add(val);
                                    fileTableInfo.Names.Add(item6);
                                }
                            }
                            foreach (ProfileTemplateTableRowModel property in profileTable.Properties)
                            {
                                val = new T
                                {
                                    Key = $"[{profileTable.Code}.{property.Key}]",
                                    Value = "  "
                                };
                                T item = val;
                                if (item5 != null && item5.Properties != null)
                                {
                                    ProfileClientAssetPropertyModel profileClientAssetPropertyModel = item5.Properties.FirstOrDefault((ProfileClientAssetPropertyModel m) => m.ClientAssetAttributeId == property.ClientAssetAttributeId);
                                    if (profileClientAssetPropertyModel != null)
                                    {
                                        ref T reference = ref item;
                                        val = default(T);
                                        if (val == null)
                                        {
                                            val = reference;
                                            reference = ref val;
                                        }
                                        reference.Value = profileClientAssetPropertyModel.Value;
                                        if (item.Value.IsNotNullAndWhiteSpace())
                                        {
                                            ref T reference2 = ref item;
                                            val = default(T);
                                            if (val == null)
                                            {
                                                val = reference2;
                                                reference2 = ref val;
                                            }
                                            reference2.Value = item.Value.Trim();
                                        }
                                        else
                                        {
                                            item.Value = " ";
                                        }
                                    }
                                }
                                fileTableRowInfo.Properties.Add(item);
                            }
                            fileTableInfo.Rows.Add(fileTableRowInfo);
                            num++;
                        }
                    }
                    fileGenerateInfo.Tables.Add(fileTableInfo);
                }
            }
            foreach (ProfileTemplateTableModel templateTable in _profileFolderTemplate.Tables)
            {
                FileTableInfo<T> fileTableInfo2 = fileGenerateInfo.Tables.FirstOrDefault((FileTableInfo<T> q) => q.Names.Exists((string w) => Regex.IsMatch(w, Regex.Escape("[" + templateTable.Code + ".") + "\\S*[\\.]{0,1}" + Regex.Escape("STT]"))));
                ProfileClientAssetCategoryModel profileClientAssetCategoryModel2 = clientAssetCategories.FirstOrDefault((ProfileClientAssetCategoryModel m) => m.CategoryId == templateTable.CategoryId);
                if (profileClientAssetCategoryModel2 != null)
                {
                    ProfileClientAssetModel profileClientAssetModel = profileClientAssetCategoryModel2.ClientAssets.LastOrDefault((ProfileClientAssetModel q) => q.IsSelected);
                    if (position.HasValue)
                    {
                        profileClientAssetModel = profileClientAssetCategoryModel2.ClientAssets.LastOrDefault((ProfileClientAssetModel m) => m.IsSelected && (m.Position == position.Value || m.CategoryId != multiPrintAssetCateId));
                    }
                    if (profileClientAssetModel != null)
                    {
                        if (fileTableInfo2 != null)
                        {
                            fileTableInfo2.NeedToKeep = true;
                        }
                        foreach (ProfileTemplateTableRowModel property2 in templateTable.Properties)
                        {
                            val = new T
                            {
                                Value = "  ",
                                Key = $"[{templateTable.Code}.{property2.Key}]"
                            };
                            T item2 = val;
                            ProfileClientAssetPropertyModel profileClientAssetPropertyModel2 = profileClientAssetModel.Properties.FirstOrDefault((ProfileClientAssetPropertyModel m) => m.ClientAssetAttributeId == property2.ClientAssetAttributeId);
                            if (profileClientAssetPropertyModel2 != null && !string.IsNullOrEmpty(profileClientAssetPropertyModel2.Value))
                            {
                                ref T reference3 = ref item2;
                                val = default(T);
                                if (val == null)
                                {
                                    val = reference3;
                                    reference3 = ref val;
                                }
                                reference3.Value = profileClientAssetPropertyModel2.Value;
                                if (item2.Value.IsNotNullAndWhiteSpace())
                                {
                                    ref T reference4 = ref item2;
                                    val = default(T);
                                    if (val == null)
                                    {
                                        val = reference4;
                                        reference4 = ref val;
                                    }
                                    reference4.Value = item2.Value.Trim();
                                }
                                else
                                {
                                    item2.Value = " ";
                                }
                            }
                            fileGenerateInfo.Properties.Add(item2);
                            if (property2.Formula == null || (!property2.Formula.StartsWith("=in26") && !property2.Formula.StartsWith("=inhoa26")))
                            {
                                continue;
                            }
                            for (int i = 1; i <= 26; i++)
                            {
                                string key = "[" + $"{templateTable.Code}.{property2.Key}" + "{" + i + "}]";
                                string text2 = StringHelper.MakeAlias(item2.Value, removeSpecialChar: false, KeepUpper: false, KeepSpace: true).ToUpper();
                                if (text2.Length < i)
                                {
                                    List<T> properties4 = fileGenerateInfo.Properties;
                                    val = new T
                                    {
                                        Key = key,
                                        Value = string.Empty
                                    };
                                    properties4.Add(val);
                                }
                                else
                                {
                                    List<T> properties5 = fileGenerateInfo.Properties;
                                    val = new T
                                    {
                                        Key = key,
                                        Value = text2[i - 1].ToString()
                                    };
                                    properties5.Add(val);
                                }
                            }
                        }
                    }
                }
                foreach (string item7 in (from Match q in Regex.Matches(input, "\\[" + templateTable.Code + "\\.NEXT[-]{0,1}\\d+\\]")
                                          select q.Value).ToList())
                {
                    int valueOrDefault = (fileTableInfo2?.Rows?.Count).GetValueOrDefault();
                    string s2 = item7.Replace("[" + templateTable.Code + ".NEXT", "").Replace("]", "");
                    List<T> properties6 = fileGenerateInfo.Properties;
                    val = new T
                    {
                        Key = item7,
                        Value = (valueOrDefault + int.Parse(s2)).ToString()
                    };
                    properties6.Add(val);
                }
            }
            foreach (ProfileTemplateTableModel templateTable2 in _profileFolderTemplate.Tables)
            {
                ProfileClientAssetCategoryModel profileClientAssetCategoryModel3 = clientAssetCategories.FirstOrDefault((ProfileClientAssetCategoryModel m) => m.CategoryId == templateTable2.CategoryId);
                if (profileClientAssetCategoryModel3 == null || templateTable2.AssetTotals == null)
                {
                    continue;
                }
                foreach (ProfileTemplateAssetTotalModel totalConfig in templateTable2.AssetTotals)
                {
                    decimal num3 = default(decimal);
                    if (profileClientAssetCategoryModel3.ClientAssets != null && profileClientAssetCategoryModel3.ClientAssets.Count > 0)
                    {
                        foreach (ProfileClientAssetModel item8 in profileClientAssetCategoryModel3.ClientAssets.Where((ProfileClientAssetModel m) => m.IsSelected))
                        {
                            ProfileClientAssetPropertyModel profileClientAssetPropertyModel3 = item8.Properties.FirstOrDefault((ProfileClientAssetPropertyModel m) => m.ClientAssetAttributeId == totalConfig.ClientAssetAttributeId);
                            if (profileClientAssetPropertyModel3 != null && profileClientAssetPropertyModel3.Value != null)
                            {
                                Tuple<decimal?, bool> tuple = NumberHelper.ParseDecimal(profileClientAssetPropertyModel3.Value);
                                if (tuple.HasValue())
                                {
                                    num3 += tuple.Item1.Value;
                                }
                            }
                        }
                    }
                    val = new T
                    {
                        Value = ConvertHelper.GroupDecimal(num3, isSmallestOrMaxDefault: false),
                        Key = string.Format("[{0}.{1}]", templateTable2.Code, totalConfig.TotalName.Replace("[", "").Replace("]", ""))
                    };
                    T item3 = val;
                    fileGenerateInfo.Properties.Add(item3);
                    string value = NumberHelper.ReadNumber(num3, null);
                    val = new T
                    {
                        Value = value,
                        Key = string.Format("[{0}.{1}]", templateTable2.Code, totalConfig.TotalNameString.Replace("[", "").Replace("]", ""))
                    };
                    T item4 = val;
                    if (!string.IsNullOrEmpty(totalConfig.ExtendTotalName))
                    {
                        ref T reference5 = ref item4;
                        val = default(T);
                        if (val == null)
                        {
                            val = reference5;
                            reference5 = ref val;
                        }
                        reference5.Value = item4.Value + " " + totalConfig.ExtendTotalName;
                    }
                    fileGenerateInfo.Properties.Add(item4);
                }
            }
        }
        return fileGenerateInfo;
    }

    #region Phương án / Dự án

    private IPhuongAnBusiness _phuongAnBusiness;

    private IPhuongAnBusiness PhuongAnBusiness => _phuongAnBusiness ?? (_phuongAnBusiness = MauBieuIoc.Kernel.Get<IPhuongAnBusiness>(new IParameter[0]));

    // Nút hiện khi loại hồ sơ có mẫu phương án dùng được, hoặc hồ sơ đã có phương án.
    private void AddPhuongAnButton()
    {
        try
        {
            bool hasTemplates = PhuongAnBusiness.GetTemplatesForFolder(FormCore.User, _profileFolderTemplateId).Count > 0;
            bool hasInstances = _clientInfo?.ClientId != null && PhuongAnBusiness.GetInstances(FormCore.User, _clientInfo.ClientId.Value, null).Count > 0;
            if (!hasTemplates && !hasInstances)
            {
                return;
            }
        }
        catch (Exception ex)
        {
            ApcLog.Logger?.Error(ex);
            return;
        }
        // Cùng loại nút với các nút mẫu biểu bên cạnh (Button_5491MB), chữ xanh đậm để dễ nhận ra.
        Button_5491MB button = new Button_5491MB
        {
            Name = "_btPhuongAn",
            Size = new Size(Dpi.Scale(205), Dpi.Scale(33)),
            Text = "Phương án / Dự án",
            Margin = new Padding(5, 0, 0, 15),
            Font = new Font("Microsoft Sans Serif", 11f, FontStyle.Bold, GraphicsUnit.Point, 0),
            Cursor = System.Windows.Forms.Cursors.Hand
        };
        button.ForeColor = Color.FromArgb(0, 112, 192);
        new ToolTip().SetToolTip(button, "Lập bảng tính doanh thu, chi phí, hiệu quả phương án; số liệu điền vào Word qua các khoá [..]");
        button.Click += buttonPhuongAn_Click;
        _groupBox.Controls.Add(button);
    }

    private void buttonPhuongAn_Click(object sender, EventArgs e)
    {
        if (!_clientInfo.ClientId.HasValue || _clientInfo.ClientId.Value == Guid.Empty)
        {
            if (ShowConfirm("Cần lưu hồ sơ trước khi lập phương án. Lưu hồ sơ ngay?") != DialogResult.Yes || !SaveData() || !_clientInfo.ClientId.HasValue)
            {
                return;
            }
        }
        // Mở bảng tính phương án của hồ sơ (chép từ mẫu nếu hồ sơ chưa có); đã lưu thì điền các ô đặt tên vào dòng hồ sơ cùng tên.
        Dictionary<string, string> outputs;
        try
        {
            outputs = PaLauncher.Open(PhuongAnBusiness, FormCore.User, _clientInfo.ClientId.Value, _profileFolderTemplateId, Text);
        }
        catch (Exception ex)
        {
            ApcLog.Logger?.Error(ex);
            this.ShowErrorDialog(Text, "Không mở được phương án / dự án.\r\n" + ex.Message, UIStyle.Red, false, 0);
            return;
        }
        if (outputs != null)
        {
            PushPhuongAnOutputs(outputs);
        }
    }

    // Ô đặt tên của phương án điền vào trường Dữ liệu của dòng hồ sơ cùng Tên dữ liệu (dòng nhập tay, không có công thức);
    // từ đó hồ sơ tự điền vào Word như mọi dòng khác.
    private void PushPhuongAnOutputs(Dictionary<string, string> outputs)
    {
        _grid.EndEdit();
        int pushed = 0;
        foreach (DataGridViewRow row in (IEnumerable)_grid.Rows)
        {
            // Ô danh sách chọn chỉ nhận giá trị có trong danh sách: không ghi số của phương án vào (như ở tab danh sách).
            if (!(row.Tag is GridAttributeRow attributeRow) || attributeRow.RowType != GridRowType.Client || !string.IsNullOrEmpty(attributeRow.Formula) || row.Cells[_col_Value.Index].ReadOnly
                || row.Cells[_col_Value.Index] is DataGridViewComboBoxCell)
            {
                continue;
            }
            string name = (row.Cells[_col_Name.Index].Value as string)?.Trim();
            if (!string.IsNullOrEmpty(name) && outputs.TryGetValue(name, out string value))
            {
                if (!Equals(row.Cells[_col_Value.Index].Value as string ?? string.Empty, value ?? string.Empty))
                {
                    row.Cells[_col_Value.Index].Value = value;
                    pushed++;
                }
            }
        }
        if (pushed > 0)
        {
            HasChange = true;
        }
        // Chỉ báo ngắn gọn là đã lưu, như phương án của tab danh sách (không liệt kê từng ô điền / chưa khớp).
        this.ShowSuccessTip("Đã lưu phương án / dự án.");
    }

    // Phương án của cả hồ sơ, kèm phương án của các tab danh sách đang bật «Chọn» (vd hợp đồng tín dụng đang in).
    private PaDocxData BuildPhuongAnDocxData(ProfileClientInfoModel clientInfo)
    {
        Guid? clientId = clientInfo?.ClientId;
        if (!clientId.HasValue || clientId.Value == Guid.Empty)
        {
            return null;
        }
        try
        {
            List<Guid> assetIds = (clientInfo.AssetCategories ?? new List<ProfileClientAssetCategoryModel>())
                .SelectMany((ProfileClientAssetCategoryModel c) => c.ClientAssets ?? new List<ProfileClientAssetModel>())
                .Where((ProfileClientAssetModel a) => a.IsSelected && a.AssetId != Guid.Empty)
                .Select((ProfileClientAssetModel a) => a.AssetId)
                .Distinct()
                .ToList();
            return PhuongAnBusiness.BuildDocxData(FormCore.User, clientId.Value, assetIds);
        }
        catch (Exception ex)
        {
            // Lỗi phương án không được chặn việc in hồ sơ.
            ApcLog.Logger?.Error(ex);
            return null;
        }
    }

    // Phương án chỉ chèn bảng vào Word. Ô một giá trị không điền thẳng vào Word: đã điền vào trường Dữ liệu
    // của dòng hồ sơ cùng tên (lúc lưu phương án), Word lấy từ dòng hồ sơ như mọi dữ liệu khác.
    private static void MergePhuongAn(FileGenerateInfo<DocxKeyValue> info, PaDocxData data)
    {
        if (data == null)
        {
            return;
        }
        if (data.Tables.Count > 0 || data.Blocks.Count > 0)
        {
            string fullText = DocxHelper.GetFullText(info.FilePath);
            info.Tables.AddRange(data.Tables.Where((FileTableInfo<DocxKeyValue> t) => t.Names.Any((string n) => fullText.IndexOf(n, StringComparison.Ordinal) >= 0)));
            // Bảng nguyên khối [Bảng.Tên]: chèn cả bảng tại chỗ đặt khoá.
            List<DocxBlockTable> blocks = data.Blocks.Where((DocxBlockTable b) => fullText.IndexOf(b.Key, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
            if (blocks.Count > 0)
            {
                info.Blocks = (info.Blocks ?? new List<DocxBlockTable>()).Concat(blocks).ToList();
            }
        }
    }

    #endregion

    private ProfileClientInfoModel GetClientInfo()
    {
        _grid.EndEdit();
        _clientInfo.Properties.Clear();
        string title = string.Empty;
        List<TypeProfileCheckModel> list = new List<TypeProfileCheckModel>();
        foreach (DataGridViewRow item in (IEnumerable)_grid.Rows)
        {
            GridAttributeRow gridAttributeRow = (GridAttributeRow)item.Tag;
            if (gridAttributeRow != null && (gridAttributeRow.RowType == GridRowType.Client || gridAttributeRow.RowType == GridRowType.General || gridAttributeRow.RowType == GridRowType.Branch || gridAttributeRow.RowType == GridRowType.Personal) && gridAttributeRow.RowType != GridRowType.Branch && gridAttributeRow.RowType != GridRowType.Personal && gridAttributeRow.DataType != DataType.Note)
            {
                ProfileTemplatePropertyModel profileTemplatePropertyModel = (ProfileTemplatePropertyModel)gridAttributeRow.Data;
                object value = item.Cells[_col_Value.Index].Value;
                ProfileClientPropertyModel profileClientPropertyModel = new ProfileClientPropertyModel
                {
                    PropertyId = profileTemplatePropertyModel.AttributeId,
                    Key = (item.Cells[_col_Name.Index].Value as string),
                    Value = ((value == null) ? string.Empty : value.ToString()),
                    RowIndex = item.Index
                };
                if (profileTemplatePropertyModel.IsPrimary)
                {
                    title = profileClientPropertyModel.Value;
                    list.Add(new TypeProfileCheckModel
                    {
                        Attribute = profileClientPropertyModel.Key,
                        Value = ((profileClientPropertyModel.Value != null) ? profileClientPropertyModel.Value.Replace(" ", "") : "")
                    });
                }
                _clientInfo.Properties.Add(profileClientPropertyModel);
            }
        }
        if (_grid.Rows.Count > 0)
        {
            _clientInfo.Title = title;
            _clientInfo.Validate = list;
        }
        _ = _clientInfo.CreatedBy;
        if (_clientInfo.CreatedBy == Guid.Empty)
        {
            _clientInfo.CreatedBy = FormCore.User.Id;
        }
        return _clientInfo;
    }

    private List<T> GetGenerateProperties<T>() where T : IKeyValue, new()
    {
        List<T> list = new List<T>();
        foreach (DataGridViewRow item in (IEnumerable)_grid.Rows)
        {
            GridAttributeRow gridAttributeRow = (GridAttributeRow)item.Tag;
            if (gridAttributeRow == null)
            {
                continue;
            }
            string text = item.Cells[_col_Name.Index].Value as string;
            if (string.IsNullOrEmpty(text))
            {
                continue;
            }
            string key = $"[{text}]";
            string text2 = item.Cells[_col_Value.Index].Value?.ToString();
            //text2 = ((!text2.IsNullOrWhiteSpace()) ? text2.Trim() : " ");
            text2 = ((!Models.Extensions.StringExtension.IsNullOrWhiteSpace(text2)) ? text2.Trim() : " ");
            if (gridAttributeRow.RowType == GridRowType.Client)
            {
                if (((ProfileTemplatePropertyModel)gridAttributeRow.Data).DataType == DataType.Note)
                {
                    continue;
                }
                if (gridAttributeRow.Formula != null && (gridAttributeRow.Formula.StartsWith("=in26") || gridAttributeRow.Formula.StartsWith("=inhoa26")))
                {
                    for (int i = 1; i <= 26; i++)
                    {
                        string key2 = "[" + text + "{" + i + "}]";
                        string text3 = StringHelper.MakeAlias(text2, removeSpecialChar: false, KeepUpper: false, KeepSpace: true).ToUpper();
                        if (text3.Length < i)
                        {
                            list.Add(new T
                            {
                                Key = key2,
                                Value = string.Empty
                            });
                        }
                        else
                        {
                            list.Add(new T
                            {
                                Key = key2,
                                Value = text3[i - 1].ToString()
                            });
                        }
                    }
                }
                list.Add(new T
                {
                    Key = key,
                    Value = text2
                });
            }
            else
            {
                list.Add(new T
                {
                    Key = key,
                    Value = text2
                });
            }
        }
        return list;
    }

    private void OpenButtonTemplate(object sender, ProfileTemplateButtonModel template)
    {
        string assetShowingTitle = GetAssetShowingTitle();
        Guid result;
        if (assetShowingTitle != null)
        {
            //ShowMessage();
            this.ShowWarningDialog(Res_Warning.ConfirmTitle, "Vui lòng đóng màn hình " + assetShowingTitle + " trước khi thực hiện thao tác này", UIStyle.Orange, true, 3000);
        }
        //else if (template.FileId.IsNullOrWhiteSpace())
        else if (Models.Extensions.StringExtension.IsNullOrWhiteSpace(template.FileId))
        {
            //ShowMessage();
            this.ShowWarningDialog(Res_Warning.ConfirmTitle, "Mẫu biểu không tồn tại (null). Vui lòng kiểm tra lại!", UIStyle.Orange, true, 3000);
        }
        else if (Guid.TryParse(template.FileId, out result))
        {
            if (template.FromFileType == 2)
            {
                DialogResult dialogResult = DialogResult.None;
                string text = null;
                string text2 = null;
                if (result == Guid.Empty)
                {
                    IDocViewer docViewer = MauBieuIoc.Kernel.Get<IDocViewer>(new IParameter[0]);
                    docViewer.IsSelectFileMode = true;
                    dialogResult = docViewer.ShowDialog(template.RemoteFileName);
                    text = docViewer.SelectedFileId;
                    text2 = docViewer.SelectedName;
                }
                else
                {
                    GD_QLTep_HoSo f_File_Profile = MauBieuIoc.Kernel.Get<GD_QLTep_HoSo>(new IParameter[0]);
                    f_File_Profile.Text = template.RemoteFileName;
                    f_File_Profile.SelectedFolderId = result;
                    f_File_Profile.ReturnFileId = true;
                    f_File_Profile.ShowDialog();
                    dialogResult = f_File_Profile.DialogResult;
                    text = f_File_Profile.SelectedFileId;
                    text2 = f_File_Profile.SelectedName;
                }
                if (dialogResult == DialogResult.OK)
                {
                    if (Guid.TryParse(text, out result))
                    {
                        string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(text2);
                        GenerateFile(result, fileNameWithoutExtension, text2, isPdf: false, template);
                    }
                    else
                    {
                        //ShowMessage(, );
                        this.ShowWarningDialog(Res_Warning.ConfirmTitle, string.Format(Res_Messages.NotFound, text), UIStyle.Orange, true, 3000);
                    }
                }
            }
            else
            {
                GenerateFile(result, template.Title, template.RemoteFileName, template.IsPdf, template);
            }
        }
        else
        {
            //ShowMessage();
            this.ShowErrorDialog(Res_Warning.ErrorTitle, ProfileRes.DocumentNotFound, UIStyle.Red, true, 3000);
        }
    }

    private void openFileLoadExcel_FileOk(object sender, CancelEventArgs e)
    {
        ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(this, pnMain);
        loading.DoWork += delegate (object s1, DoWorkEventArgs e1)
        {
            ResponseModel<ProfileClientInfoModel> responseModel = new ResponseModel<ProfileClientInfoModel>
            {
                Status = Status.Fail
            };
            ResponseModel<ImportMappingModel> importMapping = _clientImportBusiness.GetImportMapping(openFileLoadExcel.FileName, _profileFolderTemplateId);
            if (!importMapping.IsSuccess)
            {
                responseModel.Message = importMapping.Message;
                e1.Result = responseModel;
            }
            else
            {
                ResponseModel<List<ImportClientItemModel>> importClients = _clientImportBusiness.GetImportClients(openFileLoadExcel.FileName, importMapping.Data);
                if (!importClients.IsSuccess)
                {
                    responseModel.Message = importClients.Message;
                    e1.Result = responseModel;
                }
                else if (importClients.Data.Count == 0)
                {
                    responseModel.Message = "Không có khách hàng cần nhập!";
                    e1.Result = responseModel;
                }
                else
                {
                    ProfileClientInfoModel profileClientInfoModel = new ProfileClientInfoModel
                    {
                        FolderId = _profileFolderTemplateId,
                        Properties = new List<ProfileClientPropertyModel>(),
                        AssetCategories = new List<ProfileClientAssetCategoryModel>()
                    };
                    ImportClientItemModel importClientItemModel = importClients.Data.First();
                    foreach (ImportClientAttributeValueModel importAttr in importClientItemModel.AttributeValues)
                    {
                        ImportMappingAttribute importMappingAttribute = importMapping.Data.ClientInfoProperties.FirstOrDefault((ImportMappingAttribute q) => q.Id == importAttr.AttributeId);
                        if (importMappingAttribute != null)
                        {
                            profileClientInfoModel.Properties.Add(new ProfileClientPropertyModel
                            {
                                PropertyId = importAttr.AttributeId,
                                Value = importAttr.AttributeValue,
                                Key = importMappingAttribute.Name
                            });
                        }
                    }
                    List<ImportClientAssetModel> assets = importClientItemModel.Assets;
                    if (assets != null && assets.Count > 0)
                    {
                        foreach (IGrouping<Guid, ImportClientAssetModel> item in (from q in importClientItemModel.Assets
                                                                                  group q by q.AssetCategoryId).ToList())
                        {
                            List<ImportClientAssetModel> list = item.ToList();
                            ImportMappingAsset importMappingAsset = importMapping.Data.MappingAssets.FirstOrDefault((ImportMappingAsset q) => q.InAppAssetCategoryId == item.Key);
                            if (importMappingAsset != null)
                            {
                                ProfileClientAssetCategoryModel profileClientAssetCategoryModel = new ProfileClientAssetCategoryModel
                                {
                                    CategoryId = item.Key,
                                    ClientAssets = new List<ProfileClientAssetModel>(),
                                    CategoryCode = importMappingAsset.ImportAssetCategoryCode,
                                    CategoryName = importMappingAsset.ImportAssetCategoryName
                                };
                                for (int i = 0; i < list.Count; i++)
                                {
                                    ImportClientAssetModel importClientAssetModel = list[i];
                                    ProfileClientAssetModel profileClientAssetModel = new ProfileClientAssetModel
                                    {
                                        CategoryId = importClientAssetModel.AssetCategoryId,
                                        IsSelected = true,
                                        Position = i,
                                        Title = importClientAssetModel.Title,
                                        Properties = new List<ProfileClientAssetPropertyModel>()
                                    };
                                    foreach (ImportClientAssetAttributeModel assetAttribute in importClientAssetModel.AssetAttributes)
                                    {
                                        ProfileClientAssetPropertyModel item2 = new ProfileClientAssetPropertyModel
                                        {
                                            ClientAssetAttributeId = assetAttribute.AssetAttributeId,
                                            Key = assetAttribute.Key,
                                            Value = assetAttribute.Value
                                        };
                                        profileClientAssetModel.Properties.Add(item2);
                                    }
                                    profileClientAssetCategoryModel.ClientAssets.Add(profileClientAssetModel);
                                }
                                profileClientInfoModel.AssetCategories.Add(profileClientAssetCategoryModel);
                            }
                        }
                    }
                    responseModel.Status = Status.Success;
                    responseModel.Data = profileClientInfoModel;
                    e1.Result = responseModel;
                }
            }
        };
        loading.RunWorkerCompleted += delegate (object s2, RunWorkerCompletedEventArgs e2)
        {
            if (e2.Error != null)
            {
                ApcLog.Logger.Error(e2.Error);
                //ShowMessage();
                this.ShowErrorDialog(Res_Warning.ErrorTitle, e2.Error.Message, UIStyle.Red, true, 3000);
            }
            else
            {
                ResponseModel<ProfileClientInfoModel> responseModel2 = e2.Result as ResponseModel<ProfileClientInfoModel>;
                if (responseModel2.IsSuccess)
                {
                    _clientInfo = responseModel2.Data;
                    AddRows(_profileFolderTemplate, _generalInfo, _personalInfo, _branchInfo, _clientInfo);
                }
                else
                {
                    //ShowMessage();
                    this.ShowWarningDialog(Res_Warning.ConfirmTitle, responseModel2.Message, UIStyle.Orange, true, 3000);
                }
            }
        };
        loading.RunWorkerAsync();
    }

    private void btnLoadExcel_Click(object sender, EventArgs e)
    {
        string assetShowingTitle = GetAssetShowingTitle();
        if (assetShowingTitle != null)
        {
            //ShowMessage();
            this.ShowWarningDialog(Res_Warning.ConfirmTitle, "Vui lòng đóng màn hình " + assetShowingTitle + " trước khi thực hiện thao tác này", UIStyle.Orange, true, 3000);
        }
        else
        {
            openFileLoadExcel.ShowDialog();
        }
    }

    private void btnClipboard_Click(object sender, EventArgs e)
    {
        string assetShowingTitle = GetAssetShowingTitle();
        if (assetShowingTitle != null)
        {
            //ShowMessage();
            this.ShowWarningDialog(Res_Warning.ConfirmTitle, "Vui lòng đóng màn hình " + assetShowingTitle + " trước khi thực hiện thao tác này", UIStyle.Orange, true, 3000);
            return;
        }
        if (ClipboardConfigs == null)
        {
            //ShowMessage();
            this.ShowWarningDialog(Res_Warning.ConfirmTitle, ProfileRes.ClipboardNotConfig, UIStyle.Orange, true, 3000);
            return;
        }
        List<ClipboardConfigModel> source = ClipboardConfigs.Where((ClipboardConfigModel q) => q.GroupCode == ClipboardGroup).ToList();
        string text = Clipboard.GetText();
        if (string.IsNullOrEmpty(text))
        {
            //ShowMessage();
            this.ShowWarningDialog(Res_Warning.ConfirmTitle, ProfileRes.ClipboardEmpty, UIStyle.Orange, true, 3000);
            return;
        }
        string[] array = text.Split('\n');
        if (array.Length < 2 || string.IsNullOrEmpty(array[0]) || string.IsNullOrEmpty(array[1]))
        {
            return;
        }
        string[] array2 = array[0].Split('\t');
        string[] array3 = array[1].Split('\t');
        List<KeyValuePair<string, string>> list = new List<KeyValuePair<string, string>>();
        for (int i = 0; i < array2.Length; i++)
        {
            string outSiteKey = array2[i].ToLower().Replace("\r", "");
            List<ClipboardConfigModel> list2 = source.Where((ClipboardConfigModel q) => q.OutSiteCode.ToLower() == outSiteKey).ToList();
            if (list2 == null || list2.Count <= 0 || array3.Length < i + 1)
            {
                continue;
            }
            foreach (ClipboardConfigModel item in list2)
            {
                string text2 = array3[i].Replace("\r", "");
                if (!string.IsNullOrWhiteSpace(text2))
                {
                    list.Add(new KeyValuePair<string, string>(item.InsiteCode.ToLower(), text2.Trim()));
                }
            }
        }
        foreach (KeyValuePair<string, string> item2 in list)
        {
            int rowIndex = _grid.GetRowIndex(item2.Key);
            if (rowIndex >= 0)
            {
                _grid.Rows[rowIndex].Cells[_col_Value.Index].Value = item2.Value;
                HasChange = true;
            }
        }
        if (HasChange)
        {
            _grid.ExcuteMethods(null);
        }
    }

    private void f_profile_profile_create_LocationChanged(object sender, EventArgs e)
    {
        if (base.WindowState != FormWindowState.Minimized && !FormCore.AppSetting.IsShowTab && isLoaded)
        {
            ProfileFormTempConfig profileFormTempConfig = new ProfileFormTempConfig();
            profileFormTempConfig.CurrentSize = new Size(base.Size.Width, base.Size.Height);
            profileFormTempConfig.CurrentPoint = new Point(base.Location.X, base.Location.Y);
            FormConfig[FormCodeDefault] = profileFormTempConfig;
        }
    }

    private void f_profile_profile_create_Shown(object sender, EventArgs e)
    {
        isLoaded = true;
    }

    private void btnScanQR_Click(object sender, EventArgs e)
    {
        string assetShowingTitle = GetAssetShowingTitle();
        if (assetShowingTitle != null)
        {
            //ShowMessage();
            this.ShowWarningDialog(Res_Warning.ConfirmTitle, "Vui lòng đóng màn hình " + assetShowingTitle + " trước khi thực hiện thao tác này", UIStyle.Orange, true, 3000);
            return;
        }
        if (QRCodeConfigs == null || QRCodeConfigs.Count == 0 || !QRCodeConfigs.Exists((QRCodeConfigModel q) => q.InsiteCode.IsNotNullAndWhiteSpace()))
        {
            QRCodeConfigs = _mainService.GetQRCodeConfig(FormCore.User);
            if (QRCodeConfigs != null && QRCodeConfigs.Count != 0)
            {
                QRCodeConfigs.Exists((QRCodeConfigModel q) => q.InsiteCode.IsNotNullAndWhiteSpace());
            }
        }
        GD_Tienich_QRCodeScanMini f_Utility_QRCodeScanMini = MauBieuIoc.Kernel.Get<GD_Tienich_QRCodeScanMini>(new IParameter[0]);
        f_Utility_QRCodeScanMini.Init(QRCodeConfigs);
        f_Utility_QRCodeScanMini.ConfirmFunc = delegate (Dictionary<int, Dictionary<string, string>> qrData)
        {
            foreach (int item in qrData.Keys.ToList())
            {
                foreach (KeyValuePair<string, string> item2 in qrData[item])
                {
                    int rowIndex = _grid.GetRowIndex(item2.Key);
                    if (rowIndex >= 0)
                    {
                        _grid.Rows[rowIndex].Cells[_col_Value.Index].Value = item2.Value;
                        HasChange = true;
                    }
                }
            }
            if (HasChange)
            {
                _grid.ExcuteMethods(null);
            }
        };
        f_Utility_QRCodeScanMini.ShowDialog();
    }

    private void _grid_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.ColumnIndex != _col_Value.Index || e.RowIndex < 0 || !(_grid.Rows[e.RowIndex].Cells[e.ColumnIndex] is DataGridViewButtonCell))
        {
            return;
        }
        string buttonText = _grid.Rows[e.RowIndex].Cells[e.ColumnIndex].Value?.ToString();
        if (buttonText == ChangeUserInfoName)
        {
            var f = MauBieuIoc.Kernel.Get<GD.Template.GD_Template_Info_NguoiDung>(new IParameter[0]);
            f.ShowDialog();
            return;
        }
        if (buttonText != ChangeBranchName)
        {
            return;
        }
        GD_Template_Info_ThongtinCN_Select f_Info_Branch_Select = MauBieuIoc.Kernel.Get<GD_Template_Info_ThongtinCN_Select>(new IParameter[0]);
        f_Info_Branch_Select.SelectedFunc = delegate (int siteId)
        {
            _grid.ClearRows(GridRowType.Branch);
            attributeRows.RemoveAll((AttributeReferenceRowModel q) => q.RowType == GridRowType.Branch);
            _branchInfo = _infoService.GetBranchInfo(FormCore.User, siteId);
            int num = 0;
            foreach (InfoBranchModel item in _branchInfo)
            {
                num++;
                DataGridViewRow dataGridViewRow = _grid.InsertFormulaRow(item.Key, e.RowIndex + num, new FormulaAttributeRow
                {
                    DataType = DataType.Default,
                    RowType = GridRowType.Branch,
                    Formula = item.DefaultValue,
                    AutoFormula = string.Empty
                });
                GridAttributeRow tag = new GridAttributeRow
                {
                    Data = item,
                    RowType = GridRowType.Branch,
                    RowIndex = dataGridViewRow.Index,
                    IsAllowEditSpecialInfo = item.IsAllowEditInProfile
                };
                item.RowIndex = dataGridViewRow.Index;
                dataGridViewRow.Tag = tag;
                attributeRows.Add(new AttributeReferenceRowModel
                {
                    Id = item.Id,
                    AttrReference = item.AttrReference,
                    RowIndex = dataGridViewRow.Index,
                    RowType = GridRowType.Branch
                });
                dataGridViewRow.DefaultCellStyle.ForeColor = Color.FromArgb(-8388544);
                dataGridViewRow.Cells[_col_Name.Index].Value = item.Key;
                dataGridViewRow.Cells[_col_Value.Index].Value = item.Value;
                dataGridViewRow.Cells[_col_DataType.Index].Value = DataType.Default;
                string value = item.Value;
                _grid.ShowEditorCellNew(dataGridViewRow.Index, value, item.DefaultValue, null, DataType.Default, GridRowType.Branch);
            }
            if (num > 4)
            {
                num = 4;
            }
            _grid.FirstDisplayedScrollingRowIndex = e.RowIndex + num;
            foreach (KeyValuePair<string, gd_Hoso_Danhsach> assetShowing in AssetShowingList)
            {
                if (assetShowing.Value != null && !assetShowing.Value.IsDisposed && !assetShowing.Value.IsClosed)
                {
                    assetShowing.Value.RefreshGridData(null);
                }
            }
            _grid.ExcuteMethods(null);
        };
        f_Info_Branch_Select.ShowDialog();
    }

    private void f_profile_profile_create_FormClosing(object sender, FormClosingEventArgs e)
    {
        foreach (KeyValuePair<string, gd_Hoso_Danhsach> assetShowing in AssetShowingList)
        {
            if (assetShowing.Value != null && !assetShowing.Value.IsDisposed && !assetShowing.Value.IsClosed && assetShowing.Value.BaseHashCode == GetHashCode())
            {
                if (base.IsClosed)
                {
                    //ShowMessage();
                    this.ShowWarningDialog(Res_Warning.ConfirmTitle, "[" + assetShowing.Value.Text + "] đang mở! Phải đóng [" + assetShowing.Value.Text + "] trước rồi mới thoát giao diện Hồ sơ!", UIStyle.Orange, true, 3000);
                }
                base.IsClosed = false;
                e.Cancel = true;
            }
        }
    }

    private void btnFontUp_Click(object sender, EventArgs e)
    {
        _menuFontUp_Click(null, null);
    }

    private void btnFontDown_Click(object sender, EventArgs e)
    {
        _menuFontDown_Click(null, null);
    }

    private void btnFontReset_Click(object sender, EventArgs e)
    {
        FormCore.AppSetting.ProfileFontSize = 10f;
        ChangeGridFontSize(FormCore.AppSetting.ProfileFontSize);
        _profileBusiness.ChangeFontSize(FormCore.User, FormCore.AppSetting.ProfileFontSize);
    }

    private void importBKFile_Click(object sender, EventArgs e)
    {
        openFileBk.ShowDialog();
    }

    private void openFileBk_FileOk(object sender, CancelEventArgs e)
    {
        FileInfo fileInfo = new FileInfo(openFileBk.FileName);
        if (fileInfo.Exists)
        {
            ResponseModel<ImportMappingModel> importMapping = _clientImportBusiness.GetImportMapping(fileInfo.FullName, null);
            if (!importMapping.IsSuccess)
            {
                //ShowError();
                this.ShowErrorDialog(Res_Warning.ErrorTitle, importMapping.Message, UIStyle.Red, true, 3000);
            }
            else
            {
                //if (ShowConfirm($"file bk này chứa {importMapping.Data.ClientCount} khách hàng, bạn có chắc chắn muốn nhập vào tất cả?") != DialogResult.Yes)
                if (!this.ShowAskDialog(Res_Warning.ConfirmTitle, $"file bk này chứa {importMapping.Data.ClientCount} khách hàng, bạn có chắc chắn muốn nhập vào tất cả?", UIStyle.Orange, false))
                {
                    return;
                }
                _clientImportBusiness.Import(fileInfo.FullName, importMapping.Data, delegate
                {
                }, delegate
                {
                }, delegate
                {
                    _clientInfo = _profileService.GetProfileClientInfo(FormCore.User, _profileFolderTemplateId, Guid.Empty);
                    AddRows(_profileFolderTemplate, _generalInfo, _personalInfo, _branchInfo, _clientInfo);
                    foreach (Control control in assetPanel.Controls)
                    {
                        control.ForeColor = SystemColors.ControlText;
                    }
                });
            }
        }
        else
        {
            //ShowMessage();
            this.ShowErrorDialog(Res_Warning.ErrorTitle, Res_Messages.NoData, UIStyle.Red, true, 3000);
        }
    }
    private void btnDichVu_Click(object sender, EventArgs e)
    {
        MauBieuIoc.Kernel.Get<gd_template_Dichvu>(new IParameter[0]).Show();
    }
    private void checkAllButton_Click(object sender, EventArgs e)
    {
        if (_clientInfo == null)
        {
            return;
        }
        List<ProfileClientAssetCategoryModel> assetCategories = _clientInfo.AssetCategories;
        if (assetCategories == null || assetCategories.Count <= 0)
        {
            return;
        }
        foreach (ProfileClientAssetCategoryModel assetCategory in _clientInfo.AssetCategories)
        {
            foreach (ProfileClientAssetModel clientAsset in assetCategory.ClientAssets)
            {
                clientAsset.IsSelected = true;
            }
        }
        //ShowMessage();
        this.ShowSuccessTip("Đã tích chọn tất cả");
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.Hoso.gd_HoSo_TaoHoSo));
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
        this._menuExportBk = new System.Windows.Forms.ToolStripMenuItem();
        this._menuForm = new System.Windows.Forms.ToolStripMenuItem();
        this._menuTab = new System.Windows.Forms.ToolStripMenuItem();
        this._menuFontDown = new System.Windows.Forms.ToolStripMenuItem();
        this._menuFontUp = new System.Windows.Forms.ToolStripMenuItem();
        this._menuSetting = new System.Windows.Forms.ContextMenuStrip(this.components);
        this.openFileLoadExcel = new System.Windows.Forms.OpenFileDialog();
        this.toolTipMain = new System.Windows.Forms.ToolTip(this.components);
        this.btnLoadExcel = new Controls.Controls.Button_5491();
        this.btnClipboard = new Controls.Controls.Button_5491();
        this.btnScanQR = new Controls.Controls.Button_5491();
        this.importBKFile = new Controls.Controls.Button_5491();
        this.btnFontUp = new Sunny.UI.UIImageButton();
        this.btnFontReset = new Sunny.UI.UIImageButton();
        this.btnFontDown = new Sunny.UI.UIImageButton();
        this.splitContainerMain = new System.Windows.Forms.SplitContainer();
        this.panelLeft = new System.Windows.Forms.Panel();
        this._grid = new Controls.Controls.Grid5491();
        this._col_Name = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this._col_Value = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this._col_DataType = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.panelButton = new System.Windows.Forms.Panel();
        this.assetPanel = new System.Windows.Forms.FlowLayoutPanel();
        this._groupBox = new System.Windows.Forms.FlowLayoutPanel();
        this._bt_Test = new System.Windows.Forms.Button();
        this.pnBottom = new System.Windows.Forms.FlowLayoutPanel();
        this._btOpenList = new Controls.Controls.Button_5491();
        this._btNewData = new Controls.Controls.Button_5491();
        this._btSearch = new Controls.Controls.Button_5491();
        this._btSaveClient = new Controls.Controls.Button_5491();
        this.label1 = new Controls.Controls.LabelMB();
        this.openFileBk = new System.Windows.Forms.OpenFileDialog();
        //this.pnMain = new System.Windows.Forms.Panel();
        this.pnMain = new Sunny.UI.UIPanel();
        this._menuSetting.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)this.splitContainerMain).BeginInit();
        this.splitContainerMain.Panel1.SuspendLayout();
        this.splitContainerMain.Panel2.SuspendLayout();
        this.splitContainerMain.SuspendLayout();
        this.panelLeft.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)this._grid).BeginInit();
        this.panelButton.SuspendLayout();
        this._groupBox.SuspendLayout();
        this.pnBottom.SuspendLayout();
        this.pnMain.SuspendLayout();
        base.SuspendLayout();
        this._menuExportBk.Image = (System.Drawing.Image)resources.GetObject("_menuExportBk.Image");
        this._menuExportBk.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
        this._menuExportBk.Name = "_menuExportBk";
        this._menuExportBk.Size = new System.Drawing.Size(214, 30);
        this._menuExportBk.Text = "Xuất file lưu trữ (.bk)";
        this._menuExportBk.Click += new System.EventHandler(_menuExportBk_Click);
        this._menuForm.Image = (System.Drawing.Image)resources.GetObject("_menuForm.Image");
        this._menuForm.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
        this._menuForm.Name = "_menuForm";
        this._menuForm.Size = new System.Drawing.Size(214, 30);
        this._menuForm.Text = "Hiển thị dạng Form";
        this._menuForm.Click += new System.EventHandler(_menuForm_Click);
        this._menuTab.Image = (System.Drawing.Image)resources.GetObject("_menuTab.Image");
        this._menuTab.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
        this._menuTab.Name = "_menuTab";
        this._menuTab.Size = new System.Drawing.Size(214, 30);
        this._menuTab.Text = "Hiển thị dạng Tab";
        this._menuTab.Click += new System.EventHandler(_menuTab_Click);
        this._menuFontDown.Image = (System.Drawing.Image)resources.GetObject("_menuFontDown.Image");
        this._menuFontDown.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
        this._menuFontDown.Name = "_menuFontDown";
        this._menuFontDown.Size = new System.Drawing.Size(214, 30);
        this._menuFontDown.Text = "Giảm cỡ chữ";
        this._menuFontDown.Click += new System.EventHandler(_menuFontDown_Click);
        this._menuFontUp.Image = (System.Drawing.Image)resources.GetObject("_menuFontUp.Image");
        this._menuFontUp.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
        this._menuFontUp.Name = "_menuFontUp";
        this._menuFontUp.Size = new System.Drawing.Size(214, 30);
        this._menuFontUp.Text = "Tăng cỡ chữ";
        this._menuFontUp.Click += new System.EventHandler(_menuFontUp_Click);
        this._menuSetting.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this._menuSetting.Items.AddRange(new System.Windows.Forms.ToolStripItem[5] { this._menuFontUp, this._menuFontDown, this._menuTab, this._menuForm, this._menuExportBk });
        this._menuSetting.Name = "_menuSetting";
        this._menuSetting.Size = new System.Drawing.Size(215, 154);
        this.openFileLoadExcel.Filter = "|*.xlsx";
        this.openFileLoadExcel.FileOk += new System.ComponentModel.CancelEventHandler(openFileLoadExcel_FileOk);
        this.btnLoadExcel.ButtonType = global::Controls.Controls.ButtonType.FromHS;
        this.btnLoadExcel.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this.btnLoadExcel.Image = (System.Drawing.Image)resources.GetObject("_excel.Image");
        this.btnLoadExcel.Location = new System.Drawing.Point(351, 1);
        this.btnLoadExcel.Margin = new System.Windows.Forms.Padding(0, 1, 1, 3);
        this.btnLoadExcel.Name = "btnLoadExcel";
        this.btnLoadExcel.Size = new System.Drawing.Size(84, 32);
        this.btnLoadExcel.TabIndex = 13;
        this.btnLoadExcel.Text = "Excel";
        this.toolTipMain.SetToolTip(this.btnLoadExcel, "Lấy dữ liệu từ file excel vào chương trình");
        this.btnLoadExcel.Click += new System.EventHandler(btnLoadExcel_Click);
        this.btnClipboard.ButtonType = global::Controls.Controls.ButtonType.FromHS;
        this.btnClipboard.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this.btnClipboard.Image = (System.Drawing.Image)resources.GetObject("_clipboard.Image");
        this.btnClipboard.Location = new System.Drawing.Point(436, 1);
        this.btnClipboard.Margin = new System.Windows.Forms.Padding(0, 1, 1, 3);
        this.btnClipboard.Name = "btnClipboard";
        this.btnClipboard.Size = new System.Drawing.Size(105, 32);
        this.btnClipboard.TabIndex = 14;
        this.btnClipboard.Text = "Clipboard";
        this.toolTipMain.SetToolTip(this.btnClipboard, "Lấy dữ liệu từ clipboard vào ứng dụng");
        this.btnClipboard.Click += new System.EventHandler(btnClipboard_Click);
        this.btnScanQR.ButtonType = global::Controls.Controls.ButtonType.FromHS;
        this.btnScanQR.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this.btnScanQR.Image = (System.Drawing.Image)resources.GetObject("_QR.Image");
        this.btnScanQR.Location = new System.Drawing.Point(517, 1);
        this.btnScanQR.Margin = new System.Windows.Forms.Padding(0, 1, 1, 3);
        this.btnScanQR.Name = "btnScanQR";
        this.btnScanQR.Size = new System.Drawing.Size(105, 32);
        this.btnScanQR.TabIndex = 15;
        this.btnScanQR.Text = "Scan QR";
        this.toolTipMain.SetToolTip(this.btnScanQR, "Lấy dữ liệu từ Scan QR code vào ứng dụng");
        this.btnScanQR.Click += new System.EventHandler(btnScanQR_Click);
        this.importBKFile.ButtonType = global::Controls.Controls.ButtonType.FromHS;
        this.importBKFile.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this.importBKFile.Image = (System.Drawing.Image)resources.GetObject("_menuExportBk.Image");
        this.importBKFile.Location = new System.Drawing.Point(598, 1);
        this.importBKFile.Margin = new System.Windows.Forms.Padding(0, 1, 1, 3);
        this.importBKFile.Name = "importBKFile";
        this.importBKFile.Size = new System.Drawing.Size(115, 32);
        this.importBKFile.TabIndex = 20;
        this.importBKFile.Text = "Nhập file bk";
        this.toolTipMain.SetToolTip(this.importBKFile, "Import dữ liệu khách hàng từ file .bk vào ứng dụng");
        this.importBKFile.Click += new System.EventHandler(importBKFile_Click);
        //this.btnFontUp.ButtonType = CBase.Controls.ButtonType.FromHS;
        this.btnFontUp.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this.btnFontUp.Image = (System.Drawing.Image)resources.GetObject("_menuFontUp.Image");
        this.btnFontUp.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
        //this.btnFontUp.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
        this.btnFontUp.Location = new System.Drawing.Point(711, 3);
        this.btnFontUp.Margin = new System.Windows.Forms.Padding(0, 1, 1, 3);
        this.btnFontUp.Name = "btnFontUp";
        this.btnFontUp.Size = new System.Drawing.Size(50, 32);
        this.btnFontUp.TabIndex = 16;
        //this.btnFontUp.Text = "A +";
        this.toolTipMain.SetToolTip(this.btnFontUp, "Tăng cỡ chữ");
        this.btnFontUp.Click += new System.EventHandler(btnFontUp_Click);
        //this.btnFontReset.ButtonType = CBase.Controls.ButtonType.FromHS;
        this.btnFontReset.Image = (System.Drawing.Image)resources.GetObject("_menuFontnomal.Image");
        this.btnFontReset.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
        this.btnFontReset.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this.btnFontReset.Location = new System.Drawing.Point(762, 1);
        this.btnFontReset.Margin = new System.Windows.Forms.Padding(0, 1, 1, 3);
        this.btnFontReset.Name = "btnFontReset";
        this.btnFontReset.Size = new System.Drawing.Size(50, 32);
        this.btnFontReset.TabIndex = 19;
        this.toolTipMain.SetToolTip(this.btnFontReset, "Đưa về cỡ chữ mặc định");
        this.btnFontReset.Click += new System.EventHandler(btnFontReset_Click);
        //this.btnFontDown.ButtonType = CBase.Controls.ButtonType.FromHS;
        this.btnFontDown.Image = (System.Drawing.Image)resources.GetObject("_menuFontDown.Image");
        this.btnFontDown.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
        this.btnFontDown.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this.btnFontDown.Location = new System.Drawing.Point(803, 1);
        this.btnFontDown.Margin = new System.Windows.Forms.Padding(0, 1, 1, 3);
        this.btnFontDown.Name = "btnFontDown";
        this.btnFontDown.Size = new System.Drawing.Size(50, 32);
        this.btnFontDown.TabIndex = 17;
        this.toolTipMain.SetToolTip(this.btnFontDown, "Giảm cỡ chữ");
        this.btnFontDown.Click += new System.EventHandler(btnFontDown_Click);
        this.splitContainerMain.Dock = System.Windows.Forms.DockStyle.Fill;
        this.splitContainerMain.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
        this.splitContainerMain.Location = new System.Drawing.Point(0, 0);
        this.splitContainerMain.Name = "splitContainerMain";
        this.splitContainerMain.Panel1.Controls.Add(this.panelLeft);
        this.splitContainerMain.Panel2.Controls.Add(this._groupBox);
        this.splitContainerMain.Size = new System.Drawing.Size(976, 494);
        this.splitContainerMain.SplitterDistance = 755;
        this.splitContainerMain.TabIndex = 19;
        this.panelLeft.Controls.Add(this._grid);
        this.panelLeft.Controls.Add(this.panelButton);
        this.panelLeft.Dock = System.Windows.Forms.DockStyle.Fill;
        this.panelLeft.Location = new System.Drawing.Point(0, 0);
        this.panelLeft.MinimumSize = new System.Drawing.Size(515, 0);
        this.panelLeft.Name = "panelLeft";
        this.panelLeft.Padding = new System.Windows.Forms.Padding(10, 10, 0, 0);
        this.panelLeft.Size = new System.Drawing.Size(755, 494);
        this.panelLeft.TabIndex = 16;
        this._grid.AllowUserToAddRows = false;
        this._grid.AllowUserToDeleteRows = false;
        this._grid.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
        this._grid.BackgroundColor = System.Drawing.SystemColors.Window;
        dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle.BackColor = Color.FromArgb(235, 243, 255);
        dataGridViewCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
        dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
        dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
        dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
        this._grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
        this._grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this._grid.Columns.AddRange(this._col_Name, this._col_Value, this._col_DataType);
        dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
        dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
        dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
        dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
        dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
        this._grid.DefaultCellStyle = dataGridViewCellStyle2;
        this._grid.Dock = System.Windows.Forms.DockStyle.Fill;
        this._grid.Location = new System.Drawing.Point(10, 10);
        this._grid.Name = "_grid";
        dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
        dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
        dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
        dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
        dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
        this._grid.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
        this._grid.RowHeadersVisible = false;
        this._grid.RowHeadersWidth = 4;
        this._grid.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
        dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        dataGridViewCellStyle4.BackColor = System.Drawing.Color.White;
        this._grid.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(235, 243, 255);
        this._grid.RowsDefaultCellStyle = dataGridViewCellStyle4;
        this._grid.RowTemplate.Height = 25;
        this._grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
        this._grid.Size = new System.Drawing.Size(745, 448);
        this._grid.TabIndex = 6;
        this._grid.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(_grid_CellClick);
        this._grid.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(_grid_CellEndEdit);
        this._grid.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(_grid_EditingControlShowing);
        dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(224, 224, 224);
        this._col_Name.DefaultCellStyle = dataGridViewCellStyle5;
        this._col_Name.HeaderText = "Tên dữ liệu";
        this._col_Name.Name = "_col_Name";
        this._col_Name.ReadOnly = true;
        this._col_Name.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
        this._col_Name.Width = 186;
        this._col_Value.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
        dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
        this._col_Value.DefaultCellStyle = dataGridViewCellStyle6;
        this._col_Value.HeaderText = "Dữ liệu";
        this._col_Value.Name = "_col_Value";
        this._col_Value.Resizable = System.Windows.Forms.DataGridViewTriState.True;
        this._col_Value.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
        this._col_DataType.HeaderText = "DataType";
        this._col_DataType.Name = "_col_DataType";
        this._col_DataType.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
        this._col_DataType.Visible = false;
        this.panelButton.Controls.Add(this.assetPanel);
        this.panelButton.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.panelButton.Location = new System.Drawing.Point(10, 458);
        this.panelButton.Name = "panelButton";
        this.panelButton.Size = new System.Drawing.Size(745, 36);
        this.panelButton.TabIndex = 15;
        this.assetPanel.AutoScroll = true;
        this.assetPanel.Dock = System.Windows.Forms.DockStyle.Fill;
        this.assetPanel.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f);
        this.assetPanel.Location = new System.Drawing.Point(0, 0);
        this.assetPanel.Margin = new System.Windows.Forms.Padding(0);
        this.assetPanel.Name = "assetPanel";
        this.assetPanel.Size = new System.Drawing.Size(745, 36);
        this.assetPanel.TabIndex = 14;
        this._groupBox.AutoScroll = true;
        this._groupBox.Controls.Add(this._bt_Test);
        this._groupBox.Dock = System.Windows.Forms.DockStyle.Fill;
        this._groupBox.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
        this._groupBox.Location = new System.Drawing.Point(0, 0);
        this._groupBox.Name = "_groupBox";
        this._groupBox.Padding = new System.Windows.Forms.Padding(0, 9, 0, 10);
        this._groupBox.Size = new System.Drawing.Size(217, 494);
        this._groupBox.TabIndex = 12;
        this._bt_Test.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f);
        this._bt_Test.Location = new System.Drawing.Point(0, 9);
        this._bt_Test.Margin = new System.Windows.Forms.Padding(0, 0, 2, 2);
        this._bt_Test.MaximumSize = new System.Drawing.Size(210, 33);
        this._bt_Test.Name = "_bt_Test";
        this._bt_Test.Size = new System.Drawing.Size(210, 33);
        this._bt_Test.TabIndex = 0;
        this._bt_Test.Text = "Test button";
        this._bt_Test.UseVisualStyleBackColor = true;
        this.pnBottom.Controls.Add(this._btOpenList);
        this.pnBottom.Controls.Add(this._btNewData);
        this.pnBottom.Controls.Add(this._btSearch);
        this.pnBottom.Controls.Add(this._btSaveClient);
        this.pnBottom.Controls.Add(this.btnLoadExcel);
        this.pnBottom.Controls.Add(this.btnClipboard);
        this.pnBottom.Controls.Add(this.btnScanQR);
        this.pnBottom.Controls.Add(this.importBKFile);
        this.pnBottom.Controls.Add(this.label1);
        this.pnBottom.Controls.Add(this.btnFontUp);
        this.pnBottom.Controls.Add(this.btnFontReset);
        this.pnBottom.Controls.Add(this.btnFontDown);
        this.pnBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.pnBottom.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f);
        this.pnBottom.Location = new System.Drawing.Point(0, 494);
        this.pnBottom.Name = "pnBottom";
        this.pnBottom.Size = new System.Drawing.Size(976, 36);
        this.pnBottom.TabIndex = 20;
        this._btOpenList.ButtonType = global::Controls.Controls.ButtonType.FromHS;
        this._btOpenList.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this._btOpenList.Image = (System.Drawing.Image)resources.GetObject("_listHS.Image");
        this._btOpenList.Location = new System.Drawing.Point(10, 1);
        this._btOpenList.Margin = new System.Windows.Forms.Padding(10, 1, 1, 3);
        this._btOpenList.Name = "_btOpenList";
        this._btOpenList.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
        this._btOpenList.Size = new System.Drawing.Size(118, 32);
        this._btOpenList.TabIndex = 9;
        this._btOpenList.Text = "&List Hồ Sơ";
        this._btOpenList.Click += new System.EventHandler(_btOpenList_Click);
        this._btNewData.ButtonType = global::Controls.Controls.ButtonType.FromHS;
        this._btNewData.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this._btNewData.Image = (System.Drawing.Image)resources.GetObject("_btNewData.Image");
        this._btNewData.Location = new System.Drawing.Point(129, 1);
        this._btNewData.Margin = new System.Windows.Forms.Padding(0, 1, 1, 3);
        this._btNewData.Name = "_btNewData";
        this._btNewData.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
        this._btNewData.Size = new System.Drawing.Size(118, 32);
        this._btNewData.TabIndex = 10;
        this._btNewData.Text = "&Dữ liệu mới";
        this._btNewData.Click += new System.EventHandler(_btNewData_Click);
        this._btSearch.ButtonType = global::Controls.Controls.ButtonType.FromHS;
        this._btSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this._btSearch.Image = (System.Drawing.Image)resources.GetObject("_btSearch.Image");
        this._btSearch.Location = new System.Drawing.Point(129, 1);
        this._btSearch.Margin = new System.Windows.Forms.Padding(0, 1, 1, 3);
        this._btSearch.Name = "_btSearch";
        this._btSearch.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
        this._btSearch.Size = new System.Drawing.Size(104, 32);
        this._btSearch.TabIndex = 11;
        this._btSearch.Text = "&Tìm kiếm";
        this._btSearch.Click += new System.EventHandler(_btSearch_Click);
        this._btSaveClient.ButtonType = global::Controls.Controls.ButtonType.FromHS;
        this._btSaveClient.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this._btSaveClient.Image = (System.Drawing.Image)resources.GetObject("_btSaveClient.Image");
        //this._btSaveClient.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this._btSaveClient.Location = new System.Drawing.Point(234, 1);
        this._btSaveClient.Margin = new System.Windows.Forms.Padding(0, 1, 1, 3);
        this._btSaveClient.Name = "_btSaveClient";
        this._btSaveClient.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
        this._btSaveClient.Size = new System.Drawing.Size(116, 32);
        this._btSaveClient.TabIndex = 12;
        this._btSaveClient.Text = "&Lưu dữ liệu";
        //this._btSaveClient.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        //this._btSaveClient.UseVisualStyleBackColor = true;
        this._btSaveClient.Click += new System.EventHandler(_btSaveClient_Click);
        //this.label1.BackColor = System.Drawing.SystemColors.ActiveBorder;
        this.label1.BackColor = Color.FromArgb(80, 160, 255);
        this.label1.Location = new System.Drawing.Point(704, 2);
        this.label1.Margin = new System.Windows.Forms.Padding(5, 2, 5, 0);
        this.label1.Name = "label1";
        this.label1.Size = new System.Drawing.Size(2, 30);
        this.label1.TabIndex = 18;
        this.openFileBk.Filter = "|*.bk";
        this.openFileBk.FileOk += new System.ComponentModel.CancelEventHandler(openFileBk_FileOk);
        this.pnMain.Controls.Add(this.splitContainerMain);
        this.pnMain.Controls.Add(this.pnBottom);
        this.pnMain.Dock = System.Windows.Forms.DockStyle.Fill;
        //this.pnMain.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Bottom;
        this.pnMain.Location = new System.Drawing.Point(0, 0);
        this.pnMain.Margin = new System.Windows.Forms.Padding(0);
        this.pnMain.Name = "pnMain";
        this.pnMain.Size = new System.Drawing.Size(976, 530);
        this.pnMain.TabIndex = 21;
        // Scale theo DPI màn hình (trước đây None: không scale). Ở 100% hệ số = 1, không đổi gì.
        base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
        base.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
        this.AllowShowTitle = false;
        base.ClientSize = new System.Drawing.Size(981, 570);
        base.Controls.Add(this.pnMain);
        this.MinimumSize = new System.Drawing.Size(766, 465);
        base.Name = "f_profile_profile_create";
        base.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
        this.Text = "f_profile_profile_create";
        base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(f_profile_profile_create_FormClosing);
        base.Load += new System.EventHandler(f_profile_profile_create_Load);
        base.Shown += new System.EventHandler(f_profile_profile_create_Shown);
        base.LocationChanged += new System.EventHandler(f_profile_profile_create_LocationChanged);
        base.SizeChanged += new System.EventHandler(f_profile_profile_create_SizeChanged);
        this._menuSetting.ResumeLayout(false);
        this.splitContainerMain.Panel1.ResumeLayout(false);
        this.splitContainerMain.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)this.splitContainerMain).EndInit();
        this.splitContainerMain.ResumeLayout(false);
        this.panelLeft.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)this._grid).EndInit();
        this.panelButton.ResumeLayout(false);
        this._groupBox.ResumeLayout(false);
        this.pnBottom.ResumeLayout(false);
        this.pnMain.ResumeLayout(false);
        base.ResumeLayout(false);
    }

    void IFormTracking.BringToFront()
    {
        BringToFront();
    }
}
