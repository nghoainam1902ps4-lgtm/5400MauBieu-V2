using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;
using Dapper.Contrib.Extensions;
using Models.Entities;
using Models.Enums;
using Models.Interfaces.Server;
using Models.Interfaces.Template;
using Models.Models.Core;
using Models.Models.Template;
using Models.ResourceFiles.Messages;

namespace Daos.Template;

public class TemplateCategoryRepository : BaseRepository, ITemplateCategoryRepository
{
	public TemplateCategoryRepository(IConnection connection)
		: base(connection)
	{
	}

	public List<TemplateGroupListItemModel> GetGroups(UserModel user)
	{
		using IDbConnection cnn = OpenDb();
		return cnn.Query<TemplateGroupListItemModel>("\r\n                select Id,Title from Template_Groups  \r\n                order by Position asc\r\n                ", null, null, buffered: true, null, null).ToList();
	}

	public TemplateGroupListItemModel GetGroup(UserModel user, Guid groupId)
	{
		using IDbConnection cnn = OpenDb();
		string sql = "select * from Template_Groups g where Id = @p0 order by g.Position asc";
		return cnn.Query<TemplateGroupListItemModel>(sql, new
		{
			p0 = groupId
		}, null, buffered: true, null, null).SingleOrDefault();
	}

	public List<CategoryListItemModel> GetCategories(UserModel user, Guid groupId)
	{
		using IDbConnection cnn = OpenDb();
        //string sql = "\r\n                select \r\n                c.Id \r\n                , c.IsShow AS Show\r\n                , g.Title as \"Group\"\r\n                , c.Title \r\n                , c.\"Position\" \r\n                from Template_Categories c inner join Template_Groups g on c.GroupId = g.Id\r\n                where g.Id = @p0\r\n                order by c.Position asc, c.CreatedTime asc\r\n                ";
        string sql = @"
    SELECT 
        c.Id, 
        c.IsShow AS Show, 
        g.Title AS ""Group"", 
        c.Title, 
        c.""Position"", 
        c.ImgMenu
    FROM 
        Template_Categories c 
    INNER JOIN 
        Template_Groups g ON c.GroupId = g.Id 
    WHERE 
        g.Id = @p0 
    ORDER BY 
        c.Position ASC, 
        c.CreatedTime ASC";
        return cnn.Query<CategoryListItemModel>(sql, new
		{
			p0 = groupId
		}, null, buffered: true, null, null).ToList();
	}

	public CategoryEditModel GetUpdateCategory(UserModel user, Guid id)
	{
		using IDbConnection cnn = OpenDb();
		TemplateCategoryEntity templateCategoryEntity = cnn.QueryFirstOrDefault<TemplateCategoryEntity>("\r\n                select * from Template_Categories where Id=@p0 limit 1\r\n            ", new
		{
			p0 = id
		}, null, null, null);
		if (templateCategoryEntity != null)
		{
			return new CategoryEditModel
			{
				Id = templateCategoryEntity.Id,
				Title = templateCategoryEntity.Title,
				IsShow = templateCategoryEntity.IsShow,
				Position = templateCategoryEntity.Position.GetValueOrDefault(),
				GroupId = templateCategoryEntity.GroupId,
				ImgMenu = templateCategoryEntity.ImgMenu,
				IsShowBreakLine = (templateCategoryEntity.IsShowBreakLine == true)
			};
		}
		return null;
	}

	public ResponseModel DeleteCategory(UserModel user, Guid id)
	{
		ResponseModel responseModel = new ResponseModel();
		using (IDbConnection dbConnection = OpenDb())
		{
			TemplateCategoryEntity templateCategoryEntity = dbConnection.QueryFirstOrDefault<TemplateCategoryEntity>("\r\n                select * from Template_Categories where Id=@p0 limit 1\r\n            ", new
			{
				p0 = id
			}, null, null, null);
			if (templateCategoryEntity != null)
			{
				dbConnection.Delete(templateCategoryEntity, null, null);
				responseModel.Status = Status.Success;
				responseModel.Message = Res_Messages.DeleteSuccess;
			}
			else
			{
				responseModel.Status = Status.NotFound;
				responseModel.Message = Res_ValidationMessage.NotFoundData;
			}
		}
		return responseModel;
	}

