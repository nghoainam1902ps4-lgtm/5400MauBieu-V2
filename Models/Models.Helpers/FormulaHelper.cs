using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using Models.Enums;
using Models.Extensions;
using Models.Interfaces.Core;
using Models.Models.Core;

namespace Models.Helpers;

public static class FormulaHelper
{
	private const string base_SplitChar = ";";

	public const string base_SplitChar_P = "{{;}}";

	public const string base_SplitChar_P_Regex = "(?:(\\{\\{;\\}\\}))";

	private const string base_FormulaChar = "=";

	public const string base_FormulaChar_P = "{{=}}";

	private const string base_StartChar = "(";

	private const string base_StartChar_P = "{{(}}";

	private const string base_StopChar = ")";

	private const string base_StopChar_P = "{{)}}";

	private const string base_MaskStart = "{{";

	private const string base_MaskStop = "}}";

	private const string base_CodeStart = "{";

	private const string base_CodeStart_P = "{{{}}";

	private const string base_CodeStop = "}";

	private const string base_CodeStop_P = "{{}}}";

	private const string base_PropStart = "[";

	private const string base_PropStart_P = "{{[}}";

	private const string base_PropStop = "]";

	private const string base_PropStop_P = "{{]}}";

	private const string base_ForceText_P = "{{'}}";

	private const string base_Operators_Regex = "(>=|<=|!=|<>|==|>|<|=)";

	private const string base_Operators_Regex_P = "\\{\\{(>=|<=|!=|==|<>|>|<|=)\\}\\}";

	public const string inputDateFormat = "d/M/yyyy";

	private const string inputDateRegex = "[ ]*[\\d]{1,2}/[\\d]{1,2}/[\\d]{4}[ ]*";

	private const string inputNumberRegex = "[ ]*[\\d\\+\\-\\*/,\\.\\(\\)\\s]+[ ]*";

	private const string inputNumberOrEmptyRegex = "[ ]*[\\d\\+\\-\\*/,\\.\\(\\)\\s]*[ ]*";

	private const string inputGroupNumberRegex = "[\\d\\+\\-\\*/,\\.\\s]+";

	private const string inputPropertyRegex = "([ ]*\\[[^\\[\\]]+\\][ ]*)";

	private const string inputErrorPropertyRegex = "(\\[\\}\\}.*?\\{\\{\\])";

	private const string inputMaskMinRegex = "((?!\\{\\{\\)\\}\\}).)*";

	private const string inputMaskMinIfElseRegex = "((?!\\{\\{\\}\\}\\}).)*";

	private const string inputMissingDateRegex = "[ ]*[\\d\\._ ]+/[\\d\\._ ]+/[\\d\\._ ]+[ ]*";

	public const string inputMaskFullRegex = ".*";

	public const string DateDisplayDefault = "__/ __/ ____";

	public const string errErrorChar = "#ERROR?";

	public const string errUnknowChar = "#UNKNOW?";

	private const string templatePropAny = "GiaTri";

	private const string templatePropLogic = "DieuKien";

	private const string templatePropNumber = "GiaTriN";

	private const string templatePropDate = "NgayThang";

	private const string templatePropTrue = "GiaTriNeuDieuKienDung";

	private const string templatePropFalse = "GiaTriNeuDieuKienSai";

	private const string base_DeepCharIFRegex = "\".*?\"";

	private const string base_DeepCharPropRegex = "\\[.*?\\]";

	private const string emptyChar = "空";

	private static Dictionary<char, char> deepChars1 = new Dictionary<char, char>
	{
		['='] = '龠',
		['('] = '龜',
		[')'] = '龍',
		['{'] = '齒',
		['}'] = '齊',
		[';'] = '鼻'
	};

	private static Dictionary<char, char> deepCharsAll = new Dictionary<char, char>
	{
		['='] = '龠',
		['('] = '龜',
		[')'] = '龍',
		['{'] = '齒',
		['}'] = '齊',
		[';'] = '鼻',
		['"'] = '鼠'
	};

