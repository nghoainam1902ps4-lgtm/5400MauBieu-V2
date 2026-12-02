using System.Collections.Generic;
using System.Linq;

namespace Models.Models.Update;

public class UpdateFreeReport
{
	private static string _notStart = "Chưa tiến hành";

	private static string _updating = "Đang cập nhật";

	private static string _complete = "Hoàn thành";

	private static List<UpdateFreeItemModel> _needUpdateItems;

	public UpdateFreeItemModel Inprocess { get; set; }

	public UpdateFreeItemModel Complete { get; set; }

	public static List<UpdateFreeItemModel> NeedUpdateItems
	{
		get
		{
			if (_needUpdateItems == null)
			{
				_needUpdateItems = new List<UpdateFreeItemModel>
				{
					new UpdateFreeItemModel(0, "Cập nhật Modules", _notStart),
					new UpdateFreeItemModel(1, "Cập nhật Loại danh sách", _notStart),
					new UpdateFreeItemModel(2, "Cập nhật Danh sách", _notStart),
					new UpdateFreeItemModel(3, "Cập nhật Nhóm hồ sơ", _notStart),
					new UpdateFreeItemModel(4, "Cập nhật Hồ sơ", _notStart),
					new UpdateFreeItemModel(5, "Cập nhật Tên Dữ Liệu hồ sơ", _notStart),
					new UpdateFreeItemModel(6, "Cập nhật mẫu biểu", _notStart),
					new UpdateFreeItemModel(7, "Cập nhật Thông tin Thông dụng", _notStart),
					new UpdateFreeItemModel(8, "Cập nhật Tất cả dữ liệu khách hàng", _notStart),
					new UpdateFreeItemModel(9, "Cập nhật Thông tin chung", _notStart),
					new UpdateFreeItemModel(10, "Cập nhật Ghi chú", _notStart),
					new UpdateFreeItemModel(11, "Cập nhật Tất cả mẫu biểu, tài liệu", _notStart),
					new UpdateFreeItemModel(12, "Cập nhật Menu", _notStart),
					new UpdateFreeItemModel(13, "Cập nhật Thông tin Cá nhân", _notStart)
				}.OrderBy((UpdateFreeItemModel m) => m.Index).ToList();
			}
			return _needUpdateItems;
		}
	}

	public static UpdateFreeReport GetProcess(int inprocess)
	{
		UpdateFreeItemModel updateFreeItemModel = NeedUpdateItems.Single((UpdateFreeItemModel m) => m.Index == inprocess);
		updateFreeItemModel.Status = _updating;
		return new UpdateFreeReport
		{
			Inprocess = updateFreeItemModel
		};
	}

	public static UpdateFreeReport GetProcess(int inprocess, int complete)
	{
		UpdateFreeReport process = GetProcess(inprocess);
		if (inprocess == complete)
		{
			process.Inprocess.Status = _complete;
		}
		process.Complete = NeedUpdateItems.Single((UpdateFreeItemModel m) => m.Index == complete);
		process.Complete.Status = _complete;
		return process;
	}

	public static void Reset()
	{
		NeedUpdateItems.ForEach(delegate(UpdateFreeItemModel m)
		{
			m.Status = _notStart;
		});
	}
}
