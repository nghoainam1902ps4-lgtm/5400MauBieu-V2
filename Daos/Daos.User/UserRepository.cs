using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using Controls.Licenses;
using Dapper;
using Dapper.Contrib.Extensions;
using Models.Entities;
using Models.Enums;
using Models.Helpers;
using Models.Interfaces.Server;
using Models.Interfaces.User;
using Models.Models.Core;
using Models.Models.User;
using Models.ResourceFiles.Messages;
using Models.ResourceFiles.User;
using User.Domains.Models;

namespace Daos.User;

public class UserRepository : BaseRepository, IUserRepository
{
	private string dicAvatar = "Avatars/";

	public UserRepository(IConnection connection)
		: base(connection)
	{
	}

	public bool HasAdmin()
	{
		using IDbConnection cnn = OpenDb();
		return cnn.QueryFirstOrDefault<int?>("\r\n                select 1 from Users_Users limit 1", null, null, null, null) == 1;
	}

	public bool ValidateToken(int siteId, Guid userId, string token)
	{
		using IDbConnection cnn = OpenDb();
		return cnn.QueryFirstOrDefault<User_LoginEntity>("\r\n                select ul.* \r\n                from Users_Login ul\r\n                where ul.SiteId = @p0 and ul.UserId = @p1 and ul.Token = @p2\r\n                limit 1\r\n            ", new
		{
			p0 = siteId,
			p1 = userId,
			p2 = token
		}, null, null, null) != null;
	}

	public ResponseModel<UserInfoModel> ValidateLogin(LoginModel model)
	{
		ResponseModel<UserInfoModel> responseModel = new ResponseModel<UserInfoModel>();
		using (IDbConnection dbConnection = OpenDb())
		{
			User_UserEntity user_UserEntity = dbConnection.QueryFirstOrDefault<User_UserEntity>("\r\n                select u.* from Users_Users u\r\n                where u.SiteId = @p0 and u.UserName = @p1\r\n                limit 1\r\n            ", new
			{
				p0 = model.SiteId,
				p1 = model.UserName
			}, null, null, null);
			bool needsUpgrade = false;
			if (user_UserEntity != null && !SecurityHelper.VerifyPassword(model.Password, user_UserEntity.Password, out needsUpgrade))
			{
				user_UserEntity = null;
			}
			if (user_UserEntity != null && needsUpgrade)
			{
				// Nâng cấp hash SHA-256 cũ lên PBKDF2 khi đăng nhập đúng.
				user_UserEntity.Password = SecurityHelper.HashPassword(model.Password);
				dbConnection.Update(user_UserEntity, null, null);
			}
			if (user_UserEntity != null)
			{
				if (user_UserEntity.IsLocked == true)
				{
					responseModel.Status = Status.Fail;
					responseModel.Message = UserRes.UserLocked;
				}
				else
				{
					dbConnection.Execute("\r\n                        DELETE from Users_Login WHERE UserId=@p0 and SiteId=@p1\r\n                    ", new
					{
						p0 = user_UserEntity.Id,
						p1 = user_UserEntity.SiteId
					}, null, null, null);
					UserInfoModel userInfoModel = new UserInfoModel
					{
						Id = user_UserEntity.Id,
						SiteId = user_UserEntity.SiteId,
						UserName = user_UserEntity.UserName,
						FullName = (user_UserEntity.FullName ?? user_UserEntity.UserName),
						Token = SecurityHelper.RandomString(20, includeNumber: true)
					};
					IEnumerable<string> source = dbConnection.Query<string>("\r\n                        select p.Code\r\n                        from Users_Users u \r\n\t                        inner join Users_Roles r on u.RoleId = r.Id\r\n\t                        inner join Users_RolePermissions rp on r.Id = rp.RoleId\r\n\t                        inner join Users_Permissions p on rp.PermissionId = p.Id\r\n                        where u.SiteId = @p0 and u.Id = @p1\r\n                    ", new
					{
						p0 = user_UserEntity.SiteId,
						p1 = user_UserEntity.Id
					}, null, buffered: true, null, null);
					userInfoModel.Permissions = source.ToArray();
					User_LoginEntity entityToInsert = new User_LoginEntity
					{
						UserId = user_UserEntity.Id,
						CreatedBy = user_UserEntity.Id,
						Id = Guid.NewGuid(),
						SiteId = user_UserEntity.SiteId,
						Token = userInfoModel.Token,
						CreatedTime = DateTime.Now
					};
					dbConnection.Insert(entityToInsert, null, null);
					responseModel.Data = userInfoModel;
					responseModel.Status = Status.Success;
				}
			}
			else
			{
				responseModel.Status = Status.Fail;
				responseModel.Message = Res_ValidationMessage.InvalidInfo;
			}
		}
		return responseModel;
	}

