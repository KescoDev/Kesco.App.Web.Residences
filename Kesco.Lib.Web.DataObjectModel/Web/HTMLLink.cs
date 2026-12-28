using System;

namespace Kesco.Lib.Web.DataObjectModel.Web
{
	/// <summary>
	/// Summary description for HTMLLink.
	/// </summary>
	public abstract class HTMLLink:HTMLGenerator
	{
		protected Business.V2.Resources.Resource res;
		protected Business.Base obj;
		bool isActive = true;
		
		
		#region ACCESSORS
		public bool IsActive
		{
			get
			{
				return isActive;
			}
			set
			{
				isActive=value;
			}
		}
		public abstract string Url
		{
			get;
		}
		
		public abstract string Text
		{
			get;
		}
		public Business.Base Obj
		{
			set
			{
				obj=value;
			}
		}
		public Business.V2.Resources.Resource Res
		{
			set
			{
				res=value;
			}
		}

		#endregion

		public override void RenderHTML(System.Text.StringBuilder b)
		{
			if (obj==null) return;
			if(isActive) b.Append("<a href=\""+Url+"?id="+obj.ID+"\" target=_blank>");
			b.Append(Text);
			if(isActive) b.Append("</a>");
		}

		
		public HTMLLink()
		{
			//
			// TODO: Add constructor logic here
			//
		}
	}
}
