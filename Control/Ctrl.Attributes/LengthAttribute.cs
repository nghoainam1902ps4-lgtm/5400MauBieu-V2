using System.ComponentModel.DataAnnotations;

namespace Controls.Attributes;

public class LengthAttribute : StringLengthAttribute
{
	public LengthAttribute(int maxLength)
		: base(maxLength)
	{
	}
}
