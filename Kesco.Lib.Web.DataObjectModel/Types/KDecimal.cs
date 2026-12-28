using System;

namespace Kesco.Lib.Web.DataObjectModel.Types
{
	/// <summary>
	/// Summary description for KDecimal.
	/// </summary>
	public class KDecimal
	{
		
		public static decimal FromXmlString(string s)
		{
			return FromXmlString(s,decimal.MinValue);
		}
		public static decimal FromXmlString(string s, decimal defaultValue)
		{
			return s!=null&&s.Length>0?decimal.Parse(s.Replace(".",",")):defaultValue;
		}
		
		
		public static string ToHtmlString(decimal d, int scale)
		{
			if (d==decimal.MinValue) return "";

			System.Globalization.NumberFormatInfo nfi = (System.Globalization.NumberFormatInfo)System.Globalization.NumberFormatInfo.CurrentInfo.Clone();
			nfi.CurrencySymbol="";
			nfi.CurrencyDecimalDigits=scale;
			return d.ToString("C",nfi);
		
		}
		
		public KDecimal()
		{
			//
			// TODO: Add constructor logic here
			//
		}
	}
}
