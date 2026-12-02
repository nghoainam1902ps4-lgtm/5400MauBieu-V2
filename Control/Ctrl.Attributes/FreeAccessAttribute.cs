using System;
using System.ServiceModel.Channels;
using System.ServiceModel.Description;
using System.ServiceModel.Dispatcher;

namespace Controls.Attributes;

public class FreeAccessAttribute : Attribute, IOperationBehavior
{
	public void AddBindingParameters(OperationDescription operationDescription, BindingParameterCollection bindingParameters)
	{
	}

	public void ApplyClientBehavior(OperationDescription operationDescription, ClientOperation clientOperation)
	{
	}

	public void ApplyDispatchBehavior(OperationDescription operationDescription, DispatchOperation dispatchOperation)
	{
		IParameterInspector parameterInspector = null;
		foreach (IParameterInspector parameterInspector2 in dispatchOperation.ParameterInspectors)
		{
			if (parameterInspector2 is SecurityInspector)
			{
				parameterInspector = parameterInspector2;
			}
		}
		if (parameterInspector != null)
		{
			dispatchOperation.ParameterInspectors.Remove(parameterInspector);
		}
	}

	public void Validate(OperationDescription operationDescription)
	{
	}
}
