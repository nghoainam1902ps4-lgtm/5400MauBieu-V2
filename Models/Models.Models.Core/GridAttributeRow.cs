using System;
using Models.Enums;

namespace Models.Models.Core;

public class GridAttributeRow
{
	public int RowIndex { get; set; }

	public Guid Id { get; set; }

	public GridRowType RowType { get; set; }

	public object Data { get; set; }

	public DataType DataType { get; set; }

	public string Formula { get; set; }

	public string AutoFormula { get; set; }

	public Guid? AttrReference { get; set; }

	public bool IsAllowEditSpecialInfo { get; set; }
}
