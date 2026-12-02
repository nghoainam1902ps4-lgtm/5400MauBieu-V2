using System;
using System.Collections.Generic;
using System.ServiceModel;
using Models.Models.Core;
using Models.Models.Task;

namespace Models.Interfaces.Task;

[ServiceContract]
public interface ITaskService
{
	[OperationContract]
	ResponseModel<bool> AddTask(UserModel user, TaskAddModel model);

	[OperationContract]
	List<TaskListItemModel> GetTasks(UserModel user);

	[OperationContract]
	TaskEditModel GetUpdateModel(UserModel user, Guid taskId);

	[OperationContract]
	ResponseModel UpdateTask(UserModel user, TaskEditModel model);

	[OperationContract]
	void DeleteTask(UserModel user, Guid id);
}