	public void Logout(LogoutModel logoutModel)
	{
		if (logoutModel == null)
		{
			return;
		}
		using IDbConnection dbConnection = OpenDb();
		User_LoginEntity user_LoginEntity = dbConnection.QueryFirstOrDefault<User_LoginEntity>("\r\n                    select * from Users_Login\r\n                    where UserId = @p0 and SiteId = @p1 and Token = @p2\r\n                    limit 1\r\n                ", new
		{
			p0 = logoutModel.UserId,
			p1 = logoutModel.SiteId,
			p2 = logoutModel.Token
		}, null, null, null);
		if (user_LoginEntity != null)
		{
			dbConnection.Delete(user_LoginEntity, null, null);
		}
	}

	public List<UserListItemModel> GetUesrs(UserModel user)
	{
		using IDbConnection cnn = OpenDb();
		return cnn.Query<UserListItemModel>("\r\n                select u.*, r.Title as Role\r\n                from Users_Users u inner join Users_Roles r on u.RoleId = r.Id\r\n                where u.SiteId = @p0 \r\n                order by u.CreatedTime asc\r\n            ", new
		{
			p0 = user.SiteId
		}, null, buffered: true, null, null).ToList();
	}

	public ResponseModel<byte[]> LoadAvatar(UserChatModel user)
	{
		ResponseModel<byte[]> responseModel = new ResponseModel<byte[]>();
		string path = dicAvatar + user.Id.ToString().ToLower();
		if (File.Exists(path))
		{
			responseModel.Data = File.ReadAllBytes(path);
		}
		return responseModel;
	}

	public ResponseModel<byte[]> LoadThumnailAvatar(UserChatModel user)
	{
		ResponseModel<byte[]> responseModel = new ResponseModel<byte[]>();
		string text = dicAvatar + user.Id.ToString().ToLower();
		text += "_Thumnail";
		if (File.Exists(text))
		{
			responseModel.Data = File.ReadAllBytes(text);
		}
		return responseModel;
	}

