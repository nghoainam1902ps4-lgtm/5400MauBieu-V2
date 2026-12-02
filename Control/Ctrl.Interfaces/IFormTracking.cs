namespace Controls.Interfaces;

public interface IFormTracking
{
	bool HasChange { get; set; }

	bool IsClose { get; set; }

	bool SaveData();

	void BringToFront();
}
