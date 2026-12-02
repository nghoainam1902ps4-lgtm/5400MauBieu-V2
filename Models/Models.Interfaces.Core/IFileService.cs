using System;
using System.ServiceModel;

namespace Models.Interfaces.Core;

[ServiceContract]
public interface IFileService
{
	[OperationContract]
	byte[] Download(Guid guid);
}
