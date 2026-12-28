using System;

namespace Kesco.Lib.Web.DataObjectModel.Types
{
	/// <summary>
	/// Summary description for KInt.
	/// </summary>
	public class KInt
	{
		
		public static int FromXmlString(string s)
		{
			return FromXmlString(s,int.MinValue);
		}
		public static int FromXmlString(string s, int defaultValue)
		{
			return s!=null&&s.Length>0?int.Parse(s):defaultValue;
		}
		public static string ToXmlString(int n)
		{
			return (n==int.MinValue)?"":n.ToString();
		}
		public KInt()
		{
			//
			// TODO: Add constructor logic here
			//
		}
	}
}
