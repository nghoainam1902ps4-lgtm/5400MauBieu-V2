using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Description;
using System.ServiceModel.Dispatcher;

namespace Controls.Attributes;

public class SecurityAttribute : Attribute, IServiceBehavior
{
	public void AddBindingParameters(ServiceDescription serviceDescription, ServiceHostBase serviceHostBase, Collection<ServiceEndpoint> endpoints, BindingParameterCollection bindingParameters)
	{
	}

	public void ApplyDispatchBehavior(ServiceDescription serviceDescription, ServiceHostBase serviceHostBase)
	{
		IParameterInspector item = new SecurityInspector();
		foreach (ChannelDispatcher channelDispatcher in serviceHostBase.ChannelDispatchers)
		{
			foreach (EndpointDispatcher endpoint in channelDispatcher.Endpoints)
			{
				foreach (DispatchOperation item2 in (IEnumerable<DispatchOperation>)endpoint.DispatchRuntime.Operations)
				{
					if (!item2.ParameterInspectors.Contains(new FreeAccessInspector()))
					{
						item2.ParameterInspectors.Add(item);
					}
				}
			}
		}
	}

	public void Validate(ServiceDescription serviceDescription, ServiceHostBase serviceHostBase)
	{
	}
}
