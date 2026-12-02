using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;
using Dapper.Contrib.Extensions;
using Models.Entities;
using Models.Interfaces.Menu;
using Models.Interfaces.Server;
using Models.Models.Core;
using Models.Models.Menu;
using Models.ResourceFiles.Messages;

namespace Daos.Menu;

public class MenuRepository : BaseRepository, IMenuRepository
{
	private IConnection _connection;

	public MenuRepository(IConnection connection)
		: base(connection)
	{
		_connection = connection;
	}

	public List<MenuModel> GetMenus(UserModel user)
	{
		try
		{
			using IDbConnection cnn = OpenDb();
			List<MenuModel> list = new List<MenuModel>();
			List<Template_GroupEntity> list2 = cnn.Query<Template_GroupEntity>("\r\n                        select tg.*\r\n                        from Template_Groups tg\r\n                        where tg.IsShow = 1\r\n                        order by tg.Position asc\r\n                    ", null, null, buffered: true, null, null).ToList();
			List<TemplateCategoryEntity> source = cnn.Query<TemplateCategoryEntity>("\r\n                        select tc.*\r\n                        from Template_Categories tc \r\n                            inner join Template_Groups tg on tc.GroupId=tg.Id\r\n                        where tc.SiteId = @p0 and tc.IsShow = 1 and tg.IsShow = 1\r\n                    ", new
			{
				p0 = user.SiteId
			}, null, buffered: true, null, null).ToList();
			List<TemplateFolderEntity> source2 = cnn.Query<TemplateFolderEntity>("\r\n                        select tf.*\r\n                        from Template_Folders tf \r\n\t\t\t\t\t        inner join Template_Categories tc on tf.CategoryId = tc.Id\r\n\t\t\t\t\t        inner join Template_Groups tg on tc.GroupId = tg.Id\r\n                        where tf.SiteId = @p0 and tg.IsShow = 1 and tc.IsShow = 1 and tf.IsShow = 1\r\n                    ", new
			{
				p0 = user.SiteId
			}, null, buffered: true, null, null).ToList();
			foreach (Template_GroupEntity module in list2)
			{
				MenuModel menuModel = new MenuModel
				{
					Title = module.Title,
                    ImgMenu = module.ImgMenu,
					SubMenus = new List<MenuModel>()
				};
				foreach (TemplateCategoryEntity category in from m in source
					where m.GroupId == module.Id
					orderby m.Position
					select m)
				{
					MenuModel menuModel2 = new MenuModel
					{
						Title = category.Title,
						ImgMenu = category.ImgMenu,
						ShowSeparatorBefore = (category.IsShowBreakLine == true)
					};
					menuModel2.SubMenus = (from m in source2
						where m.CategoryId == category.Id
						orderby m.Position
						select new MenuModel
						{
							Tag = m.Id,
							Title = m.Title,
							ShowSeparatorBefore = (m.IsShowBreakLine == true),
							ImgMenu = m.ImgMenu,
							ShortcutKeyString = module.Position.GetValueOrDefault().ToString("00") + category.Position.GetValueOrDefault().ToString("00") + m.Position.GetValueOrDefault().ToString("00")
						}).ToList();
					menuModel.SubMenus.Add(menuModel2);
				}
				list.Add(menuModel);
			}
			return list;
		}
		catch
		{
			return null;
		}
	}

	public List<MenuListItemModel> GetManageMenus(UserModel user)
	{
		List<MenuListItemModel> list = new List<MenuListItemModel>();
		using IDbConnection cnn = OpenDb();
		IEnumerable<Menu_MenuEntity> source = cnn.Query<Menu_MenuEntity>("\r\n                select * from Menu_Menus where SiteId = @p0\r\n                ", new
		{
			p0 = user.SiteId
		}, null, buffered: true, null, null);
		foreach (Menu_MenuEntity menu in from m in source
			where !m.ParrentId.HasValue
			orderby m.Position
			select m)
		{
			MenuListItemModel item = new MenuListItemModel
			{
				Id = menu.Id,
				Title = menu.Title,
				FormName = menu.FormName
			};
			list.Add(item);
			foreach (Menu_MenuEntity item2 in from m in source.Where(delegate(Menu_MenuEntity m)
				{
					Guid id = menu.Id;
					Guid? parrentId = m.ParrentId;
					return id == parrentId;
				})
				orderby m.Position
				select m)
			{
				list.Add(new MenuListItemModel
				{
					Id = item2.Id,
					FormName = item2.FormName,
					Title = "     " + item2.Title
				});
			}
		}
		return list;
	}

	public ResponseModel CreateMenu(UserModel user, MenuCreateModel model)
	{
		ResponseModel responseModel = new ResponseModel();
		using IDbConnection connection = OpenDb();
		connection.Insert(new Menu_MenuEntity
		{
			Id = Guid.NewGuid(),
			Title = model.Title,
            SiteId = user.SiteId,
            Name = model.FormName,
			Position = model.Position,
			FormName = model.FormName,
			ParrentId = model.ParentId
		}, null, null);
		responseModel.Message = Res_Messages.UpdateSuccess;
		return responseModel;
	}

	public List<MenuTreeItemModel> GetMenuWithPermissions(UserModel user)
	{
		List<MenuTreeItemModel> list = new List<MenuTreeItemModel>();
		using IDbConnection cnn = OpenDb();
		IEnumerable<Menu_MenuEntityExModel> source = cnn.Query<Menu_MenuEntityExModel>("\r\n                select m.*, p.Id as PermissionId\r\n                from Menu_Menus m inner join Users_Permissions p on m.Permission = p.Code\r\n                where m.SiteId = @p0 \r\n            ", new
		{
			p0 = user.SiteId
		}, null, buffered: true, null, null);
		foreach (Menu_MenuEntityExModel menu in from m in source
			where !m.ParrentId.HasValue
			orderby m.Position
			select m)
		{
			MenuTreeItemModel menuTreeItemModel = new MenuTreeItemModel
			{
				Title = menu.Title,
				PermissionId = menu.PermissionId,
				SubMenus = new List<MenuTreeItemModel>()
			};
			foreach (Menu_MenuEntityExModel item in from m in source.Where(delegate(Menu_MenuEntityExModel m)
				{
					Guid id = menu.Id;
					Guid? parrentId = m.ParrentId;
					return id == parrentId;
				})
				orderby m.Position
				select m)
			{
				menuTreeItemModel.SubMenus.Add(new MenuTreeItemModel
				{
					Title = item.Title,
					PermissionId = item.PermissionId,
					SubMenus = new List<MenuTreeItemModel>()
				});
			}
			list.Add(menuTreeItemModel);
		}
		return list;
	}
}
