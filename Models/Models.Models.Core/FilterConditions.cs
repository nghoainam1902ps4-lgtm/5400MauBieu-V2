using System.Collections.Generic;
using System.Data.SqlClient;

namespace Models.Models.Core;

public class FilterConditions
{
	public string WhereQuery { get; set; }

	public List<SqlParameter> Parameters { get; set; }
}