	public ResponseModel<Guid> CreateCategory(UserModel user, CategoryCreateModel model)
	{
		ResponseModel<Guid> responseModel = new ResponseModel<Guid>();
		using (IDbConnection dbConnection = OpenDb())
		{
			if (dbConnection.QueryFirstOrDefault<int?>("\r\n                select 1 from Template_Categories\r\n                where GroupId=@p0 and Title=@p1\r\n                limit 1\r\n                ", new
			{
				p0 = model.GroupId,
				p1 = model.Title
			}, null, null, null) == 1)
			{
				responseModel.Status = Status.Existed;
				responseModel.Message = Res_ValidationMessage.MustBeUniqueInfo;
			}
			else
			{
				if (!model.SkipPoisition)
				{
					List<Guid> list = dbConnection.Query<Guid>("\r\n                        select tbl.Id \r\n                        from Template_Categories tbl\r\n                        where tbl.GroupId = @p0 and tbl.Position >= @p1\r\n                        order by tbl.Position asc, tbl.CreatedTime\r\n                        ", new
					{
						p0 = model.GroupId,
						p1 = model.Position
					}, null, buffered: true, null, null).ToList();
					model.Position = ((model.Position <= 0) ? 1 : model.Position);
					int num = model.Position + 1;
					foreach (Guid item in list)
					{
						dbConnection.Execute("\r\n                            update Template_Categories set Position = @p1\r\n                            where Id = @p0", new
						{
							p0 = item,
							p1 = num
						}, null, null, null);
						num++;
					}
				}
				Guid guid = Guid.NewGuid();
				dbConnection.Insert(new TemplateCategoryEntity
				{
					Id = guid,
					CreatedBy = user.Id,
					CreatedTime = DateTime.Now,
					IsShow = model.IsShow,
					SiteId = user.SiteId,
					Title = model.Title,
					GroupId = model.GroupId,
					Position = model.Position,
					IsShowBreakLine = model.IsShowBreakLine,
					ImgMenu = model.ImgMenu
                }, null, null);
				responseModel.Data = guid;
				responseModel.Status = Status.Success;
				responseModel.Message = Res_Messages.UpdateSuccess;
			}
		}
		return responseModel;
	}

	public ResponseModel UpdateCategory(UserModel user, CategoryEditModel model)
	{
		ResponseModel responseModel = new ResponseModel();
		using (IDbConnection dbConnection = OpenDb())
		{
			TemplateCategoryEntity entity = dbConnection.QueryFirstOrDefault<TemplateCategoryEntity>("\r\n                select * from Template_Categories where Id=@p0 limit 1\r\n                ", new
			{
				p0 = model.Id
			}, null, null, null);
			if (entity == null)
			{
				responseModel.Status = Status.NotFound;
				responseModel.Message = Res_ValidationMessage.NotFoundData;
			}
			else if (dbConnection.QueryFirstOrDefault<int?>("\r\n                    select 1 from Template_Categories\r\n                    where Id <> @p0 and GroupId=@p1 and Title=@p2\r\n                    limit 1\r\n                ", new
			{
				p0 = model.Id,
				p1 = model.GroupId,
				p2 = model.Title
			}, null, null, null) == 1)
			{
				responseModel.Status = Status.Existed;
				responseModel.Message = Res_ValidationMessage.MustBeUniqueInfo;
			}
			else
			{
				List<Guid> list = (from q in dbConnection.GetAll<TemplateCategoryEntity>(null, null)
					where q.SiteId == user.SiteId && q.GroupId == entity.GroupId && q.Position >= model.Position && q.Id != entity.Id
					orderby q.Position
					select q.Id).ToList();
				model.Position = ((model.Position <= 0) ? 1 : model.Position);
				int num = model.Position + 1;
				foreach (Guid item in list)
				{
					dbConnection.Execute("\r\n                            update Template_Categories set Position = @p1\r\n                            where Id = @p0\r\n                        ", new
					{
						p0 = item,
						p1 = num
					}, null, null, null);
					num++;
				}
				entity.Title = model.Title;
				entity.IsShow = model.IsShow;
				entity.Position = model.Position;
				entity.UpdatedTime = DateTime.Now;
				entity.GroupId = model.GroupId;
				entity.IsShowBreakLine = model.IsShowBreakLine;
				entity.ImgMenu = model.ImgMenu;
                dbConnection.Update(entity, null, null);
				responseModel.Status = Status.Success;
				responseModel.Message = Res_Messages.UpdateSuccess;
			}
		}
		return responseModel;
	}
}
