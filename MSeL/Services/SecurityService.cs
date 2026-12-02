using System;
using System.Security;
using System.ServiceModel;
using System.ServiceModel.Channels;
using Models.Models.Core;

namespace MSel;

public class SecurityService : BaseService
{
	private UserModel _currentUser;

	protected UserModel GetUser()
	{
		if (_currentUser == null)
		{
			string ns = "apc_ns";
			MessageHeaders incomingMessageHeaders = OperationContext.Current.IncomingMessageHeaders;
			if (incomingMessageHeaders.FindHeader("guid", ns) <= -1 || incomingMessageHeaders.FindHeader("siteid", ns) <= -1)
			{
				throw new SecurityException("Access denied!");
			}
			Guid header = incomingMessageHeaders.GetHeader<Guid>("guid", ns);
			int header2 = incomingMessageHeaders.GetHeader<int>("siteid", ns);
			_currentUser = new UserModel
			{
				Id = header,
				SiteId = header2
			};
		}
		return _currentUser;
	}
}
