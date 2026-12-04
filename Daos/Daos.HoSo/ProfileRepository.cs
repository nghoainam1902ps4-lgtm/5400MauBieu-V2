using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Threading;
using Dapper;
using Dapper.Contrib.Extensions;
using Models.Entities;
using Models.Enums;
using Models.Interfaces.Profile;
using Models.Interfaces.Server;
using Models.Models.Core;
using Models.Models.Profile;
using Models.ResourceFiles.Messages;
using Models.ResourceFiles.Profile;

namespace Daos.HoSo;

public class ProfileRepository : BaseRepository, IProfileRepository
{
	public ProfileRepository(IConnection connection)
		: base(connection)
	{
	}

	public ProfileShowTypeModel IsTemplateCategoryType(UserModel user, Guid folderTemplateId)
	{
		ProfileShowTypeModel profileShowTypeModel = new ProfileShowTypeModel();
		using IDbConnection cnn = OpenDb();
		TemplateFolderEntity templateFolderEntity = cnn.QueryFirstOrDefault<TemplateFolderEntity>("SELECT * FROM Template_Folders WHERE Id = @p0", new
		{
			p0 = folderTemplateId
		}, null, null, null);
		if (templateFolderEntity == null)
		{
			return profileShowTypeModel;
		}
		profileShowTypeModel.IsShowCategoryType = templateFolderEntity.IsShowCategoryType == true;
		profileShowTypeModel.SelectedFolderId = templateFolderEntity.SelectedFolderId;
		return profileShowTypeModel;
	}

	public ProfileFolderTemplateModel GetFolderTemplate(UserModel user, Guid folderTemplateId)
	{
		ProfileFolderTemplateModel profileFolderTemplateModel = null;
		using (IDbConnection dbConnection = OpenDb())
		{
			TemplateFolderEntity templateFolderEntity = dbConnection.Get<TemplateFolderEntity>(folderTemplateId, null, null);
			if (templateFolderEntity != null || folderTemplateId == Guid.Empty)
			{
				profileFolderTemplateModel = new ProfileFolderTemplateModel
				{
					Title = templateFolderEntity?.Title,
					FullTitle = templateFolderEntity?.Title,
					IsShowProjectButton = (templateFolderEntity?.IsShowProjectButton == true),
					IsHideBranchAttributes = (templateFolderEntity?.IsHideBranchAttributes == true),
					IsHideFolderAttributes = (templateFolderEntity?.IsHideFolderAttributes == true),
					IsHidePersonalAttributes = (templateFolderEntity?.IsHidePersonalAttributes == true),
					Properties = new List<ProfileTemplatePropertyModel>(),
					TemplateButtons = new List<ProfileTemplateButtonModel>(),
					Tables = new List<ProfileTemplateTableModel>()
				};
				foreach (TemplateAttributeEntityExModel item in dbConnection.Query<TemplateAttributeEntityExModel>("\r\n                    select ta.*, ca.Title as Title\r\n                    from Template_Attributes ta inner join Client_Attributes ca on ta.AttributeId = ca.Id\r\n                    where ta.FolderId = @p1 \r\n                    union\r\n                    select ta.*, ta.Note as Title\r\n\t\t\t\t\tfrom Template_Attributes ta\r\n\t\t\t\t\twhere ta.FolderId= @p1 \r\n\t\t\t\t\t\tand AttributeId = @p2\r\n                    Order by ta.Position asc, ta.CreatedTime asc\r\n                ", new
				{
					p1 = folderTemplateId,
					p2 = Guid.Empty
				}, null, buffered: true, null, null))
				{
					ProfileTemplatePropertyModel profileTemplatePropertyModel = new ProfileTemplatePropertyModel
					{
						Id = item.Id,
						Name = item.Title,
						Formula = item.Formular,
						IsHideRow = !item.IsShow,
						IsPrimary = item.IsPrimary,
						AttributeId = item.AttributeId,
						DataType = (DataType)item.DataType,
						AutoFormula = item.AutoFormular,
						AttrReference = item.AttrReference,
						IsSearch = item.IsSearch
					};
					if (profileTemplatePropertyModel.DataType == DataType.Note)
					{
						profileTemplatePropertyModel.AttributeId = profileTemplatePropertyModel.Id;
					}
					if (item.Color != null && int.TryParse(item.Color, out var result))
					{
						profileTemplatePropertyModel.Color = result;
					}
					if (item.FontColor != null && int.TryParse(item.FontColor, out var result2))
					{
						profileTemplatePropertyModel.FontColor = result2;
					}
					profileFolderTemplateModel.Properties.Add(profileTemplatePropertyModel);
				}
				foreach (TemplateDocumentEntity item2 in dbConnection.Query<TemplateDocumentEntity>("\r\n                    select td.*\r\n                    from Template_Documents td\r\n                    where td.SiteId = @p0 and td.FolderId = @p1 and td.IsShow = 1\r\n                    order by td.Position, td.CreatedTime\r\n                ", new
				{
					p0 = user.SiteId,
					p1 = folderTemplateId
				}, null, buffered: true, null, null))
				{
					profileFolderTemplateModel.TemplateButtons.Add(new ProfileTemplateButtonModel
					{
						IsPdf = item2.IsPdf,
						Title = item2.Title,
						TemplateId = item2.Id,
						FileId = item2.FileId,
						RemoteFileName = item2.FileName,
						Color = item2.Color,
						Note = item2.Note,
						IsShowBreakLine = (item2.IsShowBreakLine == true),
						FromFileType = item2.FromFileType.GetValueOrDefault(),
						IsMultiPrint = (item2.IsMultiPrint == true),
						MultiPrintAssetCode = item2.MultiPrintAssetCode
					});
				}
				profileFolderTemplateModel.Tables = dbConnection.Query<ProfileTemplateTableModel>("\r\n                    select tac.Id as CategoryId, tac.Title, tac.Code\r\n                    from Template_AssetCategories tac\r\n                    where tac.SiteId = @p1 and tac.id in (\r\n\t                    select c.Id \r\n                        from Template_AssetAttributes a \r\n                            inner join Template_AssetCategories c on a.CategoryId = c.Id\r\n\t                        inner join Template_Assets ta on ta.folderid = a.FolderId and ta.categoryid = a.CategoryId\r\n                        where ta.IsShow = 1 and a.IsShow = 1 and a.FolderId = @p0 and a.SiteId = @p1\r\n\t                    group by c.Id\r\n                    )\r\n                    order by tac.Position asc, tac.CreatedTime asc\r\n                ", new
				{
					p0 = folderTemplateId,
					p1 = user.SiteId
				}, null, buffered: true, null, null).ToList();
				List<TemplateAssetAttributeEntityExModel> source = dbConnection.Query<TemplateAssetAttributeEntityExModel>("\r\n\t                select taa.*, caa.Title\r\n                    from Template_AssetAttributes taa inner join Template_AssetCategories tac on taa.CategoryId = tac.Id\r\n\t                    inner join Template_Assets ta on ta.folderid = taa.FolderId and ta.categoryid = taa.CategoryId\r\n                        inner join Client_AssetAttributes caa on taa.ClientAssetAttributeId = caa.Id\r\n                    where taa.FolderId = @p0 and taa.SiteId = @p1\r\n                    union\r\n                    select taa.*, taa.Note as Title\r\n                    from Template_AssetAttributes taa\r\n                    where taa.ClientAssetAttributeId = @p2\r\n\t                    and taa.FolderId = @p0 and taa.SiteId = @p1\r\n\t                order by taa.CategoryId, taa.Position, taa.CreatedTime\r\n                ", new
				{
					p0 = folderTemplateId,
					p1 = user.SiteId,
					p2 = Guid.Empty
				}, null, buffered: true, null, null).ToList();
				foreach (ProfileTemplateTableModel table in profileFolderTemplateModel.Tables)
				{
					table.Properties = new List<ProfileTemplateTableRowModel>();
					table.AssetTotals = new List<ProfileTemplateAssetTotalModel>();
					IEnumerable<TemplateAssetAttributeEntityExModel> source2 = source.Where((TemplateAssetAttributeEntityExModel m) => m.CategoryId == table.CategoryId);
					table.Properties = source2.Select((TemplateAssetAttributeEntityExModel m) => new ProfileTemplateTableRowModel
					{
						Key = m.Title,
						Color = m.Color,
						AttributeId = m.Id,
						Formula = m.Formular,
						DataType = (DataType)m.DataType,
						ClientAssetAttributeId = m.ClientAssetAttributeId,
						FontColor = m.FontColor,
						AutoFormula = m.AutoFormular,
						AttrReference = m.AttrReference,
						IsHideRow = !m.IsShow
					}).ToList();
					foreach (TemplateAssetAttributeEntityExModel item3 in source2.Where((TemplateAssetAttributeEntityExModel m) => m.HasTotal))
					{
						table.AssetTotals.Add(new ProfileTemplateAssetTotalModel
						{
							AttributeId = item3.Id,
							ExtendTotalName = item3.Extension,
							ClientAssetAttributeId = item3.ClientAssetAttributeId,
							PropName = item3.Title,
							TotalName = string.Format(ProfileRes.TotalName, item3.Title),
							TotalNameString = string.Format(ProfileRes.TotalNameString, item3.Title)
						});
					}
				}
			}
		}
		return profileFolderTemplateModel;
	}

