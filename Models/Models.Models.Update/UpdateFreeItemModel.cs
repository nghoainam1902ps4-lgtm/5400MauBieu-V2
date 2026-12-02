namespace Models.Models.Update;

public class UpdateFreeItemModel
{
	public int Index { get; set; }

	public string Title { get; set; }

	public string Status { get; set; }

	public UpdateFreeItemModel()
	{
	}

	public UpdateFreeItemModel(int index, string title, string status)
	{
		Index = index;
		Title = title;
		Status = status;
	}
}
