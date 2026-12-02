using System;
using Models.Enums;

namespace Models.Models.Info;

public class AttributeReferenceRowModel
{
	public int RowIndex { get; set; }

	public Guid Id { get; set; }

	public Guid? AttrReference { get; set; }

	public bool IsLooping { get; set; }

	public GridRowType RowType { get; set; }
}
