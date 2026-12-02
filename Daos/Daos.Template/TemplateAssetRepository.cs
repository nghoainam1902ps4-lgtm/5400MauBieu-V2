using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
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

public class TemplateAssetRepository : BaseRepository, ITemplateAssetRepository
{
	public TemplateAssetRepository(IConnection connection)
		: base(connection)
	{
	}

	public List<AssetCategoryListItemModel> GetAssetCategories(UserModel user)
	{
		using IDbConnection cnn = OpenDb();
		return cnn.Query<AssetCategoryListItemModel>("\r\n                select tac.Id, tac.Title, tac.Code, tac.Position, \r\n\t                count(ta.id) as UsingTotal, tac.Title + ' - ' + tac.Code as FullTitle\r\n                from Template_AssetCategories tac\r\n\t                left join Template_Assets ta on tac.Id = ta.CategoryId\r\n                where tac.SiteId = @p0\r\n                group by tac.Id, tac.Title, tac.Code, tac.Position\r\n                order by tac.Position\r\n            ", new
		{
			p0 = user.SiteId
		}, null, buffered: true, null, null).ToList();
	}

	public List<AssetCategoryListItemModel> GetAssetCategoriesByFolderId(UserModel user, Guid folderId)
	{
		using IDbConnection cnn = OpenDb();
		List<AssetCategoryListItemModel> list = new List<AssetCategoryListItemModel>();
		foreach (TemplateAssetCategoryEntity item in cnn.Query<TemplateAssetCategoryEntity>("\r\n                select distinct c.*\r\n                from Template_AssetAttributes a inner join Template_AssetCategories c on a.CategoryId = c.Id\r\n                    inner join Template_Assets ta on a.FolderId = ta.FolderId and a.CategoryId = ta.CategoryId\r\n                where a.SiteId = @p0 and ta.IsShow = 1 and a.FolderId = @p1\r\n                order by c.Position asc, c.CreatedTime asc\r\n            ", new
		{
			p0 = user.SiteId,
			p1 = folderId
		}, null, buffered: true, null, null))
		{
			list.Add(new AssetCategoryListItemModel
			{
				Id = item.Id,
				Code = item.Code,
				Title = item.Title,
				Position = item.Position.GetValueOrDefault()
			});
		}
		return list;
	}

	public ResponseModel CreateAssetCategory(UserModel user, AssetCategoryCreateModel model)
	{
		ResponseModel responseModel = new ResponseModel(Status.Success);
		using (IDbConnection dbConnection = OpenDb())
		{
			if (dbConnection.QueryFirstOrDefault<int?>("\r\n                select 1\r\n                from Template_AssetCategories\r\n                where SiteId = @p0 and (Title = @p1 or Code = @p2)\r\n                limit 1\r\n            ", new
			{
				p0 = user.SiteId,
				p1 = model.Title,
				p2 = model.Code
			}, null, null, null) == 1)
			{
				responseModel.Status = Status.Existed;
				responseModel.Message = Res_ValidationMessage.MustBeUniqueInfo;
			}
			else
			{
				if (!model.SkipPosition)
				{
					List<Guid> list = dbConnection.Query<Guid>("\r\n                        select tbl.Id \r\n                        from Template_AssetCategories tbl\r\n                        where tbl.SiteId = @p0 and tbl.Position >= @p1\r\n                        order by tbl.Position asc, tbl.CreatedTime\r\n                    ", new
					{
						p0 = user.SiteId,
						p1 = model.Position
					}, null, buffered: true, null, null).ToList();
					model.Position = ((model.Position <= 0) ? 1 : model.Position);
					int num = model.Position + 1;
					foreach (Guid item in list)
					{
						dbConnection.Execute("\r\n                            update Template_AssetCategories set Position = @p1\r\n                            where Id = @p0", new
						{
							p0 = item,
							p1 = num
						}, null, null, null);
						num++;
					}
				}
				Guid guid = Guid.NewGuid();
				dbConnection.Insert(new TemplateAssetCategoryEntity
				{
					Id = guid,
					Code = model.Code,
					CreatedBy = user.Id,
					Title = model.Title,
					SiteId = user.SiteId,
					Position = model.Position,
					CreatedTime = DateTime.Now
				}, null, null);
				responseModel.Status = Status.Success;
				responseModel.Data = guid;
				responseModel.Message = Res_Messages.UpdateSuccess;
			}
		}
		return responseModel;
	}

