using System;
using Dapper.Contrib.Extensions;
using Models.Interfaces.Server;

namespace Models.Entities;

[Table("Template_Folders")]
public class TemplateFolderEntity : IEntity, IOrder, ISite
{
	[ExplicitKey]
	public Guid Id { get; set; }

	public int SiteId { get; set; }

	public Guid CategoryId { get; set; }

	public string Title { get; set; }

	public bool IsShowAssetButton { get; set; }

	public bool IsShowProjectButton { get; set; }

	public bool? IsHideBranchAttributes { get; set; }

	public bool? IsHideFolderAttributes { get; set; }

	public bool? IsHidePersonalAttributes { get; set; }

	public bool? IsShowCategoryType { get; set; }

	public Guid? SelectedFolderId { get; set; }

	public int? Position { get; set; }

	public bool IsShow { get; set; }

	public DateTime CreatedTime { get; set; }

	public DateTime? UpdatedTime { get; set; }

	public Guid CreatedBy { get; set; }

	public bool? IsShowBreakLine { get; set; }

	public string ImgMenu { get; set; }

    public TemplateFolderEntity Clone()
	{
		return (TemplateFolderEntity)MemberwiseClone();
	}
}
