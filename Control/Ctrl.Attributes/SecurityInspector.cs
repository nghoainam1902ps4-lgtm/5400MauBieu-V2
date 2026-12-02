using System;
using System.Security;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Dispatcher;
using Controls.Security;
using Ninject;
using Ninject.Parameters;
using Models.Helpers;

namespace Controls.Attributes;

public class SecurityInspector : IParameterInspector
{
	public void AfterCall(string operationName, object[] outputs, object returnValue, object correlationState)
	{
	}

	public object BeforeCall(string operationName, object[] inputs)
	{
		bool flag = false;
		string ns = "apc_ns";
		MessageHeaders incomingMessageHeaders = OperationContext.Current.IncomingMessageHeaders;
		if (incomingMessageHeaders.FindHeader("guid", ns) > -1 && incomingMessageHeaders.FindHeader("token", ns) > -1 && incomingMessageHeaders.FindHeader("siteid", ns) > -1)
		{
			Guid header = incomingMessageHeaders.GetHeader<Guid>("guid", ns);
			int header2 = incomingMessageHeaders.GetHeader<int>("siteid", ns);
			string header3 = incomingMessageHeaders.GetHeader<string>("token", ns);
			if (header3 != null)
			{
				flag = MauBieuIoc.Kernel.Get<IUserValidation>(new IParameter[0]).Validate(header2, header, header3).IsSuccess;
			}
		}
		if (!flag)
		{
			throw new SecurityException("Access denied!");
		}
		return null;
	}
}
