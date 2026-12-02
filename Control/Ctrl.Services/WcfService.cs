using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Xml;
using Models.Interfaces.Core;
using Models.Models.Core;

namespace Controls.Services;

public class WcfService<IService> where IService : class
{
	private class ClientService<TChannel> : ClientBase<TChannel> where TChannel : class
	{
		public ClientService(Binding binding, EndpointAddress remoteAddress)
			: base(binding, remoteAddress)
		{
			base.ChannelFactory.Faulted += ChannelFactory_Faulted;
		}

		private void ChannelFactory_Faulted(object sender, EventArgs e)
		{
			// Ném exception trong event handler (có thể ở luồng nền) làm sập ứng dụng; chỉ ghi log,
			// ChannelFactory lỗi sẽ được tạo lại ở lần truy cập Channel kế tiếp.
			ApcLog.Logger.Error("WCF channel factory faulted");
		}
	}

	private ClientService<IService> _service;

	private readonly string _uri;

	private readonly UserModel _user;

	private IService _channel;

	private readonly object _channelLock = new object();

	/// <summary>Dùng lại một kênh; chỉ tạo kênh mới khi kênh cũ bị lỗi/đóng (trước đây mỗi lần truy cập tạo một kênh và không đóng).</summary>
	public IService Channel
	{
		get
		{
			lock (_channelLock)
			{
				if (_service.ChannelFactory.State == CommunicationState.Faulted || _service.ChannelFactory.State == CommunicationState.Closed)
				{
					// ChannelFactory đã lỗi thì CreateChannel() sẽ ném lỗi: tạo lại cả ClientService.
					_service.Abort();
					_service = CreateService();
					_channel = null;
				}
				ICommunicationObject communicationObject = _channel as ICommunicationObject;
				if (communicationObject == null || communicationObject.State == CommunicationState.Faulted || communicationObject.State == CommunicationState.Closed || communicationObject.State == CommunicationState.Closing)
				{
					if (communicationObject != null)
					{
						communicationObject.Abort();
					}
					_channel = _service.ChannelFactory.CreateChannel();
				}
				return _channel;
			}
		}
	}

	private static BasicHttpBinding CreateBinding(string uri)
	{
		// Bật mã hoá kênh (TLS) khi máy chủ dùng https; trước đây luôn SecurityMode.None.
		BasicHttpSecurityMode mode = ((uri != null && uri.StartsWith("https://", StringComparison.OrdinalIgnoreCase)) ? BasicHttpSecurityMode.Transport : BasicHttpSecurityMode.None);
		return new BasicHttpBinding(mode)
		{
			MaxReceivedMessageSize = 2147483647L,
			OpenTimeout = new TimeSpan(0, 10, 0),
			CloseTimeout = new TimeSpan(0, 10, 0),
			ReceiveTimeout = new TimeSpan(0, 10, 0),
			SendTimeout = new TimeSpan(0, 10, 0),
			ReaderQuotas = new XmlDictionaryReaderQuotas
			{
				MaxDepth = int.MaxValue,
				MaxArrayLength = int.MaxValue,
				MaxBytesPerRead = int.MaxValue,
				MaxNameTableCharCount = int.MaxValue,
				MaxStringContentLength = int.MaxValue
			}
		};
	}

	private ClientService<IService> CreateService()
	{
		ClientService<IService> clientService = new ClientService<IService>(CreateBinding(_uri), new EndpointAddress(_uri));
		if (_user != null)
		{
			clientService.Endpoint.Behaviors.Add(new ClientEndpointBehavior(_user));
		}
		return clientService;
	}

	public WcfService(string uri)
	{
		_uri = uri;
		_service = CreateService();
	}

	public WcfService(string uri, UserModel user)
	{
		_uri = uri;
		_user = user;
		_service = CreateService();
	}
}
