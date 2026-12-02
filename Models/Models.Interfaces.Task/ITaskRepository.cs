using System;
using System.Collections.Generic;
using Models.Models.Core;
using Models.Models.Task;

namespace Models.Interfaces.Task;

public interface ITaskRepository
{
	ResponseModel<bool> AddTask(UserModel user, TaskAddModel model);

	List<TaskListItemModel> GetTasks(UserModel user);

	TaskEditModel GetUpdateModel(UserModel user, Guid taskId);

	ResponseModel UpdateTask(UserModel user, TaskEditModel model);

	void DeleteTask(UserModel user, Guid id);
}
