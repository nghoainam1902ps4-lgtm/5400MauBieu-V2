using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;
using Dapper.Contrib.Extensions;
using Models.Entities;
using Models.Enums;
using Models.Extensions;
using Models.Interfaces.Info;
using Models.Interfaces.Server;
using Models.Models.Core;
using Models.Models.Info;
using Models.Models.User;
using Models.ResourceFiles.Messages;

namespace Daos.Info;

public class InfoRepository : BaseRepository, IInfoRepository
{
	public InfoRepository(IConnection connection)
		: base(connection)
	{
	}

	public List<InfoRefBranchListItemModel> GetRefBranches(UserModel user)
	{
		using IDbConnection cnn = OpenDb();
		return cnn.Query<InfoRefBranchListItemModel>("\r\n                SELECT irb.*, ib.AttrReference \r\n                FROM Info_Ref_Branches irb\r\n                LEFT JOIN Info_Branches ib ON irb.Id = ib.RefId \r\n                ORDER BY irb.\"Position\", irb.CreatedTime\r\n            ", null, null, buffered: true, null, null).ToList();
	}

	public ResponseModel CopyRefBranch(UserModel user, IEnumerable<Guid> guids, int fromSite, int toSite)
	{
		ResponseModel responseModel = new ResponseModel();
		using IDbConnection dbConnection = OpenDb();
		List<Info_Ref_BranchEntity> list = dbConnection.Query<Info_Ref_BranchEntity>("SELECT * FROM Info_Ref_Branches WHERE SiteId = @p0 AND Id IN @p1", new
		{
			p0 = fromSite,
			p1 = guids
		}, null, buffered: true, null, null).ToList();
		List<Info_Ref_BranchEntity> list2 = dbConnection.Query<Info_Ref_BranchEntity>("SELECT * FROM Info_Ref_Branches WHERE SiteId = @p0", new DataParam(toSite), null, buffered: true, null, null).ToList();
		List<Info_Ref_BranchEntity> list3 = new List<Info_Ref_BranchEntity>();
		foreach (Info_Ref_BranchEntity item in list)
		{
			if (list2.Exists((Info_Ref_BranchEntity q) => q.Title.ToLower() == item.Title.ToLower()))
			{
				responseModel.Status = Status.Existed;
				responseModel.Message = Res_ValidationMessage.MustBeUniqueInfo;
				return responseModel;
			}
			Info_Ref_BranchEntity item2 = new Info_Ref_BranchEntity
			{
				Id = Guid.NewGuid(),
				SiteId = toSite,
				Title = item.Title,
				Default = item.Default,
				Note = item.Note,
				Position = item.Position,
				CreatedTime = DateTime.Now,
				UpdatedTime = null,
				CreatedBy = user.Id
			};
			list3.Add(item2);
		}
		if (dbConnection.Insert(list3, null, null) > 0)
		{
			list2 = (from q in dbConnection.Query<Info_Ref_BranchEntity>("SELECT * FROM Info_Ref_Branches WHERE SiteId = @p0", new DataParam(toSite), null, buffered: true, null, null).ToList()
				orderby q.Position.GetValueOrDefault()
				select q).ToList();
			foreach (Info_Ref_BranchEntity item3 in list2)
			{
				item3.Position = list2.IndexOf(item3) + 1;
				dbConnection.Update(item3, null, null);
			}
			responseModel.Message = "Sao chép thành công";
			responseModel.Status = Status.Success;
		}
		else
		{
			responseModel.Message = "Sao chép không thành công";
			responseModel.Status = Status.Fail;
		}
		return responseModel;
	}

