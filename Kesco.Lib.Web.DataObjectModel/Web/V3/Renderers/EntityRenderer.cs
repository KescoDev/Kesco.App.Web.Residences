using System.IO;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	public class EntityRenderer : Renderer
	{
		private Kesco.Lib.Web.Entities.Entity entity;
		protected string url = "";
		private bool linkBanned = false;

		public Kesco.Lib.Web.Entities.Entity Entity
		{
			get { return entity; }
			set { entity = value; }
		}

		public string Url
		{
			get { return url; }
		}


		protected bool IsLinkRendering()
		{
			return !linkBanned && !Page.IsPrintVersion && url != null && url.Length > 0;
		}


		public void SetLinkBanned( bool linkBanned )
		{
			this.linkBanned = linkBanned;
		}


		public virtual void RenderLink( TextWriter w, string _entity )
		{
			RenderLink( w, _entity, "" );
		}


		public virtual void RenderLink( TextWriter w, string _entity, string tabIndex )
		{
			RenderLink( w, _entity, tabIndex, "" );
		}


		public virtual void RenderLink( TextWriter w, string _entity, string tabIndex, string color )
		{
			if( IsLinkRendering() )
				w.Write("<a href=\"#\" onclick=\"Kesco.windowOpen('{0}?id={1}', '_blank', null, 'link');\"{2}{3}>",
					url, _entity, tabIndex.Length > 0 ? " tabIndex=" + tabIndex : "", color.Length > 0 ? " style='color:" + color + "'" : "");
		}


		public virtual void RenderLinkEnd( TextWriter w )
		{
			if( IsLinkRendering() ) w.Write( "</a>" );
		}


		public virtual void RenderContent( TextWriter w, string _value )
		{
		}


		public virtual void RenderNtf( TextWriter w, string _value )
		{
		}


		public override void Render( TextWriter w, string _value )
		{
			if( _value != null && _value.Length > 0 )
			{
				RenderLink( w, _value );
				RenderContent( w, _value );
				RenderLinkEnd( w );
				RenderNtf( w, _value );
			}
		}


		public override void Render( TextWriter w )
		{
			if( entity == null ) return;

			RenderLink( w );
			RenderContent( w );
			RenderLinkEnd( w );
		}


		public virtual void RenderLink( TextWriter w )
		{
			if( IsLinkRendering() ) w.Write( "<A href=\"{0}?id={1}\" target=\"_blank\">", url, entity._ID );
		}


		public virtual void RenderContent( TextWriter w )
		{
		}
	}
}