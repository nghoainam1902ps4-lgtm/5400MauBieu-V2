using System;
using System.Collections.Generic;
using Models.Interfaces.Server;
using Models.Interfaces.Task;
using Models.Models.Core;
using Models.Models.Task;

namespace Daos.QuanLyTask;

public class TaskRepository : BaseRepository, ITaskRepository
{
	public TaskRepository(IConnection connection)
		: base(connection)
	{
	}

	public ResponseModel<bool> AddTask(UserModel user, TaskAddModel model)
	{
		return new ResponseModel<bool>();
	}

	public List<TaskListItemModel> GetTasks(UserModel user)
	{
		return null;
	}

	public TaskEditModel GetUpdateModel(UserModel user, Guid taskId)
	{
		return null;
	}

	public ResponseModel UpdateTask(UserModel user, TaskEditModel model)
	{
		return new ResponseModel();
	}

	public void DeleteTask(UserModel user, Guid id)
	{
	}
}
