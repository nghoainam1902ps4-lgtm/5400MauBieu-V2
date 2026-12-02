using System;
using System.Collections.Generic;
using System.Linq;

namespace Models.Models.Utility;

[Serializable]
public class ChatKeyModel
{
	public string GroupKey { get; set; }

	public List<string> Users { get; set; }

	public string Title { get; set; }

	public static bool operator ==(ChatKeyModel a, ChatKeyModel b)
	{
		if ((object)a == null && (object)b == null)
		{
			return true;
		}
		if ((object)a == null || (object)b == null)
		{
			return false;
		}
		if (!(a.GroupKey == b.GroupKey) || a.GroupKey == null || b.GroupKey == null)
		{
			if (a.GroupKey == null && b.GroupKey == null)
			{
				return (from q in a.Users
					join w in b.Users on q equals w
					select q).Count() == a.Users.Count();
			}
			return false;
		}
		return true;
	}

	public static bool operator !=(ChatKeyModel a, ChatKeyModel b)
	{
		if ((object)a == null && (object)b == null)
		{
			return false;
		}
		if ((object)a == null || (object)b == null)
		{
			return true;
		}
		if (!(a.GroupKey != b.GroupKey) || a.GroupKey == null || b.GroupKey == null)
		{
			if (a.GroupKey == null && b.GroupKey == null)
			{
				return (from q in a.Users
					join w in b.Users on q equals w
					select q).Count() != a.Users.Count();
			}
			return false;
		}
		return true;
	}

	public override bool Equals(object obj)
	{
		if (obj is ChatKeyModel)
		{
			return this == (ChatKeyModel)obj;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}
}