	private static Dictionary<FormulaName, FormulaModel> _formulas = new Dictionary<FormulaName, FormulaModel>
	{
		[FormulaName.DocSo] = new FormulaModel
		{
			Title = "Đọc số",
			Template = "=docso(GiaTri)",
			Method = "=docso(",
			MaskRegex = Regex.Escape("{{=}}docso{{(}}") + "((?!\\{\\{\\)\\}\\}).)*" + Regex.Escape("{{)}}") + "[\\&]{0,1}",
			ValidRegex = Regex.Escape("{{=}}docso{{(}}") + "[ ]*[\\d\\+\\-\\*/,\\.\\(\\)\\s]+[ ]*" + Regex.Escape("{{)}}") + "[\\&]{0,1}"
		},
		[FormulaName.DocNgayThangNam] = new FormulaModel
		{
			Title = "Đọc Ng.th.năm",
			Template = "=docntn(NgayThang)",
			Method = "=docntn(",
			MaskRegex = Regex.Escape("{{=}}docntn{{(}}") + "((?!\\{\\{\\)\\}\\}).)*" + Regex.Escape("{{)}}") + "[\\&]{0,1}",
			ValidRegex = Regex.Escape("{{=}}docntn{{(}}") + "[ ]*[\\d\\._ ]+/[\\d\\._ ]+/[\\d\\._ ]+[ ]*" + Regex.Escape("{{)}}") + "[\\&]{0,1}"
		},
		[FormulaName.InHoa26] = new FormulaModel
		{
			Title = "In hoa 26",
			Template = "=inhoa26(GiaTri)",
			Method = "=inhoa26(",
			MaskRegex = Regex.Escape("{{=}}inhoa26{{(}}") + "((?!\\{\\{\\)\\}\\}).)*" + Regex.Escape("{{)}}"),
			ValidRegex = Regex.Escape("{{=}}inhoa26{{(}}") + "((?!\\{\\{\\)\\}\\}).)*" + Regex.Escape("{{)}}")
		},
		[FormulaName.In26] = new FormulaModel
		{
			Method = "=in26(",
			Template = "=in26(GiaTri)",
			MaskRegex = Regex.Escape("{{=}}in26{{(}}") + "((?!\\{\\{\\)\\}\\}).)*" + Regex.Escape("{{)}}"),
			ValidRegex = Regex.Escape("{{=}}in26{{(}}") + "((?!\\{\\{\\)\\}\\}).)*" + Regex.Escape("{{)}}")
		},
		[FormulaName.InHoa] = new FormulaModel
		{
			Title = "In hoa",
			Method = "=inhoa(",
			Template = "=inhoa(GiaTri)",
			MaskRegex = Regex.Escape("{{=}}inhoa{{(}}") + "((?!\\{\\{\\)\\}\\}).)*" + Regex.Escape("{{)}}"),
			ValidRegex = Regex.Escape("{{=}}inhoa{{(}}") + "((?!\\{\\{\\)\\}\\}).)*" + Regex.Escape("{{)}}")
		},
		[FormulaName.NgayHomNay] = new FormulaModel
		{
			Title = "Ngày hiện tại",
			Method = "=today()",
			Template = "=today()",
			MaskRegex = (Regex.Escape("{{=}}today{{(}}{{)}}") ?? ""),
			ValidRegex = (Regex.Escape("{{=}}today{{(}}{{)}}") ?? "")
		},
		[FormulaName.LayNgay] = new FormulaModel
		{
			Title = "Lấy ngày",
			Method = "=ngay(",
			Template = "=ngay(NgayThang)",
			MaskRegex = Regex.Escape("{{=}}ngay{{(}}") + "((?!\\{\\{\\)\\}\\}).)*" + Regex.Escape("{{)}}"),
			ValidRegex = Regex.Escape("{{=}}ngay{{(}}") + "[ ]*[\\d]{1,2}/[\\d]{1,2}/[\\d]{4}[ ]*" + Regex.Escape("{{)}}")
		},
		[FormulaName.LayThang] = new FormulaModel
		{
			Title = "Lấy tháng",
			Method = "=thang(",
			Template = "=thang(NgayThang)",
			MaskRegex = Regex.Escape("{{=}}thang{{(}}") + "((?!\\{\\{\\)\\}\\}).)*" + Regex.Escape("{{)}}"),
			ValidRegex = Regex.Escape("{{=}}thang{{(}}") + "[ ]*[\\d]{1,2}/[\\d]{1,2}/[\\d]{4}[ ]*" + Regex.Escape("{{)}}")
		},
		[FormulaName.LayNam] = new FormulaModel
		{
			Title = "Lấy năm",
			Method = "=nam(",
			Template = "=nam(NgayThang)",
			MaskRegex = Regex.Escape("{{=}}nam{{(}}") + "((?!\\{\\{\\)\\}\\}).)*" + Regex.Escape("{{)}}"),
			ValidRegex = Regex.Escape("{{=}}nam{{(}}") + "[ ]*[\\d]{1,2}/[\\d]{1,2}/[\\d]{4}[ ]*" + Regex.Escape("{{)}}")
		},
		[FormulaName.CongNgay] = new FormulaModel
		{
			Title = "Cộng ngày",
			Method = "=congngay(",
			Template = "=congngay(NgayThang;GiaTriN)",
			MaskRegex = Regex.Escape("{{=}}congngay{{(}}") + "((?!\\{\\{\\)\\}\\}).)*" + Regex.Escape("{{)}}"),
			ValidRegex = Regex.Escape("{{=}}congngay{{(}}") + "[ ]*[\\d]{1,2}/[\\d]{1,2}/[\\d]{4}[ ]*" + Regex.Escape("{{;}}") + "[ ]*[\\d\\+\\-\\*/,\\.\\(\\)\\s]+[ ]*" + Regex.Escape("{{)}}")
		},
		[FormulaName.CongThang] = new FormulaModel
		{
			Title = "Cộng tháng",
			Method = "=congthang(",
			Template = "=congthang(NgayThang;GiaTriN)",
			MaskRegex = Regex.Escape("{{=}}congthang{{(}}") + "((?!\\{\\{\\)\\}\\}).)*" + Regex.Escape("{{)}}"),
			ValidRegex = Regex.Escape("{{=}}congthang{{(}}") + "[ ]*[\\d]{1,2}/[\\d]{1,2}/[\\d]{4}[ ]*" + Regex.Escape("{{;}}") + "[ ]*[\\d\\+\\-\\*/,\\.\\(\\)\\s]+[ ]*" + Regex.Escape("{{)}}")
		},
		[FormulaName.CongNam] = new FormulaModel
		{
			Title = "Cộng năm",
			Method = "=congnam(",
			Template = "=congnam(NgayThang;GiaTriN)",
			MaskRegex = Regex.Escape("{{=}}congnam{{(}}") + "((?!\\{\\{\\)\\}\\}).)*" + Regex.Escape("{{)}}"),
			ValidRegex = Regex.Escape("{{=}}congnam{{(}}") + "[ ]*[\\d]{1,2}/[\\d]{1,2}/[\\d]{4}[ ]*" + Regex.Escape("{{;}}") + "[ ]*[\\d\\+\\-\\*/,\\.\\(\\)\\s]+[ ]*" + Regex.Escape("{{)}}")
		},
		[FormulaName.TongNgay] = new FormulaModel
		{
			Title = "Số ngày",
			Method = "=songay(",
			Template = "=songay(NgayThang2;NgayThang1)",
			MaskRegex = Regex.Escape("{{=}}songay{{(}}") + "((?!\\{\\{\\)\\}\\}).)*" + Regex.Escape("{{)}}"),
			ValidRegex = Regex.Escape("{{=}}songay{{(}}") + "[ ]*[\\d]{1,2}/[\\d]{1,2}/[\\d]{4}[ ]*" + Regex.Escape("{{;}}") + "[ ]*[\\d]{1,2}/[\\d]{1,2}/[\\d]{4}[ ]*" + Regex.Escape("{{)}}")
		},
		[FormulaName.TongThang] = new FormulaModel
		{
			Title = "Số tháng",
			Method = "=sothang(",
			Template = "=sothang(NgayThang2;NgayThang1)",
			MaskRegex = Regex.Escape("{{=}}sothang{{(}}") + "((?!\\{\\{\\)\\}\\}).)*" + Regex.Escape("{{)}}"),
			ValidRegex = Regex.Escape("{{=}}sothang{{(}}") + "[ ]*[\\d]{1,2}/[\\d]{1,2}/[\\d]{4}[ ]*" + Regex.Escape("{{;}}") + "[ ]*[\\d]{1,2}/[\\d]{1,2}/[\\d]{4}[ ]*" + Regex.Escape("{{)}}")
		},
		[FormulaName.TongNam] = new FormulaModel
		{
			Title = "Số năm",
			Method = "=sonam(",
			Template = "=sonam(NgayThang2;NgayThang1)",
			MaskRegex = Regex.Escape("{{=}}sonam{{(}}") + "((?!\\{\\{\\)\\}\\}).)*" + Regex.Escape("{{)}}"),
			ValidRegex = Regex.Escape("{{=}}sonam{{(}}") + "[ ]*[\\d]{1,2}/[\\d]{1,2}/[\\d]{4}[ ]*" + Regex.Escape("{{;}}") + "[ ]*[\\d]{1,2}/[\\d]{1,2}/[\\d]{4}[ ]*" + Regex.Escape("{{)}}")
		},
		[FormulaName.TongThoiGian] = new FormulaModel
		{
			Method = "=thoigian(",
			Template = "=thoigian(NgayThang;NgayThang)",
			MaskRegex = Regex.Escape("{{=}}thoigian{{(}}") + "((?!\\{\\{\\)\\}\\}).)*" + Regex.Escape("{{)}}"),
			ValidRegex = Regex.Escape("{{=}}thoigian{{(}}") + "[ ]*[\\d]{1,2}/[\\d]{1,2}/[\\d]{4}[ ]*" + Regex.Escape("{{;}}") + "[ ]*[\\d]{1,2}/[\\d]{1,2}/[\\d]{4}[ ]*" + Regex.Escape("{{)}}")
		},
		[FormulaName.LamTronXuong] = new FormulaModel
		{
			Title = "Làm tròn xuống",
			Method = "=lamtronxuong(",
			Template = "=lamtronxuong(GiaTri;GiaTriN)",
			MaskRegex = Regex.Escape("{{=}}lamtronxuong{{(}}") + "((?!\\{\\{\\)\\}\\}).)*" + Regex.Escape("{{)}}"),
			ValidRegex = Regex.Escape("{{=}}lamtronxuong{{(}}") + "[ ]*[\\d\\+\\-\\*/,\\.\\(\\)\\s]+[ ]*" + Regex.Escape("{{;}}") + "[ ]*[\\d\\+\\-\\*/,\\.\\(\\)\\s]+[ ]*" + Regex.Escape("{{)}}")
		},
		[FormulaName.LamTronLen] = new FormulaModel
		{
			Title = "Làm tròn lên",
			Method = "=lamtronlen(",
			Template = "=lamtronlen(GiaTri;GiaTriN)",
			MaskRegex = Regex.Escape("{{=}}lamtronlen{{(}}") + "((?!\\{\\{\\)\\}\\}).)*" + Regex.Escape("{{)}}"),
			ValidRegex = Regex.Escape("{{=}}lamtronlen{{(}}") + "[ ]*[\\d\\+\\-\\*/,\\.\\(\\)\\s]+[ ]*" + Regex.Escape("{{;}}") + "[ ]*[\\d\\+\\-\\*/,\\.\\(\\)\\s]+[ ]*" + Regex.Escape("{{)}}")
		},
		[FormulaName.LamTron] = new FormulaModel
		{
			Title = "Làm tròn",
			Method = "=lamtron(",
			Template = "=lamtron(GiaTri;GiaTriN)",
			MaskRegex = Regex.Escape("{{=}}lamtron{{(}}") + "((?!\\{\\{\\)\\}\\}).)*" + Regex.Escape("{{)}}"),
			ValidRegex = Regex.Escape("{{=}}lamtron{{(}}") + "[ ]*[\\d\\+\\-\\*/,\\.\\(\\)\\s]+[ ]*(?:(\\{\\{;\\}\\})){0,1}[ ]*[\\d\\+\\-\\*/,\\.\\(\\)\\s]*[ ]*" + Regex.Escape("{{)}}")
		},
		[FormulaName.LamTronThapPhan1] = new FormulaModel
		{
			Method = "=lamtron1(",
			MaskRegex = Regex.Escape("{{=}}lamtron1{{(}}") + "((?!\\{\\{\\)\\}\\}).)*" + Regex.Escape("{{)}}"),
			ValidRegex = Regex.Escape("{{=}}lamtron1{{(}}") + "[ ]*[\\d\\+\\-\\*/,\\.\\(\\)\\s]+[ ]*" + Regex.Escape("{{)}}")
		},
		[FormulaName.LamTronThapPhan2] = new FormulaModel
		{
			Method = "=lamtron2(",
			MaskRegex = Regex.Escape("{{=}}lamtron2{{(}}") + "((?!\\{\\{\\)\\}\\}).)*" + Regex.Escape("{{)}}"),
			ValidRegex = Regex.Escape("{{=}}lamtron2{{(}}") + "[ ]*[\\d\\+\\-\\*/,\\.\\(\\)\\s]+[ ]*" + Regex.Escape("{{)}}")
		},
		[FormulaName.LamTronThapPhan3] = new FormulaModel
		{
			Method = "=lamtron3(",
			MaskRegex = Regex.Escape("{{=}}lamtron3{{(}}") + "((?!\\{\\{\\)\\}\\}).)*" + Regex.Escape("{{)}}"),
			ValidRegex = Regex.Escape("{{=}}lamtron3{{(}}") + "[ ]*[\\d\\+\\-\\*/,\\.\\(\\)\\s]+[ ]*" + Regex.Escape("{{)}}")
		},
		[FormulaName.LamTronThapPhan4] = new FormulaModel
		{
			Method = "=lamtron4(",
			MaskRegex = Regex.Escape("{{=}}lamtron4{{(}}") + "((?!\\{\\{\\)\\}\\}).)*" + Regex.Escape("{{)}}"),
			ValidRegex = Regex.Escape("{{=}}lamtron4{{(}}") + "[ ]*[\\d\\+\\-\\*/,\\.\\(\\)\\s]+[ ]*" + Regex.Escape("{{)}}")
		},
		[FormulaName.TronTram] = new FormulaModel
		{
			Method = "=trontram(",
			MaskRegex = Regex.Escape("{{=}}trontram{{(}}") + "((?!\\{\\{\\)\\}\\}).)*" + Regex.Escape("{{)}}"),
			ValidRegex = Regex.Escape("{{=}}trontram{{(}}") + "[ ]*[\\d\\+\\-\\*/,\\.\\(\\)\\s]+[ ]*" + Regex.Escape("{{)}}")
		},
		[FormulaName.TronNghin] = new FormulaModel
		{
			Method = "=tronnghin(",
			MaskRegex = Regex.Escape("{{=}}tronnghin{{(}}") + "((?!\\{\\{\\)\\}\\}).)*" + Regex.Escape("{{)}}"),
			ValidRegex = Regex.Escape("{{=}}tronnghin{{(}}") + "[ ]*[\\d\\+\\-\\*/,\\.\\(\\)\\s]+[ ]*" + Regex.Escape("{{)}}")
		},
		[FormulaName.TronTrieu] = new FormulaModel
		{
			Method = "=trontrieu(",
			MaskRegex = Regex.Escape("{{=}}trontrieu{{(}}") + "((?!\\{\\{\\)\\}\\}).)*" + Regex.Escape("{{)}}"),
			ValidRegex = Regex.Escape("{{=}}trontrieu{{(}}") + "[ ]*[\\d\\+\\-\\*/,\\.\\(\\)\\s]+[ ]*" + Regex.Escape("{{)}}")
		},
		[FormulaName.TinhToanPhucTap] = new FormulaModel
		{
			Method = "=(",
			MaskRegex = Regex.Escape("{{=}}{{(}}") + "((?!\\{\\{\\)\\}\\}).)*" + Regex.Escape("{{)}}"),
			ValidRegex = Regex.Escape("{{=}}{{(}}") + "[ ]*[\\d\\+\\-\\*/,\\.\\(\\)\\s]+[ ]*" + Regex.Escape("{{)}}")
		},
		[FormulaName.TinhToanDonGian] = new FormulaModel
		{
			Method = "=",
			MaskRegex = Regex.Escape("{{=}}") + "((?!\\{\\{\\)\\}\\}).)*",
			ValidRegex = Regex.Escape("{{=}}") + "[ ]*[\\d\\+\\-\\*/,\\.\\(\\)\\s]+[ ]*",
			IsExtension = true
		},
		[FormulaName.XuLyChuoi] = new FormulaModel
		{
			Method = "=(",
			MaskRegex = Regex.Escape("{{=}}{{(}}") + ".*" + Regex.Escape("{{)}}"),
			ValidRegex = Regex.Escape("{{=}}{{(}}") + ".*" + Regex.Escape("{{)}}"),
			IsExtension = true
		},
		[FormulaName.IfExcel] = new FormulaModel
		{
			Title = "iif (Excel)",
			Method = "=iif(",
			Template = "=iif(DieuKien;GiaTriNeuDieuKienDung;GiaTriNeuDieuKienSai)",
			MaskRegex = Regex.Escape("{{=}}iif{{(}}") + "((?!\\{\\{\\)\\}\\}).)*" + Regex.Escape("{{)}}"),
			ValidRegex = Regex.Escape("{{=}}iif{{(}}") + "((?!\\{\\{\\)\\}\\}).)*\\{\\{(>=|<=|!=|==|<>|>|<|=)\\}\\}{1}((?!\\{\\{\\)\\}\\}).)*(?:(\\{\\{;\\}\\}))((?!\\{\\{\\)\\}\\}).)*(?:(\\{\\{;\\}\\}))((?!\\{\\{\\)\\}\\}).)*" + Regex.Escape("{{)}}")
		},
		[FormulaName.IFElse] = new FormulaModel
		{
			Title = "if else",
			Method = "=if(",
			Template = "=if(DieuKien) {GiaTriNeuDieuKienDung} elseif(DieuKien) {GiaTriNeuDieuKienDung} else{GiaTriNeuDieuKienSai}",
			MaskRegex = Regex.Escape("{{=}}if{{(}}") + "((?!\\{\\{\\)\\}\\}).)*" + Regex.Escape("{{)}}") + "[ ]*" + Regex.Escape("{{{}}") + "((?!\\{\\{\\}\\}\\}).)*" + Regex.Escape("{{}}}") + "[ ]*(?:(elseif" + Regex.Escape("{{(}}") + "((?!\\{\\{\\)\\}\\}).)*" + Regex.Escape("{{)}}") + "[ ]*" + Regex.Escape("{{{}}") + "((?!\\{\\{\\}\\}\\}).)*" + Regex.Escape("{{}}}") + "[ ]*))*(?:(else[ ]*" + Regex.Escape("{{{}}") + "((?!\\{\\{\\}\\}\\}).)*" + Regex.Escape("{{}}}") + "[ ]*)){0,1}",
			ValidRegex = Regex.Escape("{{=}}if{{(}}") + "((?!\\{\\{\\)\\}\\}).)*\\{\\{(>=|<=|!=|==|<>|>|<|=)\\}\\}((?!\\{\\{\\)\\}\\}).)*" + Regex.Escape("{{)}}") + "[ ]*" + Regex.Escape("{{{}}") + "((?!\\{\\{\\}\\}\\}).)*" + Regex.Escape("{{}}}") + "[ ]*(?:(elseif" + Regex.Escape("{{(}}") + "((?!\\{\\{\\)\\}\\}).)*\\{\\{(>=|<=|!=|==|<>|>|<|=)\\}\\}((?!\\{\\{\\)\\}\\}).)*" + Regex.Escape("{{)}}") + "[ ]*" + Regex.Escape("{{{}}") + "((?!\\{\\{\\}\\}\\}).)*" + Regex.Escape("{{}}}") + "[ ]*))*(?:(else[ ]*" + Regex.Escape("{{{}}") + "((?!\\{\\{\\}\\}\\}).)*" + Regex.Escape("{{}}}") + "[ ]*)){0,1}"
		}
	};

