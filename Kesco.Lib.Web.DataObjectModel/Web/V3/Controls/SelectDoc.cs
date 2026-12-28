using System.Collections.Specialized;
using System.IO;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	/// <summary>
	///  онтрол выбора документа без проставлени€ единственного подход€щего в контрол
	/// </summary>
	public class DocNoSingleMatch : Doc
	{
		protected override bool SetSingleMatch()
		{
			return false;
		}
	}


	public class Doc : Select
	{
		private bool advIcons = false;

		public bool AdvIcons
		{
			get { return advIcons; }
			set { advIcons = value; }
		}


		public new Dso4Select.Doc DataSource
		{
			get { return (Dso4Select.Doc) dataSource; }
		}


		protected override void AdvSearch( string url )
		{
			OnBeforeSearch();

			string msg = "search=" + searchText;
			DataSource.SaveToUrl( ref msg );

			//затираем то, что ввел пользователь потому,что при возвращении из DocView получаетс€ очень моного onbeforedeactivate
			RefreshRequired = true;
			searchText = "";

			Page.JS.Write( "srv4js('SEARCH',{0},", Page.AddJSArg( msg ) );
			Page.JS.Write( @"
function(rez,obj)
{
	if(!rez.error)
		switch(rez.value)
		{
			case '-1': alert('ќшибка взаимодействи€ с архивом документов!'); break;
			case '0': break;
			default:  
				doSrvCmd('V3EV_Control','" + ID + @"','AdvSearchComplete',rez.value);
				break;
		}
	else
		alert('ќшибка взаимодействи€ с архивом документов:\n'+rez.errorMsg);
}" );
			Page.JS.Write( ",null);" );
		}


		private void CreateNewEntity( string url )
		{
			base.AdvSearch( url );
		}


		public override void V3_ProcessClientCommand( string name )
		{
			switch( name )
			{
				case "CreateNewEntity":
					CreateNewEntity( Page.ElCmd.GetAttribute( "arg2" ) );
					break;
				default:
					base.V3_ProcessClientCommand( name );
					break;
			}
		}


		protected override void RenderShowDetailsScript( TextWriter w )
		{
			w.Write( "docView_show({0});", value );
		}


		protected override void RenderCreateEntityButton( TextWriter w, ref int h )
		{
			if( !(
				DataSource.Type.Enabled &&
					DataSource.Type.Fixed &&
					DataSource.Type.Count == 1
				) ) return;

			Kesco.Lib.Web.DocTypes.DocType dt = new Kesco.Lib.Web.DocTypes.DocType( DataSource.Type.GetItemValue( 0 ).ToString() );

			if( dt.Unavailable || dt._Url.Length == 0 ) return;

			string url = dt._Url + ( dt._Url.IndexOf( "?" ) == -1 ? "?" : "&" ) + "search=" + SearchText;

			h += 20;
			w.Write( "<tr popup_cmd=\"document.popup.hide();doSrvCmd('V3EV_Control','{0}','CreateNewEntity','{1}');\">", ID, url );
			w.Write( "<td><img src=\"/styles/doc.gif\" title=\"создать документ '" + dt._Name.ToLower() + "'\"></td>" );
			w.Write( "<td width=\"100%\" nowrap> создать документ '" + dt._Name.ToLower() + "'</td>" );
			w.Write( "</tr>" );
		}


		public override void RenderContent(TextWriter w)
		{
			if (AdvIcons && Value.Length > 0)
			{
				if (AdvIconsCollection ==null) AdvIconsCollection = new NameValueCollection();
				Business.V2.Docs.Doc.FillAdvIcons(Value, AdvIconsCollection);
			}
			base.RenderContent(w);
		}


		public Doc()
		{
			dataSource = new Dso4Select.Doc();
		}
	}
}