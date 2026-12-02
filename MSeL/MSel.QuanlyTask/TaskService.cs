using System;
using System.Collections.Generic;
using Models.Enums;
using Models.Helpers;
using Models.Interfaces.Task;
using Models.Models.Core;
using Models.Models.Task;

namespace MSel.QuanlyTask;

public class TaskService : ITaskService
{
	private ITaskRepository _taskRepository;

	public TaskService(ITaskRepository taskRepository)
	{
		_taskRepository = taskRepository;
	}

	public ResponseModel<bool> AddTask(UserModel user, TaskAddModel model)
	{
		ResponseModel<bool> responseModel = new ResponseModel<bool>();
		ValidationResult validationResult = ValidateHelper.Validate(model);
		if (validationResult.IsValid)
		{
			responseModel = _taskRepository.AddTask(user, model);
		}
		else
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = validationResult.ErrorMessage;
		}
		return responseModel;
	}

	public List<TaskListItemModel> GetTasks(UserModel user)
	{
		return _taskRepository.GetTasks(user);
	}

	public TaskEditModel GetUpdateModel(UserModel user, Guid taskId)
	{
		return _taskRepository.GetUpdateModel(user, taskId);
	}

	public ResponseModel UpdateTask(UserModel user, TaskEditModel model)
	{
		ResponseModel responseModel = new ResponseModel();
		ValidationResult validationResult = ValidateHelper.Validate(model);
		if (validationResult.IsValid)
		{
			responseModel = _taskRepository.UpdateTask(user, model);
		}
		else
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = validationResult.ErrorMessage;
		}
		return responseModel;
	}

	public void DeleteTask(UserModel user, Guid id)
	{
		_taskRepository.DeleteTask(user, id);
	}
}
