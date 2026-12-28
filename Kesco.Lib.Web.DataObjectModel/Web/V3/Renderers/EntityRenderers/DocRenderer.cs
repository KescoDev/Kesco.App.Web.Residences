using System.IO;
using System.Threading;
using System.Web;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	public class DocRenderer : EntityRenderer
	{
		public void RenderRedLink( TextWriter w, string _entity )
		{
			if( IsLinkRendering() ) w.Write( "<A href=\"javascript:docView_show({0});\" style=\"color:red\">", _entity );
		}


		public override void RenderLink( TextWriter w, string _entity )
		{
			if( IsLinkRendering() ) w.Write( "<A href=\"javascript:docView_show({0});\">", _entity );
		}


		public override void RenderLink( TextWriter w )
		{
			if( IsLinkRendering() ) w.Write( "<A href=\"javascript:docView_show({0});\">", Entity._ID );
		}


		public void RenderLinkRWNakl( TextWriter w, string _number )
		{
			if( !IsLinkRendering()) return;
			string _rwId=Business.V2.Docs.Doc.GetRWNaklIdByNumber(_number);
			if (_rwId.Length>0)
				w.Write( "<A href=\"javascript:docView_show({0});\">", _rwId);
			else
				w.Write( "<A title='∆ƒ накладна€ с таким номером не найдена или не доступна' onclick=\"return false;\">");

		}



		public override void RenderContent( TextWriter w, string _value )
		{
			if( _value == null || _value.Length == 0 ) return;
			Entity = new Business.V2.Docs.Doc( _value );
			RenderContent( w );
		}


		public override void RenderContent( TextWriter w )
		{
			Business.V2.Docs.Doc doc = (Business.V2.Docs.Doc) Entity;

			if( doc.Unavailable ) w.Write( "#" + doc._ID );
			else
				switch( Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName )
				{
					case "ru":
						HttpUtility.HtmlEncode( doc.FullName, w );
						break;
					default:
						HttpUtility.HtmlEncode( doc.FullNameEng, w );
						break;
				}
		}


		public DocRenderer()
		{
			url = "yes"; //чтоб не переопредел€ть IsLinkRendering
		}
	}


	public class BudgetRenderer : EntityRenderer
	{
		public override void RenderLink( TextWriter w, string _entity )
		{
			if( IsLinkRendering() ) w.Write( "<A href=\"javascript:docView_show({0});\">", _entity );
		}


		public override void RenderLink( TextWriter w )
		{
			if( IsLinkRendering() ) w.Write( "<A href=\"javascript:docView_show({0});\">", Entity._ID );
		}


		public override void RenderContent( TextWriter w, string _value )
		{
			if( _value == null || _value.Length == 0 ) return;
			Entity = new Business.V2.BudgetLines.BudgetLine( _value );
			RenderContent( w );
		}


		public override void RenderContent( TextWriter w )
		{
			Business.V2.BudgetLines.BudgetLine doc = (Business.V2.BudgetLines.BudgetLine) Entity;

			if( doc.Unavailable )
				w.Write( "#" + doc._ID );
			else
				HttpUtility.HtmlEncode( doc._Name, w );
		}


		public BudgetRenderer()
		{
			url = "yes"; //чтоб не переопредел€ть IsLinkRendering
		}

	}
}