using System.IO;
using System.Web;
using Kesco.Lib.Web.DataObjectModel.Business.V2;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	public class WeselRenderer : EntityRenderer
	{
		public override void RenderContent( TextWriter w, string _entity )
		{
			TRWesel tr = new TRWesel( _entity );

			if( tr.Unavailable ) w.Write( "#" + _entity );
			else
			{
				if( tr._RW.Length > 0 )
				{
					w.Write( "[" );
					HttpUtility.HtmlEncode( tr._ID, w );
					w.Write( "] " );
				}

				HttpUtility.HtmlEncode( tr._Name, w );

				if( tr._RW.Length > 0 )
				{
					RailWay rw = new RailWay( tr._RW );
					if( !rw.Unavailable )
					{
						w.Write( " [" );
						HttpUtility.HtmlEncode( rw._Name, w );
						w.Write( "]" );
					}
				}
			}
		}
	}
}