using System;
using Models.Interfaces.Core;

namespace Models.Models.Client;

public class ImportExcelTemplateListItemModel : IListItem
{
	public Guid Id { get; set; }

	public string Title { get; set; }

	public DateTime CreatedTime { get; set; }

	public string FileId { get; set; }

	public int Position { get; set; }
}
