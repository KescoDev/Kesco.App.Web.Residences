using System;

namespace Kesco.Lib.Web.DataObjectModel.Web
{
	/// <summary>
	/// Summary description for DecimalHTML.
	/// </summary>
	public class DecimalHTML
	{
	
		int scale;

		public int Scale
		{
			get{return scale;}
			set{scale=value;}
		}

		public string GetHTML(decimal d)
		{
			if (d==decimal.MinValue) return "";

			System.Globalization.NumberFormatInfo nfi = (System.Globalization.NumberFormatInfo)System.Globalization.NumberFormatInfo.CurrentInfo.Clone();
			nfi.CurrencySymbol="";
			nfi.CurrencyDecimalDigits=scale;
			return d.ToString("C",nfi);
		}
		
		public DecimalHTML():this(2)
		{
			//
			// TODO: Add constructor logic here
			//
		}
		public DecimalHTML(int scale)
		{
			this.scale=scale;
		}
	}
}
