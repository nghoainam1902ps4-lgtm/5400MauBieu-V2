namespace Models.Interfaces.Core;

public interface IUpdateConfig
{
	string FileUpdateVersion { get; set; }

	string FileUpdateTime { get; set; }

	string FileUpdateCustom { get; set; }
}
