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
using Models.Models.Template.ExportModels;
using Models.ResourceFiles.Messages;
using Models.ResourceFiles.Template;

namespace Daos.Template;

public class TemplateAttributeRepository : BaseRepository, ITemplateAttributeRepository
{
	public TemplateAttributeRepository(IConnection connection)
		: base(connection)
	{
	}

	public List<AttributeListItemModel> GetAttributes(UserModel user, Guid folderId)
	{
		List<AttributeListItemModel> list = new List<AttributeListItemModel>();
		using IDbConnection cnn = OpenDb();
		foreach (TemplateAttributeEntityExModel item in cnn.Query<TemplateAttributeEntityExModel>("\r\n                select ta.*, ca.Title as Title\r\n                    from Template_Attributes ta inner join Client_Attributes ca on  ta.AttributeId = ca.Id\r\n                    where ta.FolderId = @p0\r\n                    union\r\n                    select ta.*, ta.Note as Title\r\n                    from Template_Attributes ta\r\n                    where ta.FolderId = @p0 and ta.AttributeId = @p1\r\n                    order by ta.Position\r\n                ", new
		{
			p0 = folderId,
			p1 = Guid.Empty
		}, null, buffered: true, null, null).ToList())
		{
			list.Add(new AttributeListItemModel
			{
				Id = item.Id,
				Color = item.Color,
				IsShow = item.IsShow,
				Formular = item.Formular,
				CanSearch = item.IsSearch,
				AttributeName = item.Title,
				IsPrimary = item.IsPrimary,
				Position = item.Position.GetValueOrDefault(),
				DataType = EnumHelper.GetDescription<DataType>(item.DataType),
				DataTypeInt = item.DataType,
				FontColor = item.FontColor,
				AutoFormular = item.AutoFormular,
				AttrReference = item.AttrReference
			});
		}
		return list;
	}

	public List<AttributeByNameModel> GetAttributesByName(UserModel user, string attributeName)
	{
		new List<AttributeByNameModel>();
		using IDbConnection cnn = OpenDb();
		return cnn.Query<AttributeByNameModel>("\r\n                SELECT\r\n\t\t\t\t    ATT.Id\r\n\t\t\t\t    , GR.Title\t\tAS GroupTitle\r\n\t\t\t\t    , CAT.Title\t\tAS CategoryTitle\r\n\t\t\t\t    , FOL.Title\t\tAS FolderTitle\r\n\t\t\t\t    , CLAT.Title\tAS PropTitle\r\n\t\t\t\t    , ATT.DataType\r\n\t\t\t\t    , ATT.Formular\r\n\t\t\t\t    FROM \r\n\t\t\t\t    Template_Attributes ATT\r\n\t\t\t\t    INNER JOIN Client_Attributes CLAT ON ATT.AttributeId = CLAT.Id\r\n\t\t\t\t    INNER JOIN Template_Folders FOL ON ATT.FolderId = FOL.Id\r\n\t\t\t\t    INNER JOIN Template_Categories CAT ON FOL.CategoryId = CAT.Id\r\n\t\t\t\t    INNER JOIN Template_Groups GR ON CAT.GroupId = GR.Id\r\n\t\t\t\t    WHERE\r\n\t\t\t\t    CLAT.Title = @p0\r\n\t\t\t\t    ORDER BY GR.Title, CAT.Title, FOL.Title\r\n            ", new
		{
			p0 = attributeName
		}, null, buffered: true, null, null).ToList();
	}

