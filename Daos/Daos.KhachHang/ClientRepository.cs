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
using Models.Helpers;
using Models.Interfaces.Client;
using Models.Interfaces.Core;
using Models.Interfaces.Server;
using Models.Models.Client;
using Models.Models.Client.Export;
using Models.Models.Client.Replace;
using Models.Models.Core;
using Models.ResourceFiles.Client;
using Models.ResourceFiles.Messages;

namespace Daos.KhachHang;

public class ClientRepository : BaseRepository, IClientRepository
{
    public ClientRepository(IConnection connection)
        : base(connection)
    {
    }

    public DateTime GetAttributeLastedTime()
    {
        using IDbConnection cnn = OpenDb();
        return cnn.QueryFirstOrDefault<DateTime?>("SELECT\r\n                    IFNULL (UpdatedTime  , CreatedTime) LastedTime\r\n                    FROM Template_Attributes\r\n                    ORDER BY IFNULL (UpdatedTime  , CreatedTime) DESC\r\n                    LIMIT 1", null, null, null, null).GetValueOrDefault(DateTime.MinValue);
    }

    public DateTime GetAssetAttributeLastedTime()
    {
        using IDbConnection cnn = OpenDb();
        return cnn.QueryFirstOrDefault<DateTime?>("SELECT\r\n                    IFNULL (UpdatedTime  , CreatedTime) LastedTime\r\n                    FROM Template_AssetAttributes\r\n                    ORDER BY IFNULL (UpdatedTime  , CreatedTime) DESC\r\n                    LIMIT 1", null, null, null, null).GetValueOrDefault(DateTime.MinValue);
    }

    public List<ClientAttributeItemListModel> GetAttributes(UserModel user, string text)
    {
        using IDbConnection cnn = OpenDb();
        return cnn.Query<ClientAttributeItemListModel>("\r\n                select ca.Id, ca.Title, count(ta.Id) as Total, ta.DataType\r\n                from Client_Attributes ca \r\n                    left join Template_Attributes ta on ca.Id = ta.AttributeId\r\n                where ca.SiteId = @p0 and ca.Title != 'ID' and ca.Title like @p1\r\n                group by ca.Id, ca.Title, ta.DataType\r\n               order by ca.Title asc, count(ta.Id) desc\r\n            ", new
        {
            p0 = user.SiteId,
            p1 = "%" + text + "%"
        }, null, buffered: true, null, null).ToList();
    }

    public List<ClientAttributeItemListModel> GetAttributesWithFolderId(UserModel user, Guid folderId)
    {
        using IDbConnection cnn = OpenDb();
        return cnn.Query<ClientAttributeItemListModel>("\r\n                select ca.Id, ca.Title, count(ta.Id) as Total, ta.DataType\r\n                from Client_Attributes ca \r\n                    left join Template_Attributes ta on ca.Id = ta.AttributeId\r\n                where ca.SiteId = @p0 and ca.Title != 'ID' and ta.FolderId = @p1\r\n                group by ca.Id, ca.Title, ta.DataType\r\n               order by ca.Title asc, count(ta.Id) desc\r\n            ", new DataParam(user.SiteId, folderId), null, buffered: true, null, null).ToList();
    }

