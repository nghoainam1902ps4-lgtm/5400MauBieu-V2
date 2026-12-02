using System;
using Models.Interfaces.Core;

namespace Models.Models.Info;

public class InfoGeneralModel : IListItem
{
	public Guid Id { get; set; }

	public Guid AttributeId { get; set; }

	public string Key { get; set; }

	public string Value { get; set; }

	public string Note { get; set; }

	public int Position { get; set; }

	public string DefaultValue { get; set; }

	public string[] ExecutedValues { get; set; }
}