	public AssetCategoryEditModel GetUpdateAssetCategory(UserModel user, Guid assetCategoryId)
	{
		using IDbConnection connection = OpenDb();
		TemplateAssetCategoryEntity templateAssetCategoryEntity = connection.Get<TemplateAssetCategoryEntity>(assetCategoryId, null, null);
		if (templateAssetCategoryEntity != null)
		{
			return new AssetCategoryEditModel
			{
				Id = templateAssetCategoryEntity.Id,
				Code = templateAssetCategoryEntity.Code,
				Title = templateAssetCategoryEntity.Title,
				Position = templateAssetCategoryEntity.Position.GetValueOrDefault()
			};
		}
		return null;
	}

	public ResponseModel UpdateAssetCategory(UserModel user, AssetCategoryEditModel model)
	{
		using IDbConnection dbConnection = OpenDb();
		ResponseModel responseModel = new ResponseModel();
		if (dbConnection.QueryFirstOrDefault<int?>("\r\n                select 1 from Template_AssetCategories\r\n                where SiteId = @p0 and Id <> @p1 and (Title = @p2 or Code = @p3)\r\n                limit 1\r\n            ", new
		{
			p0 = user.SiteId,
			p1 = model.Id,
			p2 = model.Title,
			p3 = model.Code
		}, null, null, null) == 1)
		{
			responseModel.Status = Status.Existed;
			responseModel.Message = Res_ValidationMessage.MustBeUniqueInfo;
		}
		else
		{
			TemplateAssetCategoryEntity templateAssetCategoryEntity = dbConnection.Get<TemplateAssetCategoryEntity>(model.Id, null, null);
			if (templateAssetCategoryEntity == null)
			{
				responseModel.Status = Status.NotFound;
				responseModel.Message = Res_ValidationMessage.NotFoundData;
			}
			else
			{
				IEnumerable<Guid> enumerable = dbConnection.Query<Guid>("\r\n                        select tbl.Id \r\n                        from Template_AssetCategories tbl\r\n                        where tbl.SiteId = @p0 and tbl.Position >= @p1 and tbl.Id <> @p2\r\n                        order by tbl.Position asc, tbl.CreatedTime\r\n                    ", new
				{
					p0 = user.SiteId,
					p1 = model.Position,
					p2 = templateAssetCategoryEntity.Id
				}, null, buffered: true, null, null);
				model.Position = ((model.Position <= 0) ? 1 : model.Position);
				int num = model.Position + 1;
				foreach (Guid item in enumerable)
				{
					dbConnection.Execute("\r\n                            update Template_AssetCategories set Position = @p1\r\n                            where Id = @p0\r\n                        ", new
					{
						p0 = item,
						p1 = num
					}, null, null, null);
					num++;
				}
				templateAssetCategoryEntity.Code = model.Code;
				templateAssetCategoryEntity.Title = model.Title;
				templateAssetCategoryEntity.Position = model.Position;
				templateAssetCategoryEntity.UpdatedTime = DateTime.Now;
				dbConnection.Update(templateAssetCategoryEntity, null, null);
				responseModel.Status = Status.Success;
				responseModel.Message = Res_Messages.UpdateSuccess;
			}
		}
		return responseModel;
	}

	public ResponseModel DeleteAssetCategory(UserModel user, Guid assetCategoryId)
	{
		using IDbConnection connection = OpenDb();
		ResponseModel responseModel = new ResponseModel();
		TemplateAssetCategoryEntity templateAssetCategoryEntity = connection.Get<TemplateAssetCategoryEntity>(assetCategoryId, null, null);
		if (templateAssetCategoryEntity != null)
		{
			connection.Delete(templateAssetCategoryEntity, null, null);
			responseModel.Message = Res_Messages.DeleteSuccess;
		}
		else
		{
			responseModel.Status = Status.NotFound;
			responseModel.Message = Res_ValidationMessage.NotFoundData;
		}
		return responseModel;
	}

