using System;

namespace Kesco.Lib.Web.DataObjectModel.Types
{
	/// <summary>
	/// Summary description for KDate.
	/// </summary>
	public class KDate
	{
		
		public static string ToXmlString(DateTime dt)
		{
			return dt.Equals(DateTime.MinValue)?"":dt.ToString("dd.MM.yyyy");
		}
		public static DateTime FromXmlString(string s)
		{
			return FromXmlString(s,DateTime.MinValue);
		}
		public static DateTime FromXmlString(string s, DateTime defaultValue)
		{
			return s!=null&&s.Length>0?DateTime.Parse(s):defaultValue;
		}
					
		public KDate()
		{
			//
			// TODO: Add constructor logic here
			//
		}
	}
}
