using System;
using Models.Interfaces.Core;

namespace Models.Models.Info;

public class InfoBranchModel : IListItem
{
	public int RowIndex { get; set; }

	public Guid Id { get; set; }

	public Guid AttributeId { get; set; }

	public string Key { get; set; }

	public string Value { get; set; }

	public int Position { get; set; }

	public string DefaultValue { get; set; }

	public Guid CheckId { get; set; }

	public Guid? AttrReference { get; set; }

	public string AttrReferenceName { get; set; }

	public bool IsAllowEditInProfile { get; set; }
}
