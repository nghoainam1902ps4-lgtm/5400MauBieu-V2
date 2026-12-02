using System.Collections.Generic;
using Models.Entities;

namespace Models.Models.Update;

public class UpdateClientDataModel
{
	public bool IsSuccess { get; set; }

	public List<ClientAssetAttributeValueEntity> Client_AssetAttributeValues { get; set; }

	public List<ClientAssetEntity> Client_Assets { get; set; }

	public List<ClientAttributeValueEntity> Client_AttributeValues { get; set; }

	public List<ClientInfoEntity> Client_ClientInfo { get; set; }
}
