using System;
using System.Collections.Generic;
using Models.Entities;
using Models.Models.Core;
using Models.PhuongAn;

namespace Models.Interfaces.PhuongAn;

public interface IPhuongAnRepository
{
	List<PaTemplateModel> GetTemplates(UserModel user, bool includeHidden);

	PaTemplateModel GetTemplate(UserModel user, Guid id);

	// Mẫu được gán cho loại hồ sơ; rỗng nếu loại hồ sơ chưa gán mẫu nào.
	List<PaTemplateModel> GetTemplatesForFolder(UserModel user, Guid folderId);

	bool ExistsTemplateCode(UserModel user, string code, Guid exceptId);

	ResponseModel<PaTemplateModel> SaveTemplate(UserModel user, PaTemplateModel model);

	ResponseModel DeleteTemplate(UserModel user, Guid id);

	ResponseModel SetTemplateVisible(UserModel user, Guid id, bool isShow);

	List<PaFolderOption> GetFolderOptions(UserModel user);

	// Tên dữ liệu có sẵn của loại hồ sơ (dòng nhập tay, không công thức) để đặt tên ô phương án trùng; không có loại nào thì lấy mọi loại.
	List<string> GetDataNames(UserModel user, List<Guid> folderIds);

	// Phương án của cả hồ sơ (assetId null) hoặc của một tab danh sách hồ sơ (vd một hợp đồng tín dụng).
	List<PaInstanceModel> GetInstances(UserModel user, Guid clientId, Guid? assetId);

	// Mọi phương án đã lưu (không kèm bảng tính) để chép sang khách hàng / tab khác.
	List<PaInstanceSource> GetInstanceSources(UserModel user);

	PaInstanceModel GetInstance(UserModel user, Guid id);

	PaInstanceModel GetActiveInstance(UserModel user, Guid clientId, Guid? assetId);

	ResponseModel<PaInstanceModel> SaveInstance(UserModel user, PaInstanceModel model);

	ResponseModel DeleteInstance(UserModel user, Guid id);

	// Nhận đồng bộ: trộn mẫu từ gói vào máy này (upsert theo Id, Origin = 1; xoá mẫu đồng bộ không còn trong gói;
	// giữ nguyên mẫu tạo tại máy; bỏ qua gán loại hồ sơ không có ở máy này).
	ResponseModel<PaMergeReport> MergeSynced(UserModel user, List<PA_TemplateEntity> templates, List<PA_TemplateFolderEntity> folders);
}
