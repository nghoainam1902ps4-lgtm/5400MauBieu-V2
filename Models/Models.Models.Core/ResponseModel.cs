using Models.Enums;

namespace Models.Models.Core;

public class ResponseModel
{
	public bool IsSuccess => Status == Status.Success;

	public Status Status { get; set; }

	public string Message { get; set; }

	public object Data { get; set; }

	public ResponseModel()
	{
		Status = Status.Fail;
	}

	public ResponseModel(Status status)
	{
		Status = status;
	}
}
public class ResponseModel<T>
{
	public bool IsSuccess => Status == Status.Success;

	public Status Status { get; set; }

	public string Message { get; set; }

	public T Data { get; set; }

	public ResponseModel()
	{
		Status = Status.Fail;
	}

	public ResponseModel(Status status)
	{
		Status = status;
	}
}
public class ResponseModel<T1, T2>
{
	public bool IsSuccess => Status == Status.Success;

	public Status Status { get; set; }

	public string Message { get; set; }

	public T1 Data1 { get; set; }

	public T2 Data2 { get; set; }

	public ResponseModel()
	{
	}

	public ResponseModel(Status status)
	{
		Status = status;
	}
}