	public ResponseModel<byte[]> UpdateAvatar(UserChatModel user, byte[] dataImage, byte[] thumnailImage)
	{
		ResponseModel<byte[]> responseModel = new ResponseModel<byte[]>();
		if (!Directory.Exists(dicAvatar))
		{
			Directory.CreateDirectory(dicAvatar);
		}
		string text = dicAvatar + user.Id.ToString().ToLower();
		string path = text + "_Thumnail";
		if (dataImage.Length > 2097152 || thumnailImage.Length > 2097152)
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = UserRes.BigFileError;
			return responseModel;
		}
		File.WriteAllBytes(text, dataImage);
		File.WriteAllBytes(path, thumnailImage);
		responseModel.Data = thumnailImage;
		responseModel.Status = Status.Success;
		responseModel.Message = UserRes.SaveSuccess;
		return responseModel;
	}

	public List<RoleModel> GetRoles(UserModel user)
	{
		using IDbConnection cnn = OpenDb();
		return cnn.Query<RoleModel>("\r\n                select ur.Id, ur.Title, count(uu.Id) as UserTotal\r\n                from Users_Roles ur left join Users_Users uu on ur.Id = uu.RoleId\r\n                where ur.SiteId = @p0\r\n                group by ur.Id, ur.Title, ur.CreatedTime\r\n                order by ur.CreatedTime\r\n            ", new
		{
			p0 = user.SiteId
		}, null, buffered: true, null, null).ToList();
	}

	public ResponseModel AddUser(UserModel user, User_UserAddModel model)
	{
		ResponseModel responseModel = new ResponseModel();
		using (IDbConnection dbConnection = OpenDb())
		{
			if (dbConnection.Query<int?>("\r\n                select 1 from Users_Users\r\n                where SiteId  =@p0\r\n            ", new
			{
				p0 = user.SiteId
			}, null, buffered: true, null, null).Count() >= License_MB.Info.Users)
			{
				responseModel.Status = Status.Fail;
				responseModel.Message = UserRes.CantAddUser;
			}
			else
			{
				dynamic val = dbConnection.QueryFirstOrDefault("\r\n                    select 1 from Users_Users\r\n                    where SiteId = @p0 and UserName = @p1\r\n                    limit 1\r\n                ", new
				{
					p0 = user.SiteId,
					p1 = model.UserName
				}, null, null, null);
				if (val == 1)
				{
					responseModel.Status = Status.Existed;
					responseModel.Message = UserRes.UserExisted;
				}
				else
				{
					User_UserEntity user_UserEntity = new User_UserEntity
					{
						CreatedBy = user.Id,
						Id = Guid.NewGuid(),
						SiteId = user.SiteId,
						RoleId = model.RoleId,
						CreatedTime = DateTime.Now,
						UserName = model.UserName,
						IsLocked = !model.IsActive,
						Password = SecurityHelper.HashPassword(model.Password)
					};
					dbConnection.Insert(user_UserEntity, null, null);
					if (model.UserInfo != null)
					{
						foreach (User_UserInfoModel item in model.UserInfo)
						{
							dbConnection.Insert(new Info_PersonalEntity
							{
								Id = Guid.NewGuid(),
								SiteId = user.SiteId,
								CreatedBy = user_UserEntity.Id,
								Value = item.Value,
								RefId = item.RefId,
								CreatedTime = DateTime.Now
							}, null, null);
						}
					}
					if (model.GeneralInfo != null)
					{
						foreach (User_GeneralInfoModel item2 in model.GeneralInfo)
						{
							dbConnection.Insert(new Info_GeneralEntity
							{
								Id = Guid.NewGuid(),
								SiteId = user.SiteId,
								CreatedBy = user_UserEntity.Id,
								Value = item2.Value,
								RefId = item2.RefId,
								CreatedTime = DateTime.Now
							}, null, null);
						}
					}
					responseModel.Status = Status.Success;
					responseModel.Message = Res_Messages.UpdateSuccess;
				}
			}
		}
		return responseModel;
	}

	public ResponseModel DeleteUser(UserModel user, Guid id)
	{
		ResponseModel responseModel = new ResponseModel();
		using (IDbConnection cnn = OpenDb())
		{
			User_UserEntity user_UserEntity = cnn.QueryFirstOrDefault<User_UserEntity>("\r\n                select * from Users_Users\r\n                where Id = @p0 and SiteId = @p1\r\n                limit 1\r\n            ", new
			{
				p0 = id,
				p1 = user.SiteId
			}, null, null, null);
			if (user_UserEntity == null)
			{
				responseModel.Status = Status.NotFound;
				responseModel.Message = Res_ValidationMessage.NotFoundData;
			}
			else if (user_UserEntity.UserName.ToLower() == "admin")
			{
				responseModel.Status = Status.Fail;
				responseModel.Message = UserRes.CantDeleteAdmin;
			}
			else
			{
				// Phương án của các tab danh sách sắp bị xoá theo người dùng (tab nằm trong hồ sơ của người khác vẫn còn hồ sơ).
				Daos.PhuongAn.PhuongAnSchema.DeleteInstancesOfUserAssets(cnn, null, user_UserEntity.SiteId, user_UserEntity.Id);
				cnn.Execute("\r\n                        delete from Users_Users where SiteId = @p0 and Id = @p1;\r\n                        delete from Info_Generals where SiteId = @p0 and CreatedBy = @p1;\r\n                        delete from Info_Personals where SiteId = @p0 and CreatedBy = @p1;\r\n                        delete from Utility_Notes where SiteId = @p0 and CreatedBy = @p1;\r\n                        delete from Client_AssetAttributeValues where SiteId = @p0 and CreatedBy = @p1;\r\n                        delete from Client_Assets where SiteId = @p0 and CreatedBy = @p1;\r\n                        delete from Client_AttributeValues where SiteId = @p0 and CreatedBy = @p1;\r\n                        delete from Client_ClientInfo where SiteId = @p0 and CreatedBy = @p1;\r\n                    ", new
				{
					p0 = user_UserEntity.SiteId,
					p1 = user_UserEntity.Id
				}, null, null, null);
				Daos.PhuongAn.PhuongAnSchema.DeleteOrphanInstances(cnn);
			}
		}
		return responseModel;
	}

	public ResponseModel DeleteRole(UserModel user, Guid id)
	{
		ResponseModel responseModel = new ResponseModel();
		using (IDbConnection dbConnection = OpenDb())
		{
			User_RoleEntity user_RoleEntity = dbConnection.Get<User_RoleEntity>(id, null, null);
			if (user_RoleEntity == null)
			{
				responseModel.Status = Status.NotFound;
				responseModel.Message = Res_ValidationMessage.NotFoundData;
			}
			else if (user_RoleEntity.Title.ToLower() == "admin")
			{
				responseModel.Status = Status.Fail;
				responseModel.Message = UserRes.CantDeleteAdminRole;
			}
			else
			{
				dbConnection.Execute("\r\n                        Delete from Users_Roles where SiteId = @p0 and Id = @p1;\r\n                        Delete from Users_RolePermissions where SiteId = @p0 and RoleId = @p1;\r\n                        Update Users_Users set RoleId = NULL where SiteId = @p0 and RoleId = @p1;\r\n                    ", new
				{
					p0 = user.SiteId,
					p1 = id
				}, null, null, null);
				responseModel.Message = Res_Messages.DeleteSuccess;
			}
		}
		return responseModel;
	}

	public ResponseModel AddRole(UserModel user, User_RoleAddModel model)
	{
		ResponseModel responseModel = new ResponseModel();
		using (IDbConnection dbConnection = OpenDb())
		{
			User_RoleEntity user_RoleEntity = dbConnection.QueryFirstOrDefault<User_RoleEntity>("\r\n                select * from Users_Roles\r\n                where SiteId = @p0 and Title = @p1\r\n                limit 1\r\n            ", new
			{
				p0 = user.SiteId,
				p1 = model.Title
			}, null, null, null);
			if (user_RoleEntity != null)
			{
				responseModel.Status = Status.Existed;
				responseModel.Message = Res_ValidationMessage.MustBeUniqueInfo;
			}
			else
			{
				user_RoleEntity = new User_RoleEntity
				{
					CreatedBy = user.Id,
					Title = model.Title,
					Id = Guid.NewGuid(),
					SiteId = user.SiteId,
					CreatedTime = DateTime.Now
				};
				foreach (Guid permissionId in model.PermissionIds)
				{
					dbConnection.Insert(new User_RolePermissionEntity
					{
						Id = Guid.NewGuid(),
						CreatedBy = user.Id,
						SiteId = user.SiteId,
						RoleId = user_RoleEntity.Id,
						CreatedTime = DateTime.Now,
						PermissionId = permissionId
					}, null, null);
				}
				dbConnection.Insert(user_RoleEntity, null, null);
				responseModel.Message = Res_Messages.UpdateSuccess;
			}
		}
		return responseModel;
	}

	public User_RoleEditModel GetUpdateRole(UserModel user, Guid roleId)
	{
		User_RoleEditModel user_RoleEditModel = null;
		using (IDbConnection dbConnection = OpenDb())
		{
			User_RoleEntity user_RoleEntity = dbConnection.Get<User_RoleEntity>(roleId, null, null);
			if (user_RoleEntity != null)
			{
				user_RoleEditModel = new User_RoleEditModel
				{
					Id = user_RoleEntity.Id,
					Title = user_RoleEntity.Title
				};
				user_RoleEditModel.PermissionIds = dbConnection.Query<Guid>("\r\n                    select rp.PermissionId \r\n                    from Users_RolePermissions rp\r\n                    where rp.SiteId = @p0 and rp.RoleId = @p1\r\n                ", new
				{
					p0 = user.SiteId,
					p1 = roleId
				}, null, buffered: true, null, null).ToList();
			}
		}
		return user_RoleEditModel;
	}

	public ResponseModel UpdateRole(UserModel user, User_RoleEditModel model)
	{
		ResponseModel responseModel = new ResponseModel();
		using (IDbConnection dbConnection = OpenDb())
		{
			User_RoleEntity user_RoleEntity = dbConnection.Get<User_RoleEntity>(model.Id, null, null);
			if (user_RoleEntity != null)
			{
				if (dbConnection.QueryFirstOrDefault<int?>("\r\n                    select 1 from Users_Roles\r\n                    where SiteId = @p0 and Id <> @p1 and Title = @p2\r\n                    limit 1\r\n                ", new
				{
					p0 = user.SiteId,
					p1 = model.Id,
					p2 = model.Title
				}, null, null, null) != 1)
				{
					if (user_RoleEntity.Title.ToLower() == "admin" && model.Title.ToLower() != "admin")
					{
						responseModel.Status = Status.Fail;
						responseModel.Message = UserRes.CantChangeAdminRoleName;
					}
					else
					{
						user_RoleEntity.Title = model.Title;
						user_RoleEntity.UpdatedTime = DateTime.Now;
						if (model.PermissionIds != null)
						{
							dbConnection.Execute("\r\n                                delete from Users_RolePermissions where SiteId = @p0 and RoleId = @p1\r\n                            ", new
							{
								p0 = user.SiteId,
								p1 = model.Id
							}, null, null, null);
							foreach (Guid item in model.PermissionIds.Distinct())
							{
								dbConnection.Insert(new User_RolePermissionEntity
								{
									Id = Guid.NewGuid(),
									CreatedBy = user.Id,
									SiteId = user.SiteId,
									RoleId = user_RoleEntity.Id,
									CreatedTime = DateTime.Now,
									UpdatedTime = DateTime.Now,
									PermissionId = item
								}, null, null);
							}
							responseModel.Message = Res_Messages.UpdateSuccess;
						}
					}
				}
				else
				{
					responseModel.Status = Status.Existed;
					responseModel.Message = Res_ValidationMessage.MustBeUniqueInfo;
				}
			}
			else
			{
				responseModel.Status = Status.NotFound;
				responseModel.Message = Res_ValidationMessage.NotFoundData;
			}
		}
		return responseModel;
	}

	public User_UserEditModel GetUpdateUser(UserModel user, Guid userId)
	{
		User_UserEditModel result = null;
		using (IDbConnection cnn = OpenDb())
		{
			User_UserEntity user_UserEntity = cnn.QueryFirstOrDefault<User_UserEntity>("\r\n                select * from Users_Users\r\n                where SiteId = @p0 and Id = @p1\r\n                limit 1\r\n            ", new
			{
				p0 = user.SiteId,
				p1 = userId
			}, null, null, null);
			if (user_UserEntity != null)
			{
				result = new User_UserEditModel
				{
					Id = user_UserEntity.Id,
					RoleId = user_UserEntity.RoleId,
					UserName = user_UserEntity.UserName,
					IsActive = (user_UserEntity.IsLocked != true)
				};
			}
		}
		return result;
	}

	public ResponseModel UpdateUser(UserModel user, User_UserEditModel model)
	{
		ResponseModel responseModel = new ResponseModel();
		using (IDbConnection dbConnection = OpenDb())
		{
			User_UserEntity user_UserEntity = dbConnection.QueryFirstOrDefault<User_UserEntity>("\r\n                select * from Users_Users\r\n                where SiteId = @p0 and Id = @p1\r\n                limit 1\r\n            ", new
			{
				p0 = user.SiteId,
				p1 = model.Id
			}, null, null, null);
			if (user_UserEntity != null)
			{
				if (dbConnection.QueryFirstOrDefault<int?>("\r\n                    select 1 from Users_Users\r\n                    where  SiteId = @p0 and Id <> @p1 and UserName = @p2\r\n                    limit 1\r\n                ", new
				{
					p0 = user.SiteId,
					p1 = model.Id,
					p2 = model.UserName
				}, null, null, null) == 1)
				{
					responseModel.Status = Status.Existed;
					responseModel.Message = Res_ValidationMessage.MustBeUniqueInfo;
				}
				else if (user_UserEntity.UserName.ToLower() == "admin" && model.UserName.ToLower() != "admin")
				{
					responseModel.Status = Status.Fail;
					responseModel.Message = UserRes.CantChangeAdminName;
				}
				else
				{
					user_UserEntity.RoleId = model.RoleId;
					user_UserEntity.UserName = model.UserName;
					user_UserEntity.UpdatedTime = DateTime.Now;
					user_UserEntity.IsLocked = !model.IsActive;
					if (model.UserInfo != null)
					{
						dbConnection.Execute("\r\n                                delete from Info_Personals \r\n                                where SiteId = @p0 and CreatedBy = @p1\r\n                            ", new
						{
							p0 = user_UserEntity.SiteId,
							p1 = user_UserEntity.Id
						}, null, null, null);
						foreach (User_UserInfoModel item in model.UserInfo)
						{
							dbConnection.Insert(new Info_PersonalEntity
							{
								Id = Guid.NewGuid(),
								Value = item.Value,
								RefId = item.RefId,
								CreatedBy = user_UserEntity.Id,
								CreatedTime = DateTime.Now,
								UpdatedTime = DateTime.Now,
								SiteId = user_UserEntity.SiteId
							}, null, null);
						}
					}
					if (model.GeneralInfo != null)
					{
						dbConnection.Execute("\r\n                                delete from Info_Generals \r\n                                where SiteId = @p0 and CreatedBy = @p1\r\n                            ", new
						{
							p0 = user_UserEntity.SiteId,
							p1 = user_UserEntity.Id
						}, null, null, null);
						foreach (User_GeneralInfoModel item2 in model.GeneralInfo)
						{
							dbConnection.Insert(new Info_GeneralEntity
							{
								Id = Guid.NewGuid(),
								Value = item2.Value,
								RefId = item2.RefId,
								CreatedBy = user_UserEntity.Id,
								CreatedTime = DateTime.Now,
								UpdatedTime = DateTime.Now,
								SiteId = user_UserEntity.SiteId
							}, null, null);
						}
					}
					responseModel.Status = Status.Success;
					responseModel.Message = Res_Messages.UpdateSuccess;
				}
			}
			else
			{
				responseModel.Status = Status.NotFound;
				responseModel.Message = Res_ValidationMessage.NotFoundData;
			}
		}
		return responseModel;
	}

	public ResponseModel ChangePassword(UserModel user, User_ChangePassword model)
	{
		ResponseModel responseModel = new ResponseModel();
		using (IDbConnection dbConnection = OpenDb())
		{
			if (dbConnection.QueryFirstOrDefault<int?>("\r\n                select 1 from Users_Login\r\n                where SiteId = @p0 and UserId = @p1 and Token = @p2\r\n                limit 1\r\n            ", new
			{
				p0 = user.SiteId,
				p1 = user.Id,
				p2 = user.Token
			}, null, null, null) == 1)
			{
				User_UserEntity user_UserEntity = dbConnection.QueryFirstOrDefault<User_UserEntity>("\r\n                    select * from Users_Users\r\n                    where Id = @p0\r\n                    limit 1\r\n                ", new
				{
					p0 = user.Id
				}, null, null, null);
				if (user_UserEntity != null && !SecurityHelper.VerifyPassword(model.CurrentPassword, user_UserEntity.Password, out var _))
				{
					user_UserEntity = null;
				}
				if (user_UserEntity != null)
				{
					user_UserEntity.UpdatedTime = DateTime.Now;
					user_UserEntity.Password = SecurityHelper.HashPassword(model.NewPassword);
					dbConnection.Update(user_UserEntity, null, null);
					responseModel.Status = Status.Success;
					responseModel.Message = Res_Messages.UpdateSuccess;
				}
				else
				{
					responseModel.Status = Status.Fail;
					responseModel.Message = UserRes.IncorrectCurrentPassword;
				}
			}
			else
			{
				responseModel.Status = Status.Fail;
				responseModel.Message = Res_Warning.SystemError;
			}
		}
		return responseModel;
	}

	public ResponseModel ResetPassword(UserModel user, User_ResetPassword model)
	{
		ResponseModel responseModel = new ResponseModel();
		string hashPassword = SecurityHelper.HashPassword(model.Password);
		using (IDbConnection dbConnection = OpenDb())
		{
			User_UserEntity user_UserEntity = dbConnection.QueryFirstOrDefault<User_UserEntity>("\r\n                select * from Users_Users\r\n                where SiteId = @p0 and UserName = @p1\r\n                limit 1\r\n            ", new
			{
				p0 = user.SiteId,
				p1 = model.UserName
			}, null, null, null);
			if (user_UserEntity != null)
			{
				user_UserEntity.UpdatedTime = DateTime.Now;
				user_UserEntity.Password = hashPassword;
				dbConnection.Update(user_UserEntity, null, null);
				responseModel.Status = Status.Success;
			}
			else
			{
				responseModel.Status = Status.Fail;
				responseModel.Message = Res_ValidationMessage.NotFoundData;
			}
		}
		return responseModel;
	}

	public List<PermissonTreeItemModel> GetManagePermissions(UserModel user)
	{
		List<PermissonTreeItemModel> list = new List<PermissonTreeItemModel>();
		using IDbConnection cnn = OpenDb();
		foreach (Template_GroupEntityExModel item in cnn.Query<Template_GroupEntityExModel>("\r\n                select tg.*, up.Id as PermissionId from Template_Groups tg \r\n\t                inner join Users_Permissions up on tg.Permission = up.Code\r\n                where tg.SiteId = @p0\r\n                order by tg.Position asc\r\n            ", new
		{
			p0 = user.SiteId
		}, null, buffered: true, null, null))
		{
			list.Add(new PermissonTreeItemModel
			{
				Title = item.Title,
				PermissionId = item.PermissionId
			});
		}
		List<Menu_MenuEntityExModel> source = cnn.Query<Menu_MenuEntityExModel>("\r\n                select m.*, p.Id as PermissionId\r\n                from Menu_Menus m inner join Users_Permissions p on m.Permission = p.Code\r\n                where m.SiteId = @p0 \r\n            ", new
		{
			p0 = user.SiteId
		}, null, buffered: true, null, null).ToList();
		foreach (Menu_MenuEntityExModel menu in from m in source
			where !m.ParrentId.HasValue
			orderby m.Position
			select m)
		{
			PermissonTreeItemModel permissonTreeItemModel = new PermissonTreeItemModel
			{
				Title = menu.Title,
				PermissionId = menu.PermissionId,
				SubMenus = new List<PermissonTreeItemModel>()
			};
			foreach (Menu_MenuEntityExModel item2 in from m in source.Where(delegate(Menu_MenuEntityExModel m)
				{
					Guid id = menu.Id;
					Guid? parrentId = m.ParrentId;
					return id == parrentId;
				})
				orderby m.Position
				select m)
			{
				permissonTreeItemModel.SubMenus.Add(new PermissonTreeItemModel
				{
					Title = item2.Title,
					PermissionId = item2.PermissionId,
					SubMenus = new List<PermissonTreeItemModel>()
				});
			}
			list.Add(permissonTreeItemModel);
		}
		return list;
	}

	public List<User_UserInfoModel> GetRefUserInfo(UserModel user, Guid userId)
	{
		List<User_UserInfoModel> result = new List<User_UserInfoModel>();
		using (IDbConnection cnn = OpenDb())
		{
			if (userId != Guid.Empty)
			{
				IEnumerable<User_UserInfoModel> enumerable = cnn.Query<User_UserInfoModel>("\r\n                    select irp.Id as RefId, irp.Title as [Key], irp.[Default] as DefaultValue, \r\n                        ip.Value as Value\r\n                    from Info_Ref_Personals irp left join Info_Personals ip on irp.Id = ip.RefId\r\n                    where irp.SiteId = @p0 and ip.CreatedBy = @p1\r\n                    order by irp.Position\r\n                ", new
				{
					p0 = user.SiteId,
					p1 = userId
				}, null, buffered: true, null, null);
				if (enumerable != null)
				{
					result = enumerable.ToList();
				}
			}
			else
			{
				IEnumerable<User_UserInfoModel> enumerable2 = cnn.Query<User_UserInfoModel>("\r\n                    select ip.Id as RefId, ip.Title as [Key], ip.[Default] as DefaultValue\r\n                    from Info_Ref_Personals ip \r\n                    where ip.SiteId = @p0\r\n                    order by ip.Position\r\n                ", new
				{
					p0 = user.SiteId
				}, null, buffered: true, null, null);
				if (enumerable2 != null)
				{
					result = enumerable2.ToList();
				}
			}
		}
		return result;
	}

	public List<User_GeneralInfoModel> GetRefGeneralInfo(UserModel user, Guid userId)
	{
		List<User_GeneralInfoModel> result = new List<User_GeneralInfoModel>();
		using (IDbConnection cnn = OpenDb())
		{
			result = ((!(userId != Guid.Empty)) ? cnn.Query<User_GeneralInfoModel>("\r\n                    select ip.Id as RefId, ip.Title as [Key], ip.[Default] as DefaultValue\r\n                    from Info_Ref_Generals ip \r\n                    where ip.SiteId = @p0\r\n                    order by ip.Position\r\n                ", new
			{
				p0 = user.SiteId
			}, null, buffered: true, null, null).ToList() : cnn.Query<User_GeneralInfoModel>("\r\n                    select irp.Id as RefId, irp.Title as [Key], irp.[Default] as DefaultValue, \r\n                        ip.Value as Value\r\n                    from Info_Ref_Generals irp left join Info_Generals ip on irp.Id = ip.RefId\r\n                    where irp.SiteId = @p0 and ip.CreatedBy = @p1\r\n                    order by irp.Position\r\n                ", new
			{
				p0 = user.SiteId,
				p1 = userId
			}, null, buffered: true, null, null).ToList());
		}
		return result;
	}

	public bool ShowResetPassword(UserModel user)
	{
		using IDbConnection cnn = OpenDb();
		return cnn.QueryFirstOrDefault<int?>("\r\n                select 1 from users_users uu where uu.SiteId = @p0 and uu.UserName = 'admin'\r\n                    and uu.Id = @p1\r\n            ", new
		{
			p0 = user.SiteId,
			p1 = user.Id
		}, null, null, null) == 1;
	}
}
