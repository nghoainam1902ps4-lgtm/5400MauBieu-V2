using System;

namespace Models.Models.Client.Export;

public class ClientAssetValueItem
{
	public long RowNumber { get; set; }

	public Guid CategoryId { get; set; }

	public string CategoryCode { get; set; }

	public int CategoryPosition { get; set; }

	public string Value { get; set; }

	public Guid AttributeId { get; set; }

	public Guid ClientId { get; set; }
}