	public List<TemplateAssetAttributeListItemModel> GetTemplateAssetAttributes(UserModel user, Guid folderId, Guid assetCategoryId)
	{
		using IDbConnection cnn = OpenDb();
		List<TemplateAssetAttributeListItemModel> list = new List<TemplateAssetAttributeListItemModel>();
		foreach (TemplateAssetAttributeEntityExModel item in cnn.Query<TemplateAssetAttributeEntityExModel>("\r\n                select ta.*, ca.Title as Title\r\n                from Template_AssetAttributes ta \r\n                inner join Client_AssetAttributes ca on  ta.ClientAssetAttributeId = ca.Id\r\n                where ca.SiteId = @p0 and ta.FolderId = @p1 and ta.CategoryId = @p2\r\n                union\r\n                select ta.*, ta.Note as Title\r\n                from Template_AssetAttributes ta\r\n                where ta.SiteId = @p0 and ta.FolderId = @p1 and ta.CategoryId = @p2 and ta.ClientAssetAttributeId = @p3\r\n                order by ta.Position\r\n            ", new
		{
			p0 = user.SiteId,
			p1 = folderId,
			p2 = assetCategoryId,
			p3 = Guid.Empty
		}, null, buffered: true, null, null))
		{
			list.Add(new TemplateAssetAttributeListItemModel
			{
				Id = item.Id,
				Color = item.Color,
				Show = item.IsShow,
				DataType = item.DataType,
				Formular = item.Formular,
				ShowTotal = item.HasTotal,
				TotalExt = item.Extension,
				AttributeName = item.Title,
				Position = item.Position.GetValueOrDefault(),
				DataTypeDesc = EnumHelper.GetDescription<DataType>(item.DataType),
				FontColor = item.FontColor,
				AutoFormular = item.AutoFormular,
				AttrReference = item.AttrReference
			});
		}
		return list;
	}

