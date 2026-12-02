using System.ComponentModel;

namespace Models.Attributes;

public class DisplayAttribute : DisplayNameAttribute
{
	public DisplayAttribute(string name)
		: base(name)
	{
	}
}
