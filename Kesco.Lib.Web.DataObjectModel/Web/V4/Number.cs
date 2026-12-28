using System;
using System.Collections;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;

namespace Kesco.Lib.Web.DataObjectModel.Web.V4
{

	public class Number:Control
	{
		decimal val=0;
		bool emptyVal=true;
		NumberFormatInfo format = (NumberFormatInfo)NumberFormatInfo.CurrentInfo.Clone();
		
		public decimal Value {get{return val;} set{val=value;}}
		public bool EmptyValue {get{return emptyVal;} set {emptyVal=value;}}
		public NumberFormatInfo Format {get{return format;}set{format=value;}}

		protected override void Render(HtmlTextWriter w)
		{
			if(emptyVal)
			{
				w.Write("&nbsp;");
				return;
			}
			int scale = format.NumberDecimalDigits;
			int n=0;
			for(decimal r=val;r-decimal.Truncate(r)!=0;r*=10) n++;
			NumberFormatInfo nfi = (NumberFormatInfo)format.Clone();
			nfi.NumberDecimalDigits=Math.Max(scale,n);
		

			w.Write(val.ToString("N",nfi));
		}

		
		
		public Number()
		{
			//
			// TODO: Add constructor logic here
			//
		}
	}
}
