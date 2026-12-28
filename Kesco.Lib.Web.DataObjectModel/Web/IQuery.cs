using System;
using System.Data.SqlClient;

namespace Kesco.Lib.Web.DataObjectModel.Web
{
	public interface IQuery
	{
		SqlCommand CreateCommand(System.Collections.Specialized.NameValueCollection queryString);
	}
}
