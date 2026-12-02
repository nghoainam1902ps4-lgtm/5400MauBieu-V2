using System;
using Models.Models.Core;

namespace Controls.Security;

public interface IUserValidation
{
	ResponseModel Validate(int SiteId, Guid userId, string token);
}
