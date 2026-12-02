using System;

namespace Models.Models.User;

public class InfoSiteModel
{
	public int Id { get; set; }

	public string Title { get; set; }

	public DateTime CreatedTime { get; set; }

	public DateTime? UpdatedTime { get; set; }

	public string CreatedBy { get; set; }
}
