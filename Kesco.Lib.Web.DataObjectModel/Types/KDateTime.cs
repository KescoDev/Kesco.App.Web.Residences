using System;
using System.Xml;
using System.Data;
using Sql=System.Data.SqlClient;

namespace Kesco.Lib.Web.DataObjectModel.Types
{
	/// <summary>
	/// Summary description for KDateTime.
	/// </summary>
	public class KDateTime:KType
	{
		DateTime dt;

		
		//DB Save 
		//имя параметра ("")	SqlParameterName
		//тип параметра	(SqlDbType.DateTime) SqlParameterType
		
		//Load
		//имя колонки	SqlColumnName

		//XML attributeName
		//XmlAttributeName
		
		
		public static string UtcToXml(DateTime dt, string format)
		{
			return System.Xml.XmlConvert.ToString(dt).Substring(0,19)+format;
		}
		
		

		public override string Xml
		{
			get
			{
				if (isUndefined) return "";

				return dt.ToString("dd.MM.yyyy");
			}
			set
			{
				isUndefined=true;
				if(value==null||value.Length==0) return;
				dt=DateTime.Parse(value);

				isUndefined=false;
			}
		}

		



		#region DB
		
		public override void Fill(DataRow row)
		{
			if (isUndefined=row.IsNull(SqlColumnName)) return;
			dt = (DateTime)row[SqlColumnName];
		}

		public object SqlParameter
		{
			get
			{
				Sql.SqlParameter p = new Sql.SqlParameter();
				p.SqlDbType=SqlDbType.DateTime;
				p.ParameterName = "";
				p.Value = IsUndefined?DBNull.Value:(object)dt;
				return p;
			}
		}
		#endregion


		public string Text
		{
			get
			{
				return "";
			}
			set
			{
				dt=DateTime.Parse(value);
			}
		}
		

		

		


		
		public KDateTime():base("","",SqlDbType.Int,"")
		{
		
			
			//
			// TODO: Add constructor logic here
			//
		}
	}
}