	public bool IsAutoPrintFolderTemplate(UserModel user, Guid folderTemplateId)
	{
		using IDbConnection cnn = OpenDb();
		bool? flag = cnn.QueryFirstOrDefault<bool?>("\r\n                    SELECT IsAutoPrint\r\n                    FROM Template_FolderRoles tfr \r\n                    WHERE \r\n                    tfr.FolderId = @p0\r\n                    AND tfr.UserId = @p1", new
		{
			p0 = folderTemplateId,
			p1 = user.Id
		}, null, null, null);
		if (!flag.HasValue)
		{
			cnn.Execute("\r\n                    INSERT INTO Template_FolderRoles (FolderId,UserId,IsAutoPrint) \r\n                    VALUES (@p0, @p1, @p2)", new
			{
				p0 = folderTemplateId,
				p1 = user.Id,
				p2 = false
			}, null, null, null);
		}
		return flag == true;
	}

	public ResponseModel SaveAutoPrintFolderTemplate(UserModel user, Guid folderTemplateId, bool isAutoPrint)
	{
		using (IDbConnection cnn = OpenDb())
		{
			cnn.Execute("\r\n                    UPDATE Template_FolderRoles SET IsAutoPrint = @p2 \r\n                    WHERE \r\n                    FolderId = @p0\r\n                    AND UserId = @p1", new
			{
				p0 = folderTemplateId,
				p1 = user.Id,
				p2 = isAutoPrint
			}, null, null, null);
		}
		return new ResponseModel
		{
			Status = Status.Success
		};
	}

