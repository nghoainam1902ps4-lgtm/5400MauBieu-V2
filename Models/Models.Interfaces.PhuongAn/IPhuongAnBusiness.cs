using System;
using System.Collections.Generic;
using Models.Models.Core;
using Models.PhuongAn;

namespace Models.Interfaces.PhuongAn;

public interface IPhuongAnBusiness
{
	List<PaTemplateModel> GetTemplates(UserModel user, bool includeHidden);

	PaTemplateModel GetTemplate(UserModel user, Guid id);

	// Mẫu đang hiện dùng được cho loại hồ sơ: mẫu gán cho loại này cộng mẫu chưa gán loại nào.
	List<PaTemplateModel> GetTemplatesForFolder(UserModel user, Guid? folderId);

	ResponseModel<PaTemplateModel> SaveTemplate(UserModel user, PaTemplateModel model);

	// Sao chép thành mẫu riêng của máy này (lần nhận đồng bộ sau không ghi đè bản sao).
	ResponseModel<PaTemplateModel> CopyTemplate(UserModel user, Guid id);

	ResponseModel DeleteTemplate(UserModel user, Guid id);

	ResponseModel SetTemplateVisible(UserModel user, Guid id, bool isShow);

	// Tạo mẫu bảng tính (chưa lưu) từ sổ tính (trống hoặc nhập từ file Excel).
	PaTemplateModel NewSheetTemplate(UserModel user, PaWorkbook book, string title);

	// Mã mẫu đã có mẫu khác dùng (exceptId: mẫu đang sửa, Guid.Empty khi thêm mới).
	bool ExistsTemplateCode(UserModel user, string code, Guid exceptId);

	List<PaFolderOption> GetFolderOptions(UserModel user);

	// Xuất các mẫu (theo Id) ra file mẫu phương án (.pamau) để máy khác nhập.
	PaTemplateFile ExportTemplates(UserModel user, IEnumerable<Guid> ids);

	// Nhập mẫu từ file .pamau thành mẫu riêng của máy này; mẫu trùng (cùng gốc / cùng mã) xử lý theo duplicate.
	PaImportReport ImportTemplates(UserModel user, IEnumerable<PaTemplateFileItem> items, PaImportDuplicate duplicate);

	// Tên dữ liệu có sẵn của loại hồ sơ (dòng nhập tay, không công thức) để đặt tên ô phương án trùng; không có loại nào thì lấy mọi loại.
	List<string> GetDataNames(UserModel user, List<Guid> folderIds);

	// Phương án của cả hồ sơ (assetId null) hoặc của một tab danh sách hồ sơ (vd một hợp đồng tín dụng).
	List<PaInstanceModel> GetInstances(UserModel user, Guid clientId, Guid? assetId);

	// Mọi phương án đã lưu (không kèm bảng tính) để chép sang khách hàng / tab khác.
	List<PaInstanceSource> GetInstanceSources(UserModel user);

	PaInstanceModel GetInstance(UserModel user, Guid id);

	PaInstanceModel GetActiveInstance(UserModel user, Guid clientId, Guid? assetId);

	// Phương án mới (chưa lưu) cho hồ sơ / tab danh sách, chụp định nghĩa hiện tại của mẫu.
	PaInstanceModel NewInstance(UserModel user, Guid clientId, Guid? assetId, PaTemplateModel template);

	// Phương án mới (chưa lưu) cho hồ sơ / tab danh sách, chép bảng tính và số liệu của một phương án đã lưu (vd của khách hàng khác).
	PaInstanceModel CopyInstance(UserModel user, Guid sourceId, Guid clientId, Guid? assetId);

	// Tính lại bảng tính, ghi cache các ô đặt tên rồi lưu.
	ResponseModel<PaInstanceModel> SaveInstance(UserModel user, PaInstanceModel model);

	ResponseModel DeleteInstance(UserModel user, Guid id);

	// Mẫu đã có bản mới hơn bản hồ sơ chép về: đưa các ô / bảng đặt tên của mẫu vào sổ tính của hồ sơ
	// (thêm tên mới; tên đã có mà mẫu đổi vùng thì lấy theo mẫu nếu bố cục hồ sơ vẫn như mẫu). Số liệu của hồ sơ giữ nguyên.
	PaNameSync SyncTemplateNames(UserModel user, PaInstanceModel instance, PaWorkbook book);

	// Khoá Word của phương án đang dùng của hồ sơ, thêm bảng của phương án các tab danh sách đang chọn
	// (assetIds; bảng trùng tên thì lấy phương án hồ sơ, rồi tab đứng trước); null nếu không có phương án nào.
	PaDocxData BuildDocxData(UserModel user, Guid clientId, List<Guid> assetIds = null);
}
