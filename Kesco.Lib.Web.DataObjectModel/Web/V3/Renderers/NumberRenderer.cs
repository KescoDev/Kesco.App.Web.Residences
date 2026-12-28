using System;
using System.IO;
using V2=Kesco.Lib.Web.DataObjectModel.Business.V2;
using System.Globalization;

namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	
	public class NumberRenderer:Renderer
	{
		int minScale;
		int maxScale;
		string groupSeparator;
		bool alignRight;
		
		decimal d=0;			//value
		bool undefined=true;	//undefined
		
		NumberFormatInfo format;

		public System.Globalization.NumberFormatInfo Format {get{return format;}}



		public string _Value
		{
			get
			{
				if(undefined) return "";
				return Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(d, 0);
			}
			set
			{
				if(value.Length>0)
				{
					d= Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(value);
					undefined = false;
				}
				else
				{
					d=0;
					undefined=true;
				}
			}
		}
		public decimal Value
		{
			set
			{
				d=value;
				undefined=false;
			}
			get
			{
				return d;
			}
		}
		public bool IsUndefined
		{
			set
			{
				undefined=value;
				if(undefined) d=0;
			}
			get{return undefined;}
		}

		public override void Render(TextWriter w, string _value)
		{
			this._Value=_value;
			Render(w);
		}
		public override void Render(TextWriter w)
		{
			if(undefined) return;

			if(alignRight)w.Write("<div align=\"right\">");
			if(format!=null)
			{
				int scale = format.NumberDecimalDigits;
				int n=0;
				for(decimal r=d;r-decimal.Truncate(r)!=0;r*=10) n++;
				NumberFormatInfo nfi = (NumberFormatInfo)format.Clone();
				nfi.NumberDecimalDigits=Math.Max(scale,n);
				w.Write(d.ToString("N",nfi));
			}
			else w.Write(V3.Number.FormatNumber(_Value,minScale,maxScale,groupSeparator));
			if(alignRight)w.Write("</div>");
		}



		public NumberRenderer( int minScale, int maxScale, string groupSeparator):this(minScale,maxScale,groupSeparator,false){}
		public NumberRenderer(int minScale, int maxScale, string groupSeparator, bool alignRight)
		{
			this.minScale=minScale;
			this.maxScale=maxScale;
			this.groupSeparator=groupSeparator;
			this.alignRight=alignRight;
			format=null;

		}

		public NumberRenderer()
		{
			format=(NumberFormatInfo)NumberFormatInfo.CurrentInfo.Clone();
		}

		public NumberRenderer(NumberFormatInfo format)
		{
			this.format = format;
		}
	}
}
