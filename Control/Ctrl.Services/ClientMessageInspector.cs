using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Dispatcher;
using Models.Models.Core;

namespace Controls.Services;

public class ClientMessageInspector : IClientMessageInspector
{
	private UserModel _user;

	public ClientMessageInspector(UserModel user)
	{
		_user = user;
	}

	public object BeforeSendRequest(ref Message request, IClientChannel channel)
	{
		if (_user != null)
		{
			request.Headers.Add(MessageHeader.CreateHeader("guid", "apc_ns", _user.Id));
			request.Headers.Add(MessageHeader.CreateHeader("siteid", "apc_ns", _user.SiteId));
			request.Headers.Add(MessageHeader.CreateHeader("token", "apc_ns", _user.Token));
		}
		return null;
	}

	public void AfterReceiveReply(ref Message reply, object correlationState)
	{
	}
}
