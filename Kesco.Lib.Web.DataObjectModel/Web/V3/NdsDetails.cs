using System.Collections;
using System.Collections.Specialized;
using System.Web.UI;
using Kesco.Lib.Web.DataObjectModel.Business.V2;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.SZ;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	/// <summary>
	/// 
	/// </summary>
	public class NdsDetails : Control
	{
		private NameValueCollection allNds;
		private StringCollection usedNds;
		private ArrayList positions;

		public ArrayList DataSource
		{
			get { return positions; }
			set { positions = value; }
		}


		public override void DataBind()
		{
			base.DataBind();

			if( positions == null ) return;

			allNds = new NameValueCollection();
			StavkaNds.FillItems( allNds );
			usedNds = new StringCollection();

			foreach( SZ_.Position pos in positions )
				usedNds.Add( pos._Nds );
		}


		protected override void Render( HtmlTextWriter w )
		{
			w.Write( "Детали НДС" );
			if( positions == null ) w.Write( "not binded" );
			else RenderChildren( w );
		}


		protected override void RenderChildren( HtmlTextWriter w )
		{
			w.AddAttribute( "border", "1" );
			w.RenderBeginTag( "table" );

			w.RenderBeginTag( "tr" );
			w.RenderBeginTag( "td" );
			w.Write( "Сумма" );
			w.RenderEndTag();

			w.RenderBeginTag( "td" );
			w.Write( "НДС" );
			w.RenderEndTag();

			w.RenderBeginTag( "td" );
			w.Write( "Сумма НДС" );
			w.RenderEndTag();

			w.RenderBeginTag( "td" );
			w.Write( "Всего" );
			w.RenderEndTag();

			w.RenderEndTag();

			foreach( SZ_.Position pos in positions )
				usedNds.Add( pos._Nds );

			foreach( SZ_.Position pos in positions )
			{
				w.RenderBeginTag( "tr" );
				w.RenderBeginTag( "td" );
				w.Write( "Сумма" );
				w.RenderEndTag();

				w.RenderBeginTag( "td" );
				RenderPpr( w, pos );
				w.RenderEndTag();

				w.RenderBeginTag( "td" );
				RenderPpr( w, null );
				w.RenderEndTag();

				w.RenderBeginTag( "td" );
				w.Write( "Всего" );
				w.RenderEndTag();

				w.RenderEndTag();
			}

			//можно добавить
			if( usedNds.Count < allNds.Count )
			{
				w.RenderBeginTag( "tr" );
				w.RenderBeginTag( "td" );
				w.Write( "Сумма" );
				w.RenderEndTag();

				w.RenderBeginTag( "td" );
				RenderPpr( w, null );
				w.RenderEndTag();

				w.RenderBeginTag( "td" );

				w.RenderEndTag();

				w.RenderBeginTag( "td" );
				w.Write( "Всего" );
				w.RenderEndTag();

				w.RenderEndTag();

			}

			w.RenderEndTag();
		}


		private void RenderPpr( HtmlTextWriter w, SZ_.Position pos )
		{
			bool current;

			w.AddAttribute( "onchange", "doSrvCmd('NDS','" + ( pos != null ? pos._ID : "" ) + "',this.value);" );
			w.RenderBeginTag( "SELECT" );
			w.AddAttribute( "name", "" );
			w.RenderBeginTag( "OPTION" );
			w.Write( "" );
			w.RenderEndTag();

			foreach( string key in allNds.AllKeys )
			{
				current = pos != null && key.Equals( pos._Nds );
				if( !usedNds.Contains( key ) || current )
				{
					w.AddAttribute( "name", key );
					if( current ) w.AddAttribute( "SELECTED", null );
					w.RenderBeginTag( "OPTION" );
					w.Write( allNds[ key ] );
					w.RenderEndTag();
				}
			}

			w.RenderEndTag();
		}
	}
}