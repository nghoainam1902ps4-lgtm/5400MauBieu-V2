using System.ServiceModel;

namespace Models.Interfaces.Main;

[ServiceContract]
public interface IConnectService
{
	[OperationContract]
	bool TestConnect();
}
