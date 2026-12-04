using System;
using System.Collections.Generic;
using System.ServiceModel;
using Models.Entities;
using Models.Models.Core;
using Models.PhuongAn;

namespace Models.Interfaces.PhuongAn;

[ServiceContract]
public interface IPhuongAnService
{
	[OperationContract]
	List<PaTemplateModel> GetTemplates(UserModel user, bool includeHidden);

	[OperationContract]
	PaTemplateModel GetTemplate(UserModel user, Guid id);

	// Mẫu được gán cho loại hồ sơ; rỗng nếu loại hồ sơ chưa gán mẫu nào.
	[OperationContract]
	List<PaTemplateModel> GetTemplatesForFolder(UserModel user, Guid folderId);

	[OperationContract]
	bool ExistsTemplateCode(UserModel user, string code, Guid exceptId);

	[OperationContract]
	ResponseModel<PaTemplateModel> SaveTemplate(UserModel user, PaTemplateModel model);

	[OperationContract]
	ResponseModel DeleteTemplate(UserModel user, Guid id);

	[OperationContract]
	ResponseModel SetTemplateVisible(UserModel user, Guid id, bool isShow);

	[OperationContract]
	List<PaFolderOption> GetFolderOptions(UserModel user);

	// Tên dữ liệu có sẵn của loại hồ sơ (dòng nhập tay, không công thức) để đặt tên ô phương án trùng; không có loại nào thì lấy mọi loại.
	[OperationContract]
	List<string> GetDataNames(UserModel user, List<Guid> folderIds);

	// Phương án của cả hồ sơ (assetId null) hoặc của một tab danh sách hồ sơ (vd một hợp đồng tín dụng).
	[OperationContract]
	List<PaInstanceModel> GetInstances(UserModel user, Guid clientId, Guid? assetId);

	// Mọi phương án đã lưu (không kèm bảng tính) để chép sang khách hàng / tab khác.
	[OperationContract]
	List<PaInstanceSource> GetInstanceSources(UserModel user);

	[OperationContract]
	PaInstanceModel GetInstance(UserModel user, Guid id);

	[OperationContract]
	PaInstanceModel GetActiveInstance(UserModel user, Guid clientId, Guid? assetId);

	[OperationContract]
	ResponseModel<PaInstanceModel> SaveInstance(UserModel user, PaInstanceModel model);

	[OperationContract]
	ResponseModel DeleteInstance(UserModel user, Guid id);

	// Nhận đồng bộ: trộn mẫu từ gói vào máy này (upsert theo Id, Origin = 1; xoá mẫu đồng bộ không còn trong gói;
	// giữ nguyên mẫu tạo tại máy; bỏ qua gán loại hồ sơ không có ở máy này).
	[OperationContract]
	ResponseModel<PaMergeReport> MergeSynced(UserModel user, List<PA_TemplateEntity> templates, List<PA_TemplateFolderEntity> folders);
}
