using System.Collections.Generic;
using System.Linq;
using Models.Enums;

namespace Models.Models.Update;

public class UpdateReport
{
	private static string _notStart = "Chưa tiến hành";

	private static string _updating = "Đang cập nhật";

	private static string _complete = "Hoàn thành";

	private static List<UpdateEnterItemModel> _needUpdateItems;

	public UpdateEnterItemModel Inprocess { get; set; }

	public UpdateEnterItemModel Complete { get; set; }

	public static List<UpdateEnterItemModel> NeedUpdateItems
	{
		get
		{
			if (_needUpdateItems == null)
			{
				_needUpdateItems = new List<UpdateEnterItemModel>
				{
					new UpdateEnterItemModel(0, "Cập nhật Modules", _notStart),
					new UpdateEnterItemModel(1, "Cập nhật Loại danh sách", _notStart),
					new UpdateEnterItemModel(2, "Cập nhật Danh sách", _notStart),
					new UpdateEnterItemModel(3, "Cập nhật Nhóm hồ sơ", _notStart),
					new UpdateEnterItemModel(4, "Cập nhật Hồ sơ", _notStart),
					new UpdateEnterItemModel(5, "Cập nhật Tên Dữ Liệu hồ sơ", _notStart),
					new UpdateEnterItemModel(6, "Cập nhật Mẫu biểu", _notStart),
					new UpdateEnterItemModel(7, "Cập nhật Thông tin Chi nhánh", _notStart),
					new UpdateEnterItemModel(8, "Cập nhật Thông tin Thông dụng", _notStart),
					new UpdateEnterItemModel(9, "Cập nhật Thông tin Cá nhân", _notStart),
					new UpdateEnterItemModel(10, "Cập nhật Ghi chú", _notStart),
					new UpdateEnterItemModel(11, "Cập nhật Menu", _notStart),
					new UpdateEnterItemModel(12, "Cập nhật Tất cả mẫu biểu, tài liệu", _notStart),
					new UpdateEnterItemModel(13, "Cập nhật Tất cả dữ liệu khách hàng", _notStart)
				}.OrderBy((UpdateEnterItemModel m) => m.Index).ToList();
			}
			return _needUpdateItems;
		}
	}

	public static UpdateReport GetProcess(UpdateEnum inprocess)
	{
		UpdateEnterItemModel updateEnterItemModel = NeedUpdateItems.Single((UpdateEnterItemModel m) => m.Index == (int)inprocess);
		updateEnterItemModel.Status = _updating;
		return new UpdateReport
		{
			Inprocess = updateEnterItemModel
		};
	}

	public static UpdateReport GetProcess(UpdateEnum inprocess, UpdateEnum complete)
	{
		UpdateReport process = GetProcess(inprocess);
		if (inprocess == complete)
		{
			process.Inprocess.Status = _complete;
		}
		process.Complete = NeedUpdateItems.Single((UpdateEnterItemModel m) => m.Index == (int)complete);
		process.Complete.Status = _complete;
		return process;
	}

	public static void Reset()
	{
		NeedUpdateItems.ForEach(delegate(UpdateEnterItemModel m)
		{
			m.Status = _notStart;
		});
	}
}