	private static Dictionary<ExtFormulaName, FormulaModel> _extFormulas = new Dictionary<ExtFormulaName, FormulaModel>
	{
		[ExtFormulaName.DanhSach] = new FormulaModel
		{
			Title = "Danh sách",
			Method = "=ds(",
			Template = "=ds(MaDanhSach;ViTriTab;TenThuocTinh)",
			MaskRegex = Regex.Escape("{{=}}ds{{(}}") + "((?!\\{\\{\\)\\}\\}).)*" + Regex.Escape("{{)}}"),
			ValidRegex = Regex.Escape("{{=}}ds{{(}}") + "([ ]*\\[[^\\[\\]]+\\][ ]*)(?:(\\{\\{;\\}\\}))[ ]*\\d+[ ]*(?:(\\{\\{;\\}\\}))([ ]*\\[[^\\[\\]]+\\][ ]*)" + Regex.Escape("{{)}}")
		},
		[ExtFormulaName.HoSo] = new FormulaModel
		{
			Title = "Hồ sơ",
			Method = "=hs(",
			Template = "=hs(TenThuocTinh)",
			MaskRegex = Regex.Escape("{{=}}hs{{(}}") + "((?!\\{\\{\\)\\}\\}).)*" + Regex.Escape("{{)}}"),
			ValidRegex = Regex.Escape("{{=}}hs{{(}}") + "([ ]*\\[[^\\[\\]]+\\][ ]*)" + Regex.Escape("{{)}}")
		},
		[ExtFormulaName.DanhSachTongCong] = new FormulaModel
		{
			Title = "D.S tổng",
			Method = "=dstc(",
			Template = "=dstc(TenThuocTinhTong1;TenThuocTinhTong2)",
			MaskRegex = Regex.Escape("{{=}}dstc{{(}}") + "((?!\\{\\{\\)\\}\\}).)*" + Regex.Escape("{{)}}"),
			ValidRegex = Regex.Escape("{{=}}dstc{{(}}") + "([ ]*\\[[^\\[\\]]+\\][ ]*)(" + Regex.Escape("{{;}}") + "([ ]*\\[[^\\[\\]]+\\][ ]*))*" + Regex.Escape("{{)}}")
		},
		[ExtFormulaName.DanhSachNoi] = new FormulaModel
		{
			Title = "D.S nối",
			Method = "=dsnoi(",
			Template = "=dsnoi(TenThuocTinh;\" KyTuNoi \")",
			MaskRegex = Regex.Escape("{{=}}dsnoi{{(}}") + "((?!\\{\\{\\)\\}\\}).)*" + Regex.Escape("{{)}}"),
			ValidRegex = Regex.Escape("{{=}}dsnoi{{(}}") + "([ ]*\\[[^\\[\\]]+\\][ ]*)" + Regex.Escape("{{;}}") + "((?!\\{\\{\\)\\}\\}).)*" + Regex.Escape("{{)}}")
		}
	};

	private static List<FormulaName> ignoreRoundValueList = new List<FormulaName>
	{
		FormulaName.LamTron,
		FormulaName.LamTronLen,
		FormulaName.LamTronXuong,
		FormulaName.LamTronThapPhan1,
		FormulaName.LamTronThapPhan3,
		FormulaName.LamTronThapPhan3,
		FormulaName.LamTronThapPhan4,
		FormulaName.TronTram,
		FormulaName.TronNghin,
		FormulaName.TronTrieu
	};

	public static FormulaModel Get(FormulaName formulaName)
	{
		return _formulas[formulaName].Clone();
	}

	public static FormulaModel Get(ExtFormulaName formulaName)
	{
		return _extFormulas[formulaName].Clone();
	}

	public static List<FormulaModel> GetAvailableFormulas()
	{
		List<FormulaModel> list = new List<FormulaModel>();
		foreach (KeyValuePair<FormulaName, FormulaModel> formula in _formulas)
		{
			if (formula.Value.Title.IsNotNullAndWhiteSpace())
			{
				list.Add(formula.Value.Clone());
			}
		}
		foreach (KeyValuePair<ExtFormulaName, FormulaModel> extFormula in _extFormulas)
		{
			if (extFormula.Value.Title.IsNotNullAndWhiteSpace())
			{
				list.Add(extFormula.Value.Clone());
			}
		}
		return list;
	}

	public static bool IsContainNormalFormula(string match)
	{
		if (string.IsNullOrWhiteSpace(match) || !match.Contains("="))
		{
			return false;
		}
		match = UpdateOldFormula(match).Item1;
		foreach (FormulaName key in _formulas.Keys)
		{
			if (!_formulas[key].IsExtension && match.Contains(_formulas[key].Method))
			{
				return true;
			}
		}
		return Regex.IsMatch(match, "=(\\[|\\d|\\-)");
	}

