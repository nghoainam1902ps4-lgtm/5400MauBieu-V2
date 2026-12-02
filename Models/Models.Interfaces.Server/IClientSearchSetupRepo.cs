using Models.Models.Core;

namespace Models.Interfaces.Server;

public interface IClientSearchSetupRepo
{
	void AddSearchAttributeIfNotExists(UserModel user);
}
