using System;
using System.Data;
using System.Data.SqlClient;
namespace Kesco.Lib.Web.DataObjectModel.Types
{
	/// <summary>
	/// Summary description for Type.
	/// </summary>
	public abstract class KType
	{
		
		string attributeName;
		string sqlParameterName;
		SqlDbType sqlParameterDBType;
		string sqlColumnName;
		protected bool isUndefined = true;
		


		public bool IsUndefined
		{
			get
			{
				return isUndefined;
			}
		}
		public string AttributeName
		{
			get
			{
				return attributeName;
			}
			set
			{
				attributeName=value;
			}
		}

		public string SqlParameterName
		{
			get
			{
				return sqlParameterName;
			}
			set
			{
				sqlParameterName=value;
			}
		}
		
		public SqlDbType SqlParameterDBType
		{
			get
			{
				return sqlParameterDBType;
			}
			set
			{
				sqlParameterDBType=value;
			}
		}
		
		public string  SqlColumnName
		{
			get
			{
				return sqlColumnName;
			}
			set
			{
				sqlColumnName=value;
			}
		}
		



		
		public abstract string Xml{get;set;}
		

		public abstract void Fill(DataRow row);
		
		
		
		public KType(string sqlColumnName, string sqlParameterName, SqlDbType sqlParameterDBType, string attributeName)
		{
			this.sqlColumnName=sqlColumnName;
			this.sqlParameterName = sqlParameterName;
			this.sqlParameterDBType = sqlParameterDBType;
			this.attributeName = attributeName;
		}
	}
}