	public ResponseModel CreateTemplateAssetAttribute(UserModel user, TemplateAssetAttributeCreateModel model)
	{
		ResponseModel responseModel = new ResponseModel();
		if (model.Position < 0)
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = "Vị trí không thể nhỏ hơn 0";
			return responseModel;
		}
		using (IDbConnection dbConnection = OpenDb())
		{
			Guid guid = Guid.Empty;
			if (model.DataType != 2)
			{
				ClientAssetAttributeEntity clientAssetAttributeEntity = dbConnection.QueryFirstOrDefault<ClientAssetAttributeEntity>("\r\n                    select * from Client_AssetAttributes\r\n                    where SiteId = @p0 and AssetCategoryId = @p1 and Title = @p2\r\n                    limit 1\r\n                ", new
				{
					p0 = user.SiteId,
					p1 = model.CategoryId,
					p2 = model.AttributeName
				}, null, null, null);
				if (clientAssetAttributeEntity == null)
				{
					clientAssetAttributeEntity = new ClientAssetAttributeEntity
					{
						Id = Guid.NewGuid(),
						CreatedBy = user.Id,
						SiteId = user.SiteId,
						CreatedTime = DateTime.Now,
						Title = model.AttributeName,
						AssetCategoryId = model.CategoryId
					};
					dbConnection.Insert(clientAssetAttributeEntity, null, null);
				}
				guid = clientAssetAttributeEntity.Id;
				if (dbConnection.QueryFirstOrDefault<int?>("\r\n                    select 1 from Template_AssetAttributes\r\n                    where SiteId = @p0 and FolderId = @p1 and CategoryId = @p2 and ClientAssetAttributeId = @p3\r\n                    limit 1\r\n                ", new
				{
					p0 = user.SiteId,
					p1 = model.FolderId,
					p2 = model.CategoryId,
					p3 = guid
				}, null, null, null) == 1)
				{
					responseModel.Status = Status.Existed;
					responseModel.Message = Res_ValidationMessage.MustBeUniqueInfo;
					return responseModel;
				}
			}
			if (!model.SkipPosition)
			{
				IEnumerable<Guid> enumerable = dbConnection.Query<Guid>("\r\n                    select tbl.Id \r\n                    from Template_AssetAttributes tbl\r\n                    where tbl.SiteId = @p0 and tbl.Position >= @p1\r\n                        and tbl.FolderId = @p2 and tbl.CategoryId = @p3\r\n                    order by tbl.Position asc, tbl.CreatedTime\r\n                ", new
				{
					p0 = user.SiteId,
					p1 = model.Position,
					p2 = model.FolderId,
					p3 = model.CategoryId
				}, null, buffered: true, null, null);
				model.Position = ((model.Position <= 0) ? 1 : model.Position);
				int num = model.Position + 1;
				foreach (Guid item in enumerable)
				{
					dbConnection.Execute("\r\n                        update Template_AssetAttributes set Position = @p1\r\n                        where Id = @p0\r\n                    ", new
					{
						p0 = item,
						p1 = num
					}, null, null, null);
					num++;
				}
			}
			TemplateAssetAttributeEntity templateAssetAttributeEntity = new TemplateAssetAttributeEntity
			{
				Id = ((model.Id != Guid.Empty) ? model.Id : Guid.NewGuid()),
				CreatedBy = user.Id,
				SiteId = user.SiteId,
				Color = model.Color,
				IsShow = model.IsShow,
				HasTotal = model.HasTotal,
				Position = model.Position,
				Formular = model.Formular,
				FolderId = model.FolderId,
				DataType = model.DataType,
				CreatedTime = DateTime.Now,
				Extension = model.Extension,
				CategoryId = model.CategoryId,
				ClientAssetAttributeId = guid,
				FontColor = model.FontColor,
				AutoFormular = model.AutoFormular,
				AttrReference = model.AttrReference
			};
			if (model.DataType == 2)
			{
				templateAssetAttributeEntity.Note = model.AttributeName;
			}
			dbConnection.Insert(templateAssetAttributeEntity, null, null);
		}
		responseModel.Status = Status.Success;
		responseModel.Message = Res_Messages.UpdateSuccess;
		return responseModel;
	}

	public TemplateAssetAttributeEditModel GetUpdateTemplateAssetAttribute(UserModel user, Guid templateAssetId)
	{
		using IDbConnection connection = OpenDb();
		TemplateAssetAttributeEditModel templateAssetAttributeEditModel = null;
		TemplateAssetAttributeEntity templateAssetAttributeEntity = connection.Get<TemplateAssetAttributeEntity>(templateAssetId, null, null);
		if (templateAssetAttributeEntity != null)
		{
			templateAssetAttributeEditModel = new TemplateAssetAttributeEditModel
			{
				Id = templateAssetAttributeEntity.Id,
				Color = templateAssetAttributeEntity.Color,
				IsShow = templateAssetAttributeEntity.IsShow,
				HasTotal = templateAssetAttributeEntity.HasTotal,
				Formular = templateAssetAttributeEntity.Formular,
				DataType = templateAssetAttributeEntity.DataType,
				Extension = templateAssetAttributeEntity.Extension,
				CategoryId = templateAssetAttributeEntity.CategoryId,
				Position = templateAssetAttributeEntity.Position.GetValueOrDefault(),
				FontColor = templateAssetAttributeEntity.FontColor,
				AutoFormular = templateAssetAttributeEntity.AutoFormular,
				AttrReference = templateAssetAttributeEntity.AttrReference
			};
			if (templateAssetAttributeEntity.DataType == 2)
			{
				templateAssetAttributeEditModel.AttributeName = templateAssetAttributeEntity.Note;
			}
			else
			{
				ClientAssetAttributeEntity clientAssetAttributeEntity = connection.Get<ClientAssetAttributeEntity>(templateAssetAttributeEntity.ClientAssetAttributeId, null, null);
				if (clientAssetAttributeEntity != null)
				{
					templateAssetAttributeEditModel.AttributeName = clientAssetAttributeEntity.Title;
				}
			}
		}
		return templateAssetAttributeEditModel;
	}

	public ResponseModel UpdateAssetAttributeColor(UserModel user, FontAndColorUpdateModel model)
	{
		if (model.Ids == null || model.Ids.Count == 0)
		{
			return new ResponseModel
			{
				Status = Status.Fail,
				Message = "Không có dữ liệu cần cập nhật!"
			};
		}
		if (model.BackColor == null)
		{
			model.BackColor = string.Empty;
		}
		if (model.ForeColor == null)
		{
			model.ForeColor = string.Empty;
		}
		using (IDbConnection cnn = OpenDb())
		{
			cnn.Execute("UPDATE Template_AssetAttributes \r\n                    SET \r\n                    Color = @p0\r\n                    , FontColor = @p1\r\n                    WHERE Id IN @p2", new
			{
				p0 = model.BackColor,
				p1 = model.ForeColor,
				p2 = model.Ids
			}, null, null, null);
		}
		return new ResponseModel
		{
			Status = Status.Success
		};
	}

	public ResponseModel UpdateTemplateAssetAttribute(UserModel user, TemplateAssetAttributeEditModel model)
	{
		ResponseModel responseModel = new ResponseModel();
		if (model.Position < 0)
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = "Vị trí không thể nhỏ hơn 0";
			return responseModel;
		}
		using (IDbConnection dbConnection = OpenDb())
		{
			TemplateAssetAttributeEntity templateAssetAttributeEntity = dbConnection.Get<TemplateAssetAttributeEntity>(model.Id, null, null);
			if (templateAssetAttributeEntity == null)
			{
				responseModel.Status = Status.NotFound;
				responseModel.Message = Res_ValidationMessage.NotFoundData;
			}
			else
			{
				Guid guid = Guid.Empty;
				if (model.DataType != 2)
				{
					ClientAssetAttributeEntity clientAssetAttributeEntity = dbConnection.QueryFirstOrDefault<ClientAssetAttributeEntity>("\r\n                        select * from Client_AssetAttributes\r\n                        where SiteId = @p0 and AssetCategoryId = @p1 and Title = @p2\r\n                        limit 1\r\n                    ", new
					{
						p0 = user.SiteId,
						p1 = templateAssetAttributeEntity.CategoryId,
						p2 = model.AttributeName
					}, null, null, null);
					if (clientAssetAttributeEntity == null)
					{
						clientAssetAttributeEntity = new ClientAssetAttributeEntity
						{
							CreatedBy = user.Id,
							Id = Guid.NewGuid(),
							SiteId = user.SiteId,
							CreatedTime = DateTime.Now,
							Title = model.AttributeName,
							AssetCategoryId = templateAssetAttributeEntity.CategoryId
						};
						dbConnection.Insert(clientAssetAttributeEntity, null, null);
					}
					guid = clientAssetAttributeEntity.Id;
					if (dbConnection.QueryFirstOrDefault<int?>("\r\n                        select 1 from Template_AssetAttributes\r\n                        where SiteId = @p0 and FolderId = @p1 and CategoryId = @p2 and Id <> @p3 and ClientAssetAttributeId = @p4\r\n                        limit 1\r\n                    ", new
					{
						p0 = user.SiteId,
						p1 = templateAssetAttributeEntity.FolderId,
						p2 = templateAssetAttributeEntity.CategoryId,
						p3 = model.Id,
						p4 = guid
					}, null, null, null) == 1)
					{
						responseModel.Status = Status.Existed;
						responseModel.Message = Res_ValidationMessage.MustBeUniqueInfo;
						return responseModel;
					}
				}
				IEnumerable<Guid> enumerable = dbConnection.Query<Guid>("\r\n                    select tbl.Id \r\n                    from Template_AssetAttributes tbl\r\n                    where tbl.SiteId = @p0 and tbl.Position >= @p1 and tbl.Id <> @p2\r\n                        and tbl.FolderId = @p3 and tbl.CategoryId = @p4\r\n                    order by tbl.Position asc, tbl.CreatedTime\r\n                ", new
				{
					p0 = user.SiteId,
					p1 = model.Position,
					p2 = templateAssetAttributeEntity.Id,
					p3 = templateAssetAttributeEntity.FolderId,
					p4 = templateAssetAttributeEntity.CategoryId
				}, null, buffered: true, null, null);
				model.Position = ((model.Position <= 0) ? 1 : model.Position);
				int num = model.Position + 1;
				foreach (Guid item in enumerable)
				{
					dbConnection.Execute("\r\n                        update Template_AssetAttributes set Position = @p1\r\n                        where Id = @p0\r\n                    ", new
					{
						p0 = item,
						p1 = num
					}, null, null, null);
					num++;
				}
				templateAssetAttributeEntity.Color = model.Color;
				templateAssetAttributeEntity.IsShow = model.IsShow;
				templateAssetAttributeEntity.Position = model.Position;
				templateAssetAttributeEntity.HasTotal = model.HasTotal;
				templateAssetAttributeEntity.DataType = model.DataType;
				templateAssetAttributeEntity.Formular = model.Formular;
				templateAssetAttributeEntity.UpdatedTime = DateTime.Now;
				templateAssetAttributeEntity.Extension = model.Extension;
				templateAssetAttributeEntity.ClientAssetAttributeId = guid;
				templateAssetAttributeEntity.FontColor = model.FontColor;
				templateAssetAttributeEntity.AutoFormular = model.AutoFormular;
				templateAssetAttributeEntity.AttrReference = model.AttrReference;
				if (model.DataType == 2)
				{
					templateAssetAttributeEntity.Note = model.AttributeName;
				}
				dbConnection.Update(templateAssetAttributeEntity, null, null);
				responseModel.Status = Status.Success;
				responseModel.Message = Res_Messages.UpdateSuccess;
			}
		}
		return responseModel;
	}

	public ResponseModel DeleteTemplateAssetAttribute(UserModel user, Guid templateAssetId)
	{
		using IDbConnection connection = OpenDb();
		ResponseModel responseModel = new ResponseModel();
		TemplateAssetAttributeEntity templateAssetAttributeEntity = connection.Get<TemplateAssetAttributeEntity>(templateAssetId, null, null);
		if (templateAssetAttributeEntity != null)
		{
			connection.Delete(templateAssetAttributeEntity, null, null);
			responseModel.Status = Status.Success;
			responseModel.Message = Res_Messages.DeleteSuccess;
		}
		else
		{
			responseModel.Status = Status.NotFound;
			responseModel.Message = Res_ValidationMessage.NotFoundData;
		}
		return responseModel;
	}

	public ResponseModel UpdateTemplateAsset(UserModel user, TemplateAssetUpdateModel model)
	{
		using IDbConnection dbConnection = OpenDb();
		ResponseModel responseModel = new ResponseModel();
		Template_AssetEntity template_AssetEntity = dbConnection.QueryFirstOrDefault<Template_AssetEntity>("\r\n                select * from Template_Assets\r\n                where FolderId = @p0 and CategoryId = @p1\r\n                limit 1\r\n            ", new
		{
			p0 = model.FolderId,
			p1 = model.CategoryId
		}, null, null, null);
		if (template_AssetEntity == null)
		{
			template_AssetEntity = new Template_AssetEntity
			{
				Id = Guid.NewGuid(),
				CreatedBy = user.Id,
				SiteId = user.SiteId,
				IsShow = model.IsShow,
				FolderId = model.FolderId,
				CreatedTime = DateTime.Now,
				CategoryId = model.CategoryId
			};
			dbConnection.Insert(template_AssetEntity, null, null);
		}
		else
		{
			template_AssetEntity.IsShow = model.IsShow;
			template_AssetEntity.UpdatedTime = DateTime.Now;
			dbConnection.Update(template_AssetEntity, null, null);
		}
		responseModel.Status = Status.Success;
		responseModel.Message = Res_Messages.UpdateSuccess;
		return responseModel;
	}

	public TemplateAssetUpdateModel GetTemplateAsset(UserModel user, Guid folderId, Guid assetCategoryId)
	{
		using IDbConnection cnn = OpenDb();
		TemplateAssetUpdateModel templateAssetUpdateModel = new TemplateAssetUpdateModel
		{
			CategoryId = assetCategoryId,
			FolderId = folderId
		};
		Template_AssetEntity template_AssetEntity = cnn.QueryFirstOrDefault<Template_AssetEntity>("\r\n                select * from Template_Assets\r\n                where SiteId = @p0 and FolderId = @p1 and CategoryId = @p2\r\n                limit 1\r\n            ", new
		{
			p0 = user.SiteId,
			p1 = folderId,
			p2 = assetCategoryId
		}, null, null, null);
		if (template_AssetEntity == null)
		{
			templateAssetUpdateModel.IsShow = false;
		}
		else
		{
			templateAssetUpdateModel.IsShow = template_AssetEntity.IsShow;
		}
		return templateAssetUpdateModel;
	}

	public List<AssetAttributeViewModel> GetAssetAttributeByCatId(UserModel user, Guid assetCategoryId)
	{
		using IDbConnection cnn = OpenDb();
		return cnn.Query<AssetAttributeViewModel>("\r\n                select caa.Title\r\n                from Client_AssetAttributes caa\r\n\t\t\t\tleft join Template_AssetAttributes ta on ta.ClientAssetAttributeId=caa.Id\r\n                where caa.AssetCategoryId =@p0\r\n                group by caa.Id, caa.Title\r\n                order by caa.Title asc\r\n            ", new
		{
			p0 = assetCategoryId
		}, null, buffered: true, null, null).ToList();
	}
}
