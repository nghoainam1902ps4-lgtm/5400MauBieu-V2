using System;

namespace Models.Models.Profile;

public class SelectedProfileModel
{
	public Guid Id { get; set; }

	public int SiteId { get; set; }

	public string Title { get; set; }

	public DateTime CreatedTime { get; set; }

	public DateTime? UpdatedTime { get; set; }

	public Guid CreatedBy { get; set; }
}
