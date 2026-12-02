using System;
using System.Collections.ObjectModel;
using System.IdentityModel.Policy;
using System.ServiceModel;
using System.ServiceModel.Channels;

namespace Controls.Security;

public class AuthorizationManager : ServiceAuthenticationManager
{
	public override ReadOnlyCollection<IAuthorizationPolicy> Authenticate(ReadOnlyCollection<IAuthorizationPolicy> authPolicy, Uri listenUri, ref Message message)
	{
		MessageHeaders incomingMessageHeaders = OperationContext.Current.IncomingMessageHeaders;
		int num = incomingMessageHeaders.FindHeader("user_id", "apc_ns");
		if (num > -1)
		{
			incomingMessageHeaders.GetHeader<Guid>(num);
		}
		return base.Authenticate(authPolicy, listenUri, ref message);
	}
}
