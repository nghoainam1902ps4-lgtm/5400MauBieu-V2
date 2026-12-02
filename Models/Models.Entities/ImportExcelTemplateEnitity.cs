using System;
using Dapper.Contrib.Extensions;
using Models.Interfaces.Server;

namespace Models.Entities;

[Table("Import_Excel_Templates")]
public class ImportExcelTemplateEnitity : IEntity, IOrder, ISite
{
	[ExplicitKey]
	public Guid Id { get; set; }

	public int SiteId { get; set; }

	public string Title { get; set; }

	public string FileId { get; set; }

	public int? Position { get; set; }

	public DateTime CreatedTime { get; set; }

	public DateTime? UpdatedTime { get; set; }

	public Guid CreatedBy { get; set; }
}
