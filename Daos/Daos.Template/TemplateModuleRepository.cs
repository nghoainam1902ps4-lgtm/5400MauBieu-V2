using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using Dapper;
using Dapper.Contrib.Extensions;
using Models.Entities;
using Models.Enums;
using Models.Helpers;
using Models.Interfaces.Server;
using Models.Interfaces.Template;
using Models.Models.Core;
using Models.Models.Template;
using Models.ResourceFiles.Messages;

namespace Daos.Template;

public class TemplateModuleRepository : BaseRepository, ITemplateModuleRepository
{
	public TemplateModuleRepository(IConnection connection)
		: base(connection)
	{
	}

	public List<ModuleListItemModel> GetModules(UserModel user)
	{
		using IDbConnection cnn = OpenDb();
		return cnn.Query<ModuleListItemModel>("\r\n            select Id,Title,IsShow as Show,Position,ImgMenu from template_groups\r\n            Order By Position\r\n            ", null, null, buffered: true, null, null).ToList();
	}

	/// <summary>
	/// Ảnh riêng (ImgMenu dạng "b64:...") đang dùng ở cả 3 cấp menu, không trùng, theo thứ tự gặp đầu tiên
	/// (Menu → Nhóm hồ sơ → Loại hồ sơ). Không lọc SiteId: icon không phải dữ liệu riêng của chi nhánh.
	/// </summary>
	public List<string> GetCustomMenuIcons(UserModel user)
	{
		using IDbConnection cnn = OpenDb();
		return cnn.Query<string>(@"
            select ImgMenu from (
                select ImgMenu, 1 as Lvl, Position from Template_Groups where ImgMenu like 'b64:%'
                union all
                select ImgMenu, 2, Position from Template_Categories where ImgMenu like 'b64:%'
                union all
                select ImgMenu, 3, Position from Template_Folders where ImgMenu like 'b64:%'
            )
            group by ImgMenu
            order by min(Lvl * 1000000 + ifnull(Position, 0))
            ").ToList();
	}

	public ModuleEditModel GetUpdateModule(UserModel user, Guid id)
	{
		using IDbConnection cnn = OpenDb();
		Template_GroupEntity template_GroupEntity = cnn.QuerySingleOrDefault<Template_GroupEntity>("\r\n                select * from Template_Groups \r\n                where Id = @p0 and SiteId = @p1\r\n                limit 1\r\n            ", new
		{
			p0 = id,
			p1 = user.SiteId
		}, null, null, null);
		if (template_GroupEntity != null)
		{
			return new ModuleEditModel
			{
				Id = template_GroupEntity.Id,
				Title = template_GroupEntity.Title,
				IsShow = template_GroupEntity.IsShow,
                //imgmodule = model.ImgMenu
				ImgMenu = template_GroupEntity.ImgMenu,
                Position = template_GroupEntity.Position.GetValueOrDefault()
			};
		}
		return null;
	}

	public ResponseModel DeleteModule(UserModel user, IEnumerable<Guid> ids)
	{
		ResponseModel responseModel = new ResponseModel();
		using IDbConnection cnn = OpenDb();
		cnn.Execute("\r\n                delete from Template_Groups where Id in @ids\r\n            ", new { ids }, null, null, null);
		responseModel.Status = Status.Success;
		responseModel.Message = Res_Messages.DeleteSuccess;
		return responseModel;
	}

	public ResponseModel<Guid> CreateModule(UserModel user, ModuleCreateModel model)
	{
		ResponseModel<Guid> responseModel = new ResponseModel<Guid>();
		using (IDbConnection dbConnection = OpenDb())
		{
			if (dbConnection.QueryFirstOrDefault<int?>("\r\n                select 1 from Template_Groups \r\n                where SiteId = @p0 and Title = @p1\r\n                limit 1\r\n            ", new
			{
				p0 = user.SiteId,
				p1 = model.Title
			}, null, null, null) == 1)
			{
				responseModel.Status = Status.Existed;
				responseModel.Message = Res_ValidationMessage.MustBeUniqueInfo;
			}
			else
			{
				if (!model.SkipPosition)
				{
					List<Guid> list = dbConnection.Query<Guid>("\r\n                    select tbl.Id \r\n                    from Template_Groups tbl\r\n                    where tbl.SiteId = @p0 and tbl.Position >= @p1\r\n                    order by tbl.Position asc, tbl.CreatedTime\r\n                ", new
					{
						p0 = user.SiteId,
						p1 = model.Position
					}, null, buffered: true, null, null).ToList();
					model.Position = ((model.Position <= 0) ? 1 : model.Position);
					int num = model.Position + 1;
					foreach (Guid item in list)
					{
						dbConnection.Execute("\r\n                        update Template_Groups set Position = @p1\r\n                        where Id = @p0", new
						{
							p0 = item,
							p1 = num
						}, null, null, null);
						num++;
					}
				}
				Guid guid = Guid.NewGuid();
				string text = "Module_" + StringHelper.MakeAlias(model.Title);
				dbConnection.Insert(new Template_GroupEntity
				{
					Id = guid,
					CreatedBy = user.Id,
					CreatedTime = DateTime.Now,
					IsShow = model.IsShow,
					SiteId = user.SiteId,
					Title = model.Title,
					Permission = text,
					Position = model.Position,
					ImgMenu = model.ImgMenu
                }, null, null);
				User_PermissionEntity user_PermissionEntity = new User_PermissionEntity
				{
					Code = text,
					Title = model.Title,
					Id = Guid.NewGuid(),
					SiteId = user.SiteId
				};
				dbConnection.Insert(user_PermissionEntity, null, null);
				User_UserEntity user_UserEntity = dbConnection.Get<User_UserEntity>(user.Id, null, null);
				if (user_UserEntity != null)
				{
					dbConnection.Insert(new User_RolePermissionEntity
					{
						Id = Guid.NewGuid(),
						SiteId = user.SiteId,
						RoleId = user_UserEntity.RoleId,
						PermissionId = user_PermissionEntity.Id,
						CreatedTime = DateTime.Now,
						CreatedBy = user.Id
					}, null, null);
				}
				responseModel.Data = guid;
				responseModel.Status = Status.Success;
				responseModel.Message = Res_Messages.UpdateSuccess;
				responseModel.Data = guid;
			}
		}
		return responseModel;
	}

	public ResponseModel UpdateModule(UserModel user, ModuleEditModel model)
	{
		ResponseModel responseModel = new ResponseModel();
		using (IDbConnection dbConnection = OpenDb())
		{
			Template_GroupEntity template_GroupEntity = dbConnection.Get<Template_GroupEntity>(model.Id, null, null);
			if (template_GroupEntity == null)
			{
				responseModel.Status = Status.NotFound;
				responseModel.Message = Res_ValidationMessage.NotFoundData;
			}
			else if (dbConnection.QueryFirstOrDefault<int?>("\r\n                    select 1 from Template_Groups \r\n                    where SiteId = @p0 and Id<>@p1 and Title = @p2\r\n                    limit 1\r\n                ", new
			{
				p0 = user.SiteId,
				p1 = model.Id,
				p2 = model.Title
			}, null, null, null) == 1)
			{
				responseModel.Status = Status.Existed;
				responseModel.Message = Res_ValidationMessage.MustBeUniqueInfo;
			}
			else
			{
				string p = "Module_" + StringHelper.MakeAlias(template_GroupEntity.Title);
				string text = "Module_" + StringHelper.MakeAlias(model.Title);
				User_PermissionEntity user_PermissionEntity = dbConnection.QueryFirstOrDefault<User_PermissionEntity>("\r\n                        select * from Users_Permissions \r\n                        where code = @p0\r\n                        limit 1\r\n                    ", new
				{
					p0 = p
				}, null, null, null);
				if (user_PermissionEntity != null)
				{
					user_PermissionEntity.Title = model.Title;
					user_PermissionEntity.Code = text;
					dbConnection.Update(user_PermissionEntity, null, null);
				}
				else
				{
					dbConnection.Insert(new User_PermissionEntity
					{
						Code = text,
						Id = Guid.NewGuid(),
						SiteId = user.SiteId,
						Title = model.Title
					}, null, null);
				}
				List<Guid> list = dbConnection.Query<Guid>("\r\n                        select tbl.Id \r\n                        from Template_Groups tbl\r\n                        where tbl.SiteId = @p0 and tbl.Position >= @p1 and tbl.Id <> @p2\r\n                        order by tbl.Position asc, tbl.CreatedTime\r\n                    ", new
				{
					p0 = user.SiteId,
					p1 = model.Position,
					p2 = template_GroupEntity.Id
				}, null, buffered: true, null, null).ToList();
				model.Position = ((model.Position <= 0) ? 1 : model.Position);
				int num = model.Position + 1;
				foreach (Guid item in list)
				{
					dbConnection.Execute("\r\n                            update Template_Groups set Position = @p1\r\n                            where Id = @p0\r\n                        ", new
					{
						p0 = item,
						p1 = num
					}, null, null, null);
					num++;
				}
				template_GroupEntity.Title = model.Title;
				template_GroupEntity.IsShow = model.IsShow;
				template_GroupEntity.Position = model.Position;
				template_GroupEntity.ImgMenu = model.ImgMenu;
                template_GroupEntity.Permission = text;
				template_GroupEntity.UpdatedTime = DateTime.Now;
				dbConnection.Update(template_GroupEntity, null, null);
				responseModel.Status = Status.Success;
				responseModel.Message = Res_Messages.UpdateSuccess;
			}
		}
		return responseModel;
	}
}
