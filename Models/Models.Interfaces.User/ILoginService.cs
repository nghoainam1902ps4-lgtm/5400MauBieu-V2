using System;
using System.ServiceModel;
using User.Domains.Models;

namespace Models.Interfaces.User;

[ServiceContract]
public interface ILoginService
{
	[OperationContract]
	LoginResponseModel Login(string userName, string password);

	[OperationContract]
	void Logout(int siteId, Guid userId, string token);
}
