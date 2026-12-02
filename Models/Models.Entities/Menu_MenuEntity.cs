using System;
using Dapper.Contrib.Extensions;
using Models.Interfaces.Server;

namespace Models.Entities;

[Table("Menu_Menus")]
public class Menu_MenuEntity : IOrder, ISite
{
	[ExplicitKey]
	public Guid Id { get; set; }

	public int SiteId { get; set; }

	public string Title { get; set; }

	public string Name { get; set; }

	public string FormName { get; set; }

	public Guid? ParrentId { get; set; }

	public bool IsShow { get; set; }

	public int? Position { get; set; }

	public string Permission { get; set; }

	public string Data { get; set; }

	public int MenuType { get; set; }

	public bool ShowSeparatorAfter { get; set; }
}
