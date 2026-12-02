using System;
using Models.Enums;

namespace Models.Models.Profile;

public class ProfileTemplateTableRowModel
{
	public int RowIndex { get; set; }

	public Guid AttributeId { get; set; }

	public Guid ClientAssetAttributeId { get; set; }

	public string Key { get; set; }

	public bool IsHideRow { get; set; }

	public string Formula { get; set; }

	public DataType DataType { get; set; }

	public string Color { get; set; }

	public string FontColor { get; set; }

	public string AutoFormula { get; set; }

	public Guid? AttrReference { get; set; }

	public bool? IsContainAllFormula { get; set; }

	public ProfileTemplateTableRowModel Clone()
	{
		return (ProfileTemplateTableRowModel)MemberwiseClone();
	}
}
