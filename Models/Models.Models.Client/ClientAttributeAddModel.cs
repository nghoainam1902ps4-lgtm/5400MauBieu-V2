using Models.Attributes;

namespace Models.Models.Client;

public class ClientAttributeAddModel
{
	[MustNotEmpty]
	[Display("Tên Dữ liệu")]
	public string Title { get; set; }
}
