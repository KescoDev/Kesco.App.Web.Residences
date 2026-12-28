using System;
using System.IO;
using V2=Kesco.Lib.Web.DataObjectModel.Business.V2;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	public class DateTimeRenderer:Renderer
	{
		string format;

		public override void Render(TextWriter w, string _value)
		{
			if(_value.Length==0) return;
			DateTime dt =  Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_value);
			base.Render (w, dt.ToString(format));
		}
		public DateTimeRenderer():this("dd.MM.yyyy"){}
		public DateTimeRenderer(string format)
		{
			this.format=format;
		}
	}
}