	public FolderInitInfoModel GetFolderInitInfo(UserModel user, Guid folderId)
	{
		FolderInitInfoModel folderInitInfoModel = new FolderInitInfoModel();
		using (IDbConnection cnn = OpenDb())
		{
			FolderInitInfoBinder folderInitInfoBinder = cnn.QueryFirstOrDefault<FolderInitInfoBinder>("\r\n                select count(*) as Total, tf.IsShowProjectButton, \r\n                    tf.IsHideBranchAttributes, tf.IsHideFolderAttributes, tf.IsHidePersonalAttributes\r\n                from Template_Documents td inner join Template_Folders tf on td.FolderId = tf.Id\r\n                where td.IsShow = 1 and td.SiteId = @p0 and td.FolderId = @p1\r\n                group by tf.IsShowProjectButton, tf.IsShowAssetButton,\r\n                    tf.IsHideBranchAttributes, tf.IsHideFolderAttributes, tf.IsHidePersonalAttributes\r\n            ", new
			{
				p0 = user.SiteId,
				p1 = folderId
			}, null, null, null);
			if (folderInitInfoBinder != null)
			{
				folderInitInfoModel.IsHideBranchAttributes = folderInitInfoBinder.IsHideBranchAttributes == true;
				folderInitInfoModel.IsHideFolderAttributes = folderInitInfoBinder.IsHideFolderAttributes == true;
				folderInitInfoModel.IsHidePersonalAttributes = folderInitInfoBinder.IsHidePersonalAttributes == true;
				folderInitInfoModel.ButtonTotal = folderInitInfoBinder.Total + (folderInitInfoBinder.IsShowProjectButton ? 1 : 0);
			}
		}
		return folderInitInfoModel;
	}

	public List<ProfileAssetAttributeModel> GetAssetAttributes(UserModel user, Guid folderId, Guid assetCategoryId)
	{
		List<ProfileAssetAttributeModel> list = new List<ProfileAssetAttributeModel>();
		using IDbConnection cnn = OpenDb();
		foreach (TemplateAssetAttributeEntityExModel item in cnn.Query<TemplateAssetAttributeEntityExModel>("\r\n                select ta.*, ca.Title as Title\r\n                from Template_AssetAttributes ta inner join Client_AssetAttributes ca on  ta.ClientAssetAttributeId = ca.Id\r\n                where ca.SiteId = @p0 and ta.FolderId = @p1 and ta.CategoryId = @p2\r\n                union\r\n                select ta.*, ta.Note as Title\r\n                from Template_AssetAttributes ta\r\n                where ta.SiteId = @p0 and ta.FolderId = @p1 and ta.CategoryId = @p2 and ta.ClientAssetAttributeId = @p3\r\n                order by ta.Position", new
		{
			p0 = user.SiteId,
			p1 = folderId,
			p2 = assetCategoryId,
			p3 = Guid.Empty
		}, null, buffered: true, null, null))
		{
			ProfileAssetAttributeModel profileAssetAttributeModel = new ProfileAssetAttributeModel
			{
				Id = item.Id,
				Key = item.Title,
				Formular = item.Formular,
				DataType = (DataType)item.DataType
			};
			if (item.Color != null && int.TryParse(item.Color, out var result))
			{
				profileAssetAttributeModel.Color = result;
			}
			list.Add(profileAssetAttributeModel);
		}
		return list;
	}

	public List<SearchResultItemModel> Search(UserModel user, IEnumerable<Guid> displayColumns, Guid templateId, Guid attributeId, string text, int searchType, int PageSize)
	{
		List<SearchResultItemModel> list = new List<SearchResultItemModel>();
		TextInfo textInfo = Thread.CurrentThread.CurrentCulture.TextInfo;
		using (IDbConnection cnn = OpenDb())
		{
			cnn.Execute("DELETE FROM SearchClient_Temp", null, null, null, null);
			if (string.IsNullOrEmpty(text))
			{
				cnn.Execute("\r\n                    INSERT INTO SearchClient_Temp(SiteId, Id, CreatedTime,CreatedBy, UpdatedTime)\r\n                    SELECT cci.SiteId, cci.Id,cci.CreatedTime,cci.CreatedBy,\r\n                           IFNULL(cci.UpdatedTime,cci.CreatedTime) as UpdatedTime\r\n                    FROM Client_ClientInfo cci where cci.SiteId = @p0 and cci.CreatedBy = @p1\r\n                    ORDER BY UpdatedTime DESC\r\n                    LIMIT (@p2)\r\n                ", new
				{
					p0 = user.SiteId,
					p1 = user.Id,
					p2 = PageSize
				}, null, null, null);
			}
			else
			{
				cnn.Execute("\r\n                    INSERT INTO SearchClient_Temp(SiteId, Id, CreatedTime,CreatedBy, UpdatedTime)\r\n                    SELECT cci.SiteId, cci.Id,cci.CreatedTime,cci.CreatedBy,\r\n                           IFNULL(cci.UpdatedTime,cci.CreatedTime) as UpdatedTime\r\n                    FROM Client_ClientInfo cci\r\n\t\t\t\t\t\tinner join Client_AttributeValues cav on cci.Id = cav.ClientId                    \r\n                    WHERE cci.SiteId = @p0 and cci.CreatedBy = @p1 and cav.AttributeId = @p3 \r\n                        and (cav.Value like @p4 or cav.Value like @p5 or cav.Value like @p6 or cav.Value like @p7)\r\n                    ORDER BY UpdatedTime DESC\r\n                    LIMIT (@p2)\r\n                ", new
				{
					p0 = user.SiteId,
					p1 = user.Id,
					p2 = PageSize,
					p3 = attributeId,
					p4 = "%" + text.ToLower() + "%",
					p5 = "%" + text.ToUpper() + "%",
					p6 = "%" + text + "%",
					p7 = "%" + textInfo.ToTitleCase(text) + "%"
				}, null, null, null);
			}
			IEnumerable<SearchResultItemBind> source = cnn.Query<SearchResultItemBind>("\r\n                SELECT _tem.Id as ClientId, _tem.CreatedTime, _tem.UpdatedTime,\r\n                    cav.AttributeId, cav.Value as AttributeValue\r\n                FROM SearchClient_Temp _tem\r\n                    INNER JOIN Client_AttributeValues cav ON _tem.Id=cav.ClientId \r\n                WHERE cav.AttributeId in @ids\r\n            ", new
			{
				ids = displayColumns
			}, null, buffered: true, null, null);
			// Gom nhóm một lượt thay vì quét lại toàn bộ source cho mỗi KH (O(n²)).
			foreach (IGrouping<Guid, SearchResultItemBind> clientGroup in source.GroupBy((SearchResultItemBind m) => m.ClientId))
			{
				Guid clientid = clientGroup.Key;
				SearchResultItemBind searchResultItemBind = clientGroup.First();
				SearchResultItemModel searchResultItemModel = new SearchResultItemModel
				{
					ClientId = searchResultItemBind.ClientId,
					CreatedName = searchResultItemBind.CreatedName,
					UpdatedTime = (searchResultItemBind.UpdatedTime.HasValue ? searchResultItemBind.UpdatedTime.Value : searchResultItemBind.CreatedTime)
				};
				List<SearchResultItemBind> source2 = clientGroup.ToList();
				searchResultItemModel.Properties = source2.Select((SearchResultItemBind m) => new SearchResultPropertyModel
				{
					AttributeId = m.AttributeId,
					Value = m.AttributeValue
				}).ToList();
				list.Add(searchResultItemModel);
			}
		}
		return list?.OrderByDescending((SearchResultItemModel m) => m.UpdatedTime)?.ToList();
	}

