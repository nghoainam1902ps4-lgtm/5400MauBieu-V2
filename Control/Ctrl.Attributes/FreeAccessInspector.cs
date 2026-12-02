using System.ServiceModel.Dispatcher;

namespace Controls.Attributes;

public class FreeAccessInspector : IParameterInspector
{
	public void AfterCall(string operationName, object[] outputs, object returnValue, object correlationState)
	{
	}

	public object BeforeCall(string operationName, object[] inputs)
	{
		return null;
	}
}