    public ResponseModel CreateAttribute(UserModel user, ClientAttributeAddModel model)
    {
        ResponseModel responseModel = new ResponseModel();
        using IDbConnection dbConnection = OpenDb();
        if (dbConnection.QueryFirstOrDefault<int?>("\r\n                select 1 from Client_Attributes\r\n                where SiteId = @p0 and [Title] = @p1\r\n            ", new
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
            dbConnection.Insert(new ClientAttributeEntity
            {
                CreatedBy = user.Id,
                Id = Guid.NewGuid(),
                Title = model.Title,
                SiteId = user.SiteId,
                CreatedTime = DateTime.Now
            }, null, null);
            responseModel.Status = Status.Success;
            responseModel.Message = Res_Messages.UpdateSuccess;
        }
        return responseModel;
    }

    public string[] GetSuggestAttributes(UserModel user)
    {
        using IDbConnection cnn = OpenDb();
        return cnn.Query<string>("\r\n                select a.Title\r\n                from Client_Attributes a \r\n                order by a.Title", null, null, buffered: true, null, null).ToArray();
    }

    public string[] GetSuggestAssetAttributes(UserModel user, Guid assetCategoryId)
    {
        using IDbConnection cnn = OpenDb();
        return cnn.Query<string>("\r\n                select caa.Title\r\n                from Client_AssetAttributes caa\r\n                where caa.AssetCategoryId = @p0\r\n                order by caa.Title\r\n            ", new
        {
            p0 = assetCategoryId
        }, null, buffered: true, null, null).ToArray();
    }

    public List<ClientAssetAttributeItemListModel> GetAssetAttributes(UserModel user, Guid assetCategoryId)
    {
        using IDbConnection cnn = OpenDb();
        return cnn.Query<ClientAssetAttributeItemListModel>("\r\n                SELECT  \r\n                caa.Id\r\n                , caa.Title\r\n                ,COUNT(ta.Id) AS Total\r\n                , MIN(ta.DataType) DataType\r\n                FROM\r\n                Client_AssetAttributes caa\r\n                LEFT JOIN Template_AssetAttributes ta ON ta.ClientAssetAttributeId = caa.Id AND ta.CategoryId = caa.AssetCategoryId\r\n                WHERE  caa.AssetCategoryId = @p0\r\n                GROUP BY caa.Id, caa.Title\r\n                ORDER BY caa.Title ASC\r\n            ", new
        {
            p0 = assetCategoryId
        }, null, buffered: true, null, null).ToList();
    }

    public List<ClientAssetAttributeItemListModel> GetAssetAttributesWithFolderId(UserModel user, Guid assetCategoryId, Guid folderId)
    {
        using IDbConnection cnn = OpenDb();
        return cnn.Query<ClientAssetAttributeItemListModel>("\r\n               SELECT  \r\n                caa.Id\r\n                , caa.Title\r\n                ,COUNT(ta.Id) AS Total\r\n                , MIN(ta.DataType) DataType\r\n                FROM\r\n                Client_AssetAttributes caa\r\n                LEFT JOIN Template_AssetAttributes ta ON ta.ClientAssetAttributeId = caa.Id AND ta.CategoryId = caa.AssetCategoryId\r\n                WHERE  caa.AssetCategoryId = @p0 AND ta.FolderId = @p1\r\n                GROUP BY caa.Id, caa.Title\r\n                ORDER BY caa.Title ASC\r\n            ", new DataParam(assetCategoryId, folderId), null, buffered: true, null, null).ToList();
    }

    public ClientAssetAttributeEditModel GetUpdateClientAssetAttribute(UserModel user, Guid clientAssetAttributeId)
    {
        using IDbConnection cnn = OpenDb();
        return cnn.QueryFirstOrDefault<ClientAssetAttributeEditModel>("\r\n                select caa.Id, caa.Title\r\n                from Client_AssetAttributes caa\r\n                where caa.Id = @p0\r\n                limit 1\r\n            ", new
        {
            p0 = clientAssetAttributeId
        }, null, null, null);
    }

    public ResponseModel UpdateClientAssetAttribute(UserModel user, ClientAssetAttributeEditModel model)
    {
        ResponseModel responseModel = new ResponseModel();
        using IDbConnection connection = OpenDb();
        ClientAssetAttributeEntity clientAssetAttributeEntity = connection.Get<ClientAssetAttributeEntity>(model.Id, null, null);
        if (clientAssetAttributeEntity != null)
        {
            clientAssetAttributeEntity.Title = model.Title;
            connection.Update(clientAssetAttributeEntity, null, null);
            responseModel.Status = Status.Success;
            responseModel.Message = Res_Messages.UpdateSuccess;
        }
        else
        {
            responseModel.Status = Status.NotFound;
            responseModel.Message = Res_ValidationMessage.NotFoundData;
        }
        return responseModel;
    }

    public List<ClientAttributeValueListItemModel> GetAttributeClient(UserModel user, Guid Id)
    {
        using IDbConnection cnn = OpenDb();
        return cnn.Query<ClientAttributeValueListItemModel>("\r\n                select ca.Id as AttributeId, ca.Title, cav.Value \r\n                from Client_Attributes ca inner join Client_AttributeValues cav\r\n\t            on ca.Id = cav.AttributeId        \r\n                where cav.clientid=@p0        \r\n            ", new
        {
            p0 = Id
        }, null, buffered: true, null, null).ToList();
    }

    public List<SearchConditionItemModel> GetSearchConditions(UserModel user)
    {
        using IDbConnection cnn = OpenDb();
        return cnn.Query<SearchConditionItemModel>("\r\n                select ca.AttributeId as Id,ca.Title,ca.Position \r\n                from Client_AttributeSearchs ca \r\n                where ca.IsShow = 1 \r\n                order by ca.Position\r\n            ", null, null, buffered: true, null, null).ToList();
    }

    public List<ConditionItemModel> GetAllSearchConditions(UserModel user)
    {
        using IDbConnection cnn = OpenDb();
        List<ConditionItemModel> source = cnn.Query<ConditionItemModel>("\r\n                SELECT \r\n                CASE WHEN CAS.Id IS NOT NULL THEN CAST(1 AS BIT) ELSE CAST(0 AS BIT) END IsDisplay\r\n                , ATT.Id\r\n                , ATT.Title \r\n                , CACV.UsedCount\r\n                FROM \r\n                Client_Attributes ATT\r\n                INNER JOIN (\r\n \t                SELECT AttributeId, COUNT(ClientId) UsedCount\r\n \t                FROM Client_AttributeValues \r\n\t                GROUP BY AttributeId \r\n                ) CACV ON ATT.Id  = CACV.AttributeId\r\n                LEFT JOIN Client_AttributeSearchs CAS ON ATT.Id = CAS.AttributeId\r\n                ", null, null, buffered: true, null, null).ToList();
        source = (from q in source
                  orderby q.IsDisplay descending, q.UsedCount descending
                  select q).ToList();
        int num = 0;
        foreach (ConditionItemModel item in source)
        {
            if (num > 50 && !item.IsDisplay)
            {
                break;
            }
            item.Checked = true;
            num++;
        }
        return source;
    }

    public ResponseModel UpdateClientInfo(UserModel user, Guid clientId, List<InfoClientUpdateItemModel> list)
    {
        ResponseModel responseModel = new ResponseModel();
        using IDbConnection dbConnection = OpenDb();
        using IDbTransaction dbTransaction = dbConnection.BeginTransaction();
        foreach (InfoClientUpdateItemModel item in list)
        {
            dbConnection.Execute("\r\n                    update Client_AttributeValues\r\n                    set Value = @p0,UpdatedTime = @p1\r\n                    where clientId=@p2 and siteid = @p3 and attributeid=@p4\r\n                ", new
            {
                p0 = item.Value,
                p1 = DateTime.Now,
                p2 = clientId,
                p3 = user.SiteId,
                p4 = item.Id
            }, dbTransaction, null, null);
        }
        dbTransaction.Commit();
        responseModel.Message = Res_Messages.UpdateSuccess;
        return responseModel;
    }

    public ResponseModel DeleteClientInfo(UserModel user, IEnumerable<Guid> clientIds)
    {
        ResponseModel responseModel = new ResponseModel();
        List<Guid> allIds = clientIds?.Distinct().ToList() ?? new List<Guid>();
        using IDbConnection cnn = OpenDb();
        using IDbTransaction dbTransaction = cnn.BeginTransaction();
        // Chia lô để không vượt giới hạn 999 tham số của SQLite; chỉ xoá khách hàng do chính user tạo.
        for (int i = 0; i < allIds.Count; i += 500)
        {
            List<Guid> chunk = allIds.Skip(i).Take(500).ToList();
            List<Guid> ownedIds = cnn.Query<Guid>("select Id from Client_ClientInfo where Id in @chunk and CreatedBy = @userId", new
            {
                chunk,
                userId = user.Id
            }, dbTransaction, buffered: true, null, null).ToList();
            if (ownedIds.Count == 0)
            {
                continue;
            }
            cnn.Execute("\r\n                delete from Client_AttributeValues where ClientId in @clientIds;\r\n                delete from Client_AssetAttributeValues\r\n                where assetid in(\r\n\t                select id from client_assets where clientid in @clientIds);\r\n                delete from Client_Assets where ClientId in @clientIds;\r\n                delete from Client_ClientInfo where Id in @clientIds\r\n            ", new
            {
                clientIds = ownedIds
            }, dbTransaction, null, null);
        }
        Daos.PhuongAn.PhuongAnSchema.DeleteOrphanInstances(cnn, dbTransaction);
        dbTransaction.Commit();
        responseModel.Status = Status.Success;
        responseModel.Message = Res_Messages.DeleteSuccess;
        return responseModel;
    }

    public List<ViewConditionItemModel> GetViewConditions(UserModel user, Guid clientId)
    {
        using IDbConnection cnn = OpenDb();
        return cnn.Query<ViewConditionItemModel>("\r\n                select tac.Id, tac.Title from Template_AssetCategories tac\r\n                inner join Client_Assets ca\r\n                on tac.Id=ca.CategoryId\r\n                where ca.ClientId=@p0\r\n                group by tac.Id, tac.Title\r\n            ", new
        {
            p0 = clientId
        }, null, buffered: true, null, null).ToList();
    }

    public List<ClientAttributeValueListItemModel> GetAssetAttributeValue(UserModel user, Guid clientId, Guid assetCategoryId)
    {
        using IDbConnection cnn = OpenDb();
        return cnn.Query<ClientAttributeValueListItemModel>("\r\n                select * \r\n                from Client_AssetAttributeValues caav\r\n\t            inner join Client_Assets ca on caav.AssetId = ca.Id\r\n                where ca.CategoryId = @p0 and  ca.ClientId = @p1\r\n            ", new
        {
            p0 = assetCategoryId,
            p1 = clientId
        }, null, buffered: true, null, null).ToList();
    }

    public List<ClientAssetItemListModel> GetClientAssets(UserModel user, Guid clientId, Guid assetCategoryId)
    {
        using IDbConnection cnn = OpenDb();
        return (from m in cnn.Query<AttributeClientAssetPropertyModel>("\r\n                select ca.Id as AssetId,\r\n                caav.AttributeId as ClientAssetAttributeId,\r\n                caa.Title as Property,caav.Value\r\n                from Client_AssetAttributeValues caav\r\n                inner join Client_Assets ca \r\n                on caav.AssetId = ca.Id \r\n                inner join Client_AssetAttributes caa \r\n                on caa.Id=caav.AttributeId\r\n                where ca.ClientId=@p0 and ca.CategoryId=@p1\r\n                order by ca.Position\r\n            ", new
        {
            p0 = clientId,
            p1 = assetCategoryId
        }, null, buffered: true, null, null)
                group m by m.AssetId into m
                select new ClientAssetItemListModel
                {
                    AssetId = m.Key,
                    Attributes = m.Select((AttributeClientAssetPropertyModel attr) => attr).ToList()
                }).ToList();
    }

    public void DeleteAssetAttributeValue(UserModel user, object assetTabId)
    {
        using IDbConnection cnn = OpenDb();
        cnn.Execute("\r\n                delete from Client_AssetAttributeValues where AssetId=@p0;\r\n                delete from Client_Assets where Id=@p0;\r\n            ", new
        {
            p0 = assetTabId
        }, null, null, null);
    }

    public ResponseModel ImportClient(UserModel user, ImportClientItemModel importModel)
    {
        ResponseModel responseModel = new ResponseModel();
        try
        {
            if (importModel != null && importModel.AttributeValues != null && importModel.AttributeValues.Count > 0)
            {
                ClientInfoEntity clientInfoEntity;
                if (importModel.ClientId.HasValue)
                {
                    using (IDbConnection cnn = OpenDb())
                    {
                        clientInfoEntity = cnn.QueryFirstOrDefault<ClientInfoEntity>("SELECT * FROM Client_ClientInfo cci WHERE cci.Id = @p0", new
                        {
                            p0 = importModel.ClientId.Value
                        }, null, null, null);
                    }
                    if (clientInfoEntity == null)
                    {
                        clientInfoEntity = new ClientInfoEntity
                        {
                            Id = importModel.ClientId.Value,
                            SiteId = user.SiteId,
                            CreatedBy = user.Id,
                            CreatedTime = DateTime.Now,
                            Title = importModel.AttributeValues[0].AttributeValue
                        };
                        importModel.ClientId = null;
                    }
                    else
                    {
                        clientInfoEntity.UpdatedTime = DateTime.Now;
                    }
                }
                else
                {
                    clientInfoEntity = new ClientInfoEntity
                    {
                        Id = Guid.NewGuid(),
                        SiteId = user.SiteId,
                        CreatedBy = user.Id,
                        CreatedTime = DateTime.Now,
                        Title = importModel.AttributeValues[0].AttributeValue
                    };
                }
                List<ClientAttributeValueEntity> list = new List<ClientAttributeValueEntity>();
                List<Guid> ids = importModel.AttributeValues.Select((ImportClientAttributeValueModel q) => q.AttributeId).ToList();
                using (IDbConnection dbConnection = OpenDb())
                {
                    using IDbTransaction dbTransaction = dbConnection.BeginTransaction();
                    List<ClientAttributeEntity> list2 = dbConnection.Query<ClientAttributeEntity>("SELECT * FROM Client_Attributes WHERE Id IN @ids", new { ids }, dbTransaction, buffered: true, null, null).ToList();
                    List<ClientAttributeValueEntity> source = new List<ClientAttributeValueEntity>();
                    if (importModel.ClientId.HasValue)
                    {
                        source = dbConnection.Query<ClientAttributeValueEntity>("SELECT * FROM Client_AttributeValues WHERE ClientId = @p0 AND AttributeId IN @ids", new
                        {
                            p0 = importModel.ClientId.Value,
                            ids = ids
                        }, dbTransaction, buffered: true, null, null).ToList();
                    }
                    foreach (ImportClientAttributeValueModel attribute in importModel.AttributeValues)
                    {
                        if ((!list.Any((ClientAttributeValueEntity m) => m.AttributeId == attribute.AttributeId) || !(attribute.AttributeId != Guid.Empty)) && list2.Exists((ClientAttributeEntity q) => q.Id == attribute.AttributeId))
                        {
                            ClientAttributeValueEntity clientAttributeValueEntity = source.FirstOrDefault((ClientAttributeValueEntity q) => q.AttributeId == attribute.AttributeId);
                            if (clientAttributeValueEntity != null)
                            {
                                clientAttributeValueEntity.Value = attribute.AttributeValue;
                                clientAttributeValueEntity.UpdatedTime = DateTime.Now;
                                list.Add(clientAttributeValueEntity);
                                continue;
                            }
                            list.Add(new ClientAttributeValueEntity
                            {
                                Id = Guid.NewGuid(),
                                CreatedBy = user.Id,
                                SiteId = user.SiteId,
                                ClientId = clientInfoEntity.Id,
                                CreatedTime = DateTime.Now,
                                Value = attribute.AttributeValue,
                                AttributeId = attribute.AttributeId
                            });
                        }
                    }
                    List<ClientAttributeValueEntity> entityToInsert = list.Where((ClientAttributeValueEntity q) => !q.UpdatedTime.HasValue).ToList();
                    List<ClientAttributeValueEntity> entityToUpdate = list.Where((ClientAttributeValueEntity q) => q.UpdatedTime.HasValue).ToList();
                    dbConnection.Insert(entityToInsert, dbTransaction, null);
                    dbConnection.Update(entityToUpdate, dbTransaction, null);
                    if (!clientInfoEntity.UpdatedTime.HasValue)
                    {
                        dbConnection.Insert(clientInfoEntity, dbTransaction, null);
                    }
                    else
                    {
                        dbConnection.Update(clientInfoEntity, dbTransaction, null);
                    }
                    if (importModel.Assets != null)
                    {
                        List<ClientAssetEntity> source2 = new List<ClientAssetEntity>();
                        List<Guid> ids2 = importModel.Assets.Select((ImportClientAssetModel q) => q.AssetCategoryId).Distinct().ToList();
                        if (importModel.ClientId.HasValue)
                        {
                            source2 = dbConnection.Query<ClientAssetEntity>("SELECT * FROM Client_Assets WHERE ClientId = @p0 AND CategoryId IN @ids", new
                            {
                                p0 = importModel.ClientId.Value,
                                ids = ids2
                            }, dbTransaction, buffered: true, null, null).ToList();
                        }
                        int num = 1;
                        foreach (ImportClientAssetModel asset in importModel.Assets)
                        {
                            List<ClientAssetEntity> list3 = (from q in source2
                                                             where q.CategoryId == asset.AssetCategoryId
                                                             orderby q.Position.GetValueOrDefault()
                                                             select q).ToList();
                            ClientAssetEntity clientAssetEntity;
                            if (num <= list3.Count)
                            {
                                clientAssetEntity = list3[num - 1];
                                clientAssetEntity.UpdatedTime = DateTime.Now;
                                clientAssetEntity.Position = num;
                            }
                            else
                            {
                                clientAssetEntity = new ClientAssetEntity
                                {
                                    CategoryId = asset.AssetCategoryId,
                                    ClientId = clientInfoEntity.Id,
                                    CreatedBy = user.Id,
                                    Id = Guid.NewGuid(),
                                    CreatedTime = DateTime.Now,
                                    SiteId = user.SiteId,
                                    Position = num,
                                    Title = asset.Title,
                                    IsSelected = true
                                };
                            }
                            int num2 = 0;
                            if (asset.AssetAttributes != null)
                            {
                                List<ClientAssetAttributeValueEntity> source3 = new List<ClientAssetAttributeValueEntity>();
                                if (importModel.ClientId.HasValue && clientAssetEntity.UpdatedTime.HasValue)
                                {
                                    source3 = dbConnection.Query<ClientAssetAttributeValueEntity>("SELECT * FROM Client_AssetAttributeValues WHERE AssetId = @p0", new
                                    {
                                        p0 = clientAssetEntity.Id
                                    }, dbTransaction, buffered: true, null, null).ToList();
                                }
                                foreach (ImportClientAssetAttributeModel assetAttribute in asset.AssetAttributes)
                                {
                                    ClientAssetAttributeValueEntity clientAssetAttributeValueEntity = source3.FirstOrDefault((ClientAssetAttributeValueEntity q) => q.AttributeId == assetAttribute.AssetAttributeId);
                                    if (clientAssetAttributeValueEntity != null)
                                    {
                                        clientAssetAttributeValueEntity.Value = assetAttribute.Value;
                                        clientAssetAttributeValueEntity.UpdatedTime = DateTime.Now;
                                        dbConnection.Update(clientAssetAttributeValueEntity, dbTransaction, null);
                                    }
                                    else
                                    {
                                        dbConnection.Insert(new ClientAssetAttributeValueEntity
                                        {
                                            AssetId = clientAssetEntity.Id,
                                            AttributeId = assetAttribute.AssetAttributeId,
                                            CreatedBy = user.Id,
                                            CreatedTime = DateTime.Now,
                                            Id = Guid.NewGuid(),
                                            SiteId = user.SiteId,
                                            Value = assetAttribute.Value
                                        }, dbTransaction, null);
                                    }
                                    num2++;
                                }
                            }
                            if (num2 > 0)
                            {
                                num++;
                                if (clientAssetEntity.UpdatedTime.HasValue)
                                {
                                    dbConnection.Update(clientAssetEntity, dbTransaction, null);
                                }
                                else
                                {
                                    dbConnection.Insert(clientAssetEntity, dbTransaction, null);
                                }
                            }
                        }
                    }
                    dbTransaction.Commit();
                }
                responseModel.Status = Status.Success;
                responseModel.Message = Res_Messages.UpdateSuccess;
                responseModel.Data = clientInfoEntity.Id;
            }
            else
            {
                responseModel.Status = Status.Fail;
                responseModel.Message = Res_Warning.SystemError;
            }
        }
        catch (Exception ex)
        {
            responseModel.Status = Status.Fail;
            responseModel.Message = ex.Message;
        }
        return responseModel;
    }

    public ResponseModel DeleteAttribute(UserModel user, IEnumerable<Guid> ids)
    {
        ResponseModel responseModel = new ResponseModel();
        using IDbConnection cnn = OpenDb();
        cnn.Execute("\r\n                Delete from Template_Attributes where AttributeId in @ids;\r\n                Delete from Client_AttributeValues where AttributeId in @ids;\r\n                Delete from Client_Attributes where id in @ids;\r\n            ", new { ids }, null, null, null);
        responseModel.Message = Res_Messages.DeleteSuccess;
        return responseModel;
    }

    public ClientAtrributeEditModel GetUpdateModel(UserModel user, Guid id)
    {
        ClientAtrributeEditModel result = null;
        using IDbConnection connection = OpenDb();
        ClientAttributeEntity clientAttributeEntity = connection.Get<ClientAttributeEntity>(id, null, null);
        if (clientAttributeEntity != null)
        {
            result = new ClientAtrributeEditModel
            {
                Id = clientAttributeEntity.Id,
                Title = clientAttributeEntity.Title
            };
        }
        return result;
    }

    public ResponseModel UpdateAttribute(UserModel user, ClientAtrributeEditModel model)
    {
        ResponseModel responseModel = new ResponseModel();
        using IDbConnection dbConnection = OpenDb();
        if (dbConnection.QueryFirstOrDefault<int?>("\r\n                select 1 from Client_Attributes\r\n                where Id <> @p0 and [Title] = @p1\r\n                limit 1\r\n            ", new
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
            ClientAttributeEntity clientAttributeEntity = dbConnection.Get<ClientAttributeEntity>(model.Id, null, null);
            if (clientAttributeEntity == null)
            {
                responseModel.Status = Status.NotFound;
                responseModel.Message = Res_ValidationMessage.NotFoundData;
            }
            else
            {
                clientAttributeEntity.Title = model.Title;
                dbConnection.Update(clientAttributeEntity, null, null);
                responseModel.Status = Status.Success;
                responseModel.Message = Res_Messages.UpdateSuccess;
            }
        }
        return responseModel;
    }

    public ResponseModel UpadteAssetAttributeValue(UserModel user, Guid _clientId, List<AssetProfileUpdateModel> assets, Guid CategoryId)
    {
        ResponseModel result = new ResponseModel();
        using IDbConnection dbConnection = OpenDb();
        using IDbTransaction dbTransaction = dbConnection.BeginTransaction();
        foreach (AssetProfileUpdateModel asset in assets)
        {
            if (asset.AssetId != Guid.Empty)
            {
                foreach (AssetAttributeValueUpdateModel item in asset.Property)
                {
                    ClientAssetAttributeValueEntity clientAssetAttributeValueEntity = dbConnection.QueryFirstOrDefault<ClientAssetAttributeValueEntity>("\r\n                            select * from Client_AssetAttributeValues\r\n                            where AttributeId = @p0 and AssetId = @p1\r\n                        ", new
                    {
                        p0 = item.AttributeId,
                        p1 = asset.AssetId
                    }, null, null, null);
                    if (clientAssetAttributeValueEntity != null)
                    {
                        clientAssetAttributeValueEntity.Value = item.Value;
                        clientAssetAttributeValueEntity.SiteId = user.SiteId;
                        clientAssetAttributeValueEntity.UpdatedTime = DateTime.Now;
                        dbConnection.Update(clientAssetAttributeValueEntity, dbTransaction, null);
                        continue;
                    }
                    dbConnection.Insert(new ClientAssetAttributeValueEntity
                    {
                        Id = Guid.NewGuid(),
                        AttributeId = item.AttributeId,
                        CreatedBy = user.Id,
                        SiteId = user.SiteId,
                        CreatedTime = DateTime.Now,
                        UpdatedTime = DateTime.Now,
                        Value = item.Value,
                        AssetId = asset.AssetId
                    }, dbTransaction, null);
                }
            }
            else
            {
                if (!(asset.AssetId == Guid.Empty))
                {
                    continue;
                }
                ClientAssetEntity clientAssetEntity = new ClientAssetEntity
                {
                    Id = Guid.NewGuid(),
                    SiteId = user.SiteId,
                    CategoryId = CategoryId,
                    ClientId = _clientId,
                    CreatedBy = user.Id,
                    CreatedTime = DateTime.Now,
                    Position = asset.Position
                };
                dbConnection.Insert(clientAssetEntity, dbTransaction, null);
                foreach (AssetAttributeValueUpdateModel item2 in asset.Property)
                {
                    dbConnection.Insert(new ClientAssetAttributeValueEntity
                    {
                        Id = Guid.NewGuid(),
                        AttributeId = item2.AttributeId,
                        CreatedBy = user.Id,
                        SiteId = user.SiteId,
                        CreatedTime = DateTime.Now,
                        UpdatedTime = DateTime.Now,
                        Value = item2.Value,
                        AssetId = clientAssetEntity.Id
                    }, dbTransaction, null);
                }
            }
        }
        dbTransaction.Commit();
        return result;
    }

    public List<ClientAssetAttributeModel> GetClientAssetAttribute(UserModel user, Guid categoryId)
    {
        using IDbConnection cnn = OpenDb();
        return cnn.Query<ClientAssetAttributeModel>("\r\n                select Id, Title from Client_AssetAttributes\r\n                where AssetCategoryId = @p0\r\n                order by Title\r\n            ", new
        {
            p0 = categoryId
        }, null, buffered: true, null, null).ToList();
    }

    public ResponseModel<DataPaging<SearchResultModel>> SearchClient(UserModel user, SearchModel searchModel, SearchCustomerResultModel customSearchModel)
    {
        DataPaging<SearchResultModel> dataPaging = new DataPaging<SearchResultModel>
        {
            Data = new List<SearchResultModel>(),
            Paging = new Paging
            {
                PageInex = searchModel.PageIndex,
                PageSize = searchModel.PageSize
            }
        };
        if (searchModel.Conditions == null)
        {
            searchModel.Conditions = new List<SearchItemModel>();
        }
        using (IDbConnection cnn = OpenDb())
        {
            Dictionary<string, object> dictionary = new Dictionary<string, object>
            {
                { "siteId", user.SiteId },
                { "userId", user.Id },
                { "pageSize", searchModel.PageSize },
                {
                    "skip",
                    (searchModel.PageIndex - 1) * searchModel.PageSize
                }
            };
            List<string> list = customSearchModel?.DisplayClientHexIds?.ToList();
            string text = "\r\n                        SELECT \r\n                        cci.Id ClientId\r\n                        , HEX(cci.Id) HexClientId \r\n                        , IFNULL(cci.UpdatedTime, cci.CreatedTime) Updated\r\n                        ";
            string text2 = "\r\n                        SELECT COUNT(*)\r\n                        ";
            string text3 = "FROM \r\n                        Client_ClientInfo cci\r\n                        ";
            string text4 = "\r\n                        WHERE cci.CreatedBy = @userId\r\n                        ";
            string text5 = "\r\n                        ORDER BY IFNULL(cci.UpdatedTime, cci.CreatedTime) DESC\r\n                        LIMIT (@pageSize) OFFSET @skip";
            int num = 0;
            foreach (SearchItemModel condition in searchModel.Conditions)
            {
                if (customSearchModel != null && customSearchModel.IsQuickSearch && list != null && list.Count > 0)
                {
                    break;
                }
                string text6 = $"JOIN Client_AttributeValues cav{num} ON cci.Id = cav{num}.ClientId AND cav{num}.AttributeId = @p{num}";
                if (condition != null && condition.Text != null)
                {
                    if (searchModel.IsSearchLike)
                    {
                        text6 = "\nINNER " + text6;
                        if (condition.Text == string.Empty)
                        {
                            continue;
                        }
                        TextInfo textInfo = Thread.CurrentThread.CurrentCulture.TextInfo;
                        text4 += $"\nAND (cav{num}.Value LIKE @v{num}t0 OR cav{num}.Value LIKE @v{num}t1 OR cav{num}.Value LIKE @v{num}t2 OR cav{num}.Value LIKE @v{num}t3)";
                        dictionary[$"v{num}t0"] = "%" + condition.Text + "%";
                        dictionary[$"v{num}t1"] = "%" + condition.Text.ToUpper() + "%";
                        dictionary[$"v{num}t2"] = "%" + condition.Text.ToLower() + "%";
                        dictionary[$"v{num}t3"] = "%" + textInfo.ToTitleCase(condition.Text) + "%";
                    }
                    else
                    {
                        text6 = "\nLEFT " + text6;
                        text4 += $"\nAND cav{num}.Value = @v{num}t0";
                        dictionary[$"v{num}t0"] = condition.Text;
                    }
                }
                else
                {
                    text6 = "\nLEFT " + text6;
                    text4 += $"\nAND cav{num}.Value IS NULL ";
                }
                text3 += text6;
                dictionary[$"p{num}"] = condition.Id;
                num++;
            }
            if (list != null && list.Count > 0)
            {
                text4 = text4 + "\nAND cci.Id IN (X'" + string.Join("',X'", list) + "')";
            }
            string sql = text + text3 + text4 + text5;
            dataPaging.Data = cnn.Query<SearchResultModel>(sql, dictionary, null, buffered: true, null, null);
            if (searchModel.RePaging)
            {
                sql = text2 + text3 + text4;
                dataPaging.Paging.TotalRecord = cnn.QueryFirstOrDefault<int>(sql, dictionary, null, null, null);
            }
            List<Guid> clientIds = dataPaging.Data.Select((SearchResultModel x) => x.ClientId).ToList();
            if (dataPaging.Data != null)
            {
                IEnumerable<SearchResultItemBind> enumerable = cnn.Query<SearchResultItemBind>("\r\n                    select cav.ClientId as ClientId, ca.Title as AttributeTitle, cav.AttributeId, cav.Value as AttributeValue\r\n                    from Client_AttributeValues cav INNER JOIN Client_Attributes ca on cav.AttributeId = ca.Id\r\n                    where cav.AttributeId in @displayIds and cav.ClientId in @clientIds\r\n                ", new
                {
                    displayIds = searchModel.DisplayConditionIds,
                    clientIds = clientIds
                }, null, buffered: true, null, null);
                if (enumerable != null)
                {
                    foreach (SearchResultModel client in dataPaging.Data)
                    {
                        client.Properties = (from m in enumerable
                                             where m.ClientId == client.ClientId
                                             select m into attr
                                             select new SearchResultPropertyModel
                                             {
                                                 AttributeId = attr.AttributeId,
                                                 Value = attr.AttributeValue
                                             }).ToList();
                    }
                }
            }
            if (searchModel.RePaging)
            {
                dataPaging.Paging.TotalPage = dataPaging.Paging.TotalRecord / dataPaging.Paging.PageSize;
                if (dataPaging.Paging.TotalPage * dataPaging.Paging.PageSize < dataPaging.Paging.TotalRecord)
                {
                    dataPaging.Paging.TotalPage++;
                }
            }
        }
        return new ResponseModel<DataPaging<SearchResultModel>>
        {
            Data = dataPaging,
            Status = Status.Success
        };
    }

    public ClientInfoModel GetClientExport(UserModel user, Guid selectedClientId)
    {
        ClientInfoModel result = new ClientInfoModel();
        using IDbConnection cnn = OpenDb();
        ClientInfoEntity clientInfoEntity = cnn.QueryFirstOrDefault<ClientInfoEntity>("\r\n                select * from Client_ClientInfo\r\n                where Id = @p0 and SiteId = @p1\r\n            ", new
        {
            p0 = selectedClientId,
            p1 = user.SiteId
        }, null, null, null);
        List<ClientPropertyValue> clientAttributes = cnn.Query<ClientPropertyValue>("\r\n                select ca.Title as [Key], cav.Value\r\n                from Client_Attributes ca \r\n                    inner join Client_AttributeValues cav on ca.Id = cav.AttributeId\r\n                where cav.ClientId = @p0\r\n            ", new
        {
            p0 = selectedClientId
        }, null, buffered: true, null, null).ToList();
        IEnumerable<BindResultModel> entityAssets = cnn.Query<BindResultModel>("\r\n                select \r\n                tac.Title CategoryTitle\r\n                ,tac.Code CategoryCode\r\n                ,ca.Title as ChangedTitle\r\n                ,caav.AssetId\r\n                ,caa.Title as AssetAttribute\r\n                ,caav.Value as AssetAttributeValue\r\n                from Client_AssetAttributeValues caav\r\n                inner join Client_AssetAttributes caa on caa.Id =caav.AttributeId\r\n                inner join Client_Assets ca on ca.Id=caav.AssetId \r\n                inner join Template_AssetCategories tac on ca.CategoryId=tac.Id\r\n                where ca.ClientId=@p0\r\n            ", new
        {
            p0 = selectedClientId
        }, null, buffered: true, null, null);
        List<ClientAsset> clientAssets = (from m in entityAssets
                                          group m by new { m.AssetId, m.AssetTitle, m.CategoryTitle, m.CategoryCode } into m
                                          select new ClientAsset
                                          {
                                              Title = m.Key.CategoryTitle,
                                              Code = m.Key.CategoryCode,
                                              AssetProperties = (from p in entityAssets
                                                                 where p.AssetId == m.Key.AssetId
                                                                 select new ClientPropertyValue
                                                                 {
                                                                     Key = p.AssetAttribute,
                                                                     Value = p.AssetAttributeValue
                                                                 }).ToList()
                                          } into m
                                          orderby m.Title
                                          select m).ToList();
        if (clientInfoEntity != null)
        {
            result = new ClientInfoModel
            {
                Title = clientInfoEntity.Title,
                ClientAttributes = clientAttributes,
                ClientAssets = clientAssets
            };
        }
        return result;
    }

    public List<ComboboxAssetTypeModel> GetAssetType(UserModel user)
    {
        using IDbConnection cnn = OpenDb();
        return cnn.Query<ComboboxAssetTypeModel>("\r\n                select Id, Code, Title FROM Template_AssetCategories\r\n                ", null, null, buffered: true, null, null).ToList();
    }

    public AttributeAssetEditModel GetUpdateAssetAttributeModel(UserModel user, Guid Id)
    {
        AttributeAssetEditModel result = new AttributeAssetEditModel();
        using IDbConnection connection = OpenDb();
        ClientAssetAttributeEntity clientAssetAttributeEntity = connection.Get<ClientAssetAttributeEntity>(Id, null, null);
        if (clientAssetAttributeEntity != null)
        {
            result = new AttributeAssetEditModel
            {
                CategotyId = clientAssetAttributeEntity.AssetCategoryId,
                Id = clientAssetAttributeEntity.Id,
                Title = clientAssetAttributeEntity.Title
            };
        }
        return result;
    }

    public ResponseModel UpdateAssetAttribute(UserModel user, AttributeAssetEditModel model)
    {
        ResponseModel responseModel = new ResponseModel();
        using IDbConnection dbConnection = OpenDb();
        if (dbConnection.QueryFirstOrDefault<int?>("\r\n                select 1 from Client_AssetAttributes \r\n                where AssetCategoryId = @p0 and Id <> @p1 and Title = @p2\r\n            ", new
        {
            p0 = model.CategotyId,
            p1 = model.Id,
            p2 = model.Title
        }, null, null, null) == 1)
        {
            responseModel.Status = Status.Existed;
            responseModel.Message = Res_ValidationMessage.MustBeUniqueInfo;
        }
        else
        {
            ClientAssetAttributeEntity clientAssetAttributeEntity = dbConnection.Get<ClientAssetAttributeEntity>(model.Id, null, null);
            if (clientAssetAttributeEntity == null)
            {
                responseModel.Status = Status.NotFound;
                responseModel.Message = Res_ValidationMessage.NotFoundData;
            }
            else
            {
                clientAssetAttributeEntity.Title = model.Title;
                clientAssetAttributeEntity.UpdatedTime = DateTime.Now;
                dbConnection.Update(clientAssetAttributeEntity, null, null);
                responseModel.Status = Status.Success;
                responseModel.Message = Res_Messages.UpdateSuccess;
            }
        }
        return responseModel;
    }

    public void DeleteAssetAttribute(UserModel user, IEnumerable<Guid> ids)
    {
        using IDbConnection cnn = OpenDb();
        cnn.Execute("\r\n                delete from Client_AssetAttributes where Id in @ids;\r\n                delete from Client_AssetAttributeValues where AttributeId in @ids;\r\n            ", new { ids }, null, null, null);
    }

    public List<SelectExportAttribute> GetAllAttributes(UserModel user)
    {
        using IDbConnection cnn = OpenDb();
        return cnn.Query<SelectExportAttribute>("\r\n                select ca.Id, ca.Title, cav.Value \r\n                from Client_Attributes ca \r\n                    inner join Client_AttributeValues cav on ca.Id = cav.AttributeId\r\n            ", null, null, buffered: true, null, null).ToList();
    }

    public List<GroupExportExcelModel> GetGroupExport(UserModel user)
    {
        using IDbConnection cnn = OpenDb();
        return cnn.Query<GroupExportExcelModel>("\r\n                select Id, Title from Export_Templates\r\n                order by Title\r\n                ", null, null, buffered: true, null, null).ToList();
    }

    public List<ColumnExportModel> GetAllColumnExport(UserModel user)
    {
        using IDbConnection cnn = OpenDb();
        return cnn.Query<ColumnExportModel>("\r\n                select ca.AttributeId as Id,ca.Title,ca.Position \r\n                from Client_AttributeSearchs ca \r\n                where ca.IsShow = 1 \r\n                order by ca.Position\r\n            ", null, null, buffered: true, null, null).ToList();
    }

    public List<ColumnExportModel> GetColumnInGroup(UserModel user, Guid id)
    {
        List<ColumnExportModel> result = new List<ColumnExportModel>();
        using IDbConnection dbConnection = OpenDb();
        Export_TemplateEntity export_TemplateEntity = dbConnection.Get<Export_TemplateEntity>(id, null, null);
        if (export_TemplateEntity != null)
        {
            IEnumerable<Guid> ids = from m in JsonHelper.Deserialize<List<CheckedColumnId>>(export_TemplateEntity.Value)
                                    select m.Id;
            result = dbConnection.Query<ColumnExportModel>("\r\n                    select Id, Title from Client_Attributes\r\n                    where Id in @ids order by Title\r\n                ", new { ids }, null, buffered: true, null, null).ToList();
        }
        return result;
    }

    public List<ClientExportList> GetAllAttributeValueExport(UserModel user, List<Guid> seletedClient)
    {
        List<ClientExportList> list = new List<ClientExportList>();
        using IDbConnection cnn = OpenDb();
        List<ClientAttributeValueEntity> list2 = new List<ClientAttributeValueEntity>();
        decimal num = Math.Ceiling((decimal)seletedClient.Count / 500m);
        for (int i = 0; (decimal)i < num; i++)
        {
            List<ClientAttributeValueEntity> collection = cnn.Query<ClientAttributeValueEntity>("\r\n                    select * from Client_AttributeValues\r\n                    where ClientId in @ids order by Value\r\n                    ", new
            {
                ids = seletedClient.Skip(i * 500).Take(500)
            }, null, buffered: true, null, null).ToList();
            list2.AddRange(collection);
        }
        // Gom nhóm một lượt (giữ thứ tự KH xuất hiện và thứ tự giá trị trong nhóm). Trước đây mỗi KH lại
        // quét toàn bộ list2: 2.784 KH x 191k giá trị ≈ 16 giây khi xuất tất cả.
        foreach (IGrouping<Guid, ClientAttributeValueEntity> group in list2.GroupBy((ClientAttributeValueEntity m) => m.ClientId))
        {
            Guid clientId = group.Key;
            ClientExportList clientExportList = new ClientExportList
            {
                ClientId = clientId,
                Values = group.Select((ClientAttributeValueEntity m) => new AttributeExport
                {
                    Id = m.AttributeId,
                    Value = m.Value
                }).ToList()
            };
            clientExportList.Values.Insert(0, new AttributeExport
            {
                Id = Guid.Empty,
                Value = clientId.ToString()
            });
            list.Add(clientExportList);
        }
        return list;
    }

    public ResponseModel CreateAttributeSearch(UserModel user, CreateAttributeSearchModel model)
    {
        ResponseModel responseModel = new ResponseModel();
        using IDbConnection dbConnection = OpenDb();
        ClientAttributeEntity clientAttributeEntity = dbConnection.QueryFirstOrDefault<ClientAttributeEntity>("\r\n                select * from Client_Attributes where Title = @p0 limit 1\r\n            ", new
        {
            p0 = model.Title
        }, null, null, null);
        if (clientAttributeEntity != null)
        {
            if (dbConnection.QueryFirstOrDefault<int?>("\r\n                    select 1 \r\n                    from Client_AttributeSearchs\r\n                    where Title = @p0\r\n                    limit 1\r\n                ", new
            {
                p0 = model.Title
            }, null, null, null) == 1)
            {
                responseModel.Status = Status.Existed;
                responseModel.Message = Res_ValidationMessage.MustBeUniqueInfo;
            }
            else
            {
                dbConnection.Insert(new ClientAttributeSearchEntity
                {
                    Id = Guid.NewGuid(),
                    SiteId = user.SiteId,
                    CreatedBy = user.Id,
                    IsShow = model.IsShow,
                    Position = model.Position,
                    CreatedTime = DateTime.Now,
                    Title = clientAttributeEntity.Title,
                    AttributeId = clientAttributeEntity.Id
                }, null, null);
                responseModel.Status = Status.Success;
            }
        }
        else
        {
            responseModel.Status = Status.NotFound;
            responseModel.Message = ClientRes.RequireSameTitleDefault;
        }
        return responseModel;
    }

    public IEnumerable<ClientAttributeSearchViewModel> GetAttributeSearchs(UserModel user)
    {
        using IDbConnection cnn = OpenDb();
        return cnn.Query<ClientAttributeSearchViewModel>("\r\n                    select Id,Title,IsShow,Position\r\n                    from Client_AttributeSearchs", null, null, buffered: true, null, null).ToList();
    }

    public ResponseModel<EditAttributeSearchModel> GetUpdateAttributeSearch(UserModel user, Guid id)
    {
        ResponseModel<EditAttributeSearchModel> responseModel = new ResponseModel<EditAttributeSearchModel>();
        using IDbConnection cnn = OpenDb();
        responseModel.Data = cnn.QueryFirstOrDefault<EditAttributeSearchModel>("\r\n                select Id, Title, IsShow, Position \r\n                from Client_AttributeSearchs\r\n                where Id = @p0\r\n            ", new
        {
            p0 = id
        }, null, null, null);
        if (responseModel.Data != null)
        {
            responseModel.Status = Status.Success;
        }
        else
        {
            responseModel.Status = Status.NotFound;
            responseModel.Message = ClientRes.ClientAttributeNotFound;
        }
        return responseModel;
    }

    public ResponseModel UpdateAttributeSearch(UserModel user, EditAttributeSearchModel attributeUpdate)
    {
        ResponseModel responseModel = new ResponseModel();
        using IDbConnection dbConnection = OpenDb();
        Guid attributeId = dbConnection.QueryFirstOrDefault<Guid>("\r\n                select Id\r\n                from Client_Attributes\r\n                where Title = @p0\r\n                limit 1\r\n            ", new
        {
            p0 = attributeUpdate.Title
        }, null, null, null);
        if (dbConnection.QueryFirstOrDefault<ClientAttributeSearchEntity>("\r\n                    select * from Client_AttributeSearchs\r\n                    where Id <> @p0 and Title = @p1\r\n                    limit 1\r\n                ", new
        {
            p0 = attributeUpdate.Id,
            p1 = attributeUpdate.Title
        }, null, null, null) != null)
        {
            responseModel.Status = Status.Existed;
            responseModel.Message = Res_ValidationMessage.MustBeUniqueInfo;
        }
        else
        {
            using IDbTransaction dbTransaction = dbConnection.BeginTransaction();
            ClientAttributeSearchEntity clientAttributeSearchEntity = dbConnection.Get<ClientAttributeSearchEntity>(attributeUpdate.Id, null, null);
            if (clientAttributeSearchEntity != null)
            {
                List<Guid> list = dbConnection.Query<Guid>("\r\n                            select ca.Id \r\n                            from Client_AttributeSearchs ca\r\n                             where ca.Id != @p0\r\n                            order by ca.Position asc\r\n                        ", new
                {
                    p0 = attributeUpdate.Id
                }, null, buffered: true, null, null).ToList();
                int num = 1;
                int position = attributeUpdate.Position;
                position = ((position < 1) ? 1 : ((position > list.Count + 1) ? (list.Count + 1) : position));
                foreach (Guid item in list)
                {
                    if (position == num)
                    {
                        num++;
                    }
                    dbConnection.Execute("\r\n                                update Client_AttributeSearchs set Position = @p1\r\n                                where Id = @p0 and CreatedBy = @p2\r\n                                ", new
                    {
                        p0 = item,
                        p1 = num,
                        p2 = user.Id
                    }, null, null, null);
                    num++;
                }
                clientAttributeSearchEntity.AttributeId = attributeId;
                clientAttributeSearchEntity.Title = attributeUpdate.Title;
                clientAttributeSearchEntity.IsShow = attributeUpdate.IsShow;
                clientAttributeSearchEntity.Position = position;
                dbConnection.Update(clientAttributeSearchEntity, dbTransaction, null);
            }
            dbTransaction.Commit();
            responseModel.Status = Status.Success;
        }
        return responseModel;
    }

    public ResponseModel DeleteAttributeSearch(UserModel user, IEnumerable<Guid> ids)
    {
        ResponseModel responseModel = new ResponseModel();
        if (ids != null)
        {
            using IDbConnection cnn = OpenDb();
            cnn.Execute("\r\n                    delete from Client_AttributeSearchs\r\n                    where id in @ids \r\n                ", new { ids }, null, null, null);
            responseModel.Status = Status.Success;
        }
        else
        {
            responseModel.Status = Status.Fail;
            responseModel.Message = Res_Warning.SystemError;
        }
        return responseModel;
    }

    public List<ClientImportAttributeModel> GetImportAttributes(UserModel user)
    {
        using IDbConnection cnn = OpenDb();
        return cnn.Query<ClientImportAttributeModel>("\r\n                select Id,AttributeTitle,ColumnName from Client_Import_Attributes\r\n            ", null, null, buffered: true, null, null).ToList();
    }

    public ResponseModel SaveImportAttribute(UserModel user, List<ClientImportAttributeModel> data)
    {
        ResponseModel responseModel = new ResponseModel();
        List<ClientImportAttributeEntity> list = new List<ClientImportAttributeEntity>();
        if (data != null)
        {
            foreach (ClientImportAttributeModel datum in data)
            {
                list.Add(new ClientImportAttributeEntity
                {
                    Id = Guid.NewGuid(),
                    SiteId = user.SiteId,
                    AttributeTitle = datum.AttributeTitle,
                    ColumnName = datum.ColumnName,
                    Position = datum.Position,
                    CreatedTime = DateTime.Now,
                    CreatedBy = user.Id
                });
            }
            using (IDbConnection dbConnection = OpenDb())
            {
                dbConnection.Execute("Delete from Client_Import_Attributes", null, null, null, null);
                dbConnection.Insert(list, null, null);
            }
            responseModel.Status = Status.Success;
        }
        else
        {
            responseModel.Status = Status.Fail;
        }
        return responseModel;
    }

    public ResponseModel DeleteAttributeImport(UserModel user, IEnumerable<Guid> listId)
    {
        ResponseModel responseModel = new ResponseModel();
        if (listId != null)
        {
            using (IDbConnection cnn = OpenDb())
            {
                cnn.Execute("\r\n                delete from Client_Import_Attributes where id in @p0\r\n                ", new
                {
                    p0 = listId
                }, null, null, null);
            }
            responseModel.Status = Status.Success;
        }
        else
        {
            responseModel.Status = Status.Fail;
            responseModel.Message = ClientRes.DeleteImprotCilentAttribute_Fail;
        }
        return responseModel;
    }

    public List<SearchResultExportExcel> SearhClientExportExcel(UserModel user, Guid attributeId1, Guid attributeId2, Guid attributeId3, string textSearch1, string textSearch2, string textSearch3)
    {
        int pageSize = 50;
        List<SearchResultExportExcel> list = new List<SearchResultExportExcel>();
        List<SearchResultItemBind> list2 = new List<SearchResultItemBind>();
        using IDbConnection cnn = OpenDb();
        cnn.Execute("delete from SearchClient_Temp", null, null, null, null);
        List<Guid> list3 = new List<Guid>();
        list3 = ((!string.IsNullOrEmpty(textSearch1) || !string.IsNullOrEmpty(textSearch2) || !string.IsNullOrEmpty(textSearch3)) ? cnn.Query<Guid>("\r\n                    SELECT cav.ClientId,IFNULL(cav.UpdatedTime,cav.CreatedTime) as UpdatedTime\r\n                    FROM Client_AttributeValues cav\r\n                    WHERE cav.VALUE LIKE @text1 AND cav.AttributeId = @attribute1\r\n                    and(@textSearch2 = '' or cav.ClientId in (\r\n                        SELECT cav.ClientId\r\n                        FROM Client_AttributeValues cav\r\n                        WHERE cav.VALUE LIKE @text2 AND cav.AttributeId = @attribute2)\r\n\t\t\t\t\t)\r\n\t\t\t\t\tand(@textSearch3 = '' or cav.ClientId in (\r\n                        SELECT cav.ClientId\r\n                        FROM Client_AttributeValues cav\r\n                        WHERE cav.VALUE LIKE @text3 AND cav.AttributeId = @attribute3)\r\n\t\t\t\t\t)\r\n                     order by UpdatedTime desc\r\n                    limit @pageSize\r\n                ", new
        {
            pageSize = pageSize,
            textSearch2 = textSearch2,
            textSearch3 = textSearch3,
            text1 = "%" + textSearch1 + "%",
            text2 = "%" + textSearch2 + "%",
            text3 = "%" + textSearch3 + "%",
            attribute1 = attributeId1,
            attribute2 = attributeId2,
            attribute3 = attributeId3
        }, null, buffered: true, null, null).ToList() : cnn.Query<Guid>("\r\n                    select Id,IFNULL(cci.UpdatedTime,cci.CreatedTime) as UpdatedTime from Client_ClientInfo cci\r\n                    order by UpdatedTime desc\r\n                    limit @pageSize\r\n                    ", new { pageSize }, null, buffered: true, null, null).ToList());
        list2 = cnn.Query<SearchResultItemBind>("\r\n                select cav.ClientId,ca.Id as AttributeId,ca.Title as AttributeTitle\r\n                ,cav.Value as AttributeValue,cav.UpdatedTime,cav.CreatedTime\r\n                from Client_AttributeValues cav\r\n                inner join Client_Attributes ca on ca.Id=cav.AttributeId\r\n                where cav.clientId in @ids\r\n\r\n            ", new
        {
            ids = list3
        }, null, buffered: true, null, null).ToList();
        foreach (IGrouping<Guid, SearchResultItemBind> clientGroup in list2.GroupBy((SearchResultItemBind m) => m.ClientId))
        {
            Guid clientId = clientGroup.Key;
            SearchResultItemBind searchResultItemBind = clientGroup.First();
            SearchResultExportExcel searchResultExportExcel = new SearchResultExportExcel
            {
                ClientId = clientId,
                UpdateTime = (searchResultItemBind.UpdatedTime.HasValue ? searchResultItemBind.UpdatedTime.Value : searchResultItemBind.CreatedTime)
            };
            List<SearchResultItemBind> source = clientGroup.ToList();
            searchResultExportExcel.MyProperty = source.Select((SearchResultItemBind m) => new SearchResultPropertyModel
            {
                AttributeId = m.AttributeId,
                Value = m.AttributeValue
            }).ToList();
            list.Add(searchResultExportExcel);
        }
        return list.OrderByDescending((SearchResultExportExcel m) => m.UpdateTime).ToList();
    }

    public List<ExportCreatedGroupModel> GetCreatedGroup(UserModel user)
    {
        using IDbConnection cnn = OpenDb();
        return cnn.Query<ExportCreatedGroupModel>("\r\n                select * from Export_Templates order by CreatedTime desc\r\n            ", null, null, buffered: true, null, null).ToList();
    }

    public ResponseModel DeleteGroup(UserModel user, List<Guid> listIds)
    {
        ResponseModel responseModel = new ResponseModel();
        using IDbConnection cnn = OpenDb();
        cnn.Execute("\r\n                delete from Export_Templates where Id in @ids\r\n            ", new
        {
            ids = listIds
        }, null, null, null);
        responseModel.Status = Status.Success;
        return responseModel;
    }

    public ResponseModel SaveCreatedGroup(UserModel user, ExportExcelTemplateModel model)
    {
        ResponseModel responseModel = new ResponseModel();
        using IDbConnection dbConnection = OpenDb();
        if (dbConnection.QueryFirstOrDefault<int?>("\r\n                select top 1 1 from Export_Templates\r\n                where Id <> @p0 and Title = @p1\r\n            ", new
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
        }
        return responseModel;
    }

    public ExportUpdateGroupBindModel GetUpdateGroup(UserModel user, Guid id)
    {
        using IDbConnection dbConnection = OpenDb();
        Export_TemplateEntity export_TemplateEntity = dbConnection.Get<Export_TemplateEntity>(id, null, null);
        ExportUpdateGroupBindModel exportUpdateGroupBindModel = new ExportUpdateGroupBindModel();
        if (export_TemplateEntity != null)
        {
            exportUpdateGroupBindModel = new ExportUpdateGroupBindModel
            {
                Id = export_TemplateEntity.Id,
                Title = export_TemplateEntity.Title,
                Value = export_TemplateEntity.Value,
                AllColumns = new List<ColumnExportModel>()
            };
            exportUpdateGroupBindModel.AllColumns = dbConnection.Query<ColumnExportModel>("\r\n                    select Id,Title from Client_Attributes order by Title\r\n                ", null, null, buffered: true, null, null).ToList();
        }
        return exportUpdateGroupBindModel;
    }

    public ResponseModel UpdateGroup(UserModel user, ExportUpdateGroupModel model)
    {
        ResponseModel responseModel = new ResponseModel();
        using IDbConnection dbConnection = OpenDb();
        Export_TemplateEntity export_TemplateEntity = dbConnection.Get<Export_TemplateEntity>(model.Id, null, null);
        if (dbConnection.QueryFirstOrDefault<int?>("\r\n                select top 1 1 from Export_Templates\r\n                where Id <> @p0 and Title = @p1\r\n             ", new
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
        }
        return responseModel;
    }

    public ResponseModel UploadImportExcelFileTemplate(UserModel user, string name, int position, string fileId)
    {
        string empty = string.Empty;
        ResponseModel responseModel = new ResponseModel();
        if (fileId != null)
        {
            using (IDbConnection connection = OpenDb())
            {
                connection.Insert(new ImportExcelTemplateEnitity
                {
                    Title = name,
                    FileId = fileId,
                    Id = Guid.NewGuid(),
                    Position = position,
                    CreatedBy = user.Id,
                    SiteId = user.SiteId,
                    CreatedTime = DateTime.Now
                }, null, null);
            }
            responseModel.Status = Status.Success;
        }
        else
        {
            responseModel.Message = empty;
            responseModel.Status = Status.Fail;
        }
        return responseModel;
    }

    public List<ImportExcelTemplateListItemModel> GetImportExcelTemplates(UserModel user)
    {
        using IDbConnection cnn = OpenDb();
        return cnn.Query<ImportExcelTemplateListItemModel>("\r\n                select Id, Title, CreatedTime, FileId \r\n                from Import_Excel_Templates\r\n                order by Position\r\n            ", null, null, buffered: true, null, null).ToList();
    }

    public ResponseModel DeleteImportExcelTemplate(UserModel user, IEnumerable<Guid> ids)
    {
        ResponseModel responseModel = new ResponseModel();
        if (ids != null)
        {
            using (IDbConnection cnn = OpenDb())
            {
                cnn.Execute("\r\n                    delete from Import_Excel_Templates where Id in @p0\r\n                ", new
                {
                    p0 = ids
                }, null, null, null);
            }
            responseModel.Status = Status.Success;
        }
        else
        {
            responseModel.Status = Status.Fail;
            responseModel.Message = Res_Warning.SystemError;
        }
        return responseModel;
    }

    public int GetCountCustomer(UserModel user)
    {
        using IDbConnection cnn = OpenDb();
        return cnn.QueryFirstOrDefault<int>("\r\n                select count(Id) from Client_ClientInfo where SiteId=@siteId\r\n            ", new
        {
            siteId = user.SiteId
        }, null, null, null);
    }

    public List<ClientAssetValueItem> GetClientAssetValues(UserModel user, List<AssetExportItem> assetAttributes, List<Guid> clientIds)
    {
        using IDbConnection cnn = OpenDb();
        List<Guid> p = assetAttributes.Select((AssetExportItem m) => m.Id).ToList();
        List<ClientAssetValueItem> list = cnn.Query<ClientAssetValueItem>("\r\n                 SELECT\r\n                 ca.Position RowNumber\r\n                 , cav.Value\r\n                 , cav.AttributeId\r\n                 , ca.ClientId\r\n                 , ca.CategoryId\r\n                 , tac.Code CategoryCode\r\n                 , tac.\"Position\" \r\n                FROM\r\n                Client_AssetAttributeValues cav \r\n                    INNER JOIN Client_Assets ca ON cav.AssetId = ca.Id\r\n                    INNER JOIN Template_AssetCategories tac ON ca.CategoryId = tac.Id\r\n                WHERE cav.SiteId = @p0 \r\n                AND ca.ClientId IN @p1 \r\n                AND cav.AttributeId IN @p2\r\n                ", new
        {
            p0 = user.SiteId,
            p1 = clientIds,
            p2 = p
        }, null, buffered: true, null, null).ToList();
        foreach (var item in (from q in list
                              group q by new { q.CategoryId, q.AttributeId, q.ClientId }).ToList())
        {
            List<ClientAssetValueItem> list2 = item.OrderBy((ClientAssetValueItem q) => q.RowNumber).ToList();
            int num = 1;
            foreach (ClientAssetValueItem item2 in list2)
            {
                item2.RowNumber = num;
                num++;
            }
        }
        return list;
    }

    public List<ClientAttributeEditViewModel> GetAllAttributeEdit(UserModel user, string keyword)
    {
        using IDbConnection cnn = OpenDb();
        return cnn.Query<ClientAttributeEditViewModel>("\r\n                select ca.id as AttributeId,ca.Title as AttributeName,tf.id as FolderId,tg.title as ModuleName,tc.title as GroupName,tf.title as FolderName \r\n                , ta.DataType, ta.Formular\r\n                from template_groups tg\r\n                inner join template_categories tc on tc.groupid=tg.id\r\n                inner join template_folders tf on tf.CategoryId=tc.id\r\n                inner join template_attributes ta on tf.id=ta.folderid\r\n                inner join client_attributes ca on ta.attributeid=ca.id\r\n                where ca.siteId = @p0 and ca.title =  @p1\r\n                order by tf.Position\r\n            ", new
        {
            p0 = user.SiteId,
            p1 = (keyword ?? "")
        }, null, buffered: true, null, null).ToList();
    }

    public List<ClientAttributeEditViewModel> GetAttributeInFolders(UserModel user, Guid folderId)
    {
        return new List<ClientAttributeEditViewModel>();
    }

    public List<ClientAttributeReplace> GetTemplateAttribute(UserModel user)
    {
        using IDbConnection cnn = OpenDb();
        return cnn.Query<ClientAttributeReplace>("\r\n                        select tf.id as FolderId,ca.id as AttributeId,ca.title as AttributeName from template_attributes ta\r\n                        inner join template_folders tf on ta.folderid=tf.id\r\n                        inner join client_attributes ca on ta.attributeid=ca.id\r\n                        where ca.siteid = @p0 \r\n                        order by tf.position\r\n            ", new
        {
            p0 = user.SiteId
        }, null, buffered: true, null, null).ToList();
    }

    public ResponseModel<List<Guid>> ChangeAttribute(UserModel user, List<Guid> ids, PropReplacementModel changeModel, ILoading loading)
    {
        ResponseModel<List<Guid>> responseModel = new ResponseModel<List<Guid>>
        {
            Status = Status.Fail,
            Message = ClientRes.ClientAttributeNotFound,
            Data = new List<Guid>()
        };
        using (IDbConnection dbConnection = OpenDb())
        {
            ClientAttributeEntity clientAttributeEntity = dbConnection.QueryFirstOrDefault<ClientAttributeEntity>("\r\n                        select * from Client_Attributes where SiteId=@p0 and title= @p1 \r\n                        limit 1\r\n                        ", new
            {
                p0 = user.SiteId,
                p1 = (changeModel.SearchText ?? "")
            }, null, null, null);
            if (clientAttributeEntity == null)
            {
                return responseModel;
            }
            List<TemplateAttributeEntity> list = dbConnection.Query<TemplateAttributeEntity>("\r\n                        select * from template_attributes ta\r\n                        where siteid = @p0 and AttributeId=@p1\r\n                        order by position\r\n                        ", new
            {
                p0 = user.SiteId,
                p1 = clientAttributeEntity.Id
            }, null, buffered: true, null, null).ToList();
            if (ids.Count > 0)
            {
                list = list.Where((TemplateAttributeEntity p) => ids.Contains(p.FolderId)).ToList();
            }
            ClientAttributeEntity clientAttributeEntity2 = null;
            List<Guid> list2 = null;
            if (changeModel.IsChangeName)
            {
                clientAttributeEntity2 = dbConnection.QueryFirstOrDefault<ClientAttributeEntity>("\r\n                        select * from Client_Attributes  where siteId = @p0 and title =  @p1\r\n                        limit 1\r\n                        ", new
                {
                    p0 = user.SiteId,
                    p1 = (changeModel.NewName ?? "")
                }, null, null, null);
                if (clientAttributeEntity2 == null)
                {
                    ClientAttributeEntity obj = new ClientAttributeEntity
                    {
                        Id = Guid.NewGuid(),
                        CreatedBy = user.Id,
                        SiteId = user.SiteId,
                        CreatedTime = DateTime.Now,
                        Title = changeModel.NewName
                    };
                    clientAttributeEntity2 = obj;
                    dbConnection.Insert(obj, null, null);
                }
                list2 = dbConnection.Query<Guid>("\r\n                        select ta.FolderId from template_attributes ta\r\n                        inner join client_attributes ca on ta.AttributeId=ca.id\r\n                        where ca.title =@p0\r\n                ", new
                {
                    p0 = (changeModel.NewName ?? "")
                }, null, buffered: true, null, null).ToList();
            }
            int num = 1;
            int count = list.Count;
            if (clientAttributeEntity != null)
            {
                foreach (TemplateAttributeEntity item in list)
                {
                    if (loading.CancellationPending)
                    {
                        break;
                    }
                    if (changeModel.IsChangeName)
                    {
                        if (!list2.Contains(item.FolderId))
                        {
                            item.AttributeId = clientAttributeEntity2.Id;
                        }
                        else
                        {
                            responseModel.Data.Add(item.FolderId);
                        }
                    }
                    if (changeModel.IsChangeDataType)
                    {
                        item.DataType = changeModel.NewDataType;
                    }
                    if (changeModel.IsChangeFormular)
                    {
                        item.Formular = changeModel.NewFormular;
                    }
                    loading.ReportProgress(0, $"{num}/{count}");
                    num++;
                }
                dbConnection.Update(list, null, null);
                responseModel.Status = Status.Success;
                responseModel.Message = ClientRes.ReplaceSuccess;
            }
        }
        return responseModel;
    }

    public List<DropdownListAssetCategory> GetAssetCategories(UserModel user)
    {
        using IDbConnection cnn = OpenDb();
        return cnn.Query<DropdownListAssetCategory>("\r\n                        select * from template_assetcategories\r\n                        where siteid = @p0 \r\n                        order by position\r\n            ", new
        {
            p0 = user.SiteId
        }, null, buffered: true, null, null).ToList();
    }

    public List<ClientAssetAttributeReplace> GetAssetAttributeReplace(UserModel user, Guid selectGroup, string keyword)
    {
        using IDbConnection cnn = OpenDb();
        List<ClientAssetAttributeReplace> list = cnn.Query<ClientAssetAttributeReplace>("\r\n                select tg.title AS Module\r\n                    ,tc.Title as CategoryName\r\n                    ,tac.title AS AssetType\r\n                    ,taa.CategoryId as AssetCategoryId\r\n                    ,tf.id AS FolderId\r\n                    ,tf.Title as FolderName \r\n\t\t\t\t\t,taa.DataType\r\n\t\t\t\t\t,taa.Formular\r\n                    from template_folders tf\r\n                inner join Template_Categories tc on tc.id=tf.CategoryId\r\n\t\t\t\tinner join Template_Groups tg on tc.GroupId=tg.Id                \r\n                inner join Template_AssetAttributes taa on tf.id=taa.FolderId\r\n                inner join Client_AssetAttributes caa on taa.ClientAssetAttributeId=caa.Id\r\n                inner join Template_AssetCategories tac on tac.id=taa.CategoryId\r\n                where taa.SiteId= @p0 \r\n                    and caa.title=@p1\r\n                order by tf.Title\r\n            ", new
        {
            p0 = user.SiteId,
            p1 = (keyword ?? "")
        }, null, buffered: true, null, null).ToList();
        if (selectGroup != Guid.Empty)
        {
            list = list.Where((ClientAssetAttributeReplace p) => p.AssetCategoryId == selectGroup).ToList();
        }
        return list;
    }

    public ResponseModel<List<Guid>> ChangeAssetAttribute(UserModel user, List<Guid> ids, Guid cbAssetCategory, PropReplacementModel changeModel, ILoading loading)
    {
        ResponseModel<List<Guid>> responseModel = new ResponseModel<List<Guid>>
        {
            Status = Status.Fail,
            Message = ClientRes.ClientAttributeNotFound,
            Data = new List<Guid>()
        };
        using (IDbConnection dbConnection = OpenDb())
        {
            ClientAssetAttributeEntity clientAssetAttributeEntity = dbConnection.QueryFirstOrDefault<ClientAssetAttributeEntity>("\r\n                        select * from Client_AssetAttributes where SiteId=@p0 and title= @p1 and AssetCategoryId=@p2\r\n                        ", new
            {
                p0 = user.SiteId,
                p1 = (changeModel.SearchText ?? ""),
                p2 = cbAssetCategory
            }, null, null, null);
            if (clientAssetAttributeEntity == null)
            {
                return responseModel;
            }
            List<TemplateAssetAttributeEntity> list = (from p in dbConnection.Query<TemplateAssetAttributeEntity>("\r\n                        select * from Template_AssetAttributes ta\r\n                        where SiteId = @p0 and ClientAssetAttributeId=@p1 and CategoryId=@p2\r\n                        order by position\r\n                        ", new
            {
                p0 = user.SiteId,
                p1 = clientAssetAttributeEntity.Id,
                p2 = cbAssetCategory
            }, null, buffered: true, null, null)
                                                       where ids.Contains(p.FolderId)
                                                       select p).ToList();
            ClientAssetAttributeEntity clientAssetAttributeEntity2 = null;
            List<Guid> list2 = null;
            if (changeModel.IsChangeName)
            {
                clientAssetAttributeEntity2 = dbConnection.QueryFirstOrDefault<ClientAssetAttributeEntity>("\r\n                         select * from Client_AssetAttributes where SiteId=@p0 and title= @p1 and AssetCategoryId=@p2\r\n                        ", new
                {
                    p0 = user.SiteId,
                    p1 = (changeModel.NewName ?? ""),
                    p2 = cbAssetCategory
                }, null, null, null);
                if (clientAssetAttributeEntity2 == null)
                {
                    ClientAssetAttributeEntity obj = new ClientAssetAttributeEntity
                    {
                        CreatedBy = user.Id,
                        Id = Guid.NewGuid(),
                        SiteId = user.SiteId,
                        CreatedTime = DateTime.Now,
                        Title = changeModel.NewName,
                        AssetCategoryId = cbAssetCategory
                    };
                    clientAssetAttributeEntity2 = obj;
                    dbConnection.Insert(obj, null, null);
                }
                list2 = (from p in dbConnection.Query<Guid>("\r\n                        select ta.FolderId from Template_AssetAttributes ta\r\n                        where SiteId = @p0 and ClientAssetAttributeId=@p1 and CategoryId=@p2\r\n                        order by position\r\n                        ", new
                {
                    p0 = user.SiteId,
                    p1 = clientAssetAttributeEntity2.Id,
                    p2 = cbAssetCategory
                }, null, buffered: true, null, null)
                         where ids.Contains(p)
                         select p).ToList();
            }
            int num = 1;
            int count = list.Count;
            if (clientAssetAttributeEntity != null)
            {
                foreach (TemplateAssetAttributeEntity item in list)
                {
                    if (changeModel.IsChangeName)
                    {
                        if (!list2.Contains(item.FolderId))
                        {
                            item.ClientAssetAttributeId = clientAssetAttributeEntity2.Id;
                        }
                        else
                        {
                            responseModel.Data.Add(item.FolderId);
                        }
                    }
                    if (changeModel.IsChangeDataType)
                    {
                        item.DataType = changeModel.NewDataType;
                    }
                    if (changeModel.IsChangeFormular)
                    {
                        item.Formular = changeModel.NewFormular;
                    }
                    loading.ReportProgress(0, $"{num}/{count}");
                    num++;
                }
                dbConnection.Update(list, null, null);
                responseModel.Status = Status.Success;
                responseModel.Message = ClientRes.ReplaceSuccess;
            }
        }
        return responseModel;
    }

    public List<ClientInfoAttributeReplace> GetAllClientAttributeEdit(UserModel user, string keyword)
    {
        using IDbConnection cnn = OpenDb();
        Guid p = Guid.Parse("49ff1f0e-6717-4127-b60a-af3034de588a");
        return cnn.Query<ClientInfoAttributeReplace>("\r\n                select cav.Id as AttributeId,cav.Value as CustomerName from Client_Attributes ca\r\n                inner join Client_AttributeValues cav on cav.AttributeId=ca.id\r\n                where ca.SiteId=@p0 and ca.Id=@p1  and cav.ClientId  in \r\n                    (select cav.ClientId from Client_AttributeValues cav \r\n                    inner join client_Attributes ca on ca.id=cav.AttributeId\r\n                    where ca.Title=@p2 )\r\n            ", new
        {
            p0 = user.SiteId,
            p1 = p,
            p2 = (keyword ?? "")
        }, null, buffered: true, null, null).ToList();
    }

    public ResponseModel ChangeClientAttributeForAll(UserModel user, string oldText, string newText)
    {
        oldText = oldText ?? "";
        newText = newText ?? "";
        ResponseModel responseModel = new ResponseModel
        {
            Status = Status.Fail,
            Message = ClientRes.ClientAttributeNotFound
        };
        using IDbConnection dbConnection = OpenDb();
        if (oldText.Contains(".") && newText.Contains("."))
        {
            ClientAssetAttributeEntity clientAssetAttributeEntity = dbConnection.QueryFirstOrDefault<ClientAssetAttributeEntity>("\r\n                        SELECT caa.*\r\n                        FROM Template_AssetCategories tac \r\n                        INNER JOIN Client_AssetAttributes caa ON tac.Id = caa.AssetCategoryId \r\n                        WHERE (tac.Code || \".\" || caa.Title) = @p0", new
            {
                p0 = oldText
            }, null, null, null);
            if (clientAssetAttributeEntity == null)
            {
                return responseModel;
            }
            ClientAssetAttributeEntity clientAssetAttributeEntity2 = dbConnection.QueryFirstOrDefault<ClientAssetAttributeEntity>("\r\n                        SELECT caa.*\r\n                        FROM Template_AssetCategories tac \r\n                        INNER JOIN Client_AssetAttributes caa ON tac.Id = caa.AssetCategoryId \r\n                        WHERE (tac.Code || \".\" || caa.Title) = @p0", new
            {
                p0 = newText
            }, null, null, null);
            if (clientAssetAttributeEntity2 == null)
            {
                string[] array = newText.Split('.');
                if (array.Length != 2)
                {
                    return responseModel;
                }
                TemplateAssetCategoryEntity templateAssetCategoryEntity = dbConnection.QueryFirstOrDefault<TemplateAssetCategoryEntity>("SELECT * FROM Template_AssetCategories tac WHERE tac.Code = @p0", new
                {
                    p0 = array[0]
                }, null, null, null);
                if (templateAssetCategoryEntity == null)
                {
                    return responseModel;
                }
                clientAssetAttributeEntity2 = new ClientAssetAttributeEntity
                {
                    AssetCategoryId = templateAssetCategoryEntity.Id,
                    Id = Guid.NewGuid(),
                    CreatedBy = user.Id,
                    CreatedTime = DateTime.Now,
                    Title = array[1],
                    SiteId = user.SiteId
                };
                dbConnection.Insert(clientAssetAttributeEntity2, null, null);
            }
            int num = dbConnection.Execute("UPDATE Client_AssetAttributeValues SET AttributeId = @p0 WHERE AttributeId = @p1", new
            {
                p0 = clientAssetAttributeEntity2.Id,
                p1 = clientAssetAttributeEntity.Id
            }, null, null, null);
            responseModel.Status = Status.Success;
            responseModel.Message = $"Thành công với {num} dòng ảnh hưởng!";
        }
        else
        {
            ClientAttributeEntity clientAttributeEntity = dbConnection.QueryFirstOrDefault<ClientAttributeEntity>("\r\n                        select * from Client_Attributes where SiteId=@p0 and title= @p1 \r\n                        limit 1", new
            {
                p0 = user.SiteId,
                p1 = oldText
            }, null, null, null);
            if (clientAttributeEntity == null)
            {
                return responseModel;
            }
            ClientAttributeEntity clientAttributeEntity2 = dbConnection.QueryFirstOrDefault<ClientAttributeEntity>("\r\n                        select * from Client_Attributes  where siteId = @p0 and title =  @p1\r\n                        limit 1", new
            {
                p0 = user.SiteId,
                p1 = newText
            }, null, null, null);
            if (clientAttributeEntity2 == null)
            {
                clientAttributeEntity2 = new ClientAttributeEntity
                {
                    Id = Guid.NewGuid(),
                    CreatedBy = user.Id,
                    SiteId = user.SiteId,
                    CreatedTime = DateTime.Now,
                    Title = newText
                };
                dbConnection.Insert(clientAttributeEntity2, null, null);
            }
            int num2 = dbConnection.Execute("UPDATE Client_AttributeValues SET AttributeId = @p0 WHERE AttributeId = @p1", new
            {
                p0 = clientAttributeEntity2.Id,
                p1 = clientAttributeEntity.Id
            }, null, null, null);
            responseModel.Status = Status.Success;
            responseModel.Message = $"Thành công với {num2} dòng ảnh hưởng!";
        }
        return responseModel;
    }

    public ResponseModel<List<Guid>> ChangeClientAttribute(UserModel user, List<Guid> ids, string oldText, string newText)
    {
        oldText = oldText ?? "";
        newText = newText ?? "";
        ResponseModel<List<Guid>> responseModel = new ResponseModel<List<Guid>>
        {
            Status = Status.Fail,
            Message = ClientRes.ClientAttributeNotFound,
            Data = new List<Guid>()
        };
        using IDbConnection dbConnection = OpenDb();
        if (oldText.Contains(".") && newText.Contains("."))
        {
            ClientAssetAttributeEntity clientAssetAttributeEntity = dbConnection.QueryFirstOrDefault<ClientAssetAttributeEntity>("\r\n                        SELECT caa.*\r\n                        FROM Template_AssetCategories tac \r\n                        INNER JOIN Client_AssetAttributes caa ON tac.Id = caa.AssetCategoryId \r\n                        WHERE (tac.Code || \".\" || caa.Title) = @p0", new
            {
                p0 = oldText
            }, null, null, null);
            if (clientAssetAttributeEntity == null)
            {
                return responseModel;
            }
            ClientAssetAttributeEntity clientAssetAttributeEntity2 = dbConnection.QueryFirstOrDefault<ClientAssetAttributeEntity>("\r\n                        SELECT caa.*\r\n                        FROM Template_AssetCategories tac \r\n                        INNER JOIN Client_AssetAttributes caa ON tac.Id = caa.AssetCategoryId \r\n                        WHERE (tac.Code || \".\" || caa.Title) = @p0", new
            {
                p0 = newText
            }, null, null, null);
            if (clientAssetAttributeEntity2 == null)
            {
                string[] array = newText.Split('.');
                if (array.Length != 2)
                {
                    return responseModel;
                }
                TemplateAssetCategoryEntity templateAssetCategoryEntity = dbConnection.QueryFirstOrDefault<TemplateAssetCategoryEntity>("SELECT * FROM Template_AssetCategories tac WHERE tac.Code = @p0", new
                {
                    p0 = array[0]
                }, null, null, null);
                if (templateAssetCategoryEntity == null)
                {
                    return responseModel;
                }
                clientAssetAttributeEntity2 = new ClientAssetAttributeEntity
                {
                    AssetCategoryId = templateAssetCategoryEntity.Id,
                    Id = Guid.NewGuid(),
                    CreatedBy = user.Id,
                    CreatedTime = DateTime.Now,
                    Title = array[1],
                    SiteId = user.SiteId
                };
                dbConnection.Insert(clientAssetAttributeEntity2, null, null);
            }
            int num = dbConnection.Execute("UPDATE Client_AssetAttributeValues SET AttributeId = @p0 WHERE Id IN \r\n                    (\r\n                    SELECT caav.Id\r\n                    FROM Client_AssetAttributeValues caav \r\n                    INNER JOIN Client_Assets ca ON caav.AssetId = ca.Id \r\n                    WHERE \r\n                    caav.AttributeId = @p1 AND ca.ClientId IN @p2\r\n                    )", new
            {
                p0 = clientAssetAttributeEntity2.Id,
                p1 = clientAssetAttributeEntity.Id,
                p2 = ids
            }, null, null, null);
            responseModel.Status = Status.Success;
            responseModel.Message = $"Thành công với {num} dòng ảnh hưởng!";
        }
        else
        {
            ClientAttributeEntity clientAttributeEntity = dbConnection.QueryFirstOrDefault<ClientAttributeEntity>("\r\n                        select * from Client_Attributes where SiteId=@p0 and title= @p1 \r\n                        limit 1", new
            {
                p0 = user.SiteId,
                p1 = oldText
            }, null, null, null);
            if (clientAttributeEntity == null)
            {
                return responseModel;
            }
            if (dbConnection.Query<ClientAttributeValueEntity>("\r\n                        select * from Client_AttributeValues\r\n                        where SiteId = @p0 and AttributeId = @p1  and ClientId in @p2\r\n                        ", new
            {
                p0 = user.SiteId,
                p1 = clientAttributeEntity.Id,
                p2 = ids
            }, null, buffered: true, null, null).ToList().Count == 0)
            {
                responseModel.Message = ClientRes.ImportClient_NoSearch;
                return responseModel;
            }
            ClientAttributeEntity clientAttributeEntity2 = dbConnection.QueryFirstOrDefault<ClientAttributeEntity>("\r\n                        select * from Client_Attributes  where siteId = @p0 and title =  @p1\r\n                        limit 1", new
            {
                p0 = user.SiteId,
                p1 = newText
            }, null, null, null);
            if (clientAttributeEntity2 == null)
            {
                clientAttributeEntity2 = new ClientAttributeEntity
                {
                    Id = Guid.NewGuid(),
                    CreatedBy = user.Id,
                    SiteId = user.SiteId,
                    CreatedTime = DateTime.Now,
                    Title = newText
                };
                dbConnection.Insert(clientAttributeEntity2, null, null);
            }
            int num2 = dbConnection.Execute("UPDATE Client_AttributeValues SET AttributeId = @p0 WHERE AttributeId = @p1 AND ClientId in @p2", new
            {
                p0 = clientAttributeEntity2.Id,
                p1 = clientAttributeEntity.Id,
                p2 = ids
            }, null, null, null);
            responseModel.Status = Status.Success;
            responseModel.Message = $"Thành công với {num2} dòng ảnh hưởng!";
        }
        return responseModel;
    }

    public IEnumerable<Guid> GetAllClientId(UserModel user)
    {
        using IDbConnection cnn = OpenDb();
        return cnn.Query<Guid>("\r\n                select Id from client_clientInfo where siteId = @p0", new
        {
            p0 = user.SiteId
        }, null, buffered: true, null, null);
    }

    public ResponseModel<DataPaging<SearchResultModel>> DoubleClientsSearch(UserModel user, SearchModel searchModel)
    {
        ResponseModel<DataPaging<SearchResultModel>> responseModel = new ResponseModel<DataPaging<SearchResultModel>>();
        try
        {
            using IDbConnection cnn = OpenDb();
            string text = " SELECT \r\n                     GROUP_CONCAT(HEX(CLIENT.Id),',') ClientIds\r\n                     , MAX(IFNULL(CLIENT.UpdatedTime, CLIENT.CreatedTime)) LastModified \r\n                     FROM Client_ClientInfo CLIENT";
            string text2 = "GROUP BY ";
            Dictionary<string, object> dictionary = new Dictionary<string, object>();
            if (searchModel.Conditions == null)
            {
                searchModel.Conditions = new List<SearchItemModel>();
            }
            foreach (SearchItemModel condition in searchModel.Conditions)
            {
                int num = searchModel.Conditions.IndexOf(condition);
                text += $"\nLEFT JOIN Client_AttributeValues ATTV{num} ON CLIENT.Id = ATTV{num}.ClientId AND ATTV{num}.AttributeId = @p{num}";
                text2 += $"ATTV{num}.[Value], ";
                dictionary[$"p{num}"] = condition.Id;
            }
            text2 = text2.Trim().Trim(',');
            text = text + "\n" + text2 + "\nHAVING COUNT(*) > 1";
            List<ClientGroupSearchModel> list = (from q in cnn.Query<ClientGroupSearchModel>(text, dictionary, null, buffered: true, null, null).ToList()
                                                 orderby q.LastModified descending
                                                 select q).ToList();
            int count = list.Count;
            List<ClientGroupSearchModel> list2 = list.Skip((searchModel.PageIndex - 1) * searchModel.PageSize).Take(searchModel.PageSize).ToList();
            List<string> displayClientHexIds = list2.Select((ClientGroupSearchModel q) => q.First).ToList();
            SearchCustomerResultModel customSearchModel = new SearchCustomerResultModel
            {
                IsQuickSearch = true,
                Total = count,
                DisplayClientHexIds = displayClientHexIds
            };
            ResponseModel<DataPaging<SearchResultModel>> responseModel2 = SearchClient(user, searchModel, customSearchModel);
            if (!responseModel2.IsSuccess)
            {
                responseModel.Status = Status.Fail;
                responseModel.Message = responseModel2.Message;
                return responseModel;
            }
            DataPaging<SearchResultModel> data = responseModel2.Data;
            data.Data = data.Data.Join(list2, (SearchResultModel q) => q.HexClientId, (ClientGroupSearchModel w) => w.First, delegate (SearchResultModel q, ClientGroupSearchModel w)
            {
                q.Count = w.Count;
                return q;
            }).ToList();
            responseModel.Data = data;
            responseModel.Status = Status.Success;
            return responseModel;
        }
        catch (Exception ex)
        {
            responseModel.Status = Status.Fail;
            responseModel.Message = ex.Message;
            return responseModel;
        }
    }

    public ResponseModel<List<string>> DoubleClientsSearchIds(UserModel user, SearchModel searchModel)
    {
        ResponseModel<List<string>> responseModel = new ResponseModel<List<string>>();
        try
        {
            using IDbConnection cnn = OpenDb();
            string text = " SELECT \r\n                     GROUP_CONCAT(HEX(CLIENT.Id),',') ClientIds\r\n                     FROM Client_ClientInfo CLIENT";
            string text2 = "GROUP BY ";
            Dictionary<string, object> dictionary = new Dictionary<string, object>();
            if (searchModel.Conditions == null)
            {
                searchModel.Conditions = new List<SearchItemModel>();
            }
            foreach (SearchItemModel condition in searchModel.Conditions)
            {
                int num = searchModel.Conditions.IndexOf(condition);
                text += $"\nLEFT JOIN Client_AttributeValues ATTV{num} ON CLIENT.Id = ATTV{num}.ClientId AND ATTV{num}.AttributeId = @p{num}";
                text2 += $"ATTV{num}.[Value], ";
                dictionary[$"p{num}"] = condition.Id;
            }
            text2 = text2.Trim().Trim(',');
            text = text + "\n" + text2 + "\nHAVING COUNT(*) > 1";
            List<string> data = cnn.Query<string>(text, dictionary, null, buffered: true, null, null).ToList();
            responseModel.Data = data;
            responseModel.Status = Status.Success;
            return responseModel;
        }
        catch (Exception ex)
        {
            responseModel.Status = Status.Fail;
            responseModel.Message = ex.Message;
            return responseModel;
        }
    }

    public ResponseModel DeleteDoubleClientsIds(UserModel user, List<string> hexClientIds)
    {
        ResponseModel responseModel = new ResponseModel();
        try
        {
            string text = "SELECT \r\n                        cci.Id ClientId\r\n                        , HEX(cci.Id) HexClientId \r\n                        , IFNULL(cci.UpdatedTime, cci.CreatedTime) Updated\r\n                        FROM \r\n                        Client_ClientInfo cci\r\n                        WHERE cci.CreatedBy = @p0\r\n                        ";
            if (hexClientIds != null && hexClientIds.Count > 0)
            {
                text = text + "\nAND cci.Id IN (X'" + string.Join("',X'", hexClientIds) + "')";
                text += "ORDER BY IFNULL(cci.UpdatedTime, cci.CreatedTime) DESC";
                List<Guid> list = new List<Guid>();
                using (IDbConnection cnn = OpenDb())
                {
                    List<DoubleClientSearchIdModel> list2 = cnn.Query<DoubleClientSearchIdModel>(text, new
                    {
                        p0 = user.Id
                    }, null, buffered: true, null, null).ToList();
                    list2.RemoveAt(0);
                    list.AddRange(list2.Select((DoubleClientSearchIdModel q) => q.ClientId).ToList());
                }
                if (list.Count > 0)
                {
                    return DeleteClientInfo(user, list);
                }
                responseModel.Status = Status.Fail;
                responseModel.Message = "Không tìm thấy id khách hàng!";
                return responseModel;
            }
            responseModel.Status = Status.Fail;
            responseModel.Message = "Không tìm thấy id khách hàng!";
            return responseModel;
        }
        catch (Exception ex)
        {
            responseModel.Status = Status.Fail;
            responseModel.Message = ex.Message;
            return responseModel;
        }
    }

    public ResponseModel<DataPaging<SearchResultModel>> DoubleClientDetailsSearch(UserModel user, SearchModel searchModel)
    {
        ResponseModel<DataPaging<SearchResultModel>> responseModel = new ResponseModel<DataPaging<SearchResultModel>>();
        try
        {
            if (searchModel == null || searchModel.Conditions == null || searchModel.Conditions.Count == 0)
            {
                new DataPaging<SearchResultModel>().Data = new List<SearchResultModel>();
            }
            string text = "SELECT HEX(CLIENT.Id) ClientId FROM Client_ClientInfo CLIENT";
            string text2 = "\nWHERE CLIENT.CreatedBy = @userId";
            Dictionary<string, object> dictionary = new Dictionary<string, object> { ["userId"] = user.Id };
            int num = 0;
            foreach (SearchItemModel condition in searchModel.Conditions)
            {
                text += $"\nLEFT JOIN Client_AttributeValues ATTV{num} ON CLIENT.Id = ATTV{num}.ClientId AND ATTV{num}.AttributeId = @p{num}";
                dictionary[$"p{num}"] = condition.Text ?? "";
                text2 = ((condition == null || condition.Text == null) ? (text2 + $"\nAND ATTV{num}.Value IS NULL ") : (text2 + $"\nAND ATTV{num}.Value = @p{num} "));
                num++;
            }
            text = text + text2 + "\nORDER BY IFNULL(CLIENT.UpdatedTime, CLIENT.CreatedTime) DESC";
            SearchCustomerResultModel customSearchModel = null;
            using (IDbConnection cnn = OpenDb())
            {
                List<string> list = cnn.Query<string>(text, dictionary, null, buffered: true, null, null).ToList();
                customSearchModel = new SearchCustomerResultModel
                {
                    IsQuickSearch = true,
                    Total = list.Count,
                    DisplayClientHexIds = list
                };
            }
            return SearchClient(user, searchModel, customSearchModel);
        }
        catch (Exception ex)
        {
            responseModel.Status = Status.Fail;
            responseModel.Message = ex.Message;
            return responseModel;
        }
    }
}