	public List<ProfileClientAssetSearchModel> SearchAsset(UserModel user, string text, Guid categoryId, List<Guid> displayColumns, Guid searchCondition)
	{
		List<ProfileClientAssetSearchModel> list = new List<ProfileClientAssetSearchModel>();
		if (displayColumns == null || displayColumns.Count == 0)
		{
			return list;
		}
		text = text ?? string.Empty;
		using IDbConnection cnn = OpenDb();
		string text2 = Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(text.Trim().ToLower());
		string text3 = "";
		for (int i = 0; i < displayColumns.Count(); i++)
		{
			text3 = text3 + "COLUMN" + i + ".[Value] Column" + i + ", ";
		}
		string text4 = "SELECT " + text3 + "\r\n                  CLIENT.Id ClientId, ASSET.Id AssetId, ASSET.Title AssetTitle, CATEGORY.Title AssetCategoryTitle, ASSET.Position\r\n                  FROM\r\n                  Client_ClientInfo CLIENT\r\n                  INNER JOIN Client_Assets ASSET ON ASSET.ClientId = CLIENT.Id\r\n                  INNER JOIN Template_AssetCategories CATEGORY ON ASSET.CategoryId = CATEGORY.Id AND CATEGORY.Id = @categoryId\r\n                  ";
		int num = 0;
		for (int j = 0; j < displayColumns.Count(); j++)
		{
			text4 = text4 + "LEFT JOIN Client_AttributeValues COLUMN" + j + " ON COLUMN" + j + ".ClientId = CLIENT.Id AND COLUMN" + j + ".AttributeId = @p" + j + "\n";
			if (displayColumns[j] == searchCondition)
			{
				num = j;
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			text4 += "WHERE CLIENT.CreatedBy = @userId AND \n";
			text4 = text4 + "COLUMN" + num + ".AttributeId = @p" + num + " AND (\n";
			for (int k = 0; k < displayColumns.Count(); k++)
			{
				if (k == num)
				{
					text4 += $"COLUMN{k}.[Value] LIKE @searchText OR COLUMN{k}.[Value] LIKE @searchTextUp OR COLUMN{k}.[Value] LIKE @searchTextDown OR COLUMN{k}.[Value] LIKE @searchTextCapitalize OR ";
				}
			}
			text4 += "ASSET.Title LIKE @searchText OR ASSET.Title LIKE @searchTextUp OR ASSET.Title LIKE @searchTextDown OR ASSET.Title LIKE @searchTextCapitalize)";
		}
		else
		{
			text4 += "WHERE CLIENT.CreatedBy = @userId AND \n";
			text4 = text4 + "COLUMN" + num + ".AttributeId = @p" + num;
		}
		text4 += "\n ORDER BY CLIENT.UpdatedTime DESC, CLIENT.CreatedTime DESC";
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		for (int l = 0; l < displayColumns.Count; l++)
		{
			dictionary.Add("p" + l, displayColumns[l]);
		}
		dictionary.Add("categoryId", categoryId);
		dictionary.Add("userId", user.Id);
		dictionary.Add("searchText", "%" + text.Trim() + "%");
		dictionary.Add("searchTextUp", "%" + text.Trim().ToUpper() + "%");
		dictionary.Add("searchTextDown", "%" + text.Trim().ToLower() + "%");
		dictionary.Add("searchTextCapitalize", "%" + text2 + "%");
		return cnn.Query<ProfileClientAssetSearchModel>(text4, dictionary, null, buffered: true, null, null).ToList();
	}

	public ProfileClientInfoModel GetAsset(UserModel user, List<Guid> AssetIds)
	{
		ProfileClientInfoModel profileClientInfoModel = null;
		using (IDbConnection cnn = OpenDb())
		{
			profileClientInfoModel = new ProfileClientInfoModel();
			List<ClientAssetItemBinder> list = cnn.Query<ClientAssetItemBinder>("\r\n                    select ca.Id as AssetId\r\n                        ,caa.Id as AssetAttributeId\r\n                        ,taa.FolderId as FolderId\r\n                        ,caa.AssetCategoryId as CategoryId\r\n                        ,cav.Value\r\n                        ,ca.Title\r\n                        ,ca.Position as AssetOrder\r\n                        ,ca.IsSelected,\r\n                        caa.Title as [Key]\r\n                    from Client_Assets ca \r\n                        inner join Client_AssetAttributeValues cav on ca.Id = cav.AssetId\r\n                        inner join Client_AssetAttributes caa on cav.AttributeId = caa.Id\r\n\t                    inner join Template_AssetAttributes taa on taa.ClientAssetAttributeId = caa.Id\r\n                    where ca.Id in @Ids\r\n                ", new
			{
				Ids = AssetIds
			}, null, buffered: true, null, null).ToList();
			if (list != null)
			{
				profileClientInfoModel.AssetCategories = (from category in list
					group category by category.CategoryId into cat
					select new ProfileClientAssetCategoryModel
					{
						CategoryId = cat.Key,
						ClientAssets = (from a in cat
							group a by a.AssetId into a
							select new ProfileClientAssetModel
							{
								AssetId = a.Key,
								IsSelected = a.First().IsSelected,
								CategoryId = cat.Key,
								Title = a.First().Title,
								Position = a.First().AssetOrder,
								Properties = a.Select((ClientAssetItemBinder property) => new ProfileClientAssetPropertyModel
								{
									Key = property.Key,
									Value = property.Value,
									ClientAssetAttributeId = property.AssetAttributeId
								}).ToList()
							} into m
							orderby m.Position
							select m).ToList()
					}).ToList();
				profileClientInfoModel.AssetCategories.ForEach(delegate(ProfileClientAssetCategoryModel p)
				{
					if (!p.ClientAssets.Any((ProfileClientAssetModel pp) => pp.IsSelected))
					{
						foreach (ProfileClientAssetModel clientAsset in p.ClientAssets)
						{
							clientAsset.IsSelected = true;
						}
					}
				});
			}
		}
		return profileClientInfoModel;
	}

	public Guid UpdateProfileClient(UserModel user, ProfileClientInfoModel clientInfo)
	{
		using IDbConnection dbConnection = OpenDb();
		Guid empty = Guid.Empty;
		if (!clientInfo.ClientId.HasValue || clientInfo.ClientId == Guid.Empty)
		{
			return CreateClient(dbConnection, user, clientInfo);
		}
		ClientInfoEntity clientInfoEntity = dbConnection.Get<ClientInfoEntity>(clientInfo.ClientId, null, null);
		if (clientInfoEntity == null)
		{
			return CreateClient(dbConnection, user, clientInfo);
		}
		return UpdateClient(dbConnection, user, clientInfo, clientInfoEntity);
	}

	public ProfileClientInfoModel GetProfileClientInfo(UserModel user, Guid folderId, Guid clientId)
	{
		ProfileClientInfoModel profileClientInfoModel = null;
		using IDbConnection dbConnection = OpenDb();
		if (clientId == Guid.Empty)
		{
			clientId = dbConnection.QueryFirstOrDefault<Guid?>("SELECT Id FROM \r\n                    Client_ClientInfo cci\r\n                    WHERE \r\n                    cci.CreatedBy = @p0\r\n                    ORDER BY IFNULL (cci.UpdatedTime, cci.CreatedTime) DESC\r\n                    LIMIT 1", new
			{
				p0 = user.Id
			}, null, null, null).GetValueOrDefault();
		}
		ClientInfoEntity clientInfoEntity = dbConnection.Get<ClientInfoEntity>(clientId, null, null);
		if (clientInfoEntity != null)
		{
			profileClientInfoModel = new ProfileClientInfoModel(folderId)
			{
				ClientId = clientInfoEntity.Id,
				Title = clientInfoEntity.Title,
				CreatedBy = clientInfoEntity.CreatedBy
			};
			profileClientInfoModel.Properties = dbConnection.Query<ProfileClientPropertyModel>("\r\n                    select ca.Id as PropertyId, ca.Title as [Key], cav.Value as Value\r\n                    from Template_Attributes ta \r\n\t\t                    inner join Client_Attributes ca on ta.AttributeId = ca.Id\r\n\t\t                    inner join Client_AttributeValues cav on ca.id = cav.AttributeId\r\n                    where ta.FolderId = @p0 and ta.SiteId = @p1 and cav.ClientId = @p2\r\n                ", new
			{
				p0 = folderId,
				p1 = user.SiteId,
				p2 = clientId
			}, null, buffered: true, null, null).ToList();
			List<ProfileClientPropertyModel> collection = dbConnection.Query<ProfileClientPropertyModel>("\r\n                    SELECT irb.Id AS PropertyId, irb.Title AS \"Key\",  cav.Value\r\n                    FROM Info_Ref_Branches irb \r\n                    INNER JOIN Client_AttributeValues cav on irb.id = cav.AttributeId\r\n                    WHERE\r\n                    cav.ClientId = @p1\r\n                ", new
			{
				p0 = user.SiteId,
				p1 = clientId
			}, null, buffered: true, null, null).ToList();
			profileClientInfoModel.Properties.AddRange(collection);
			List<ProfileClientPropertyModel> collection2 = dbConnection.Query<ProfileClientPropertyModel>("\r\n                    SELECT irp.Id AS PropertyId, irp.Title AS \"Key\",  cav.Value\r\n                    FROM Info_Ref_Personals irp \r\n                    INNER JOIN Client_AttributeValues cav on irp.id = cav.AttributeId\r\n                    WHERE\r\n                    cav.ClientId = @p1\r\n                ", new
			{
				p0 = user.SiteId,
				p1 = clientId
			}, null, buffered: true, null, null).ToList();
			profileClientInfoModel.Properties.AddRange(collection2);
			List<ClientAssetItemBinder> list = dbConnection.Query<ClientAssetItemBinder>("\r\n                    select ca.Id as AssetId\r\n                        ,caa.Id as AssetAttributeId\r\n                        ,taa.FolderId as FolderId\r\n                        ,caa.AssetCategoryId as CategoryId\r\n                        ,tac.Title CategoryName\r\n                        ,tac.Code CategoryCode\r\n                        ,cav.Value\r\n                        ,ca.Title\r\n                        ,ca.Position as AssetOrder\r\n                        ,ca.IsSelected\r\n                         ,caa.Title as [Key]\r\n                        ,taa.Formular\r\n                    from Client_Assets ca \r\n                        inner join Client_AssetAttributeValues cav on ca.Id = cav.AssetId\r\n                        inner join Client_AssetAttributes caa on cav.AttributeId = caa.Id\r\n\t                    inner join Template_AssetAttributes taa on taa.ClientAssetAttributeId = caa.Id\r\n                        left join Template_AssetCategories tac on caa.AssetCategoryId = tac.Id\r\n                    where ca.ClientId = @p0 \r\n                        and ca.SiteId = @p1\r\n\t                    and taa.FolderId = @p2\r\n                ", new
			{
				p0 = clientId,
				p1 = user.SiteId,
				p2 = folderId
			}, null, buffered: true, null, null).ToList();
			if (list != null)
			{
				profileClientInfoModel.AssetCategories = (from category in list
					group category by category.CategoryId into cat
					select new ProfileClientAssetCategoryModel
					{
						CategoryId = cat.Key,
						CategoryName = cat.First().CategoryName,
						CategoryCode = cat.First().CategoryCode,
						ClientAssets = (from a in cat
							group a by a.AssetId into a
							select new ProfileClientAssetModel
							{
								AssetId = a.Key,
								IsSelected = a.First().IsSelected,
								CategoryId = cat.Key,
								Title = a.First().Title,
								Position = a.First().AssetOrder,
								Properties = a.Select((ClientAssetItemBinder property) => new ProfileClientAssetPropertyModel
								{
									Key = property.Key,
									Value = property.Value,
									ClientAssetAttributeId = property.AssetAttributeId
								}).ToList()
							} into m
							orderby m.Position
							select m).ToList()
					}).ToList();
			}
		}
		return profileClientInfoModel;
	}

	public List<SearchConditionItemModel> GetSearchConditions(UserModel user, Guid folderId)
	{
		using IDbConnection cnn = OpenDb();
		return cnn.Query<SearchConditionItemModel>("\r\n                select ca.Id, ca.Title as Title\r\n                from Template_Attributes ta inner join Client_Attributes ca on ta.AttributeId = ca.Id\r\n                    and ta.SiteId = ca.SiteId\r\n                where ta.SiteId = @p0 and ta.FolderId = @p1 and ta.IsSearch = 1 \r\n                Order by ta.Position asc, ta.CreatedTime asc\r\n            ", new
		{
			p0 = user.SiteId,
			p1 = folderId
		}, null, buffered: true, null, null).ToList();
	}

	public List<SearchConditionItemModel> GetFullSearchConditions(UserModel user)
	{
		using IDbConnection cnn = OpenDb();
		return cnn.Query<SearchConditionItemModel>("\r\n                select ca.AttributeId as Id,ca.Title,ca.Position \r\n                from Client_AttributeSearchs ca \r\n                where ca.IsShow = 1 \r\n                order by ca.Position\r\n            ", null, null, buffered: true, null, null).ToList();
	}

	public ResponseModel CopyClient(UserModel user, Guid clientId, Guid newClientId)
	{
		ResponseModel responseModel = new ResponseModel();
		using (IDbConnection dbConnection = OpenDb())
		{
			ClientInfoEntity clientInfoEntity = dbConnection.QueryFirstOrDefault<ClientInfoEntity>("\r\n                select * from Client_ClientInfo where Id = @clientId\r\n            ", new { clientId }, null, null, null);
			if (clientInfoEntity != null)
			{
				using (IDbTransaction dbTransaction = dbConnection.BeginTransaction())
				{
					dbConnection.Insert(new ClientInfoEntity
					{
						Id = newClientId,
						CreatedBy = user.Id,
						SiteId = user.SiteId,
						Title = clientInfoEntity.Title,
						CreatedTime = DateTime.Now,
						UpdatedTime = DateTime.Now
					}, dbTransaction, null);
					foreach (ClientAttributeValueEntity item in dbConnection.Query<ClientAttributeValueEntity>("\r\n                    select * from Client_AttributeValues where ClientId = @clientId\r\n                ", new { clientId }, null, buffered: true, null, null))
					{
						dbConnection.Insert(new ClientAttributeValueEntity
						{
							Id = Guid.NewGuid(),
							CreatedBy = user.Id,
							SiteId = user.SiteId,
							Value = item.Value,
							ClientId = newClientId,
							CreatedTime = DateTime.Now,
							UpdatedTime = DateTime.Now,
							AttributeId = item.AttributeId
						}, dbTransaction, null);
					}
					// Id tab cũ -> tab mới, để phương án của từng tab danh sách đi theo tab mới.
					Dictionary<Guid, Guid> assetMap = new Dictionary<Guid, Guid>();
					foreach (ClientAssetEntity item2 in dbConnection.Query<ClientAssetEntity>("\r\n                            select * from Client_Assets where ClientId = @p0\r\n                            ", new
					{
						p0 = clientId
					}, null, buffered: true, null, null))
					{
						Guid guid = Guid.NewGuid();
						assetMap[item2.Id] = guid;
						dbConnection.Insert(new ClientAssetEntity
						{
							Id = guid,
							CreatedBy = user.Id,
							SiteId = user.SiteId,
							ClientId = newClientId,
							Position = item2.Position,
							CreatedTime = DateTime.Now,
							UpdatedTime = DateTime.Now,
							CategoryId = item2.CategoryId,
							IsSelected = item2.IsSelected,
							Title = item2.Title
						}, dbTransaction, null);
						foreach (ClientAssetAttributeValueEntity item3 in dbConnection.Query<ClientAssetAttributeValueEntity>("\r\n                                select * from Client_AssetAttributeValues where AssetId = @assetId\r\n                            ", new
						{
							assetId = item2.Id
						}, null, buffered: true, null, null))
						{
							dbConnection.Insert(new ClientAssetAttributeValueEntity
							{
								Id = Guid.NewGuid(),
								CreatedBy = user.Id,
								AssetId = guid,
								SiteId = user.SiteId,
								Value = item3.Value,
								CreatedTime = DateTime.Now,
								UpdatedTime = DateTime.Now,
								AttributeId = item3.AttributeId
							}, dbTransaction, null);
						}
					}
					Daos.PhuongAn.PhuongAnSchema.CopyInstances(dbConnection, dbTransaction, clientId, newClientId, user.Id, user.SiteId, assetMap);
					dbTransaction.Commit();
				}
				responseModel.Status = Status.Success;
			}
			else
			{
				responseModel.Message = Res_ValidationMessage.NotFoundData;
			}
		}
		return responseModel;
	}

	public List<SelectedProfileModel> GetProfileClient(UserModel user, Guid clientId)
	{
		using IDbConnection cnn = OpenDb();
		return cnn.Query<SelectedProfileModel>("\r\n                select * from Client_ClientInfo cci where cci.Id=@p0\r\n            ", new
		{
			p0 = clientId
		}, null, buffered: true, null, null).ToList();
	}

	public List<AttributeModel> GetAllAttribute(UserModel user, Guid templateId)
	{
		using IDbConnection cnn = OpenDb();
		return cnn.Query<AttributeModel>("\r\n                select ca.Id as AttributeId, ca.Title as Title\r\n                from Template_Attributes ta inner join Client_Attributes ca on ta.AttributeId = ca.Id\r\n                and ta.SiteId = ca.SiteId\r\n                where ta.SiteId = 0 and ta.FolderId = @p1\r\n                Order by ta.Position asc, ta.CreatedTime asc\r\n            ", new
		{
			p0 = user.SiteId,
			p1 = templateId
		}, null, buffered: true, null, null).ToList();
	}

	private Guid CreateClient(IDbConnection db, UserModel user, ProfileClientInfoModel clientInfo)
	{
		ClientInfoEntity clientInfoEntity = new ClientInfoEntity
		{
			Id = Guid.NewGuid(),
			CreatedBy = user.Id,
			SiteId = user.SiteId,
			Title = clientInfo.Title,
			CreatedTime = DateTime.Now,
			UpdatedTime = DateTime.Now
		};
		using IDbTransaction dbTransaction = db.BeginTransaction();
		db.Insert(clientInfoEntity, dbTransaction, null);
		clientInfo.ClientId = clientInfoEntity.Id;
		foreach (ProfileClientPropertyModel property in clientInfo.Properties)
		{
			if (!string.IsNullOrEmpty(property.Value))
			{
				db.Insert(new ClientAttributeValueEntity
				{
					CreatedBy = user.Id,
					Id = Guid.NewGuid(),
					SiteId = user.SiteId,
					Value = property.Value,
					CreatedTime = DateTime.Now,
					AttributeId = property.PropertyId,
					ClientId = clientInfo.ClientId.Value
				}, dbTransaction, null);
			}
		}
		foreach (ProfileClientAssetCategoryModel assetCategory in clientInfo.AssetCategories)
		{
			foreach (ProfileClientAssetModel clientAsset in assetCategory.ClientAssets)
			{
				Guid guid = Guid.NewGuid();
				db.Insert(new ClientAssetEntity
				{
					Id = guid,
					CreatedBy = user.Id,
					SiteId = user.SiteId,
					Position = clientAsset.Position,
					IsSelected = clientAsset.IsSelected,
					CreatedTime = DateTime.Now,
					UpdatedTime = DateTime.Now,
					CategoryId = clientAsset.CategoryId,
					ClientId = clientInfo.ClientId.Value,
					Title = clientAsset.Title
				}, dbTransaction, null);
				foreach (ProfileClientAssetPropertyModel property2 in clientAsset.Properties)
				{
					if (!string.IsNullOrEmpty(property2.Value))
					{
						db.Insert(new ClientAssetAttributeValueEntity
						{
							AssetId = guid,
							Id = Guid.NewGuid(),
							CreatedBy = user.Id,
							SiteId = user.SiteId,
							Value = property2.Value,
							CreatedTime = DateTime.Now,
							AttributeId = property2.ClientAssetAttributeId
						}, dbTransaction, null);
					}
				}
			}
		}
		dbTransaction.Commit();
		return clientInfo.ClientId.Value;
	}

	private Guid UpdateClient(IDbConnection db, UserModel user, ProfileClientInfoModel clientInfo, ClientInfoEntity clientEntity)
	{
		clientEntity.Title = clientInfo.Title;
		clientEntity.UpdatedTime = DateTime.Now;
		using (IDbTransaction dbTransaction = db.BeginTransaction())
		{
			db.Update(clientEntity, dbTransaction, null);
			foreach (ProfileClientPropertyModel property in clientInfo.Properties)
			{
				db.Execute("\r\n                    delete from Client_AttributeValues \r\n                    where ClientId=@p0 and SiteId = @p1 and AttributeId = @p2\r\n                ", new
				{
					p0 = clientInfo.ClientId,
					p1 = user.SiteId,
					p2 = property.PropertyId
				}, dbTransaction, null, null);
				if (!string.IsNullOrEmpty(property.Value))
				{
					db.Insert(new ClientAttributeValueEntity
					{
						CreatedBy = user.Id,
						Id = Guid.NewGuid(),
						SiteId = user.SiteId,
						Value = property.Value,
						CreatedTime = DateTime.Now,
						UpdatedTime = DateTime.Now,
						AttributeId = property.PropertyId,
						ClientId = clientInfo.ClientId.Value
					}, dbTransaction, null);
				}
			}
			foreach (ProfileClientAssetCategoryModel assetCategory in clientInfo.AssetCategories)
			{
				List<Guid> list = new List<Guid>();
				foreach (ProfileClientAssetModel item in assetCategory.ClientAssets.OrderBy((ProfileClientAssetModel m) => m.Position))
				{
					Guid guid = item.AssetId;
					if (guid != Guid.Empty)
					{
						ClientAssetEntity clientAssetEntity = db.QueryFirstOrDefault<ClientAssetEntity>("SELECT * FROM Client_Assets WHERE Id = @p0", new
						{
							p0 = guid
						}, dbTransaction, null, null);
						if (clientAssetEntity != null)
						{
							clientAssetEntity.Position = item.Position;
							clientAssetEntity.IsSelected = item.IsSelected;
							clientAssetEntity.UpdatedTime = DateTime.Now;
							clientAssetEntity.Title = item.Title;
							db.Update(clientAssetEntity, dbTransaction, null);
						}
						else
						{
							db.Insert(new ClientAssetEntity
							{
								Id = guid,
								CreatedBy = user.Id,
								SiteId = user.SiteId,
								Position = item.Position,
								IsSelected = item.IsSelected,
								CreatedTime = DateTime.Now,
								UpdatedTime = DateTime.Now,
								CategoryId = item.CategoryId,
								ClientId = clientInfo.ClientId.Value,
								// Tab mới đã có sẵn Id (vd đã lập phương án cho tab trước khi lưu hồ sơ): giữ cả tên tab.
								Title = item.Title
							}, dbTransaction, null);
						}
					}
					else
					{
						guid = Guid.NewGuid();
						db.Insert(new ClientAssetEntity
						{
							Id = guid,
							CreatedBy = user.Id,
							SiteId = user.SiteId,
							Position = item.Position,
							IsSelected = item.IsSelected,
							CreatedTime = DateTime.Now,
							UpdatedTime = DateTime.Now,
							CategoryId = item.CategoryId,
							ClientId = clientInfo.ClientId.Value
						}, dbTransaction, null);
					}
					list.Add(guid);
					foreach (ProfileClientAssetPropertyModel property2 in item.Properties)
					{
						db.Execute("\r\n                            delete from Client_AssetAttributeValues \r\n                            where SiteId = @p0 and AttributeId = @p1 and AssetId = @p2\r\n                        ", new
						{
							p0 = user.SiteId,
							p1 = property2.ClientAssetAttributeId,
							p2 = guid
						}, dbTransaction, null, null);
						if (!string.IsNullOrEmpty(property2.Value))
						{
							db.Insert(new ClientAssetAttributeValueEntity
							{
								AssetId = guid,
								Id = Guid.NewGuid(),
								CreatedBy = user.Id,
								SiteId = user.SiteId,
								Value = property2.Value,
								CreatedTime = DateTime.Now,
								UpdatedTime = DateTime.Now,
								AttributeId = property2.ClientAssetAttributeId
							}, dbTransaction, null);
						}
					}
				}
				if (list.Count > 0)
				{
					db.Execute("\r\n                        delete from Client_AssetAttributeValues\r\n                        where SiteId = @p0 and AssetId in (\r\n\t                        select Id from Client_Assets \r\n\t                        where ClientId = @p1 and CategoryId = @p2 \r\n                                and Id not in @ids\r\n                        )\r\n                    ", new
					{
						p0 = user.SiteId,
						p1 = clientEntity.Id,
						p2 = assetCategory.CategoryId,
						ids = list
					}, dbTransaction, null, null);
				}
				else
				{
					db.Execute("\r\n                        delete from Client_AssetAttributeValues\r\n                        where SiteId = @p0 and AssetId in (\r\n\t                        select Id from Client_Assets \r\n\t                        where ClientId = @p1 and CategoryId = @p2 \r\n                        )\r\n                    ", new
					{
						p0 = user.SiteId,
						p1 = clientEntity.Id,
						p2 = assetCategory.CategoryId
					}, dbTransaction, null, null);
				}
				db.Execute("\r\n                    delete from Client_Assets\r\n                    where ClientId = @p0 and CategoryId = @p1 \r\n                        and (@p2=0 or Id not in @ids)\r\n                ", new
				{
					p0 = clientEntity.Id,
					p1 = assetCategory.CategoryId,
					p2 = list.Count,
					ids = list
				}, dbTransaction, null, null);
			}
			Daos.PhuongAn.PhuongAnSchema.DeleteOrphanTabInstances(db, dbTransaction, clientEntity.Id);
			dbTransaction.Commit();
		}
		return clientInfo.ClientId.Value;
	}
}
