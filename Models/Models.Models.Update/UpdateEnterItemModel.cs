namespace Models.Models.Update;

public class UpdateEnterItemModel
{
	public int Index { get; set; }

	public string Title { get; set; }

	public string Status { get; set; }

	public UpdateEnterItemModel Clone()
	{
		return (UpdateEnterItemModel)MemberwiseClone();
	}

	public UpdateEnterItemModel()
	{
	}

	public UpdateEnterItemModel(int index, string title, string status)
	{
		Index = index;
		Title = title;
		Status = status;
	}
}
