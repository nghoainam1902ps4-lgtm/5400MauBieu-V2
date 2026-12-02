using System;
using System.Collections.Generic;

namespace Models.Models.Update;

public class TemplateFolderModel
{
	public Guid Id { get; set; }

	public Guid CategoryId { get; set; }

	public string Title { get; set; }

	public bool IsShowAssetButton { get; set; }

	public bool IsShowProjectButton { get; set; }

	public int Position { get; set; }

	public bool IsShow { get; set; }

	public bool IsHideBranchAttributes { get; set; }

	public bool IsHideFolderAttributes { get; set; }

	public bool IsHidePersonalAttributes { get; set; }

	public bool IsShowCategoryType { get; set; }

	public Guid? SelectedFolderId { get; set; }

	public string SelectedFolderName { get; set; }

	public bool IsShowBreakLine { get; set; }

	public List<TemplateDocumentModel> TemplateDocuments { get; set; }

	public List<TemplateAttributeModel> TemplateAttributes { get; set; }

	public List<TemplateAssetCategoryModel> TemplateAssetCategories { get; set; }
}
