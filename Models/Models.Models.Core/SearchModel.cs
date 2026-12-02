using System;
using System.Collections.Generic;

namespace Models.Models.Core;

public class SearchModel
{
	public bool IsSearchLike { get; set; }

	public int PageSize { get; set; }

	public int PageIndex { get; set; }

	public bool RePaging { get; set; }

	public List<Guid> DisplayConditionIds { get; set; }

	public List<SearchItemModel> Conditions { get; set; }

	public SearchModel Clone()
	{
		return (SearchModel)MemberwiseClone();
	}
}
