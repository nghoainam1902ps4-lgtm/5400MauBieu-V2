using System;
using Models.Enums;

namespace Models.Models.Profile;

public class ProfileTemplatePropertyModel
{
	public int RowIndex { get; set; }

	public Guid Id { get; set; }

	public Guid AttributeId { get; set; }

	public string Name { get; set; }

	public string Formula { get; set; }

	public DataType DataType { get; set; }

	public int? Color { get; set; }

	public bool IsHideRow { get; set; }

	public bool IsPrimary { get; set; }

	public int? FontColor { get; set; }

	public string AutoFormula { get; set; }

	public Guid? AttrReference { get; set; }

	public bool IsSearch { get; set; }
}