	public static bool IsContainExtFormula(string match)
	{
		if (string.IsNullOrWhiteSpace(match) || !match.Contains("="))
		{
			return false;
		}
		foreach (ExtFormulaName key in _extFormulas.Keys)
		{
			if (!_extFormulas[key].IsExtension && match.Contains(_extFormulas[key].Method))
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsContainAllFormula(string match)
	{
		if (string.IsNullOrWhiteSpace(match) || !match.Contains("="))
		{
			return false;
		}
		match = UpdateOldFormula(match).Item1;
		foreach (FormulaName key in _formulas.Keys)
		{
			if (!_formulas[key].IsExtension && match.Contains(_formulas[key].Method))
			{
				return true;
			}
		}
		foreach (ExtFormulaName key2 in _extFormulas.Keys)
		{
			if (!_extFormulas[key2].IsExtension && match.Contains(_extFormulas[key2].Method))
			{
				return true;
			}
		}
		return Regex.IsMatch(match, "=(\\[|\\d|\\-)");
	}

	public static Tuple<string, string[]> MatchSplit(string input, string pattern)
	{
		List<Match> list = Regex.Matches(input, pattern).Cast<Match>().ToList();
		if (list != null && list.Count > 0)
		{
			List<string> list2 = new List<string>();
			int num = 0;
			string value = list[0].Value;
			foreach (Match item in list)
			{
				list2.Add(input.Substring(num, item.Index - num));
				num = item.Index + item.Length;
			}
			list2.Add(input.Substring(num, input.Length - num));
			return new Tuple<string, string[]>(value, list2.ToArray());
		}
		return new Tuple<string, string[]>(string.Empty, new string[1] { input });
	}

	public static string MaskFormula(string match)
	{
		if (string.IsNullOrWhiteSpace(match) || match.Contains("{{=}}") || match.Contains("{{(}}") || match.Contains("{{;}}") || match.Contains("{{)}}") || match.Contains("{{{}}") || match.Contains("{{}}}"))
		{
			return match;
		}
		if (Regex.IsMatch(match, "\\{\\{(>=|<=|!=|==|<>|>|<|=)\\}\\}", RegexOptions.Singleline))
		{
			return match;
		}
		match = MaskDeepChars(match, "\\[.*?\\]", isMaskAll: true);
		match = MaskDeepChars(match, "\".*?\"", isMaskAll: false);
		match = Regex.Replace(match, "[\\{\\}]{1}", (Match m) => "{{" + m.Value + "}}");
		match = Regex.Replace(match, "(>=|<=|!=|<>|==|>|<|=)", (Match m) => "{{" + m.Value + "}}");
		match = match.Replace("(", "{{(}}");
		match = match.Replace(";", "{{;}}");
		match = match.Replace(")", "{{)}}");
		return match;
	}

	public static string MaskDeepChars(string match, string pattern, bool isMaskAll)
	{
		if (string.IsNullOrWhiteSpace(pattern))
		{
			if (isMaskAll)
			{
				foreach (KeyValuePair<char, char> item in deepCharsAll)
				{
					match = match.Replace(item.Key, item.Value);
				}
			}
			else
			{
				foreach (KeyValuePair<char, char> item2 in deepChars1)
				{
					match = match.Replace(item2.Key, item2.Value);
				}
			}
			return match;
		}
		if (Regex.IsMatch(match, pattern, RegexOptions.Singleline))
		{
			match = Regex.Replace(match, pattern, delegate(Match m)
			{
				string text = m.Value;
				if (isMaskAll)
				{
					foreach (KeyValuePair<char, char> item3 in deepCharsAll)
					{
						text = text.Replace(item3.Key, item3.Value);
					}
				}
				else
				{
					foreach (KeyValuePair<char, char> item4 in deepChars1)
					{
						text = text.Replace(item4.Key, item4.Value);
					}
				}
				return text;
			});
		}
		return match;
	}

	public static string MaskExtFormula(string match)
	{
		if (string.IsNullOrWhiteSpace(match) || match.Contains("{{[}}") || match.Contains("{{]}}"))
		{
			return match;
		}
		foreach (KeyValuePair<ExtFormulaName, FormulaModel> extFormula in _extFormulas)
		{
			match = Regex.Replace(match, extFormula.Value.MaskRegex, (Match m) => m.Value.Replace("[", "{{[}}").Replace("]", "{{]}}"));
		}
		return match;
	}

	public static string UnMaskFormula(string match)
	{
		if (string.IsNullOrWhiteSpace(match))
		{
			return match;
		}
		match = Regex.Replace(match, "\\{\\{(>=|<=|!=|==|<>|>|<|=)\\}\\}", (Match m) => m.Value.TrimStart("{{".ToArray()).TrimEnd("}}".ToArray()));
		match = match.Replace("{{(}}", "(");
		match = match.Replace("{{;}}", ";");
		match = match.Replace("{{)}}", ")");
		match = match.Replace("{{{}}", "{");
		match = match.Replace("{{}}}", "}");
		match = match.Replace("{{'}}", string.Empty);
		match = UnMaskDeepChars(match);
		return match;
	}

	public static string UnMaskDeepChars(string match)
	{
		if (string.IsNullOrWhiteSpace(match))
		{
			return match;
		}
		if (deepCharsAll.Any((KeyValuePair<char, char> q) => match.Contains(q.Value)))
		{
			foreach (KeyValuePair<char, char> item in deepCharsAll)
			{
				match = match.Replace(item.Value, item.Key);
			}
		}
		return match;
	}

	public static string UnMaskExtFormula(string match)
	{
		if (string.IsNullOrWhiteSpace(match))
		{
			return match;
		}
		match = match.Replace("{{[}}", "[");
		match = match.Replace("{{]}}", "]");
		return match;
	}

	public static Tuple<string, bool> UpdateOldFormula(string match)
	{
		bool flag = false;
		if (string.IsNullOrWhiteSpace(match) || !match.Contains("="))
		{
			return new Tuple<string, bool>(match, flag);
		}
		string pattern = Regex.Escape("=docso") + "([ ]*\\[[^\\[\\]]+\\][ ]*)[&]{0,1}";
		if (Regex.IsMatch(match, pattern))
		{
			flag = true;
			match = Regex.Replace(match, pattern, delegate(Match m)
			{
				string value = Regex.Match(m.Value, "([ ]*\\[[^\\[\\]]+\\][ ]*)").Value;
				return "=docso(" + value + ")";
			});
		}
		string pattern2 = Regex.Escape("=inhoa") + "([ ]*\\[[^\\[\\]]+\\][ ]*)";
		if (Regex.IsMatch(match, pattern2))
		{
			flag = true;
			match = Regex.Replace(match, pattern2, delegate(Match m)
			{
				string value2 = Regex.Match(m.Value, "([ ]*\\[[^\\[\\]]+\\][ ]*)").Value;
				return "=inhoa(" + value2 + ")";
			});
		}
		string pattern3 = Regex.Escape("=") + "cong(ngay|thang|nam)" + Regex.Escape("(") + ".*?,.*?" + Regex.Escape(")");
		if (Regex.IsMatch(match, pattern3))
		{
			flag = true;
			match = Regex.Replace(match, pattern3, (Match m) => (!m.Value.Contains(";")) ? m.Value.Replace(",", ";") : m.Value);
		}
		string pattern4 = Regex.Escape("=") + "so(ngay|thang|nam)" + Regex.Escape("(") + ".*?-.*?" + Regex.Escape(")");
		if (Regex.IsMatch(match, pattern4))
		{
			flag = true;
			match = Regex.Replace(match, pattern4, (Match m) => (!m.Value.Contains(";")) ? m.Value.Replace("-", ";") : m.Value);
		}
		string pattern5 = Regex.Escape("=") + "thoigian" + Regex.Escape("(") + ".*?-.*?" + Regex.Escape(")");
		if (Regex.IsMatch(match, pattern5))
		{
			flag = true;
			match = Regex.Replace(match, pattern5, (Match m) => (!m.Value.Contains(";")) ? m.Value.Replace("-", ";") : m.Value);
		}
		string pattern6 = Regex.Escape("=ds(") + "([ ]*\\[[^\\[\\]]+\\][ ]*)\\[\\d+\\]([ ]*\\[[^\\[\\]]+\\][ ]*)" + Regex.Escape(")");
		if (Regex.IsMatch(match, pattern6))
		{
			flag = true;
			match = Regex.Replace(match, "\\[\\d+\\]", delegate(Match m)
			{
				string text = m.Value.TrimStart('[').TrimEnd(']');
				return ";" + text + ";";
			});
		}
		if (!flag)
		{
			foreach (FormulaName key in _formulas.Keys)
			{
				if (!_formulas[key].IsExtension && match.Contains(_formulas[key].Method))
				{
					return new Tuple<string, bool>(match, item2: false);
				}
			}
			foreach (ExtFormulaName key2 in _extFormulas.Keys)
			{
				if (!_extFormulas[key2].IsExtension && match.Contains(_extFormulas[key2].Method))
				{
					return new Tuple<string, bool>(match, item2: false);
				}
			}
		}
		if (!flag)
		{
			string pattern7 = "^[ ]*" + Regex.Escape("=") + ".*?([ ]*\\[[^\\[\\]]+\\][ ]*)";
			if (Regex.IsMatch(match, pattern7) && Regex.IsMatch(match, "([ ]*\\[[^\\[\\]]+\\][ ]*)"))
			{
				flag = true;
				string text2 = Regex.Replace(match, "^[ ]*" + Regex.Escape("="), string.Empty);
				match = "=(" + text2 + ")";
			}
		}
		return new Tuple<string, bool>(match, flag);
	}

	public static List<string> GetProperties(string match)
	{
		if (string.IsNullOrWhiteSpace(match))
		{
			return new List<string>();
		}
		return (from q in (from Match q in Regex.Matches(match, "([ ]*\\[[^\\[\\]]+\\][ ]*)")
				select q.Value).Distinct().ToList()
			where !Regex.IsMatch(q, "(\\[\\}\\}.*?\\{\\{\\])")
			select q.Trim()).ToList();
	}

	private static bool IsContainFormula(FormulaName formulaName, string match)
	{
		if (string.IsNullOrWhiteSpace(match))
		{
			return false;
		}
		string text = MaskFormula(_formulas[formulaName].Method);
		return match.Contains(text ?? "");
	}

	private static bool IsContainFormula(ExtFormulaName formulaName, string match)
	{
		if (string.IsNullOrWhiteSpace(match))
		{
			return false;
		}
		string text = MaskFormula(_extFormulas[formulaName].Method);
		return match.Contains(text ?? "");
	}

	private static bool IsMasked(FormulaName formulaName, string match)
	{
		if (string.IsNullOrWhiteSpace(match))
		{
			return false;
		}
		FormulaModel formulaModel = _formulas[formulaName];
		return Regex.IsMatch(match, formulaModel.MaskRegex, RegexOptions.Singleline);
	}

	private static bool IsMasked(ExtFormulaName formulaName, string match)
	{
		if (string.IsNullOrWhiteSpace(match))
		{
			return false;
		}
		FormulaModel formulaModel = _extFormulas[formulaName];
		return Regex.IsMatch(match, formulaModel.MaskRegex, RegexOptions.Singleline);
	}

	private static List<string> GetMaskedList(FormulaName formulaName, string match)
	{
		FormulaModel formulaModel = _formulas[formulaName];
		return (from Match q in Regex.Matches(match, formulaModel.MaskRegex, RegexOptions.Singleline)
			select q.Value).Distinct().ToList();
	}

	private static List<string> GetMaskedList(ExtFormulaName formulaName, string match)
	{
		FormulaModel formulaModel = _extFormulas[formulaName];
		return (from Match q in Regex.Matches(match, formulaModel.MaskRegex, RegexOptions.Singleline)
			select q.Value).Distinct().ToList();
	}

	private static bool IsValid(FormulaName formulaName, string match)
	{
		if (string.IsNullOrWhiteSpace(match))
		{
			return false;
		}
		FormulaModel formulaModel = _formulas[formulaName];
		return Regex.IsMatch(match, formulaModel.ValidRegex, RegexOptions.Singleline);
	}

	private static bool IsValid(ExtFormulaName formulaName, string match)
	{
		if (string.IsNullOrWhiteSpace(match))
		{
			return false;
		}
		FormulaModel formulaModel = _extFormulas[formulaName];
		return Regex.IsMatch(match, formulaModel.ValidRegex, RegexOptions.Singleline);
	}

	private static string GetValid(FormulaName formulaName, string match)
	{
		FormulaModel formulaModel = _formulas[formulaName];
		return Regex.Match(match, formulaModel.ValidRegex, RegexOptions.Singleline).Value;
	}

	private static string GetValid(ExtFormulaName formulaName, string match)
	{
		FormulaModel formulaModel = _extFormulas[formulaName];
		return Regex.Match(match, formulaModel.ValidRegex, RegexOptions.Singleline).Value;
	}

	private static string GetInnerValue(FormulaName formulaName, string validString)
	{
		string str = MaskFormula(_formulas[formulaName].Method);
		string text = Regex.Replace(validString, "^" + Regex.Escape(str), string.Empty, RegexOptions.Singleline);
		switch (formulaName)
		{
		case FormulaName.DocSo:
			text = Regex.Replace(text, Regex.Escape("{{)}}") + "[&]{0,1}$", string.Empty, RegexOptions.Singleline);
			break;
		default:
			text = Regex.Replace(text, Regex.Escape("{{)}}") + "$", string.Empty, RegexOptions.Singleline);
			break;
		case FormulaName.TinhToanDonGian:
			break;
		}
		return text;
	}

	private static string GetInnerValue(ExtFormulaName formulaName, string validString)
	{
		string str = MaskFormula(_extFormulas[formulaName].Method);
		return Regex.Replace(Regex.Replace(validString, "^" + Regex.Escape(str), string.Empty, RegexOptions.Singleline), Regex.Escape("{{)}}") + "$", string.Empty, RegexOptions.Singleline);
	}

	private static string MakeError(FormulaName formulaName, string match)
	{
		string oldValue = MaskFormula(_formulas[formulaName].Method);
		return match.Replace(oldValue, "#ERROR?{{(}}");
	}

	private static string MakeError(ExtFormulaName formulaName, string match)
	{
		string oldValue = MaskFormula(_extFormulas[formulaName].Method);
		return match.Replace(oldValue, "#ERROR?{{(}}");
	}

	private static bool? checkCondition(string condition)
	{
		condition = condition.Trim();
		Tuple<string, string[]> tuple = MatchSplit(condition.Trim(), "\\{\\{(>=|<=|!=|==|<>|>|<|=)\\}\\}");
		if (tuple.Item2.Length == 2)
		{
			string text = UnMaskFormula(tuple.Item1);
			string text2 = tuple.Item2[0].Trim().Replace("空", "");
			string text3 = tuple.Item2[1].Trim().Replace("空", "");
			if (text3.StartsWith("\"") && text3.EndsWith("\""))
			{
				text3 = Regex.Replace(text3, "^\"", "", RegexOptions.Singleline);
				text3 = Regex.Replace(text3, "\"$", "", RegexOptions.Singleline);
			}
			if (text2.StartsWith("\"") && text2.EndsWith("\""))
			{
				text2 = Regex.Replace(text2, "^\"", "", RegexOptions.Singleline);
				text2 = Regex.Replace(text2, "\"$", "", RegexOptions.Singleline);
			}
			string match;
			string match2;
			if (DateHelper.IsDate(text2) && DateHelper.IsDate(text3))
			{
				DateTime value = DateHelper.ParseToDate(text2).Value;
				DateTime value2 = DateHelper.ParseToDate(text3).Value;
				match = value.ToString("yyyyMMdd");
				match2 = value2.ToString("yyyyMMdd");
			}
			else if (Regex.IsMatch(text2, "^[ ]*[\\d\\+\\-\\*/,\\.\\(\\)\\s]+[ ]*$") && Regex.IsMatch(text3, "^[ ]*[\\d\\+\\-\\*/,\\.\\(\\)\\s]+[ ]*$"))
			{
				Tuple<decimal?, bool> tuple2 = NumberHelper.ParseDecimal(text2);
				Tuple<decimal?, bool> tuple3 = NumberHelper.ParseDecimal(text3);
				if (tuple2.HasValue() && tuple3.HasValue())
				{
					bool? flag = NumberHelper.Compare(tuple2.Item1.Value, tuple3.Item1.Value, text);
					if (flag.HasValue)
					{
						return flag.Value;
					}
					match = text2;
					match2 = text3;
				}
				else
				{
					match = text2;
					match2 = text3;
				}
			}
			else
			{
				match = text2;
				match2 = text3;
			}
			match = MaskDeepChars(match, null, isMaskAll: false);
			match2 = MaskDeepChars(match2, null, isMaskAll: false);
			List<string> list = new List<string> { match, match2 };
			list.Sort();
			bool flag2 = match == match2;
			bool flag3 = match == list[1];
			return text switch
			{
				">=" => flag2 || flag3, 
				"<=" => flag2 || !flag3, 
				"!=" => !flag2, 
				"<>" => !flag2, 
				"==" => flag2, 
				">" => !flag2 && flag3, 
				"<" => !flag2 && !flag3, 
				"=" => flag2, 
				_ => null, 
			};
		}
		return null;
	}

	private static string getMaybeCaculateString(string text, DataType typeMatch)
	{
		try
		{
			List<int> list = (from Match q in Regex.Matches(text, Regex.Escape("{{(}}"))
				select q.Index into q
				orderby q
				select q).ToList();
			List<int> list2 = (from Match q in Regex.Matches(text, Regex.Escape("{{)}}"))
				select q.Index into q
				orderby q
				select q).ToList();
			int num = list.Count - 1;
			while (num >= 0)
			{
				bool flag = false;
				if (list.Count <= 0 || list.Count <= 0)
				{
					continue;
				}
				bool flag2 = false;
				string text2 = string.Empty;
				int num2 = -1;
				while (num >= 0)
				{
					for (int i = 0; i < list2.Count; i++)
					{
						if (list[num] >= list2[i])
						{
							continue;
						}
						string expression = text.Substring(list[num] + "{{(}}".Length, list2[i] - list[num] - "{{(}}".Length);
						if (NumberHelper.IsCalculate(expression))
						{
							Tuple<decimal?, bool> tuple = NumberHelper.ParseDecimal(expression);
							if (tuple.HasValue())
							{
								string text3 = text.Substring(0, list[num]);
								string text4 = text.Substring(list2[i] + "{{(}}".Length);
								text2 = ((typeMatch != DataType.Number) ? (text3 + NumberHelper.ToString(tuple.Item1.Value) + text4) : (text3 + ConvertHelper.GroupDecimal(tuple.Item1.Value, isSmallestOrMaxDefault: false) + text4));
								num2 = list2[i];
								list.RemoveAt(num);
								list2.RemoveAt(i);
								flag2 = true;
								break;
							}
						}
					}
					if (flag2)
					{
						break;
					}
					num--;
				}
				if (flag2)
				{
					num--;
					for (int j = 0; j < list2.Count; j++)
					{
						if (num2 < list2[j] && !string.IsNullOrEmpty(text.Substring(list[num] + "{{(}}".Length, list2[j] - list[num] - "{{(}}".Length)))
						{
							text = text2;
							flag = true;
							break;
						}
					}
				}
				if (flag)
				{
					list = (from Match q in Regex.Matches(text, Regex.Escape("{{(}}"))
						select q.Index into q
						orderby q
						select q).ToList();
					list2 = (from Match q in Regex.Matches(text, Regex.Escape("{{)}}"))
						select q.Index into q
						orderby q
						select q).ToList();
					num = list.Count - 1;
				}
			}
			return text;
		}
		catch (Exception ex)
		{
			ApcLog.Logger.Error(ex);
			return text;
		}
	}

	private static Tuple<string, bool> excute(FormulaName formulaName, Tuple<string, bool> tMatch, Func<string, string> process)
	{
		string text = tMatch.Item1;
		bool item = tMatch.Item2;
		if (IsContainFormula(formulaName, tMatch.Item1))
		{
			if (formulaName != FormulaName.IfExcel && formulaName != FormulaName.IFElse)
			{
				string item2 = tMatch.Item1;
				if (item2 != null && item2.Contains("空"))
				{
					return tMatch;
				}
			}
			if (IsMasked(formulaName, tMatch.Item1))
			{
				foreach (string masked in GetMaskedList(formulaName, tMatch.Item1))
				{
					if (IsValid(formulaName, masked))
					{
						string valid = GetValid(formulaName, masked);
						string innerValue = GetInnerValue(formulaName, valid);
						string text2 = process(innerValue);
						text = text.Replace(valid, text2);
						if (text2 != valid)
						{
							item = true;
						}
					}
					else if (formulaName != FormulaName.TinhToanDonGian && formulaName != FormulaName.TinhToanPhucTap)
					{
						text = text.Replace(masked, "#ERROR?");
						item = true;
					}
				}
			}
			else if (formulaName != FormulaName.TinhToanDonGian && formulaName != FormulaName.TinhToanPhucTap)
			{
				text = MakeError(formulaName, text);
				item = true;
			}
		}
		return new Tuple<string, bool>(text, item);
	}

	private static Tuple<string, bool> excute(ExtFormulaName formulaName, Tuple<string, bool> tMatch, DataType typeMatch, Func<string, DataType, string> process)
	{
		string text = tMatch.Item1;
		bool item = tMatch.Item2;
		if (IsContainFormula(formulaName, tMatch.Item1))
		{
			if (IsMasked(formulaName, tMatch.Item1))
			{
				foreach (string masked in GetMaskedList(formulaName, tMatch.Item1))
				{
					if (IsValid(formulaName, masked))
					{
						string valid = GetValid(formulaName, masked);
						string innerValue = GetInnerValue(formulaName, valid);
						if (process != null)
						{
							string newValue = process(innerValue, typeMatch);
							text = text.Replace(valid, newValue);
							item = true;
						}
						else
						{
							text = text.Replace(masked, "#UNKNOW?");
							item = true;
						}
					}
					else
					{
						text = text.Replace(masked, "#ERROR?");
						item = true;
					}
				}
			}
			else
			{
				text = MakeError(formulaName, text);
				item = true;
			}
		}
		return new Tuple<string, bool>(text, item);
	}

	public static Tuple<string, bool> ExcuteExtFormula(Tuple<string, bool> tMatch, DataType typeMatch, Dictionary<ExtFormulaName, Func<string, DataType, string>> processDic)
	{
		foreach (KeyValuePair<ExtFormulaName, Func<string, DataType, string>> item in processDic)
		{
			tMatch = excute(item.Key, tMatch, typeMatch, item.Value);
		}
		if (tMatch.Item1.Contains("空"))
		{
			tMatch = new Tuple<string, bool>(string.Empty, tMatch.Item2);
		}
		return tMatch;
	}

	public static Tuple<string, bool, List<FormulaName>> ExcuteFormula(Tuple<string, bool> tMatch, DataType typeMatch)
	{
		List<FormulaName> matchedFormulas = new List<FormulaName>();
		if ((typeMatch == DataType.Number || typeMatch == DataType.Default) && !string.IsNullOrEmpty(tMatch.Item1))
		{
			string pattern = Regex.Escape("{{(}}") + "[\\d\\+\\-\\*/,\\.\\s]+" + Regex.Escape("{{)}}");
			if (Regex.IsMatch(tMatch.Item1, pattern))
			{
				tMatch = new Tuple<string, bool>(getMaybeCaculateString(tMatch.Item1, typeMatch), item2: false);
			}
		}
		tMatch = excute(FormulaName.DocSo, tMatch, delegate(string valueStr)
		{
			Tuple<decimal?, bool> tuple = NumberHelper.ParseDecimal(valueStr);
			if (tuple.HasValue())
			{
				if (tuple.Item2)
				{
					string result = NumberHelper.ReadNumber(tuple.Item1.Value, null);
					matchedFormulas.Add(FormulaName.DocSo);
					return result;
				}
				return NumberHelper.ReadNumber(valueStr);
			}
			return "#ERROR?";
		});
		tMatch = excute(FormulaName.DocNgayThangNam, tMatch, delegate(string valueStr)
		{
			if (DateHelper.IsDate(valueStr))
			{
				DateTime? dateTime = DateHelper.ParseToDate(valueStr);
				if (dateTime.HasValue)
				{
					return ("ngày " + NumberHelper.ReadNumber(dateTime.Value.Day, null) + " tháng " + NumberHelper.ReadNumber(dateTime.Value.Month, null) + " năm " + NumberHelper.ReadNumber(dateTime.Value.Year, null)).ToLower();
				}
				return "#ERROR?";
			}
			if (DateHelper.IsMissingDate(valueStr))
			{
				string[] array = valueStr.Trim().Split('/');
				if (array.Length == 3)
				{
					string empty = string.Empty;
					empty = ((!Regex.IsMatch(array[2], "^\\d+$")) ? ("ngày " + array[0] + " tháng " + array[1] + " năm " + array[2]) : ((!Regex.IsMatch(array[1], "^\\d+$")) ? ("ngày " + array[0] + " tháng " + array[1] + " năm " + NumberHelper.ReadNumber(array[2])) : ("ngày " + array[0] + " tháng " + NumberHelper.ReadNumber(array[1]) + " năm " + NumberHelper.ReadNumber(array[2]))));
					return empty.ToLower();
				}
				return "#ERROR?";
			}
			return "#ERROR?";
		});
		tMatch = excute(FormulaName.InHoa26, tMatch, delegate(string valueStr)
		{
			valueStr = StringHelper.MakeAlias(valueStr, removeSpecialChar: false, KeepUpper: false, KeepSpace: true);
			matchedFormulas.Add(FormulaName.InHoa26);
			return valueStr.ToUpper();
		});
		tMatch = excute(FormulaName.In26, tMatch, delegate(string valueStr)
		{
			valueStr = StringHelper.MakeAlias(valueStr, removeSpecialChar: false, KeepUpper: false, KeepSpace: true);
			matchedFormulas.Add(FormulaName.In26);
			return valueStr.ToUpper();
		});
		tMatch = excute(FormulaName.InHoa, tMatch, delegate(string valueStr)
		{
			string result2 = valueStr.ToUpper();
			matchedFormulas.Add(FormulaName.InHoa);
			return result2;
		});
		tMatch = excute(FormulaName.NgayHomNay, tMatch, delegate
		{
			string result3 = DateTime.Today.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
			matchedFormulas.Add(FormulaName.NgayHomNay);
			return result3;
		});
		tMatch = excute(FormulaName.LayNgay, tMatch, delegate(string valueStr)
		{
			DateTime? dateTime2 = DateHelper.ParseToDate(valueStr);
			if (dateTime2.HasValue)
			{
				string result4 = dateTime2.Value.Day.ToString("D2");
				matchedFormulas.Add(FormulaName.LayNgay);
				return result4;
			}
			return "#ERROR?";
		});
		tMatch = excute(FormulaName.LayThang, tMatch, delegate(string valueStr)
		{
			DateTime? dateTime3 = DateHelper.ParseToDate(valueStr);
			if (dateTime3.HasValue)
			{
				string result5 = dateTime3.Value.Month.ToString("D2");
				matchedFormulas.Add(FormulaName.LayThang);
				return result5;
			}
			return "#ERROR?";
		});
		tMatch = excute(FormulaName.LayNam, tMatch, delegate(string valueStr)
		{
			DateTime? dateTime4 = DateHelper.ParseToDate(valueStr);
			if (!dateTime4.HasValue)
			{
				return "#ERROR?";
			}
			matchedFormulas.Add(FormulaName.LayNam);
			return (typeMatch == DataType.Number) ? ConvertHelper.GroupDecimal((decimal?)dateTime4.Value.Year, isSmallestOrMaxDefault: false) : NumberHelper.ToString(dateTime4.Value.Year);
		});
		tMatch = excute(FormulaName.CongNgay, tMatch, delegate(string valueStr)
		{
			string[] item = MatchSplit(valueStr, "(?:(\\{\\{;\\}\\}))").Item2;
			if (item.Length == 2)
			{
				DateTime? dateTime5 = DateHelper.ParseToDate(item[0].Trim());
				if (!dateTime5.HasValue)
				{
					return "#ERROR?";
				}
				Tuple<decimal?, bool> tuple2 = NumberHelper.ParseDecimal(item[1].Trim());
				if (tuple2.HasValue())
				{
					string result6 = dateTime5.Value.AddDays((double)tuple2.Item1.GetValueOrDefault()).ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
					matchedFormulas.Add(FormulaName.CongNgay);
					return result6;
				}
				return "#ERROR?";
			}
			return "#ERROR?";
		});
		tMatch = excute(FormulaName.CongThang, tMatch, delegate(string valueStr)
		{
			string[] item2 = MatchSplit(valueStr, "(?:(\\{\\{;\\}\\}))").Item2;
			if (item2.Length == 2)
			{
				DateTime? dateTime6 = DateHelper.ParseToDate(item2[0].Trim());
				if (!dateTime6.HasValue)
				{
					return "#ERROR?";
				}
				Tuple<decimal?, bool> tuple3 = NumberHelper.ParseDecimal(item2[1].Trim());
				if (tuple3.HasValue())
				{
					string result7 = dateTime6.Value.AddMonths((int)tuple3.Item1.GetValueOrDefault()).ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
					matchedFormulas.Add(FormulaName.CongThang);
					return result7;
				}
				return "#ERROR?";
			}
			return "#ERROR?";
		});
		tMatch = excute(FormulaName.CongNam, tMatch, delegate(string valueStr)
		{
			string[] item3 = MatchSplit(valueStr, "(?:(\\{\\{;\\}\\}))").Item2;
			if (item3.Length == 2)
			{
				DateTime? dateTime7 = DateHelper.ParseToDate(item3[0].Trim());
				if (!dateTime7.HasValue)
				{
					return "#ERROR?";
				}
				Tuple<decimal?, bool> tuple4 = NumberHelper.ParseDecimal(item3[1].Trim());
				if (tuple4.HasValue())
				{
					string result8 = dateTime7.Value.AddYears((int)tuple4.Item1.GetValueOrDefault()).ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
					matchedFormulas.Add(FormulaName.CongNam);
					return result8;
				}
				return "#ERROR?";
			}
			return "#ERROR?";
		});
		tMatch = excute(FormulaName.TongNgay, tMatch, delegate(string valueStr)
		{
			string[] item4 = MatchSplit(valueStr, "(?:(\\{\\{;\\}\\}))").Item2;
			if (item4.Length == 2)
			{
				string expression = item4[0].Trim();
				string expression2 = item4[1].Trim();
				DateTime? dateTime8 = DateHelper.ParseToDate(expression);
				DateTime? dateTime9 = DateHelper.ParseToDate(expression2);
				if (!dateTime8.HasValue || !dateTime9.HasValue)
				{
					return "#ERROR?";
				}
				int num = Math.Abs((dateTime8.Value - dateTime9.Value).Days);
				if (typeMatch == DataType.Number)
				{
					string result9 = ConvertHelper.GroupDecimal((decimal?)num, isSmallestOrMaxDefault: false);
					matchedFormulas.Add(FormulaName.TongNgay);
					return result9;
				}
				return NumberHelper.ToString(num);
			}
			return "#ERROR?";
		});
		tMatch = excute(FormulaName.TongThang, tMatch, delegate(string valueStr)
		{
			string[] item5 = MatchSplit(valueStr, "(?:(\\{\\{;\\}\\}))").Item2;
			if (item5.Length == 2)
			{
				string expression3 = item5[0].Trim();
				string expression4 = item5[1].Trim();
				DateTime? dateTime10 = DateHelper.ParseToDate(expression3);
				DateTime? dateTime11 = DateHelper.ParseToDate(expression4);
				if (!dateTime10.HasValue || !dateTime11.HasValue)
				{
					return "#ERROR?";
				}
				if (dateTime10.Value < dateTime11.Value)
				{
					DateTime? dateTime12 = dateTime11;
					dateTime11 = dateTime10;
					dateTime10 = dateTime12;
				}
				int num2 = 0;
				int num3 = 0;
				int num4 = 0;
				num2 = dateTime10.Value.Year - dateTime11.Value.Year;
				num3 = dateTime10.Value.Month - dateTime11.Value.Month;
				if (num3 < 0)
				{
					num2--;
					num3 += 12;
				}
				DateTime dateTime13 = dateTime11.Value.AddYears(num2).AddMonths(num3);
				num4 = (dateTime10.Value - dateTime13).Days;
				if (num4 < 0)
				{
					num3--;
					if (num3 < 0)
					{
						num2--;
						num3 += 12;
					}
					num4 = (dateTime10.Value - dateTime11.Value.AddYears(num2).AddMonths(num3)).Days;
				}
				dateTime13 = dateTime11.Value.AddYears(num2).AddMonths(num3);
				double num5 = DateTime.DaysInMonth(dateTime13.Year, dateTime13.Month);
				double num6 = num2 * 12 + num3;
				num6 += Math.Round((double)num4 / num5, 2, MidpointRounding.AwayFromZero);
				matchedFormulas.Add(FormulaName.TongThang);
				if (typeMatch == DataType.Number)
				{
					return ConvertHelper.GroupDecimal(num6, isSmallestOrMaxDefault: false);
				}
				return NumberHelper.ToString((decimal)num6);
			}
			return "#ERROR?";
		});
		tMatch = excute(FormulaName.TongNam, tMatch, delegate(string valueStr)
		{
			string[] item6 = MatchSplit(valueStr, "(?:(\\{\\{;\\}\\}))").Item2;
			if (item6.Length == 2)
			{
				string expression5 = item6[0].Trim();
				string expression6 = item6[1].Trim();
				DateTime? dateTime14 = DateHelper.ParseToDate(expression5);
				DateTime? dateTime15 = DateHelper.ParseToDate(expression6);
				if (!dateTime14.HasValue || !dateTime15.HasValue)
				{
					return "#ERROR?";
				}
				if (dateTime14.Value < dateTime15.Value)
				{
					DateTime? dateTime16 = dateTime15;
					dateTime15 = dateTime14;
					dateTime14 = dateTime16;
				}
				int num7 = 0;
				double num8 = 0.0;
				double num9 = 0.0;
				num7 = dateTime14.Value.Year - dateTime15.Value.Year;
				num8 = dateTime14.Value.Month - dateTime15.Value.Month;
				if (num8 < 0.0)
				{
					num7--;
					num8 += 12.0;
				}
				num9 = (dateTime14.Value - dateTime15.Value.AddYears(num7).AddMonths((int)num8)).Days;
				if (num9 < 0.0)
				{
					num8 -= 1.0;
					if (num8 < 0.0)
					{
						num7--;
						num8 += 12.0;
					}
					num9 = (dateTime14.Value - dateTime15.Value.AddYears(num7).AddMonths((int)num8)).Days;
				}
				double num10 = (double)num7 + Math.Round(num8 / 12.0, 2) + Math.Round(num9 / 365.0, 2);
				matchedFormulas.Add(FormulaName.TongNam);
				if (typeMatch == DataType.Number)
				{
					return ConvertHelper.GroupDecimal(num10, isSmallestOrMaxDefault: false);
				}
				return NumberHelper.ToString((decimal)num10);
			}
			return "#ERROR?";
		});
		tMatch = excute(FormulaName.TongThoiGian, tMatch, delegate(string valueStr)
		{
			string[] item7 = MatchSplit(valueStr, "(?:(\\{\\{;\\}\\}))").Item2;
			if (item7.Length == 2)
			{
				string expression7 = item7[0].Trim();
				string expression8 = item7[1].Trim();
				DateTime? dateTime17 = DateHelper.ParseToDate(expression7);
				DateTime? dateTime18 = DateHelper.ParseToDate(expression8);
				if (dateTime17.HasValue && dateTime18.HasValue)
				{
					if (dateTime17 < dateTime18)
					{
						DateTime? dateTime19 = dateTime18;
						dateTime18 = dateTime17;
						dateTime17 = dateTime19;
					}
					int num11 = 0;
					int num12 = 0;
					int num13 = 0;
					num11 = dateTime17.Value.Year - dateTime18.Value.Year;
					num12 = dateTime17.Value.Month - dateTime18.Value.Month;
					if (num12 < 0)
					{
						num11--;
						num12 += 12;
					}
					num13 = (dateTime17.Value - dateTime18.Value.AddYears(num11).AddMonths(num12)).Days;
					if (num13 < 0)
					{
						num12--;
						if (num12 < 0)
						{
							num11--;
							num12 += 12;
						}
						num13 = (dateTime17.Value - dateTime18.Value.AddYears(num11).AddMonths(num12)).Days;
					}
					string result10 = string.Concat(string.Concat(string.Empty + ((num11 > 0) ? $"{num11} năm " : ""), (num12 > 0) ? $"{num12} tháng " : ""), $"{num13} ngày");
					matchedFormulas.Add(FormulaName.TongThoiGian);
					return result10;
				}
				return "#ERROR?";
			}
			return "#ERROR?";
		});
		tMatch = excute(FormulaName.LamTronXuong, tMatch, delegate(string valueStr)
		{
			string[] item8 = MatchSplit(valueStr, "(?:(\\{\\{;\\}\\}))").Item2;
			if (item8.Length == 2)
			{
				Tuple<decimal?, bool> tuple5 = NumberHelper.ParseDecimal(item8[0]);
				Tuple<int?, bool> tuple6 = NumberHelper.ParseToInt32(item8[1]);
				if (tuple5.HasValue() && tuple6.HasValue())
				{
					decimal value = NumberHelper.RoundValue(tuple5.Item1.Value, tuple6.Item1.Value, RoundValueType.ToDown);
					matchedFormulas.Add(FormulaName.LamTronXuong);
					if (typeMatch == DataType.Number)
					{
						return ConvertHelper.GroupDecimal(value, isSmallestOrMaxDefault: false);
					}
					return NumberHelper.ToString(value);
				}
				return "#ERROR?";
			}
			return "#ERROR?";
		});
		tMatch = excute(FormulaName.LamTronLen, tMatch, delegate(string valueStr)
		{
			string[] item9 = MatchSplit(valueStr, "(?:(\\{\\{;\\}\\}))").Item2;
			if (item9.Length == 2)
			{
				Tuple<decimal?, bool> tuple7 = NumberHelper.ParseDecimal(item9[0]);
				Tuple<int?, bool> tuple8 = NumberHelper.ParseToInt32(item9[1]);
				if (tuple7.HasValue() && tuple8.HasValue())
				{
					decimal value2 = NumberHelper.RoundValue(tuple7.Item1.Value, tuple8.Item1.Value, RoundValueType.toUp);
					matchedFormulas.Add(FormulaName.LamTronLen);
					if (typeMatch == DataType.Number)
					{
						return ConvertHelper.GroupDecimal(value2, isSmallestOrMaxDefault: false);
					}
					return NumberHelper.ToString(value2);
				}
				return "#ERROR?";
			}
			return "#ERROR?";
		});
		tMatch = excute(FormulaName.LamTron, tMatch, delegate(string valueStr)
		{
			string[] item10 = MatchSplit(valueStr, "(?:(\\{\\{;\\}\\}))").Item2;
			Tuple<decimal?, bool> tuple9 = NumberHelper.ParseDecimal(item10[0].Trim());
			Tuple<int?, bool> tuple10 = null;
			if (item10.Length == 2)
			{
				tuple10 = NumberHelper.ParseToInt32(item10[1].Trim());
			}
			else if (item10.Length == 1)
			{
				tuple10 = new Tuple<int?, bool>(0, item2: false);
			}
			if (tuple9.HasValue() && tuple10.HasValue())
			{
				decimal value3 = NumberHelper.RoundValue(tuple9.Item1.Value, tuple10.Item1.Value, RoundValueType.Default);
				matchedFormulas.Add(FormulaName.LamTron);
				if (typeMatch == DataType.Number)
				{
					return ConvertHelper.GroupDecimal(value3, isSmallestOrMaxDefault: false);
				}
				return NumberHelper.ToString(value3);
			}
			return "#ERROR?";
		});
		tMatch = excute(FormulaName.LamTronThapPhan1, tMatch, delegate(string valueStr)
		{
			Tuple<decimal?, bool> tuple11 = NumberHelper.ParseDecimal(valueStr);
			int roundValue = 1;
			if (tuple11.HasValue())
			{
				decimal value4 = NumberHelper.RoundValue(tuple11.Item1.Value, roundValue, RoundValueType.Default);
				matchedFormulas.Add(FormulaName.LamTronThapPhan1);
				if (typeMatch == DataType.Number)
				{
					return ConvertHelper.GroupDecimal(value4, isSmallestOrMaxDefault: false);
				}
				return NumberHelper.ToString(value4);
			}
			return "#ERROR?";
		});
		tMatch = excute(FormulaName.LamTronThapPhan2, tMatch, delegate(string valueStr)
		{
			Tuple<decimal?, bool> tuple12 = NumberHelper.ParseDecimal(valueStr);
			int roundValue2 = 2;
			if (tuple12.HasValue())
			{
				decimal value5 = NumberHelper.RoundValue(tuple12.Item1.Value, roundValue2, RoundValueType.Default);
				matchedFormulas.Add(FormulaName.LamTronThapPhan2);
				if (typeMatch == DataType.Number)
				{
					return ConvertHelper.GroupDecimal(value5, isSmallestOrMaxDefault: false);
				}
				return NumberHelper.ToString(value5);
			}
			return "#ERROR?";
		});
		tMatch = excute(FormulaName.LamTronThapPhan3, tMatch, delegate(string valueStr)
		{
			Tuple<decimal?, bool> tuple13 = NumberHelper.ParseDecimal(valueStr);
			int roundValue3 = 3;
			if (tuple13.HasValue())
			{
				decimal value6 = NumberHelper.RoundValue(tuple13.Item1.Value, roundValue3, RoundValueType.Default);
				matchedFormulas.Add(FormulaName.LamTronThapPhan3);
				if (typeMatch == DataType.Number)
				{
					return ConvertHelper.GroupDecimal(value6, isSmallestOrMaxDefault: false);
				}
				return NumberHelper.ToString(value6);
			}
			return "#ERROR?";
		});
		tMatch = excute(FormulaName.LamTronThapPhan4, tMatch, delegate(string valueStr)
		{
			Tuple<decimal?, bool> tuple14 = NumberHelper.ParseDecimal(valueStr);
			int roundValue4 = 4;
			if (tuple14.HasValue())
			{
				decimal value7 = NumberHelper.RoundValue(tuple14.Item1.Value, roundValue4, RoundValueType.Default);
				matchedFormulas.Add(FormulaName.LamTronThapPhan4);
				if (typeMatch == DataType.Number)
				{
					return ConvertHelper.GroupDecimal(value7, isSmallestOrMaxDefault: false);
				}
				return NumberHelper.ToString(value7);
			}
			return "#ERROR?";
		});
		tMatch = excute(FormulaName.TronTram, tMatch, delegate(string valueStr)
		{
			Tuple<decimal?, bool> tuple15 = NumberHelper.ParseDecimal(valueStr);
			int roundValue5 = -2;
			if (tuple15.HasValue())
			{
				decimal value8 = NumberHelper.RoundValue(tuple15.Item1.Value, roundValue5, RoundValueType.Default);
				matchedFormulas.Add(FormulaName.TronTram);
				if (typeMatch == DataType.Number)
				{
					return ConvertHelper.GroupDecimal(value8, isSmallestOrMaxDefault: false);
				}
				return NumberHelper.ToString(value8);
			}
			return "#ERROR?";
		});
		tMatch = excute(FormulaName.TronNghin, tMatch, delegate(string valueStr)
		{
			Tuple<decimal?, bool> tuple16 = NumberHelper.ParseDecimal(valueStr);
			int roundValue6 = -3;
			if (tuple16.HasValue())
			{
				decimal value9 = NumberHelper.RoundValue(tuple16.Item1.Value, roundValue6, RoundValueType.Default);
				matchedFormulas.Add(FormulaName.TronNghin);
				if (typeMatch == DataType.Number)
				{
					return ConvertHelper.GroupDecimal(value9, isSmallestOrMaxDefault: false);
				}
				return NumberHelper.ToString(value9);
			}
			return "#ERROR?";
		});
		tMatch = excute(FormulaName.TronTrieu, tMatch, delegate(string valueStr)
		{
			Tuple<decimal?, bool> tuple17 = NumberHelper.ParseDecimal(valueStr);
			int roundValue7 = -6;
			if (tuple17.HasValue())
			{
				decimal value10 = NumberHelper.RoundValue(tuple17.Item1.Value, roundValue7, RoundValueType.Default);
				matchedFormulas.Add(FormulaName.TronTrieu);
				if (typeMatch == DataType.Number)
				{
					return ConvertHelper.GroupDecimal(value10, isSmallestOrMaxDefault: false);
				}
				return NumberHelper.ToString(value10);
			}
			return "#ERROR?";
		});
		tMatch = excute(FormulaName.IfExcel, tMatch, delegate(string valueStr)
		{
			string[] item11 = MatchSplit(valueStr, Regex.Escape("{{;}}")).Item2;
			if (item11.Length == 3)
			{
				string condition = item11[0];
				string text = item11[1];
				string text2 = item11[2];
				bool? flag = checkCondition(condition);
				string empty2 = string.Empty;
				empty2 = ((flag == true) ? text : ((flag != false) ? "#ERROR?" : text2));
				if (flag.HasValue)
				{
					matchedFormulas.Add(FormulaName.IfExcel);
				}
				if (empty2.Trim().StartsWith("\"") && empty2.Trim().EndsWith("\""))
				{
					empty2 = empty2.Trim();
					empty2 = empty2.Trim('"');
				}
				if (typeMatch == DataType.Number)
				{
					Tuple<decimal?, bool> tuple18 = NumberHelper.ParseDecimal(empty2);
					if (tuple18.HasValue())
					{
						empty2 = ConvertHelper.GroupDecimal(tuple18.Item1.Value, tuple18.Item2);
					}
				}
				return empty2;
			}
			return "#ERROR?";
		});
		tMatch = excute(FormulaName.IFElse, tMatch, delegate(string valueStr)
		{
			string str = "elseif{{(}}";
			string pattern2 = "else[ ]*{{{}}";
			List<string> list = new List<string>();
			string[] item12 = MatchSplit(valueStr, Regex.Escape(str)).Item2;
			list.AddRange(item12);
			item12 = MatchSplit(list.Last(), pattern2).Item2;
			if (item12.Length > 1)
			{
				list[list.Count - 1] = item12[0];
				list.Add(item12[1]);
			}
			string text3 = string.Empty;
			foreach (string item13 in list)
			{
				string pattern3 = Regex.Escape("{{)}}") + "[ ]*" + Regex.Escape("{{{}}");
				item12 = MatchSplit(item13, pattern3).Item2;
				if (item12.Length == 2)
				{
					bool? flag2 = checkCondition(item12[0]);
					if (flag2 == true)
					{
						text3 = Regex.Replace(item12[1], Regex.Escape("{{}}}") + "[ ]*$", string.Empty);
						break;
					}
					if (flag2 != false)
					{
						text3 = "#ERROR?";
						break;
					}
				}
				else
				{
					text3 = Regex.Replace(item12[0], Regex.Escape("{{}}}") + "[ ]*$", string.Empty);
				}
			}
			if (text3.Trim().StartsWith("\"") && text3.Trim().EndsWith("\""))
			{
				text3 = text3.Trim();
				text3 = text3.Trim('"');
			}
			if (text3 != "#ERROR?")
			{
				matchedFormulas.Add(FormulaName.IFElse);
			}
			if (typeMatch == DataType.Number)
			{
				Tuple<decimal?, bool> tuple19 = NumberHelper.ParseDecimal(text3);
				if (tuple19.HasValue())
				{
					text3 = ConvertHelper.GroupDecimal(tuple19.Item1.Value, tuple19.Item2);
				}
			}
			return text3;
		});
		tMatch = excute(FormulaName.TinhToanPhucTap, tMatch, delegate(string valueStr)
		{
			if (typeMatch != DataType.Number && DateHelper.IsDate(valueStr))
			{
				return valueStr;
			}
			if (!NumberHelper.IsCalculate(valueStr))
			{
				return valueStr;
			}
			Tuple<decimal?, bool> tuple20 = NumberHelper.ParseDecimal(valueStr);
			if (tuple20.HasValue())
			{
				matchedFormulas.Add(FormulaName.TinhToanPhucTap);
				if (typeMatch == DataType.Number)
				{
					return ConvertHelper.GroupDecimal(tuple20.Item1.Value, tuple20.Item2);
				}
				return NumberHelper.ToString(tuple20.Item1.Value);
			}
			return valueStr;
		});
		tMatch = excute(FormulaName.TinhToanDonGian, tMatch, delegate(string valueStr)
		{
			Tuple<decimal?, bool> tuple21 = NumberHelper.ParseDecimal(valueStr);
			if (typeMatch != DataType.Number && DateHelper.IsDate(valueStr))
			{
				return valueStr;
			}
			if (!NumberHelper.IsCalculate(valueStr))
			{
				return valueStr;
			}
			if (tuple21.HasValue())
			{
				matchedFormulas.Add(FormulaName.TinhToanDonGian);
				if (typeMatch == DataType.Number)
				{
					return ConvertHelper.GroupDecimal(tuple21.Item1.Value, tuple21.Item2);
				}
				return NumberHelper.ToString(tuple21.Item1.Value);
			}
			return "{{=}}" + valueStr;
		});
		tMatch = excute(FormulaName.XuLyChuoi, tMatch, delegate(string valueStr)
		{
			matchedFormulas.Add(FormulaName.XuLyChuoi);
			return valueStr;
		});
		if (tMatch.Item1.StartsWith("{{=}}") && tMatch.Item2)
		{
			tMatch = new Tuple<string, bool>(Regex.Replace(tMatch.Item1, "^" + Regex.Escape("{{=}}"), string.Empty), tMatch.Item2);
		}
		if (tMatch.Item1.Contains("空"))
		{
			tMatch = new Tuple<string, bool>(string.Empty, tMatch.Item2);
		}
		matchedFormulas = matchedFormulas.Distinct().ToList();
		return new Tuple<string, bool, List<FormulaName>>(tMatch.Item1, tMatch.Item2, matchedFormulas);
	}

	public static string FinalUpdateFormula(string math, DataType typeMatch)
	{
		return math;
	}

	private static Tuple<DataType, List<FormulaName>> excute(string attrName, List<FormulaInputModel> inputModels, Dictionary<string, FormulaMatrixRow> matrix, Dictionary<ExtFormulaName, Func<string, DataType, string>> extensionFormulas, string editedAttr = null)
	{
		List<FormulaName> matchedFormulas = new List<FormulaName>();
		if (!inputModels.Exists((FormulaInputModel q) => q.Name == attrName))
		{
			return new Tuple<DataType, List<FormulaName>>(DataType.Default, matchedFormulas);
		}
		FormulaInputModel formulaInputModel = inputModels.First((FormulaInputModel q) => q.Name == attrName);
		FormulaMatrixRow formulaMatrixRow = matrix[attrName];
		if (formulaMatrixRow.IsCompleted)
		{
			return new Tuple<DataType, List<FormulaName>>(formulaInputModel.DataType, matchedFormulas);
		}
		if (formulaMatrixRow.IsProcessing)
		{
			return new Tuple<DataType, List<FormulaName>>(formulaInputModel.DataType, matchedFormulas);
		}
		formulaMatrixRow.IsProcessing = true;
		formulaMatrixRow.IsCompleted = false;
		string text = formulaInputModel.Formula;
		bool item = false;
		if (text == null)
		{
			text = string.Empty;
		}
		text = UpdateOldFormula(text).Item1;
		string[] array = text.Split('|');
		for (int i = 0; i < array.Length; i++)
		{
			string text2 = MaskFormula(array[i]);
			if (formulaMatrixRow.IsExtFormula)
			{
				text2 = MaskExtFormula(text2);
			}
			array[i] = text2;
		}
		string[] refAttributes = formulaMatrixRow.RefAttributes;
		if (refAttributes != null && refAttributes.Length != 0)
		{
			for (int j = 0; j < array.Length; j++)
			{
				string[] refAttributes2 = formulaMatrixRow.RefAttributes;
				foreach (string refAttr in refAttributes2)
				{
					Tuple<DataType, List<FormulaName>> tuple = excute(refAttr, inputModels, matrix, extensionFormulas, editedAttr);
					if (!inputModels.Exists((FormulaInputModel q) => q.Name == refAttr))
					{
						continue;
					}
					string text3 = matrix[refAttr].SelectedValue;
					if (refAttr == attrName && refAttr == editedAttr)
					{
						text3 = formulaInputModel.SelectedValue;
					}
					if (string.IsNullOrEmpty(text3) || (tuple.Item1 == DataType.Date && text3 == "__/ __/ ____"))
					{
						text3 = "空";
					}
					else if (!DateHelper.IsDate(text3) && NumberHelper.IsCalculate(text3))
					{
						Tuple<decimal?, bool> tuple2 = NumberHelper.ParseDecimal(text3);
						if (tuple2.HasValue())
						{
							if (!tuple2.Item2 && formulaInputModel.DataType == DataType.Number)
							{
								text3 = ConvertHelper.GroupDecimal(tuple2.Item1.Value, tuple2.Item2);
							}
							else if (formulaInputModel.DataType != DataType.Number && (tuple2.Item2 || !NumberHelper.IsValidFormat(text3)))
							{
								text3 = "{{'}}" + text3 + "{{'}}";
							}
						}
					}
					array[j] = array[j].Replace(MaskDeepChars(refAttr, string.Empty, isMaskAll: true), text3 ?? "");
					item = true;
				}
			}
			if (array.All((string q) => string.IsNullOrEmpty(q)))
			{
				for (int l = 0; l < array.Length; l++)
				{
					for (int m = 0; m < l; m++)
					{
						if (array[l] == array[m])
						{
							array[l] += " ";
						}
					}
				}
				matrix[formulaInputModel.Name].ExecutedValues = array;
				if (formulaInputModel.SelectedIndex >= 0 && formulaInputModel.SelectedIndex < text.Length)
				{
					matrix[formulaInputModel.Name].SelectedValue = array[formulaInputModel.SelectedIndex];
				}
				else if (array.Contains(formulaInputModel.SelectedValue))
				{
					matrix[formulaInputModel.Name].SelectedValue = formulaInputModel.SelectedValue;
				}
				else
				{
					matrix[formulaInputModel.Name].SelectedValue = array[0];
				}
				formulaMatrixRow.IsProcessing = false;
				formulaMatrixRow.IsCompleted = true;
				return new Tuple<DataType, List<FormulaName>>(formulaInputModel.DataType, matchedFormulas);
			}
		}
		if (formulaMatrixRow.IsFormula || formulaMatrixRow.IsExtFormula)
		{
			for (int n = 0; n < array.Length; n++)
			{
				string item2 = array[n];
				Tuple<string, bool> tuple3 = new Tuple<string, bool>(item2, item);
				if (formulaMatrixRow.IsFormula)
				{
					Tuple<string, bool, List<FormulaName>> tuple4 = ExcuteFormula(tuple3, formulaInputModel.DataType);
					tuple3 = new Tuple<string, bool>(tuple4.Item1, tuple4.Item2);
					matchedFormulas.AddRange(tuple4.Item3);
				}
				tuple3 = new Tuple<string, bool>(UnMaskExtFormula(tuple3.Item1), tuple3.Item2);
				if (extensionFormulas != null && formulaMatrixRow.IsExtFormula)
				{
					tuple3 = ExcuteExtFormula(tuple3, formulaInputModel.DataType, extensionFormulas);
				}
				item2 = tuple3.Item1;
				if ((formulaMatrixRow.IsExtFormula || formulaMatrixRow.IsFormula) && tuple3.Item2 && item2.StartsWith("{{=}}"))
				{
					item2 = item2.Replace("{{=}}", string.Empty);
				}
				item2 = UnMaskFormula(item2);
				if (formulaInputModel.DataType == DataType.Number && tuple3.Item2 && !ignoreRoundValueList.Exists((FormulaName q) => matchedFormulas.Contains(q)))
				{
					if (NumberHelper.IsCalculate(item2))
					{
						Tuple<decimal?, bool> tuple5 = NumberHelper.ParseDecimal(item2);
						if (tuple5.HasValue())
						{
							item2 = ConvertHelper.GroupDecimal(tuple5.Item1.Value, tuple5.Item2);
						}
					}
					else
					{
						item2 = FinalUpdateFormula(item2, formulaInputModel.DataType);
					}
				}
				if (item2.Trim() == "#ERROR?")
				{
					item2 = string.Empty;
				}
				if (formulaInputModel.AutoFormula.IsNotNullAndWhiteSpace())
				{
					item2 = AutoFormulaExecute(formulaInputModel.AutoFormula, item2);
				}
				array[n] = item2;
			}
			for (int num = 0; num < array.Length; num++)
			{
				for (int num2 = 0; num2 < num; num2++)
				{
					if (array[num] == array[num2])
					{
						array[num] += " ";
					}
				}
			}
			matrix[formulaInputModel.Name].ExecutedValues = array;
			if (formulaInputModel.SelectedIndex >= 0 && formulaInputModel.SelectedIndex < text.Length)
			{
				matrix[formulaInputModel.Name].SelectedValue = array[formulaInputModel.SelectedIndex];
			}
			else if (array.Contains(formulaInputModel.SelectedValue))
			{
				matrix[formulaInputModel.Name].SelectedValue = formulaInputModel.SelectedValue;
			}
			else
			{
				matrix[formulaInputModel.Name].SelectedValue = array[0];
			}
		}
		else
		{
			for (int num3 = 0; num3 < array.Length; num3++)
			{
				string match = array[num3];
				if (formulaMatrixRow.IsExtFormula)
				{
					match = UnMaskExtFormula(match);
				}
				match = UnMaskFormula(match);
				if (formulaInputModel.AutoFormula.IsNotNullAndWhiteSpace())
				{
					match = AutoFormulaExecute(formulaInputModel.AutoFormula, match);
				}
				array[num3] = match;
			}
			string text4 = formulaInputModel.SelectedValue;
			if (text4 == null || (array.Length > 1 && !array.Contains(text4)))
			{
				text4 = array[0];
			}
			if (formulaInputModel.DataType == DataType.Number)
			{
				if (NumberHelper.ParseDecimal(text4).HasValue())
				{
					text4 = ConvertHelper.GroupDecimalRaw(text4);
				}
			}
			else if (formulaInputModel.DataType == DataType.Date)
			{
				text4 = DateHelper.ReformatDateString(text4);
				DateTime? dateTime = DateHelper.ParseToDate(text4);
				text4 = ((!dateTime.HasValue) ? "__/ __/ ____" : dateTime.Value.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture));
			}
			matrix[formulaInputModel.Name].ExecutedValues = array;
			matrix[formulaInputModel.Name].SelectedValue = text4;
		}
		formulaMatrixRow.IsProcessing = false;
		formulaMatrixRow.IsCompleted = true;
		return new Tuple<DataType, List<FormulaName>>(formulaInputModel.DataType, matchedFormulas);
	}

	public static List<FormulaOutputModel> Execute(List<FormulaInputModel> inputModels, Dictionary<ExtFormulaName, Func<string, DataType, string>> extensionFormulas, string editedAttr = null)
	{
		Dictionary<string, FormulaMatrixRow> dictionary = new Dictionary<string, FormulaMatrixRow>();
		foreach (FormulaInputModel inputModel in inputModels)
		{
			FormulaMatrixRow value = new FormulaMatrixRow
			{
				IsExtFormula = inputModel.IsExtFormula,
				IsFormula = inputModel.IsFormula,
				RefAttributes = inputModel.RefAttributes
			};
			dictionary[inputModel.Name] = value;
		}
		List<string> exeNames = null;
		List<string> list = null;
		if (!string.IsNullOrWhiteSpace(editedAttr) && dictionary.ContainsKey(editedAttr))
		{
			exeNames = new List<string> { editedAttr };
			list = new List<string> { editedAttr };
			while (exeNames.Count < dictionary.Count)
			{
				List<string> list2 = new List<string>();
				foreach (string attr in list)
				{
					List<string> collection = (from q in dictionary
						where q.Value.RefAttributes?.Contains(attr) ?? false
						select q.Key).ToList();
					list2.AddRange(collection);
				}
				list2 = list2.Distinct().ToList();
				list2 = list2.Where((string q) => !exeNames.Contains(q)).ToList();
				if (list2.Count == 0)
				{
					break;
				}
				exeNames.AddRange(list2);
				exeNames = exeNames.Distinct().ToList();
				list = list2;
			}
			if (exeNames.Count < dictionary.Count)
			{
				List<string> collection2 = (from q in dictionary
					where q.Value.IsExtFormula
					select q.Key).ToList();
				exeNames.AddRange(collection2);
				exeNames = exeNames.Distinct().ToList();
			}
			else
			{
				exeNames = null;
			}
		}
		foreach (FormulaInputModel inputModel2 in inputModels)
		{
			List<string> list3 = exeNames;
			if (list3 != null && list3.Count > 0)
			{
				if (exeNames.Contains(inputModel2.Name))
				{
					excute(inputModel2.Name, inputModels, dictionary, extensionFormulas, editedAttr);
				}
				else
				{
					dictionary[inputModel2.Name].IsIgnore = true;
				}
			}
			else
			{
				excute(inputModel2.Name, inputModels, dictionary, extensionFormulas, editedAttr);
			}
		}
		foreach (FormulaInputModel item in inputModels.Where((FormulaInputModel q) => q.AutoFormula.IsNotNullAndWhiteSpace()).ToList())
		{
			FormulaMatrixRow formulaMatrixRow = dictionary[item.Name];
			if (!formulaMatrixRow.IsIgnore)
			{
				formulaMatrixRow.SelectedValue = AutoFormulaExecute(item.AutoFormula, formulaMatrixRow.SelectedValue);
				for (int i = 0; i < formulaMatrixRow.ExecutedValues?.Length; i++)
				{
					formulaMatrixRow.ExecutedValues[i] = AutoFormulaExecute(item.AutoFormula, formulaMatrixRow.ExecutedValues[i]);
				}
			}
		}
		List<FormulaOutputModel> result = (from q in dictionary
			where !q.Value.IsIgnore
			select new FormulaOutputModel
			{
				Name = q.Key,
				Value = q.Value.SelectedValue,
				Values = q.Value.ExecutedValues
			}).ToList();
		dictionary.Clear();
		return result;
	}

	public static List<KeyValuePair<string, string>> GetAutoFormulaList_0323()
	{
		return new List<KeyValuePair<string, string>>
		{
			new KeyValuePair<string, string>("", ""),
			new KeyValuePair<string, string>("ToUpper", "VIẾT HOA TẤT CẢ"),
			new KeyValuePair<string, string>("ToLower", "viết thường tất cả"),
			new KeyValuePair<string, string>("ToTitleCase", "Viết Hoa Chữ Cái Đầu Tiên Của Mỗi Từ"),
			new KeyValuePair<string, string>("ToUpperFirstChar", "Viết hoa 1 chữ cái đầu tiên")
		};
	}
    public static List<KeyValuePair<string, string>> GetAutoFormulaList()
    {
        return new List<KeyValuePair<string, string>>
        {
            new KeyValuePair<string, string>("", ""),
            new KeyValuePair<string, string>("ToUpper", "VIẾT HOA TẤT CẢ"),
            new KeyValuePair<string, string>("ToLower", "viết thường tất cả"),
            new KeyValuePair<string, string>("ToTitleCase", "Viết Hoa Chữ Cái Đầu Tiên Của Mỗi Từ"),
            new KeyValuePair<string, string>("ToUpperFirstChar", "Viết hoa 1 chữ cái đầu tiên")
        };
    }
    public static string AutoFormulaExecute(string autoFormula, string value)
	{
		string text = value;
		if (autoFormula.IsNotNullAndWhiteSpace())
		{
			switch (autoFormula)
			{
			case "ToUpper":
				text = text?.ToUpper();
				break;
			case "ToLower":
				text = text?.ToLower();
				break;
			case "ToTitleCase":
				text = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(text.ToLower());
				break;
			case "ToUpperFirstChar":
				if (Regex.IsMatch(text, "^\\s*\\w{1}"))
				{
					text = text.ToLower();
					text = Regex.Replace(text, "^\\s*\\w{1}", (Match m) => m.Value.ToUpper());
				}
				break;
			}
		}
		return text;
	}
}
