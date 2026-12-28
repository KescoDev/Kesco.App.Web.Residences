using System.IO;
using System.Web;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	public class Renderer
	{
		protected Page page2 = null;

		public Page Page
		{
			get
			{
				if (page2 == null) page2 = (Page) HttpContext.Current.Handler;
				return page2;
			}
		}

		public virtual void Render(TextWriter w, string _value)
		{
			w.Write(_value);
		}

		public virtual void Render(TextWriter w)
		{
		}
	}
}