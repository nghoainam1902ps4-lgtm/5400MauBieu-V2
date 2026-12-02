using System;
using System.Collections.Generic;
using Models.Interfaces.Core;
using Models.Models.Client.Export;
using Models.Models.Core;

namespace Models.Interfaces.Client;

public interface IClientExportBusiness
{
	Action<string> ShowMessages { get; set; }

	void Init(IFormOwner owner, UserModel user);

	void Export(List<Guid> clients, Action<int, int> report, Action<ResponseModel<string>> complete);

	void GetGroupExport(Action<List<GroupExportExcelModel>> complete);

	void GetColumnInGroup(Guid id, Action<List<ColumnExportModel>> complete);

	void ExportToExcel(List<ColumnExportModel> columnHeaders, List<AssetExportItem> assetAttributes, List<Guid> clients, Action<int, int> ReportAction, Action completeAction);
}
