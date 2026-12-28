using System;
using System.Collections.Specialized;
using System.Resources;
using System.Web.UI;
using Kesco.Lib.Web.DataObjectModel.Business.V2;
using Kesco.Lib.Web.DBManager;
using Kesco.Lib.Web.DataObjectModel.Web.V3;
using Doc = Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Doc;
using Page = Kesco.Lib.Web.DataObjectModel.Web.V3.Page;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;


namespace Kesco.Lib.Web.DataObjectModel.Web.Handlers
{
	public class LinkedDocPage : Page
	{
		protected V3.Doc LinkedDoc;
		protected static ResourceManager resx = new ResourceManager( typeof( LinkedDocPage ) );


		protected override void V3_Init()
		{
			base.V3_Init();

			string type = "";
			if( Request[ "type" ] != null ) type = Request[ "type" ];

			string basedate = "";
			if( Request[ "basedate" ] != null ) basedate = Request[ "basedate" ];

			string linkedDocs = "";
			if( Request[ "linkedDocs" ] != null ) linkedDocs = Request[ "linkedDocs" ];

			LinkedDoc = new V3.Doc();
			LinkedDoc.ID = "linkedDoc";
			LinkedDoc.Width = new System.Web.UI.WebControls.Unit( "500px" );
			if( type != "" )		// тип документа
			{
				LinkedDoc.DataSource.Type.Add( type, FOptItemFlags.Equals );
				LinkedDoc.DataSource.Type.Enabled = LinkedDoc.DataSource.Type.Fixed = true;
			}
			if( basedate != "" )	// дата вытекающего больше даты основания
			{
				DateTime date = DateTime.ParseExact( basedate, "yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture );
				LinkedDoc.DataSource.Date.Add( date, FOptItemFlags.EqualsOrMore );
				LinkedDoc.DataSource.Date.Enabled = LinkedDoc.DataSource.Date.Fixed = true;
			}
			if( linkedDocs != "" )	// исключение уже привязанных документов
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( linkedDocs );
				foreach( string id in col )
					LinkedDoc.DataSource.IDs.Add( id, FOptItemFlags.Equals );

				if( col.Count > 0 )
				{
					LinkedDoc.DataSource.IDs.Enabled = LinkedDoc.DataSource.IDs.Fixed = true;
					LinkedDoc.DataSource.IDs.Inverse = true;		// указанные Ids не подходят
				}
			}
			LinkedDoc.DataSource.Sign.Signed.Enabled = LinkedDoc.DataSource.Sign.Signed.Fixed = true;
			LinkedDoc.DataSource.Sign.Signed.Inverse = true;

			LinkedDoc.V3EV_Changed += new ChangedEventHandler( LinkedDoc_V3EV_Changed );
			Controls.Add( LinkedDoc );
			v3Controls.Add( LinkedDoc.ID, LinkedDoc );
		}


		protected override void V3_ProcessClientCommand( string name )
		{
			switch( name )
			{
				case "OK":
					string url = "";
					bool bAddActive = ElCmd.GetAttribute("arg0") == "-1";
					bool bChooseActive = ElCmd.GetAttribute("arg1") == "-1";

					if( ( bAddActive || bChooseActive ) && Request[ "type" ] != null )
					{
						Kesco.Lib.Web.DocTypes.DocType dtp = new Kesco.Lib.Web.DocTypes.DocType( Request[ "type" ] );

						// Если связываем существующий документ
						if( !bAddActive && bChooseActive && LinkedDoc.Value != "" )
							url = dtp._Url + ( dtp._Url.IndexOf( "?" ) > 0 ? "&" : "?" ) +
								"DocId=" + Request[ "Id" ] + "&Id=" + LinkedDoc.V3Value +
								"&fieldId=" + Request[ "field" ];
						// создаем новый документ
						else if( bAddActive && !bChooseActive )
							url = dtp._Url + ( dtp._Url.IndexOf( "?" ) > 0 ? "&" : "?" ) + "DocId=" + Request[ "Id" ] +
								"&fieldId=" + Request[ "field" ];
					}

					if( url != "" )
					{
						JS.Write("win=Kesco.windowOpen('{0}','_blank', null, 'linked');", url );

						V3CS_Close(true);
                        JS.Write("try{setTimeout(win.focus(),0);} catch(e){}");
					}
					break;
				default:
					base.V3_ProcessClientCommand( name );
					break;
			}
		}


