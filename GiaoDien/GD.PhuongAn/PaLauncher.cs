using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Models.Interfaces.PhuongAn;
using Models.Models.Core;

namespace GD.PhuongAn;

// Mở màn hình lập phương án (bảng tính trong phần mềm) cho một hồ sơ.
public static class PaLauncher
{
	// Trả giá trị các ô đặt tên (tên ô -> giá trị) để điền vào trường Dữ liệu của dòng hồ sơ cùng tên;
	// null nếu phương án không được lưu lần nào (bấm Lưu hoặc Xong).
	public static Dictionary<string, string> Open(IPhuongAnBusiness business, UserModel user, Guid clientId, Guid? folderId, string clientTitle)
	{
		return Open(business, user, clientId, folderId, clientTitle, null, null, null);
	}

	// Phương án của một tab danh sách (vd một hợp đồng tín dụng): lưu riêng theo assetId, đặt tên ô theo Tên dữ liệu của tab.
	public static Dictionary<string, string> Open(IPhuongAnBusiness business, UserModel user, Guid clientId, Guid? folderId, string clientTitle, Guid? assetId, string assetTitle, Func<IList<string>> dataNames)
	{
		using GD_PhuongAn_BangTinh sheet = new GD_PhuongAn_BangTinh(business);
		if (!sheet.Init(clientId, folderId, clientTitle, assetId, assetTitle, dataNames))
		{
			return null;
		}
		sheet.ShowDialog();
		return sheet.PushedOutputs;
	}
}