	public ResponseModel CreateAttribute(UserModel user, AttributeCreateModel model)
	{
		ResponseModel responseModel = new ResponseModel();
		if (string.IsNullOrWhiteSpace(model.AttributeName))
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = "Tên Dữ Liệu không được để trống!";
			return responseModel;
		}
		using (IDbConnection dbConnection = OpenDb())
		{
			using IDbTransaction dbTransaction = dbConnection.BeginTransaction();
			Guid attributeId;
			if (model.DataType == 2)
			{
				attributeId = Guid.Empty;
			}
			else
			{
				ClientAttributeEntity clientAttributeEntity = dbConnection.QueryFirstOrDefault<ClientAttributeEntity>("\r\n                    select * from Client_Attributes\r\n                    where Title=@p0\r\n                    limit 1\r\n                ", new
				{
					p0 = model.AttributeName
				}, null, null, null);
				if (clientAttributeEntity == null)
				{
					clientAttributeEntity = new ClientAttributeEntity
					{
						Id = Guid.NewGuid(),
						CreatedBy = user.Id,
						SiteId = user.SiteId,
						CreatedTime = DateTime.Now,
						Title = model.AttributeName
					};
					dbConnection.Insert(clientAttributeEntity, dbTransaction, null);
				}
				attributeId = clientAttributeEntity.Id;
				if (dbConnection.QueryFirstOrDefault<int?>("\r\n                    select 1 from Template_Attributes \r\n                    where FolderId=@p0 and AttributeId=@p1\r\n                    limit 1\r\n                ", new
				{
					p0 = model.FolderId,
					p1 = clientAttributeEntity.Id
				}, null, null, null) == 1)
				{
					responseModel.Status = Status.Existed;
					responseModel.Message = Res_ValidationMessage.MustBeUniqueInfo;
					return responseModel;
				}
			}
			if (!model.SkipPosition)
			{
				List<Guid> list = dbConnection.Query<Guid>("\r\n                    select ta.Id \r\n                    from Template_Attributes ta\r\n                    where ta.folderid = @p0 and ta.Position >= @p1\r\n                    order by ta.Position asc, ta.CreatedTime\r\n                ", new
				{
					p0 = model.FolderId,
					p1 = model.Position
				}, null, buffered: true, null, null).ToList();
				model.Position = ((model.Position <= 0) ? 1 : model.Position);
				int num = model.Position + 1;
				foreach (Guid item in list)
				{
					dbConnection.Execute("\r\n                        update Template_Attributes set Position = @p1\r\n                        where Id = @p0\r\n                    ", new
					{
						p0 = item,
						p1 = num
					}, dbTransaction, null, null);
					num++;
				}
			}
			TemplateAttributeEntity templateAttributeEntity = new TemplateAttributeEntity
			{
				Color = model.Color,
				CreatedBy = user.Id,
				Id = Guid.NewGuid(),
				SiteId = user.SiteId,
				IsShow = model.IsShow,
				Position = model.Position,
				DataType = model.DataType,
				FolderId = model.FolderId,
				Formular = model.Formular,
				IsSearch = model.IsSearch,
				CreatedTime = DateTime.Now,
				IsPrimary = model.IsPrimary,
				AttributeId = attributeId,
				FontColor = model.FontColor,
				AutoFormular = model.AutoFormular,
				AttrReference = model.AttrReference
			};
			if (model.DataType == 2)
			{
				templateAttributeEntity.Note = model.AttributeName;
			}
			dbConnection.Insert(templateAttributeEntity, dbTransaction, null);
			dbTransaction.Commit();
		}
		responseModel.Status = Status.Success;
		responseModel.Message = Res_Messages.UpdateSuccess;
		return responseModel;
	}

	public AttributeEditModel GetUpdateAttribute(UserModel user, Guid id)
	{
		AttributeEditModel result = null;
		using (IDbConnection cnn = OpenDb())
		{
			TemplateAttributeEntity templateAttributeEntity = cnn.QueryFirstOrDefault<TemplateAttributeEntity>("\r\n                select * from Template_Attributes\r\n                where id= @p0 \r\n                limit 1\r\n            ", new
			{
				p0 = id
			}, null, null, null);
			if (templateAttributeEntity != null)
			{
				if (templateAttributeEntity.DataType == 2)
				{
					result = new AttributeEditModel
					{
						Id = templateAttributeEntity.Id,
						Color = templateAttributeEntity.Color,
						IsShow = templateAttributeEntity.IsShow,
						Formular = templateAttributeEntity.Formular,
						DataType = templateAttributeEntity.DataType,
						IsSearch = templateAttributeEntity.IsSearch,
						AttributeName = templateAttributeEntity.Note,
						IsPrimary = templateAttributeEntity.IsPrimary,
						Position = templateAttributeEntity.Position.GetValueOrDefault(),
						FontColor = templateAttributeEntity.FontColor,
						AutoFormular = templateAttributeEntity.AutoFormular,
						AttrReference = templateAttributeEntity.AttrReference
					};
				}
				else
				{
					TemplateAttributeEntityExModel templateAttributeEntityExModel = cnn.QueryFirstOrDefault<TemplateAttributeEntityExModel>("\r\n                        select ta.*, ca.Title as Title\r\n                        from Template_Attributes ta inner join Client_Attributes ca on ta.AttributeId = ca.Id\r\n                        where ta.SiteId = @p0 and ta.Id = @p1\r\n                        limit 1\r\n                    ", new
					{
						p0 = user.SiteId,
						p1 = id
					}, null, null, null);
					if (templateAttributeEntityExModel != null)
					{
						result = new AttributeEditModel
						{
							Id = templateAttributeEntityExModel.Id,
							Color = templateAttributeEntityExModel.Color,
							IsShow = templateAttributeEntityExModel.IsShow,
							IsPrimary = templateAttributeEntity.IsPrimary,
							Formular = templateAttributeEntityExModel.Formular,
							DataType = templateAttributeEntityExModel.DataType,
							IsSearch = templateAttributeEntityExModel.IsSearch,
							AttributeName = templateAttributeEntityExModel.Title,
							Position = templateAttributeEntityExModel.Position.GetValueOrDefault(),
							FontColor = templateAttributeEntityExModel.FontColor,
							AutoFormular = templateAttributeEntityExModel.AutoFormular,
							AttrReference = templateAttributeEntityExModel.AttrReference
						};
					}
				}
			}
		}
		return result;
	}

	public ResponseModel UpdateAttribute(UserModel user, AttributeEditModel model)
	{
		ResponseModel responseModel = new ResponseModel();
		if (string.IsNullOrWhiteSpace(model.AttributeName))
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = "Tên Dữ Liệu không được để trống!";
			return responseModel;
		}
		using (IDbConnection dbConnection = OpenDb())
		{
			TemplateAttributeEntity templateAttributeEntity = dbConnection.QueryFirstOrDefault<TemplateAttributeEntity>("\r\n                select * from Template_Attributes\r\n                where Id=@p0\r\n                limit 1\r\n            ", new
			{
				p0 = model.Id
			}, null, null, null);
			if (templateAttributeEntity == null)
			{
				responseModel.Status = Status.NotFound;
			}
			else
			{
				using (IDbTransaction dbTransaction = dbConnection.BeginTransaction())
				{
					Guid attributeId;
					if (model.DataType == 2)
					{
						attributeId = Guid.Empty;
					}
					else
					{
						ClientAttributeEntity clientAttributeEntity = dbConnection.QueryFirstOrDefault<ClientAttributeEntity>("\r\n                        select * from Client_Attributes\r\n                        where Title=@p0\r\n                        limit 1\r\n                    ", new
						{
							p0 = model.AttributeName
						}, null, null, null);
						if (clientAttributeEntity == null)
						{
							ClientAttributeEntity obj = new ClientAttributeEntity
							{
								Id = Guid.NewGuid(),
								CreatedBy = user.Id,
								SiteId = user.SiteId,
								CreatedTime = DateTime.Now,
								Title = model.AttributeName
							};
							clientAttributeEntity = obj;
							dbConnection.Insert(obj, dbTransaction, null);
						}
						attributeId = clientAttributeEntity.Id;
						if (dbConnection.QueryFirstOrDefault<int?>("\r\n                        select 1 from Template_Attributes\r\n                        where FolderId=@p0 and AttributeId=@p1 and Id <> @p2\r\n                        limit 1\r\n                    ", new
						{
							p0 = templateAttributeEntity.FolderId,
							p1 = clientAttributeEntity.Id,
							p2 = model.Id
						}, null, null, null) == 1)
						{
							responseModel.Status = Status.Existed;
							responseModel.Message = Res_ValidationMessage.MustBeUniqueInfo;
							return responseModel;
						}
					}
					List<Guid> list = dbConnection.Query<Guid>("\r\n                    select ta.Id \r\n                    from Template_Attributes ta\r\n                    where ta.folderid = @p0 and ta.Position >= @p1 and ta.Id <> @p2\r\n                    order by ta.Position asc, ta.CreatedTime\r\n                ", new
					{
						p0 = templateAttributeEntity.FolderId,
						p1 = model.Position,
						p2 = templateAttributeEntity.Id
					}, null, buffered: true, null, null).ToList();
					model.Position = ((model.Position <= 0) ? 1 : model.Position);
					int num = model.Position + 1;
					foreach (Guid item in list)
					{
						dbConnection.Execute("\r\n                        update Template_Attributes set Position = @p1\r\n                        where Id = @p0\r\n                    ", new
						{
							p0 = item,
							p1 = num
						}, dbTransaction, null, null);
						num++;
					}
					templateAttributeEntity.Color = model.Color;
					templateAttributeEntity.DataType = model.DataType;
					templateAttributeEntity.Formular = model.Formular;
					templateAttributeEntity.IsShow = model.IsShow;
					templateAttributeEntity.IsSearch = model.IsSearch;
					templateAttributeEntity.UpdatedTime = DateTime.Now;
					templateAttributeEntity.Position = model.Position;
					templateAttributeEntity.IsPrimary = model.IsPrimary;
					templateAttributeEntity.AttributeId = attributeId;
					templateAttributeEntity.FontColor = model.FontColor;
					templateAttributeEntity.AutoFormular = model.AutoFormular;
					templateAttributeEntity.AttrReference = model.AttrReference;
					if (model.DataType == 2)
					{
						templateAttributeEntity.Note = model.AttributeName;
					}
					dbConnection.Update(templateAttributeEntity, dbTransaction, null);
					dbTransaction.Commit();
				}
				responseModel.Status = Status.Success;
				responseModel.Message = Res_Messages.UpdateSuccess;
			}
		}
		return responseModel;
	}

	public ResponseModel DeleteAttributes(UserModel user, IEnumerable<Guid> ids)
	{
		ResponseModel responseModel = new ResponseModel();
		using (IDbConnection cnn = OpenDb())
		{
			if (cnn.Execute("\r\n                delete from Template_Attributes\r\n                where Id in @ids\r\n                ", new { ids }, null, null, null) > 0)
			{
				responseModel.Status = Status.Success;
				responseModel.Message = Res_Messages.DeleteSuccess;
			}
			else
			{
				responseModel.Status = Status.Fail;
				responseModel.Message = Res_Warning.SystemError;
			}
		}
		return responseModel;
	}

	public ResponseModel CopyAttributeToFolder(UserModel user, Guid forFolderId, List<Guid> attributeIds, int nextPosition)
	{
		ResponseModel responseModel = new ResponseModel();
		Dictionary<Guid, TemplateAttributeEntity> dictionary = new Dictionary<Guid, TemplateAttributeEntity>();
		using (IDbConnection dbConnection = OpenDb())
		{
			List<Guid> existsList = dbConnection.Query<Guid>("\r\n                select ta.AttributeId from Template_Attributes ta\r\n                where\r\n                ta.DataType != 2 and\r\n                ta.Id in @ids\r\n\t                and ta.AttributeId in(\r\n\t\t                select ta2.AttributeId from Template_Attributes ta2\r\n\t\t                where ta2.folderid = @p0\r\n\t                )\r\n                ", new
			{
				p0 = forFolderId,
				ids = attributeIds
			}, null, buffered: true, null, null).ToList();
			List<TemplateAttributeEntity> source = dbConnection.Query<TemplateAttributeEntity>("\r\n                    select ta.*\r\n                    from Template_Attributes ta\r\n                    where ta.Id in @ids\r\n                    order by ta.Position asc, ta.CreatedTime asc\r\n                    ", new
			{
				ids = attributeIds
			}, null, buffered: true, null, null).ToList();
			source = source.Where((TemplateAttributeEntity q) => !existsList.Contains(q.AttributeId)).ToList();
			if (source.Count > 0)
			{
				using (IDbTransaction dbTransaction = dbConnection.BeginTransaction())
				{
					foreach (TemplateAttributeEntity item in source)
					{
						dictionary.Add(item.Id, item);
						item.Id = Guid.NewGuid();
						item.Position = nextPosition;
						item.CreatedBy = user.Id;
						item.CreatedTime = DateTime.Now;
						item.FolderId = forFolderId;
						item.UpdatedTime = null;
						nextPosition++;
					}
					foreach (TemplateAttributeEntity value in dictionary.Values)
					{
						if (value.AttrReference.HasValue)
						{
							if (dictionary.ContainsKey(value.AttrReference.Value))
							{
								value.AttrReference = dictionary[value.AttrReference.Value].Id;
							}
							else
							{
								value.AttrReference = null;
							}
						}
					}
					dbConnection.Insert(dictionary.Values.ToList(), dbTransaction, null);
					dbTransaction.Commit();
				}
				responseModel.Status = Status.Success;
				responseModel.Message = Res_Messages.UpdateSuccess;
			}
			else
			{
				responseModel.Status = Status.Fail;
				responseModel.Message = TemplateRes.NotFoundNewProperties;
			}
		}
		return responseModel;
	}

	public ResponseModel UpdateAttributeColor(UserModel user, FontAndColorUpdateModel model)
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
			cnn.Execute("UPDATE Template_Attributes \r\n                    SET \r\n                    Color = @p0\r\n                    , FontColor = @p1\r\n                    WHERE Id IN @p2", new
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

	public List<AllColumnsExportViewModel> GetAllColumns(UserModel user)
	{
		using IDbConnection cnn = OpenDb();
		return cnn.Query<AllColumnsExportViewModel>("\r\n                select Id,Title from Client_Attributes order by Title\r\n                ", null, null, buffered: true, null, null).ToList();
	}

	public ResponseModel SaveCreatedGroup(UserModel user, ExportExcelTemplateModel model)
	{
		ResponseModel responseModel = new ResponseModel();
		using (IDbConnection dbConnection = OpenDb())
		{
			if (dbConnection.QueryFirstOrDefault<int?>("\r\n                select 1 from Export_Templates\r\n                where Id <> @p0 and Title=@p1\r\n                limit 1\r\n            ", new
			{
				p0 = model.Id,
				p1 = model.Title
			}, null, null, null) == 1)
			{
				responseModel.Status = Status.Existed;
				responseModel.Message = Res_ValidationMessage.MustBeUniqueInfo;
			}
			else
			{
				dbConnection.Insert(new Export_TemplateEntity
				{
					Id = Guid.NewGuid(),
					SiteId = user.SiteId,
					Title = model.Title,
					Value = model.Value,
					CreatedTime = DateTime.Now,
					CreatedBy = user.Id
				}, null, null);
				responseModel.Status = Status.Success;
				responseModel.Message = Res_Messages.UpdateSuccess;
			}
		}
		return responseModel;
	}

	public List<ExportCreatedGroupModel> GetCreatedGroup(UserModel user)
	{
		using IDbConnection cnn = OpenDb();
		return (from e in cnn.Query<ExportCreatedGroupModel>("\r\n                select * from Export_Templates order by CreatedTime", null, null, buffered: true, null, null).ToList()
			select new ExportCreatedGroupModel
			{
				Id = e.Id,
				Title = e.Title,
				Value = e.Value
			}).ToList();
	}

	public ExportUpdateGroupBindModel GetUpdateGroup(UserModel user, Guid Id)
	{
		using IDbConnection cnn = OpenDb();
		Export_TemplateEntity export_TemplateEntity = cnn.QueryFirstOrDefault<Export_TemplateEntity>("\r\n                select * from Export_Templates where Id=@p0\r\n            ", new
		{
			p0 = Id
		}, null, null, null);
		ExportUpdateGroupBindModel exportUpdateGroupBindModel = new ExportUpdateGroupBindModel();
		if (export_TemplateEntity != null)
		{
			exportUpdateGroupBindModel = new ExportUpdateGroupBindModel
			{
				Id = export_TemplateEntity.Id,
				Title = export_TemplateEntity.Title,
				Value = export_TemplateEntity.Value
			};
			List<ClientAttributeEntity> list = cnn.Query<ClientAttributeEntity>("\r\n                    select * from Client_Attributes", null, null, buffered: true, null, null).ToList();
			if (list.Count > 0)
			{
				exportUpdateGroupBindModel.AllColumns = (from a in list
					select new AllColumnsExportViewModel
					{
						Id = a.Id,
						Title = a.Title
					} into m
					orderby m.Title
					select m).ToList();
			}
		}
		return exportUpdateGroupBindModel;
	}

	public ResponseModel UpdateGroup(UserModel user, ExportUpdateGroupModel model)
	{
		ResponseModel responseModel = new ResponseModel();
		using (IDbConnection dbConnection = OpenDb())
		{
			Export_TemplateEntity export_TemplateEntity = dbConnection.QueryFirstOrDefault<Export_TemplateEntity>("\r\n                select * from Export_Templates where Id=@p0 limit 1\r\n            ", new
			{
				p0 = model.Id
			}, null, null, null);
			if (dbConnection.QueryFirstOrDefault<int?>("\r\n                select 1 from Export_Templates\r\n                where Id <> @p0 and Title=@p1\r\n                limit 1\r\n            ", new
			{
				p0 = model.Id,
				p1 = model.Title
			}, null, null, null) == 1)
			{
				responseModel.Status = Status.Existed;
				responseModel.Message = Res_ValidationMessage.MustBeUniqueInfo;
			}
			else if (export_TemplateEntity != null)
			{
				export_TemplateEntity.Title = model.Title;
				export_TemplateEntity.SiteId = user.SiteId;
				export_TemplateEntity.Value = model.Value;
				export_TemplateEntity.UpdatedTime = DateTime.Now;
				export_TemplateEntity.CreatedBy = user.Id;
				dbConnection.Update(export_TemplateEntity, null, null);
				responseModel.Status = Status.Success;
				responseModel.Message = Res_Messages.UpdateSuccess;
			}
		}
		return responseModel;
	}

	public ResponseModel DeleteGroup(UserModel user, List<Guid> listIds)
	{
		ResponseModel responseModel = new ResponseModel();
		using (IDbConnection cnn = OpenDb())
		{
			cnn.Execute("\r\n                delete from Export_Templates where id in @ids", new
			{
				ids = listIds
			}, null, null, null);
		}
		responseModel.Status = Status.Success;
		responseModel.Message = Res_Messages.DeleteSuccess;
		return responseModel;
	}

	public List<AttributeMoneyModel> GetMoneyAttributes(UserModel user, Guid folderId)
	{
		List<AttributeMoneyModel> list = new List<AttributeMoneyModel>();
		using IDbConnection cnn = OpenDb();
		foreach (AttributeMoneyModel item in cnn.Query<AttributeMoneyModel>("\r\n                select ta.*, ca.Title as AttributeName\r\n                from Template_Attributes ta inner join Client_Attributes ca on  ta.AttributeId = ca.Id\r\n                where ca.SiteId = @p0 and ta.FolderId = @p1\r\n                union\r\n                select ta.*, ta.Note as Title\r\n                from Template_Attributes ta\r\n                where ta.FolderId = @p1 and ta.AttributeId = @p2\r\n                order by ta.Position\r\n                ", new
		{
			p0 = user.SiteId,
			p1 = folderId,
			p2 = Guid.Empty
		}, null, buffered: true, null, null))
		{
			list.Add(new AttributeMoneyModel
			{
				Id = item.Id,
				AttributeName = item.AttributeName,
				Position = item.Position.GetValueOrDefault(),
				Note = item.Note
			});
		}
		return list;
	}
}