		protected override void Render( System.Web.UI.HtmlTextWriter writer )
		{
			base.Render2( writer );
		}


		public override void RenderBody( System.IO.TextWriter w )
		{
			w.Write( "<input type='radio' name='action-type' onclick='enableSelect(false)' id='add' {0}><label for='add'>{0}</label><br/>", resx.GetString( "create" ) );
			w.Write( "<input type='radio' name='action-type' onclick='enableSelect(true)' id='choose' ><label for='choose'>{0}</label>", resx.GetString( "add" ) );

			HtmlTextWriter htw = new HtmlTextWriter( w );
			w.Write( "<div style=\"padding:5px;\">" );
			LinkedDoc.RenderControl( htw );
			w.Write( "</div>" );

			w.Write( "<div style=\"padding:5px;\">" );
			w.Write( "<input id='OK' type='button' style='BACKGROUND: url(/Styles/ok.gif) buttonface no-repeat left center; HEIGHT: 25px' onclick=\"if(document.activeElement==this) doSrvCmd('OK', document.all('add').checked, document.all('choose').checked);\" value='{0}' value='1'/>", resx.GetString( "btnOK" ) );
			w.Write( "<input id='btCancel' type='button' style='BACKGROUND: url(/Styles/cancel.gif) buttonface no-repeat left center; HEIGHT: 25px' onclick=\"if(document.activeElement==this) window.close();\" value='  {0}'/>", resx.GetString( "btnCancel" ) );
			w.Write( "</div>" );

			// скрипты блокирования/разблокирования контрола выбора документа
			w.Write( @"
<script language='javascript'>
<!--
	function enableSelect( enable )
	{
		if( enable )
		{
			if( document.all('linkedDocInp') != null ) document.all('linkedDocInp').disabled='';
			if( document.all('linkedDocBtn') != null ) document.all('linkedDocBtn').disabled='';
			if( document.all('linkedDocBtnDetails') != null ) document.all('linkedDocBtnDetails').disabled='';
		}
		else
		{
			doSrvCmd( 'V3EV_Control', 'linkedDoc', 'TextChanged' );
			if( document.all('linkedDocInp') != null ) document.all('linkedDocInp').disabled='disabled';
			if( document.all('linkedDocBtn') != null ) document.all('linkedDocBtn').disabled='disabled';
		}
	}

	document.title='" + resx.GetString( "title" ) + @"';
	document.all('add').checked=true;
	enableSelect(false);
-->
</script>" );
		}


		/// <summary>
		/// Проверка соответствия выбранного документа ограничениям по типу связи
		/// </summary>
		protected void LinkedDoc_V3EV_Changed( V3.KescoControl sender, V3.ChangedEventArgs e )
		{
			if( e.NewValue != "" )
			{
				// Проверка выбранного документа на подписанность
				V2.Docs.Doc akt = new Doc( e.NewValue );
				if( akt.Signed )
					sender.Ntf.Add( resx.GetString( "signedAkt" ) );

				string linkType = "";
				if( Request[ "linkType" ] != null ) linkType = Request[ "linkType" ];

				// В данном случае требуется выполнить проверку, исключающую выбранный документ в случае,
				// если он уже является вытекающим из другого документа по этому же полю
				if( linkType == "11" || linkType == "12" )
				{
					string field = "";
					if( Request[ "field" ] != null ) field = Request[ "field" ];

					string sSql = string.Format( @"
SELECT COUNT(*) FROM vwСвязиДокументов
WHERE КодПоляДокумента = {0} AND КодДокументаВытекающего = {1}", field, e.NewValue );
					string n = Env.Docs.ExecuteScalar( sSql );
					if( int.Parse( n ) > 0 )
					{
						sender.Ntf.Add( resx.GetString( "alert11" ) );
						JS.Write( "if( document.all('OK') != null ) document.all('OK').disabled='disabled';" );
						return;
					}
				}
			}

			JS.Write( "if( document.all('OK') != null ) document.all('OK').disabled='';" );
		}


		public LinkedDocPage()
		{
		}
	}
}