	private ResponseModel _CreateRefBranch(IDbConnection db, int siteId, UserModel user, InfoRefBranchCreateModel model)
	{
		ResponseModel responseModel = new ResponseModel();
		if (model.Title.IsNullOrWhiteSpace())
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = "Tên thuộc tính không thể để trống";
			return responseModel;
		}
		dynamic val = db.QueryFirstOrDefault("\r\n                select * from Info_Ref_Branches \r\n                where Title = @p0 and SiteId = @p1\r\n                limit 1\r\n            ", new DataParam(model.Title, siteId), null, null, null);
		if (val != null)
		{
			responseModel.Status = Status.Existed;
			responseModel.Message = Res_ValidationMessage.MustBeUniqueInfo;
		}
		else
		{
			Info_Ref_BranchEntity info_Ref_BranchEntity = new Info_Ref_BranchEntity
			{
				Note = model.Note,
				Id = Guid.NewGuid(),
				Title = model.Title,
				SiteId = siteId,
				Default = model.Value,
				Position = model.Position,
				CreatedTime = DateTime.Now,
				CreatedBy = user.Id,
				AttrReference = model.AttrReference,
				IsAllowEditInProfile = model.IsAllowEditInProfile
			};
			using (IDbTransaction dbTransaction = db.BeginTransaction())
			{
				db.Insert(info_Ref_BranchEntity, dbTransaction, null);
				db.Insert(new Info_BranchEntity
				{
					CreatedBy = BaseRepository.User.Id,
					Id = Guid.NewGuid(),
					RefId = info_Ref_BranchEntity.Id,
					CreatedTime = DateTime.Now,
					Value = GetRefValue(info_Ref_BranchEntity.Default)
				}, dbTransaction, null);
				dbTransaction.Commit();
			}
			responseModel.Status = Status.Success;
			responseModel.Message = Res_Messages.UpdateSuccess;
		}
		return responseModel;
	}

	public ResponseModel CreateRefBranch(UserModel user, int siteId, InfoRefBranchCreateModel model)
	{
		ResponseModel responseModel = new ResponseModel(Status.Success);
		using (IDbConnection db = OpenDb())
		{
			responseModel = _CreateRefBranch(db, siteId, user, model);
			if (!responseModel.IsSuccess)
			{
				return responseModel;
			}
		}
		using IDbConnection cnn = OpenDb();
		foreach (List<Info_Ref_BranchEntity> item in (from x in cnn.Query<Info_Ref_BranchEntity>("SELECT * FROM Info_Ref_Branches ORDER BY \"Position\" ASC, CreatedTime DESC", null, null, buffered: true, null, null).ToList()
			group x by x.SiteId into q
			select q.ToList()).ToList())
		{
			for (int i = 1; i <= item.Count; i++)
			{
				Info_Ref_BranchEntity info_Ref_BranchEntity = item[i - 1];
				cnn.Execute("UPDATE Info_Ref_Branches SET \"Position\" = @p0 WHERE Id = @p1", new DataParam(i, info_Ref_BranchEntity.Id), null, null, null);
			}
		}
		return responseModel;
	}

	public InfoRefBranchEditModel GetUpdateRefBranch(UserModel user, Guid refBranchId)
	{
		using IDbConnection cnn = OpenDb();
		return cnn.QueryFirstOrDefault<InfoRefBranchEditModel>("SELECT \r\n                    irb.Id \r\n                    , irb.Note \r\n                    , irb.Title \r\n                    , irb.\"Default\" Value\r\n                    , irb.\"Position\" \r\n                    , irb.AttrReference\r\n                    , irb.IsAllowEditInProfile\r\n                    FROM \r\n                    Info_Ref_Branches irb\r\n                    WHERE \r\n                    irb.Id = @p0", new DataParam(refBranchId), null, null, null);
	}

	private ResponseModel _UpdateRefBranch(IDbConnection db, int siteId, InfoRefBranchEditModel model)
	{
		ResponseModel responseModel = new ResponseModel();
		if (model.Title.IsNullOrWhiteSpace())
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = "Tên thuộc tính không thể để trống";
			return responseModel;
		}
		if (db.QueryFirstOrDefault<InfoRefBranchEditModel>("\r\n                select * from Info_Ref_Branches \r\n                where Id <> @p0 and Title = @p1 and SiteId = @p2\r\n                limit 1\r\n            ", new DataParam(model.Id, model.Title, siteId), null, null, null) != null)
		{
			responseModel.Status = Status.Existed;
			responseModel.Message = Res_ValidationMessage.MustBeUniqueInfo;
		}
		else
		{
			Info_Ref_BranchEntity info_Ref_BranchEntity = db.Get<Info_Ref_BranchEntity>(model.Id, null, null);
			if (info_Ref_BranchEntity == null)
			{
				responseModel.Status = Status.NotFound;
				responseModel.Message = Res_ValidationMessage.NotFoundData;
			}
			else
			{
				int num = 1;
				List<Info_Ref_BranchEntity> source = db.Query<Info_Ref_BranchEntity>("SELECT * FROM Info_Ref_Branches WHERE SiteId = @p0", new DataParam(siteId), null, buffered: true, null, null).ToList();
				if (info_Ref_BranchEntity.Position != model.Position)
				{
					double num2 = (double)model.Position + 0.5;
					source = (from m in source
						where m.Id != model.Id
						orderby m.Position
						select m).ThenBy((Info_Ref_BranchEntity q) => q.CreatedTime).ToList();
					for (int i = 0; i < source.Count; i++)
					{
						Info_Ref_BranchEntity info_Ref_BranchEntity2 = source[i];
						if ((double)num < num2 && (double)(num + 1) > num2)
						{
							info_Ref_BranchEntity.Position = num;
							num++;
						}
						info_Ref_BranchEntity2.Position = num;
						num++;
						db.Execute("\r\n                            update Info_Ref_Branches set Position = @p1\r\n                            where Id = @p0\r\n                        ", new
						{
							p0 = info_Ref_BranchEntity2.Id,
							p1 = info_Ref_BranchEntity2.Position
						}, null, null, null);
					}
					if (num2 > (double)num)
					{
						info_Ref_BranchEntity.Position = num;
					}
				}
				else
				{
					source = source.OrderBy((Info_Ref_BranchEntity m) => m.Position).ThenBy((Info_Ref_BranchEntity q) => q.CreatedTime).ToList();
					for (int j = 0; j < source.Count; j++)
					{
						source[j].Position = num;
						num++;
					}
				}
				info_Ref_BranchEntity.Note = model.Note;
				info_Ref_BranchEntity.Title = model.Title;
				info_Ref_BranchEntity.Default = model.Value;
				info_Ref_BranchEntity.UpdatedTime = DateTime.Now;
				info_Ref_BranchEntity.AttrReference = model.AttrReference;
				info_Ref_BranchEntity.IsAllowEditInProfile = model.IsAllowEditInProfile;
				Info_BranchEntity info_BranchEntity = db.QueryFirstOrDefault<Info_BranchEntity>("\r\n                        select * from Info_Branches where RefId = @p0 limit 1\r\n                    ", new
				{
					p0 = info_Ref_BranchEntity.Id
				}, null, null, null);
				if (info_BranchEntity != null)
				{
					info_BranchEntity.Value = GetRefUpdateValue(info_BranchEntity.Value, info_Ref_BranchEntity.Default);
					if (!string.IsNullOrWhiteSpace(model.SelectedValue))
					{
						info_BranchEntity.Value = model.SelectedValue;
					}
					else if (model.Value != null && !model.Value.Contains("|"))
					{
						info_BranchEntity.Value = model.SelectedValue;
					}
					else if (model.Value == null)
					{
						info_BranchEntity.Value = string.Empty;
					}
					else if (string.IsNullOrWhiteSpace(model.SelectedValue) && model.Value.Contains("|") && model.Value.Split('|').Contains(model.SelectedValue))
					{
						info_BranchEntity.Value = model.SelectedValue;
					}
					info_BranchEntity.CreatedBy = BaseRepository.User.Id;
					db.Update(info_BranchEntity, null, null);
				}
				else
				{
					info_BranchEntity = new Info_BranchEntity
					{
						CreatedBy = BaseRepository.User.Id,
						CreatedTime = DateTime.Now,
						Id = Guid.NewGuid(),
						RefId = info_Ref_BranchEntity.Id,
						SiteId = 0,
						Value = model.SelectedValue
					};
					db.Insert(info_BranchEntity, null, null);
				}
				db.Execute("DELETE FROM Info_Branches WHERE RefId = @p0 AND CreatedBy != @p1", new
				{
					p0 = info_Ref_BranchEntity.Id,
					p1 = BaseRepository.User.Id
				}, null, null, null);
				if (info_BranchEntity != null)
				{
					db.Execute("DELETE FROM Info_Branches WHERE RefId = @p0 AND Id != @p1", new
					{
						p0 = info_Ref_BranchEntity.Id,
						p1 = info_BranchEntity.Id
					}, null, null, null);
				}
				db.Update(info_Ref_BranchEntity, null, null);
				responseModel.Status = Status.Success;
				responseModel.Message = Res_Messages.UpdateSuccess;
			}
		}
		return responseModel;
	}

	public ResponseModel UpdateRefBranch(UserModel user, int siteId, InfoRefBranchEditModel model)
	{
		ResponseModel responseModel = new ResponseModel();
		using (IDbConnection db = OpenDb())
		{
			responseModel = _UpdateRefBranch(db, siteId, model);
			if (!responseModel.IsSuccess)
			{
				return responseModel;
			}
		}
		using IDbConnection cnn = OpenDb();
		foreach (List<Info_Ref_BranchEntity> item in (from x in cnn.Query<Info_Ref_BranchEntity>("SELECT * FROM Info_Ref_Branches ORDER BY \"Position\" ASC, CreatedTime DESC", null, null, buffered: true, null, null).ToList()
			group x by x.SiteId into q
			select q.ToList()).ToList())
		{
			for (int i = 1; i <= item.Count; i++)
			{
				Info_Ref_BranchEntity info_Ref_BranchEntity = item[i - 1];
				cnn.Execute("UPDATE Info_Ref_Branches SET \"Position\" = @p0 WHERE Id = @p1", new DataParam(i, info_Ref_BranchEntity.Id), null, null, null);
			}
		}
		return responseModel;
	}

	public ResponseModel<int> ImportRefBranch(UserModel user, int siteId, List<InfoRefObjectImportModel> models)
	{
		ResponseModel<int> responseModel = new ResponseModel<int>();
		if (models.Exists((InfoRefObjectImportModel q) => q.Title.IsNullOrWhiteSpace()))
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = "Tên thuộc tính không thể để trống";
		}
		models = models.OrderBy((InfoRefObjectImportModel q) => q.Position).ToList();
		using IDbConnection dbConnection = OpenDb();
		List<Info_Ref_BranchEntity> list = dbConnection.Query<Info_Ref_BranchEntity>("SELECT * FROM Info_Ref_Branches irb WHERE SiteId = @p0 ORDER BY irb.Position ASC, irb.UpdatedTime DESC", new DataParam(siteId), null, buffered: true, null, null).ToList();
		foreach (Info_Ref_BranchEntity item3 in list)
		{
			if (item3.Position != list.IndexOf(item3) + 1)
			{
				dbConnection.Execute("UPDATE Info_Ref_Branches SET Position = @P0 WHERE Id = @p1", new DataParam(list.IndexOf(item3) + 1, item3.Id), null, null, null);
			}
		}
		list = dbConnection.Query<Info_Ref_BranchEntity>("SELECT * FROM Info_Ref_Branches irb WHERE SiteId = @p0 ORDER BY irb.Position ASC, irb.UpdatedTime DESC", new DataParam(siteId), null, buffered: true, null, null).ToList();
		int num = list.Count + 1;
		List<Info_Ref_BranchEntity> list2 = new List<Info_Ref_BranchEntity>();
		List<Info_Ref_BranchEntity> list3 = new List<Info_Ref_BranchEntity>();
		Dictionary<InfoRefObjectImportModel, Info_Ref_BranchEntity> dictionary = new Dictionary<InfoRefObjectImportModel, Info_Ref_BranchEntity>();
		foreach (InfoRefObjectImportModel item in models)
		{
			Info_Ref_BranchEntity info_Ref_BranchEntity = list.Where((Info_Ref_BranchEntity q) => q.Title.Trim().ToUpper() == item.Title.Trim().ToUpper()).SingleOrDefault();
			if (info_Ref_BranchEntity != null)
			{
				info_Ref_BranchEntity.Title = item.Title.Trim();
				info_Ref_BranchEntity.Default = item.Default;
				list3.Add(info_Ref_BranchEntity);
				dictionary[item] = info_Ref_BranchEntity;
				continue;
			}
			info_Ref_BranchEntity = new Info_Ref_BranchEntity
			{
				Id = Guid.NewGuid(),
				Title = item.Title.Trim(),
				Default = item.Default,
				Position = num,
				CreatedBy = user.Id,
				SiteId = siteId,
				CreatedTime = DateTime.Now
			};
			list2.Add(info_Ref_BranchEntity);
			dictionary[item] = info_Ref_BranchEntity;
			num++;
		}
		foreach (InfoRefObjectImportModel item2 in dictionary.Keys)
		{
			if (item2.AttrReferenceName.IsNotNullAndWhiteSpace())
			{
				Info_Ref_BranchEntity info_Ref_BranchEntity2 = dictionary.Values.FirstOrDefault((Info_Ref_BranchEntity q) => q.Title.ToLower() == item2.AttrReferenceName.Trim().ToLower());
				if (info_Ref_BranchEntity2 != null)
				{
					dictionary[item2].AttrReference = info_Ref_BranchEntity2.Id;
				}
			}
		}
		int num2 = 0;
		dbConnection.Update(list3, null, null);
		num2 += list3.Count;
		dbConnection.Insert(list2, null, null);
		num2 += list2.Count;
		list = dbConnection.Query<Info_Ref_BranchEntity>("SELECT * FROM Info_Ref_Branches irb WHERE SiteId = @p0 ORDER BY irb.Position, irb.CreatedTime", new DataParam(siteId), null, buffered: true, null, null).ToList();
		foreach (Info_Ref_BranchEntity item4 in list)
		{
			if (item4.Position != list.IndexOf(item4) + 1)
			{
				dbConnection.Execute("UPDATE Info_Ref_Branches SET Position = @P0 WHERE Id = @p1", new DataParam(list.IndexOf(item4) + 1, item4.Id), null, null, null);
			}
		}
		responseModel.Status = Status.Success;
		responseModel.Data = num2;
		return responseModel;
	}

	public ResponseModel DeleteRefBranch(UserModel user, IEnumerable<Guid> refBranchIds)
	{
		ResponseModel result = new ResponseModel();
		using IDbConnection dbConnection = OpenDb();
		List<int> list = dbConnection.Query<int>("SELECT SiteId  FROM Info_Ref_Branches WHERE Id IN @ids", new
		{
			ids = refBranchIds
		}, null, buffered: true, null, null).ToList().Distinct()
			.ToList();
		dbConnection.Execute("\r\n                delete from Info_Branches where RefId in @ids;\r\n                delete from Info_Ref_Branches where Id in @ids\r\n                ", new
		{
			ids = refBranchIds
		}, null, null, null);
		foreach (int item in list)
		{
			List<Info_Ref_BranchEntity> list2 = dbConnection.Query<Info_Ref_BranchEntity>("SELECT * FROM Info_Ref_Branches WHERE SiteId = @p0  ORDER BY \"Position\"  ASC", new DataParam(item), null, buffered: true, null, null).ToList();
			int num = 1;
			foreach (Info_Ref_BranchEntity item2 in list2)
			{
				item2.Position = num;
				num++;
			}
			dbConnection.Update(list2, null, null);
		}
		return result;
	}

	public List<InfoRefGeneralListItemModel> GetRefGenerals(UserModel user)
	{
		using IDbConnection cnn = OpenDb();
		return cnn.Query<InfoRefGeneralListItemModel>("\r\n             select irg.*\r\n             from Info_Ref_Generals irg\r\n             order by irg.Position asc, irg.CreatedTime\r\n            ", null, null, buffered: true, null, null).ToList();
	}

	private ResponseModel _CreateRefGeneral(IDbConnection db, InfoRefGeneralCreateModel model)
	{
		ResponseModel responseModel = new ResponseModel();
		if (db.QueryFirstOrDefault<Info_Ref_GeneralEntity>("\r\n            select * from Info_Ref_Generals where Title = @p0 limit 1\r\n            ", new
		{
			p0 = model.Title
		}, null, null, null) != null)
		{
			responseModel.Status = Status.Existed;
			responseModel.Message = Res_ValidationMessage.MustBeUniqueInfo;
		}
		else
		{
			using (IDbTransaction dbTransaction = db.BeginTransaction())
			{
				if (!model.SkipPosition)
				{
					List<Guid> list = db.Query<Guid>("\r\n                            select irg.Id \r\n                            from Info_Ref_Generals irg\r\n                            where irg.Position >= @p0\r\n                            order by irg.Position asc, irg.CreatedTime\r\n                        ", new
					{
						p0 = model.Position
					}, null, buffered: true, null, null).ToList();
					model.Position = ((model.Position <= 0) ? 1 : model.Position);
					int num = model.Position + 1;
					foreach (Guid item in list)
					{
						db.Execute("\r\n                          update Info_Ref_Generals set Position = @p1\r\n                          where Id = @p0\r\n                        ", new
						{
							p0 = item,
							p1 = num
						}, dbTransaction, null, null);
						num++;
					}
				}
				Info_Ref_GeneralEntity info_Ref_GeneralEntity = new Info_Ref_GeneralEntity
				{
					Note = model.Note,
					Id = Guid.NewGuid(),
					Title = model.Title,
					Default = model.Value,
					Position = model.Position,
					CreatedTime = DateTime.Now
				};
				db.Insert(info_Ref_GeneralEntity, dbTransaction, null);
				db.Insert(new Info_GeneralEntity
				{
					Id = Guid.NewGuid(),
					Value = GetRefValue(info_Ref_GeneralEntity.Default),
					RefId = info_Ref_GeneralEntity.Id,
					CreatedTime = DateTime.Now
				}, dbTransaction, null);
				dbTransaction.Commit();
			}
			responseModel.Status = Status.Success;
			responseModel.Message = Res_Messages.UpdateSuccess;
		}
		return responseModel;
	}

	public ResponseModel CreateRefGeneral(UserModel user, InfoRefGeneralCreateModel model)
	{
		using IDbConnection db = OpenDb();
		return _CreateRefGeneral(db, model);
	}

	public InfoRefGeneralEditModel GetUpdateRefGeneral(UserModel user, Guid refGeneralId)
	{
		using IDbConnection connection = OpenDb();
		Info_Ref_GeneralEntity info_Ref_GeneralEntity = connection.Get<Info_Ref_GeneralEntity>(refGeneralId, null, null);
		if (info_Ref_GeneralEntity != null)
		{
			return new InfoRefGeneralEditModel
			{
				Id = info_Ref_GeneralEntity.Id,
				Note = info_Ref_GeneralEntity.Note,
				Title = info_Ref_GeneralEntity.Title,
				Value = info_Ref_GeneralEntity.Default,
				Position = info_Ref_GeneralEntity.Position.GetValueOrDefault()
			};
		}
		return null;
	}

	private ResponseModel _UpdateRefGeneral(IDbConnection db, InfoRefGeneralEditModel model)
	{
		ResponseModel responseModel = new ResponseModel();
		if (db.QueryFirstOrDefault<Info_Ref_GeneralEntity>("\r\n                select * from Info_Ref_Generals \r\n                where Id <> @p0 and Title = @p1\r\n                limit 1\r\n            ", new
		{
			p0 = model.Id,
			p1 = model.Title
		}, null, null, null) != null)
		{
			responseModel.Status = Status.Existed;
			responseModel.Message = Res_ValidationMessage.MustBeUniqueInfo;
		}
		else
		{
			Info_Ref_GeneralEntity info_Ref_GeneralEntity = db.Get<Info_Ref_GeneralEntity>(model.Id, null, null);
			if (info_Ref_GeneralEntity == null)
			{
				responseModel.Status = Status.NotFound;
				responseModel.Message = Res_ValidationMessage.NotFoundData;
			}
			else
			{
				using (IDbTransaction dbTransaction = db.BeginTransaction())
				{
					int num = 1;
					List<Info_Ref_GeneralEntity> source = db.Query<Info_Ref_GeneralEntity>("SELECT * FROM Info_Ref_Generals", null, null, buffered: true, null, null).ToList();
					if (info_Ref_GeneralEntity.Position != model.Position)
					{
						double num2 = (double)model.Position + 0.5;
						source = (from m in source
							where m.Id != model.Id
							orderby m.Position
							select m).ThenBy((Info_Ref_GeneralEntity q) => q.CreatedTime).ToList();
						for (int i = 0; i < source.Count; i++)
						{
							Info_Ref_GeneralEntity info_Ref_GeneralEntity2 = source[i];
							if ((double)num < num2 && (double)(num + 1) > num2)
							{
								info_Ref_GeneralEntity.Position = num;
								num++;
							}
							info_Ref_GeneralEntity2.Position = num;
							num++;
							db.Execute("\r\n                            update Info_Ref_Generals set Position = @p1\r\n                            where Id = @p0\r\n                        ", new
							{
								p0 = info_Ref_GeneralEntity2.Id,
								p1 = info_Ref_GeneralEntity2.Position
							}, dbTransaction, null, null);
						}
						if (num2 > (double)num)
						{
							info_Ref_GeneralEntity.Position = num;
						}
					}
					else
					{
						source = source.OrderBy((Info_Ref_GeneralEntity m) => m.Position).ThenBy((Info_Ref_GeneralEntity q) => q.CreatedTime).ToList();
						for (int j = 0; j < source.Count; j++)
						{
							source[j].Position = num;
							num++;
						}
					}
					info_Ref_GeneralEntity.Note = model.Note;
					info_Ref_GeneralEntity.Title = model.Title;
					info_Ref_GeneralEntity.Default = model.Value;
					info_Ref_GeneralEntity.UpdatedTime = DateTime.Now;
					Info_GeneralEntity info_GeneralEntity = db.QueryFirstOrDefault<Info_GeneralEntity>("\r\n                        select * from Info_Generals where RefId = @p0 limit 1\r\n                    ", new
					{
						p0 = info_Ref_GeneralEntity.Id
					}, null, null, null);
					if (info_GeneralEntity != null)
					{
						info_GeneralEntity.Value = GetRefUpdateValue(info_GeneralEntity.Value, info_Ref_GeneralEntity.Default);
						if (!string.IsNullOrWhiteSpace(model.SelectedValue))
						{
							info_GeneralEntity.Value = model.SelectedValue;
						}
						else if (model.Value != null && !model.Value.Contains("|"))
						{
							info_GeneralEntity.Value = model.SelectedValue;
						}
						else if (model.Value == null)
						{
							info_GeneralEntity.Value = string.Empty;
						}
						else if (string.IsNullOrWhiteSpace(model.SelectedValue) && model.Value.Contains("|") && model.Value.Split('|').Contains(model.SelectedValue))
						{
							info_GeneralEntity.Value = model.SelectedValue;
						}
						info_GeneralEntity.CreatedBy = BaseRepository.User.Id;
						db.Update(info_GeneralEntity, null, null);
					}
					else
					{
						info_GeneralEntity = new Info_GeneralEntity
						{
							CreatedBy = BaseRepository.User.Id,
							CreatedTime = DateTime.Now,
							Id = Guid.NewGuid(),
							RefId = info_Ref_GeneralEntity.Id,
							SiteId = 0,
							Value = model.SelectedValue
						};
						db.Insert(info_GeneralEntity, null, null);
					}
					db.Execute("DELETE FROM Info_Generals WHERE RefId = @p0 AND CreatedBy != @p1", new
					{
						p0 = info_Ref_GeneralEntity.Id,
						p1 = BaseRepository.User.Id
					}, null, null, null);
					if (info_GeneralEntity != null)
					{
						db.Execute("DELETE FROM Info_Generals WHERE RefId = @p0 AND Id != @p1", new
						{
							p0 = info_Ref_GeneralEntity.Id,
							p1 = info_GeneralEntity.Id
						}, null, null, null);
					}
					db.Update(info_Ref_GeneralEntity, dbTransaction, null);
					dbTransaction.Commit();
				}
				responseModel.Status = Status.Success;
				responseModel.Message = Res_Messages.UpdateSuccess;
			}
		}
		return responseModel;
	}

	public ResponseModel UpdateRefGeneral(UserModel user, InfoRefGeneralEditModel model)
	{
		using IDbConnection db = OpenDb();
		return _UpdateRefGeneral(db, model);
	}

	public ResponseModel<int> ImportRefGeneral(UserModel user, List<InfoGeneralModel> model)
	{
		ResponseModel<int> responseModel = new ResponseModel<int>();
		using IDbConnection db = OpenDb();
		List<InfoGeneralModel> generalInfo = GetGeneralInfo(user);
		List<InfoRefGeneralCreateModel> list = new List<InfoRefGeneralCreateModel>();
		List<InfoRefGeneralEditModel> list2 = new List<InfoRefGeneralEditModel>();
		foreach (InfoGeneralModel item in model)
		{
			InfoGeneralModel infoGeneralModel = generalInfo.Where((InfoGeneralModel q) => q.Key.Trim().ToUpper() == item.Key.Trim().ToUpper()).SingleOrDefault();
			if (infoGeneralModel != null)
			{
				InfoRefGeneralEditModel item2 = new InfoRefGeneralEditModel
				{
					Id = infoGeneralModel.Id,
					Title = infoGeneralModel.Key,
					Value = item.Value,
					Note = item.Note,
					Position = item.Position
				};
				list2.Add(item2);
			}
			else
			{
				InfoRefGeneralCreateModel item3 = new InfoRefGeneralCreateModel
				{
					Title = item.Key,
					Value = item.Value,
					Note = item.Note,
					Position = item.Position
				};
				list.Add(item3);
			}
		}
		int num = 0;
		foreach (InfoRefGeneralEditModel item4 in list2)
		{
			if (_UpdateRefGeneral(db, item4).IsSuccess)
			{
				num++;
			}
		}
		foreach (InfoRefGeneralCreateModel item5 in list)
		{
			if (_CreateRefGeneral(db, item5).IsSuccess)
			{
				num++;
			}
		}
		responseModel.Status = Status.Success;
		responseModel.Data = num;
		return responseModel;
	}

	public ResponseModel DeleteRefGeneral(UserModel user, IEnumerable<Guid> refGeneralIds)
	{
		ResponseModel responseModel = new ResponseModel();
		using IDbConnection dbConnection = OpenDb();
		List<int> list = dbConnection.Query<int>("SELECT SiteId  FROM Info_Ref_Generals WHERE Id IN @ids", new
		{
			ids = refGeneralIds
		}, null, buffered: true, null, null).ToList().Distinct()
			.ToList();
		dbConnection.Execute("\r\n                delete from Info_Ref_Generals where Id in @ids;\r\n                delete from Info_Generals where RefId in @ids\r\n                ", new
		{
			ids = refGeneralIds
		}, null, null, null);
		foreach (int item in list)
		{
			List<Info_Ref_GeneralEntity> list2 = dbConnection.Query<Info_Ref_GeneralEntity>("SELECT * FROM Info_Ref_Generals WHERE SiteId = @p0  ORDER BY \"Position\"  ASC", new DataParam(item), null, buffered: true, null, null).ToList();
			int num = 1;
			foreach (Info_Ref_GeneralEntity item2 in list2)
			{
				item2.Position = num;
				num++;
			}
			dbConnection.Update(list2, null, null);
		}
		responseModel.Message = Res_Messages.DeleteSuccess;
		return responseModel;
	}

	public List<InfoRefPersonalListItemModel> GetRefPersonals(UserModel user)
	{
		using IDbConnection cnn = OpenDb();
		return cnn.Query<InfoRefPersonalListItemModel>("\r\n                SELECT irp.*\r\n                FROM Info_Ref_Personals irp\r\n                ORDER BY irp.\"Position\" , irp.CreatedTime\r\n            ", null, null, buffered: true, null, null).ToList();
	}

	private ResponseModel _CreateRefPersonal(IDbConnection db, UserModel user, InfoRefPersonalCreateModel model)
	{
		ResponseModel responseModel = new ResponseModel();
		if (db.QueryFirstOrDefault<Info_Ref_PersonalEntity>("\r\n            select * from Info_Ref_Personals where Title = @p0 limit 1\r\n            ", new
		{
			p0 = model.Title
		}, null, null, null) != null)
		{
			responseModel.Status = Status.Existed;
			responseModel.Message = Res_ValidationMessage.MustBeUniqueInfo;
		}
		else
		{
			using (IDbTransaction dbTransaction = db.BeginTransaction())
			{
				Info_Ref_PersonalEntity info_Ref_PersonalEntity = new Info_Ref_PersonalEntity
				{
					Note = model.Note,
					Id = Guid.NewGuid(),
					Title = model.Title,
					Default = model.Default,
					Position = model.Position,
					CreatedTime = DateTime.Now,
					CreatedBy = user.Id,
					AttrReference = model.AttrReference,
					IsAllowEditInProfile = model.IsAllowEditInProfile
				};
				db.Insert(info_Ref_PersonalEntity, dbTransaction, null);
				db.Execute("DELETE FROM Info_Personals WHERE RefId = @p0", new DataParam(info_Ref_PersonalEntity.Id), dbTransaction, null, null);
				db.Insert(new Info_PersonalEntity
				{
					Value = GetRefValue(info_Ref_PersonalEntity.Default),
					Id = Guid.NewGuid(),
					RefId = info_Ref_PersonalEntity.Id,
					CreatedTime = DateTime.Now,
					CreatedBy = user.Id
				}, dbTransaction, null);
				dbTransaction.Commit();
			}
			responseModel.Status = Status.Success;
			responseModel.Message = Res_Messages.UpdateSuccess;
		}
		return responseModel;
	}

	public ResponseModel CreateRefPersonal(UserModel user, InfoRefPersonalCreateModel model)
	{
		ResponseModel responseModel = new ResponseModel(Status.Success);
		using (IDbConnection db = OpenDb())
		{
			responseModel = _CreateRefPersonal(db, user, model);
			if (!responseModel.IsSuccess)
			{
				return responseModel;
			}
		}
		using IDbConnection cnn = OpenDb();
		List<Info_Ref_PersonalEntity> list = cnn.Query<Info_Ref_PersonalEntity>("SELECT * FROM Info_Ref_Personals ORDER BY \"Position\" ASC, CreatedTime DESC", null, null, buffered: true, null, null).ToList();
		for (int i = 1; i <= list.Count; i++)
		{
			Info_Ref_PersonalEntity info_Ref_PersonalEntity = list[i - 1];
			cnn.Execute("UPDATE Info_Ref_Personals SET \"Position\" = @p0 WHERE Id = @p1", new DataParam(i, info_Ref_PersonalEntity.Id), null, null, null);
		}
		return responseModel;
	}

	public InfoRefPersonalEditModel GetUpdateRefPersonal(UserModel user, Guid refPersonalId)
	{
		using IDbConnection cnn = OpenDb();
		return cnn.QueryFirstOrDefault<InfoRefPersonalEditModel>("select irp.*\r\n                    from Info_Ref_Personals irp\r\n                    where\r\n                    irp.Id = @p0\r\n                    order by irp.Position asc, irp.CreatedTime", new DataParam(refPersonalId), null, null, null);
	}

	private ResponseModel _UpdateRefPersonal(IDbConnection db, InfoRefPersonalEditModel model)
	{
		ResponseModel responseModel = new ResponseModel();
		if (db.QueryFirstOrDefault<Info_Ref_PersonalEntity>(" \r\n                select * from Info_Ref_Personals \r\n                where Id <> @p0 and Title = @p1\r\n                limit 1\r\n            ", new
		{
			p0 = model.Id,
			p1 = model.Title
		}, null, null, null) != null)
		{
			responseModel.Status = Status.Existed;
			responseModel.Message = Res_ValidationMessage.MustBeUniqueInfo;
		}
		else
		{
			Info_Ref_PersonalEntity info_Ref_PersonalEntity = db.Get<Info_Ref_PersonalEntity>(model.Id, null, null);
			if (info_Ref_PersonalEntity == null)
			{
				responseModel.Status = Status.NotFound;
				responseModel.Message = Res_ValidationMessage.NotFoundData;
			}
			else
			{
				int num = 1;
				List<Info_Ref_PersonalEntity> source = db.Query<Info_Ref_PersonalEntity>("SELECT * FROM Info_Ref_Personals", null, null, buffered: true, null, null).ToList();
				if (info_Ref_PersonalEntity.Position != model.Position)
				{
					double num2 = (double)model.Position + 0.5;
					source = (from m in source
						where m.Id != model.Id
						orderby m.Position
						select m).ThenBy((Info_Ref_PersonalEntity q) => q.CreatedTime).ToList();
					for (int i = 0; i < source.Count; i++)
					{
						Info_Ref_PersonalEntity info_Ref_PersonalEntity2 = source[i];
						if ((double)num < num2 && (double)(num + 1) > num2)
						{
							info_Ref_PersonalEntity.Position = num;
							num++;
						}
						info_Ref_PersonalEntity2.Position = num;
						num++;
						db.Execute("\r\n                            update Info_Ref_Personals set Position = @p1\r\n                            where Id = @p0\r\n                        ", new
						{
							p0 = info_Ref_PersonalEntity2.Id,
							p1 = info_Ref_PersonalEntity2.Position
						}, null, null, null);
					}
					if (num2 > (double)num)
					{
						info_Ref_PersonalEntity.Position = num;
					}
				}
				else
				{
					source = source.OrderBy((Info_Ref_PersonalEntity m) => m.Position).ThenBy((Info_Ref_PersonalEntity q) => q.CreatedTime).ToList();
					for (int j = 0; j < source.Count; j++)
					{
						source[j].Position = num;
						num++;
					}
				}
				info_Ref_PersonalEntity.Note = model.Note;
				info_Ref_PersonalEntity.Title = model.Title;
				info_Ref_PersonalEntity.Default = model.Default;
				info_Ref_PersonalEntity.UpdatedTime = DateTime.Now;
				info_Ref_PersonalEntity.AttrReference = model.AttrReference;
				info_Ref_PersonalEntity.IsAllowEditInProfile = model.IsAllowEditInProfile;
				Info_PersonalEntity info_PersonalEntity = db.QueryFirstOrDefault<Info_PersonalEntity>("\r\n                        select * from Info_Personals where RefId = @p0 limit 1\r\n                    ", new
				{
					p0 = info_Ref_PersonalEntity.Id
				}, null, null, null);
				if (info_PersonalEntity != null)
				{
					info_PersonalEntity.Value = GetRefUpdateValue(info_PersonalEntity.Value, info_Ref_PersonalEntity.Default);
					if (!string.IsNullOrWhiteSpace(model.SelectedValue))
					{
						info_PersonalEntity.Value = model.SelectedValue;
					}
					else if (model.Default != null && !model.Default.Contains("|"))
					{
						info_PersonalEntity.Value = model.SelectedValue;
					}
					else if (model.Default == null)
					{
						info_PersonalEntity.Value = string.Empty;
					}
					info_PersonalEntity.CreatedBy = BaseRepository.User.Id;
					db.Update(info_PersonalEntity, null, null);
				}
				else
				{
					info_PersonalEntity = new Info_PersonalEntity
					{
						CreatedBy = BaseRepository.User.Id,
						CreatedTime = DateTime.Now,
						Id = Guid.NewGuid(),
						RefId = info_Ref_PersonalEntity.Id,
						SiteId = 0,
						Value = model.SelectedValue
					};
					db.Insert(info_PersonalEntity, null, null);
				}
				db.Execute("DELETE FROM Info_Personals WHERE RefId = @p0 AND CreatedBy != @p1", new
				{
					p0 = info_Ref_PersonalEntity.Id,
					p1 = BaseRepository.User.Id
				}, null, null, null);
				if (info_PersonalEntity != null)
				{
					db.Execute("DELETE FROM Info_Personals WHERE RefId = @p0 AND Id != @p1", new
					{
						p0 = info_Ref_PersonalEntity.Id,
						p1 = info_PersonalEntity.Id
					}, null, null, null);
				}
				db.Update(info_Ref_PersonalEntity, null, null);
				responseModel.Status = Status.Success;
				responseModel.Message = Res_Messages.UpdateSuccess;
			}
		}
		return responseModel;
	}

	public ResponseModel UpdateRefPersonal(UserModel user, InfoRefPersonalEditModel model)
	{
		using IDbConnection db = OpenDb();
		return _UpdateRefPersonal(db, model);
	}

	public ResponseModel<int> ImportRefPersonal(UserModel user, List<InfoPersonalModel> model)
	{
		ResponseModel<int> responseModel = new ResponseModel<int>();
		using IDbConnection db = OpenDb();
		List<InfoPersonalModel> personalInfo = GetPersonalInfo(user);
		List<InfoRefPersonalCreateModel> list = new List<InfoRefPersonalCreateModel>();
		List<InfoRefPersonalEditModel> list2 = new List<InfoRefPersonalEditModel>();
		foreach (InfoPersonalModel item in model)
		{
			InfoPersonalModel infoPersonalModel = personalInfo.Where((InfoPersonalModel q) => q.Key.Trim().ToUpper() == item.Key.Trim().ToUpper()).SingleOrDefault();
			if (infoPersonalModel != null)
			{
				InfoRefPersonalEditModel item2 = new InfoRefPersonalEditModel
				{
					Id = infoPersonalModel.Id,
					Title = infoPersonalModel.Key,
					Default = item.Value,
					Position = item.Position
				};
				list2.Add(item2);
			}
			else
			{
				InfoRefPersonalCreateModel item3 = new InfoRefPersonalCreateModel
				{
					Title = item.Key,
					Default = item.Value,
					Position = item.Position
				};
				list.Add(item3);
			}
		}
		int num = 0;
		foreach (InfoRefPersonalEditModel item4 in list2)
		{
			if (_UpdateRefPersonal(db, item4).IsSuccess)
			{
				num++;
			}
		}
		foreach (InfoRefPersonalCreateModel item5 in list)
		{
			if (_CreateRefPersonal(db, user, item5).IsSuccess)
			{
				num++;
			}
		}
		responseModel.Status = Status.Success;
		responseModel.Data = num;
		return responseModel;
	}

	public ResponseModel DeleteRefPersonal(UserModel user, IEnumerable<Guid> refPersonalIds)
	{
		ResponseModel responseModel = new ResponseModel();
		using IDbConnection dbConnection = OpenDb();
		List<int> list = dbConnection.Query<int>("SELECT SiteId  FROM Info_Ref_Personals WHERE Id IN @ids", new
		{
			ids = refPersonalIds
		}, null, buffered: true, null, null).ToList().Distinct()
			.ToList();
		dbConnection.Execute("\r\n                delete from Info_Ref_Personals where Id in @ids;\r\n                delete from Info_Personals where RefId in @ids", new
		{
			ids = refPersonalIds
		}, null, null, null);
		foreach (int item in list)
		{
			List<Info_Ref_PersonalEntity> list2 = dbConnection.Query<Info_Ref_PersonalEntity>("SELECT * FROM Info_Ref_Personals WHERE SiteId = @p0  ORDER BY \"Position\"  ASC", new DataParam(item), null, buffered: true, null, null).ToList();
			int num = 1;
			foreach (Info_Ref_PersonalEntity item2 in list2)
			{
				item2.Position = num;
				num++;
			}
			dbConnection.Update(list2, null, null);
		}
		responseModel.Message = Res_Messages.DeleteSuccess;
		return responseModel;
	}

	public List<InfoBranchModel> GetBranchInfo(UserModel user, int siteId)
	{
		using IDbConnection dbConnection = OpenDb();
		List<InfoBranchModel> list = dbConnection.Query<InfoBranchModel>("\r\n                SELECT irb.Id\r\n                , irb.Title AS \"Key\"\r\n                , ib.Value AS [Value]\r\n                ,irb.\"Default\" AS [DefaultValue]\r\n                , irb.\"Position\"\r\n                , ib.RefId AS AttributeId\r\n                , ib.Id CheckId\r\n                , irb.AttrReference\r\n                , irb1.Title AS AttrReferenceName\r\n                , irb.IsAllowEditInProfile\r\n                FROM Info_Ref_Branches irb \r\n                LEFT JOIN Info_Branches ib ON irb.Id = ib.RefId AND (ib.CreatedBy = @p0)\r\n                LEFT JOIN Info_Ref_Branches irb1 ON irb.AttrReference = irb1.Id \r\n                WHERE  \r\n                irb.SiteId = @p1 OR @p1 = -1\r\n                ORDER BY irb.\"Position\" ASC, irb.CreatedTime ASC \r\n            ", new DataParam(user?.Id, siteId), null, buffered: true, null, null).ToList();
		List<InfoBranchModel> list2 = list.Where((InfoBranchModel q) => q.CheckId == Guid.Empty).ToList();
		if (list2 != null && list2.Count > 0)
		{
			foreach (InfoBranchModel item in list2)
			{
				Info_BranchEntity info_BranchEntity = new Info_BranchEntity
				{
					RefId = item.Id,
					Value = item.DefaultValue,
					Id = Guid.NewGuid(),
					SiteId = siteId,
					CreatedTime = DateTime.Now,
					UpdatedTime = DateTime.Now
				};
				dbConnection.Insert(info_BranchEntity, null, null);
				item.AttributeId = info_BranchEntity.RefId;
				item.Value = item.DefaultValue;
			}
		}
		return list;
	}

	public ResponseModel UpdateBranchInfo(UserModel user, InfoBranchUpdateItemModel model)
	{
		ResponseModel responseModel = new ResponseModel
		{
			Status = Status.Success
		};
		using (IDbConnection dbConnection = OpenDb())
		{
			Info_Ref_BranchEntity info_Ref_BranchEntity = dbConnection.QueryFirstOrDefault<Info_Ref_BranchEntity>("\r\n           SELECT * FROM Info_Ref_Branches irb WHERE irb.Id = @p0\r\n            ", new
			{
				p0 = model.RefId
			}, null, null, null);
			if (info_Ref_BranchEntity == null)
			{
				responseModel.Status = Status.NotFound;
				responseModel.Message = "Không tìm thấy thông tin người dùng!";
				return responseModel;
			}
			Info_BranchEntity info_BranchEntity = dbConnection.QueryFirstOrDefault<Info_BranchEntity>("\r\n            SELECT * FROM Info_Branches ib WHERE ib.RefId = @p0 AND ib.CreatedBy = @p1\r\n            ", new DataParam(info_Ref_BranchEntity.Id, user.Id), null, null, null);
			if (info_BranchEntity != null)
			{
				info_BranchEntity.Value = model.Value;
				info_BranchEntity.UpdatedTime = DateTime.Now;
				dbConnection.Update(info_BranchEntity, null, null);
			}
			else
			{
				dbConnection.Insert(new Info_BranchEntity
				{
					RefId = info_Ref_BranchEntity.Id,
					Value = model.Value,
					Id = Guid.NewGuid(),
					CreatedTime = DateTime.Now,
					UpdatedTime = DateTime.Now
				}, null, null);
			}
		}
		return responseModel;
	}

	public ResponseModel UpdateBranchInfos(UserModel user, List<InfoBranchUpdateItemModel> list)
	{
		ResponseModel responseModel = new ResponseModel();
		using IDbConnection dbConnection = OpenDb();
		using IDbTransaction dbTransaction = dbConnection.BeginTransaction();
		dbConnection.Execute("delete from Info_Branches", dbTransaction, null, null, null);
		foreach (InfoBranchUpdateItemModel item in list)
		{
			dbConnection.Insert(new Info_BranchEntity
			{
				RefId = item.RefId,
				Value = item.Value,
				Id = Guid.NewGuid(),
				CreatedTime = DateTime.Now,
				UpdatedTime = DateTime.Now
			}, dbTransaction, null);
		}
		dbTransaction.Commit();
		responseModel.Message = Res_Messages.UpdateSuccess;
		return responseModel;
	}

	public List<InfoGeneralModel> GetGeneralInfo(UserModel user)
	{
		using IDbConnection cnn = OpenDb();
		return cnn.Query<InfoGeneralModel>("\r\n                select ref.Id, ref.Title as [Key], g.Value as [Value], ref.Note, ref.[Default] as DefaultValue,\r\n                    ref.Id as AttributeId, ref.Position\r\n                from Info_Ref_Generals ref left join Info_Generals g on ref.Id = g.RefId\r\n                order by ref.Position asc, ref.CreatedTime asc", null, null, buffered: true, null, null).ToList();
	}

	public ResponseModel UpdateGeneralInfo(UserModel user, InfoGeneralUpdateItemModel model)
	{
		ResponseModel result = new ResponseModel
		{
			Status = Status.Success
		};
		using IDbConnection dbConnection = OpenDb();
		Info_GeneralEntity info_GeneralEntity = dbConnection.QueryFirstOrDefault<Info_GeneralEntity>("\r\n                select * from Info_Generals where RefId = @p0 limit 1\r\n            ", new
		{
			p0 = model.Id
		}, null, null, null);
		using IDbTransaction dbTransaction = dbConnection.BeginTransaction();
		if (info_GeneralEntity != null)
		{
			info_GeneralEntity.Value = model.Value;
			info_GeneralEntity.UpdatedTime = DateTime.Now;
			dbConnection.Update(info_GeneralEntity, dbTransaction, null);
		}
		else
		{
			dbConnection.Insert(new Info_GeneralEntity
			{
				RefId = info_GeneralEntity.Id,
				Value = info_GeneralEntity.Value,
				Id = Guid.NewGuid(),
				CreatedTime = DateTime.Now,
				UpdatedTime = DateTime.Now
			}, dbTransaction, null);
		}
		dbTransaction.Commit();
		return result;
	}

	public ResponseModel UpdateGeneralInfo(UserModel user, List<InfoGeneralUpdateItemModel> list)
	{
		ResponseModel responseModel = new ResponseModel();
		using IDbConnection dbConnection = OpenDb();
		using IDbTransaction dbTransaction = dbConnection.BeginTransaction();
		dbConnection.Execute("delete from Info_Generals", dbTransaction, null, null, null);
		foreach (InfoGeneralUpdateItemModel item in list)
		{
			dbConnection.Insert(new Info_GeneralEntity
			{
				RefId = item.Id,
				Value = item.Value,
				Id = Guid.NewGuid(),
				SiteId = user.SiteId,
				CreatedTime = DateTime.Now,
				UpdatedTime = DateTime.Now
			}, dbTransaction, null);
		}
		dbTransaction.Commit();
		responseModel.Message = Res_Messages.UpdateSuccess;
		return responseModel;
	}

	public List<InfoPersonalModel> GetPersonalInfo(UserModel user)
	{
		using IDbConnection cnn = OpenDb();
		return cnn.Query<InfoPersonalModel>("\r\n                SELECT\r\n                irp.Id \r\n                , irp.Title AS \"Key\"\r\n                , irp.\"Default\" AS Value\r\n                , ip.Value AS SelectedValue\r\n                , irp.Id AS AttributeId\r\n                , irp.\"Position\"\r\n                , irp.AttrReference\r\n                , irp1.Title AS AttrReferenceName\r\n                , irp.IsAllowEditInProfile\r\n                FROM \r\n                Info_Ref_Personals irp \r\n                LEFT JOIN Info_Personals ip ON irp.Id = ip.RefId \r\n                LEFT JOIN Info_Ref_Personals irp1 ON irp.AttrReference = irp1.Id \r\n                ORDER BY irp.\"Position\" ASC, irp.CreatedTime ASC ", null, null, buffered: true, null, null).ToList();
	}

	public ResponseModel UpdatePersonalInfo(UserModel user, InfoPersonalUpdateItemModel model)
	{
		ResponseModel responseModel = new ResponseModel
		{
			Status = Status.Success
		};
		using (IDbConnection dbConnection = OpenDb())
		{
			Info_Ref_PersonalEntity info_Ref_PersonalEntity = dbConnection.QueryFirstOrDefault<Info_Ref_PersonalEntity>("\r\n                SELECT * FROM Info_Ref_Personals irp WHERE irp.Id = @p0\r\n            ", new
			{
				p0 = model.RefId
			}, null, null, null);
			if (info_Ref_PersonalEntity == null)
			{
				responseModel.Status = Status.NotFound;
				responseModel.Message = "Không tìm thấy thông tin người dùng";
			}
			Info_PersonalEntity info_PersonalEntity = dbConnection.QueryFirstOrDefault<Info_PersonalEntity>("\r\n                SELECT * FROM Info_Personals ip WHERE ip.RefId = @p0 AND ip.CreatedBy = @p1\r\n            ", new DataParam(model.RefId, user.Id), null, null, null);
			if (info_PersonalEntity != null)
			{
				info_PersonalEntity.Value = model.Value;
				info_PersonalEntity.UpdatedTime = DateTime.Now;
				info_PersonalEntity.CreatedBy = BaseRepository.User.Id;
				dbConnection.Update(info_PersonalEntity, null, null);
			}
			else
			{
				dbConnection.Insert(new Info_PersonalEntity
				{
					RefId = info_Ref_PersonalEntity.Id,
					Value = model.Value,
					Id = Guid.NewGuid(),
					CreatedTime = DateTime.Now,
					UpdatedTime = DateTime.Now,
					CreatedBy = BaseRepository.User.Id
				}, null, null);
			}
		}
		return responseModel;
	}

	public ResponseModel UpdatePersonalInfo(UserModel user, List<InfoPersonalUpdateItemModel> list)
	{
		ResponseModel responseModel = new ResponseModel();
		using IDbConnection dbConnection = OpenDb();
		using IDbTransaction dbTransaction = dbConnection.BeginTransaction();
		dbConnection.Execute("delete from Info_Personals", dbTransaction, null, null, null);
		foreach (InfoPersonalUpdateItemModel item in list)
		{
			dbConnection.Insert(new Info_PersonalEntity
			{
				RefId = item.RefId,
				Value = item.Value,
				Id = Guid.NewGuid(),
				CreatedTime = DateTime.Now,
				UpdatedTime = DateTime.Now
			}, dbTransaction, null);
		}
		dbTransaction.Commit();
		responseModel.Message = Res_Messages.UpdateSuccess;
		return responseModel;
	}

	private string GetRefValue(string defaultValue)
	{
		if (!string.IsNullOrEmpty(defaultValue) && defaultValue.Contains('|'))
		{
			return defaultValue.Split(new char[1] { '|' }, StringSplitOptions.RemoveEmptyEntries)[0];
		}
		return defaultValue;
	}

	private string GetRefUpdateValue(string updateValue, string refValue)
	{
		if (!string.IsNullOrEmpty(refValue) && refValue.Contains('|'))
		{
			string[] array = refValue.Split(new char[1] { '|' }, StringSplitOptions.RemoveEmptyEntries);
			if (!array.Contains(updateValue))
			{
				updateValue = array[0];
			}
		}
		return updateValue;
	}

	public List<InfoSiteModel> GetSites(UserModel user)
	{
		using IDbConnection cnn = OpenDb();
		return cnn.Query<InfoSiteModel>("SELECT * FROM Info_Sites", null, null, buffered: true, null, null).ToList();
	}

	public int GetSiteIDX(UserModel user)
	{
		using IDbConnection cnn = OpenDb();
		return cnn.QueryFirst<int>("SELECT MAX(Id) FROM Info_Sites", null, null, null, null) + 1;
	}

	public ResponseModel InsertSite(UserModel user, InfoSiteModel model)
	{
		ResponseModel responseModel = new ResponseModel();
		int siteIDX = GetSiteIDX(user);
		if (siteIDX != model.Id)
		{
			responseModel.Status = Status.NotFound;
			responseModel.Message = "Không tìm thấy chi nhánh!";
			return responseModel;
		}
		if (GetSites(user).Exists((InfoSiteModel q) => q.Title.ToLower() == model.Title.ToLower()))
		{
			responseModel.Status = Status.Existed;
			responseModel.Message = "Trùng tên chi nhánh!";
			return responseModel;
		}
		Info_SiteEntity entityToInsert = new Info_SiteEntity
		{
			Id = siteIDX,
			Title = model.Title,
			CreatedTime = DateTime.Now,
			UpdatedTime = null,
			CreatedBy = user.Id.ToString()
		};
		using IDbConnection connection = OpenDb();
		connection.Insert(entityToInsert, null, null);
		responseModel.Status = Status.Success;
		return responseModel;
	}

	public ResponseModel UpdateSite(UserModel user, InfoSiteModel model)
	{
		ResponseModel responseModel = new ResponseModel();
		using IDbConnection dbConnection = OpenDb();
		Info_SiteEntity info_SiteEntity = dbConnection.QueryFirstOrDefault<Info_SiteEntity>("SELECT * FROM Info_Sites WHERE Id = @p0", new DataParam(model.Id), null, null, null);
		if (info_SiteEntity == null)
		{
			responseModel.Status = Status.NotFound;
			return responseModel;
		}
		info_SiteEntity.Title = model.Title;
		info_SiteEntity.UpdatedTime = DateTime.Now;
		dbConnection.Update(info_SiteEntity, null, null);
		responseModel.Status = Status.Success;
		return responseModel;
	}

	public ResponseModel DeleteSite(UserModel user, InfoSiteModel model)
	{
		ResponseModel responseModel = new ResponseModel();
		using IDbConnection dbConnection = OpenDb();
		Info_SiteEntity info_SiteEntity = dbConnection.QueryFirstOrDefault<Info_SiteEntity>("SELECT * FROM Info_Sites WHERE Id = @p0", new DataParam(model.Id), null, null, null);
		if (info_SiteEntity == null)
		{
			responseModel.Status = Status.NotFound;
			responseModel.Message = "Không tìm thấy chi nhánh";
			return responseModel;
		}
		if (info_SiteEntity.Id == 0)
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = "Không thể xóa chi nhánh mặc định";
			return responseModel;
		}
		dbConnection.Delete(info_SiteEntity, null, null);
		dbConnection.Execute("DELETE FROM Info_Branches WHERE SiteId  = @p0", new DataParam(info_SiteEntity.Id), null, null, null);
		dbConnection.Execute("DELETE FROM Info_Ref_Branches WHERE SiteId = @p0", new DataParam(info_SiteEntity.Id), null, null, null);
		responseModel.Status = Status.Success;
		return responseModel;
	}
}
