using System.IO;
using System.Text.RegularExpressions;
using System.Web;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.AKTS;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Instructions;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.SCH;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.ZVK;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs
{
	public class DocumentHtmlContentHandler : IHttpHandler
	{
		public void ProcessRequest( HttpContext context )
		{
			string _id = context.Request.QueryString[ "id" ];
			string _rpt = context.Request.QueryString[ "rpt" ];
			string _orient = context.Request.QueryString[ "orientation" ];

			if( _orient == null || _orient.Length == 0 )
			{
				TextWriter w = context.Response.Output;

				w.Write( @"<html>
	<head>
		<title>Просмотр текста документа...</title>
		<style>
			.spnRq {text-indent:0px; border:0; }
			.spn { text-indent:25px }
		</style>
		<script language=javascript>
		<!--
			window.attachEvent('onload',function(){window.focus();});
			window.name = ""report"";
		//-->
		</script>
	</head>" );

				w.Write( "<body oncontextmenu='return false;'>" );

				if( ( _id == null ) || ( !Regex.IsMatch( _id, "^\\d+$", RegexOptions.IgnoreCase ) ) || int.Parse( _id ) <= 0 )
					w.Write( "<font color='red'>Ошибка</font>!<br>Не указан код документа." );
				else
				{
					Doc d = new Doc( _id );
					if( d.Unavailable ) w.Write( "<font color='red'>Ошибка</font>!<br>Нет доступа к документу с кодом #{0}", _id );
					else if( d.DataUnavailable ) w.Write( "<font color='red'>Ошибка</font>!<br>У документа с кодом #{0} нет электоронной формы.", _id );
					else if( d._TextDoc.Length == 0 )
					{
						switch( d._Type )
						{
							case Kesco.Lib.Web.DocTypes.DocType._ActUSL:
								AktUsl akt = new AktUsl( _id );
								w.Write( akt.GetText_AktUsl() );
								break;
							case Kesco.Lib.Web.DocTypes.DocType._Holiday:
								Holiday hol = new Holiday( _id );
								w.Write( _rpt.Equals( "2" ) ? hol.GetText_Full() : hol.GetText() );
								break;
							case Kesco.Lib.Web.DocTypes.DocType._Answer:
								Answer ans = new Answer( _id );
								StringWriter wr = new StringWriter();
								ans.RenderHTML( wr, null );
								w.Write( w.ToString());
								break;
							case Kesco.Lib.Web.DocTypes.DocType._Claim:
								Claim clm = new Claim( _id );
								w.Write( clm.GetText() );
								break;
							case Kesco.Lib.Web.DocTypes.DocType._ZVKZdPlan:
								ZVKZdPlan zvkp = new ZVKZdPlan( _id );
								w.Write( zvkp.GetText() );
								break;
							case Kesco.Lib.Web.DocTypes.DocType._InstrRW:
								InstrRW instr = new InstrRW( _id );
								w.Write( instr.GetText() );
								break;
							case Kesco.Lib.Web.DocTypes.DocType._ZVKShipment:
									ZVKShipment zvk = new ZVKShipment( _id );
									w.Write( zvk.GetText_ZvkShipment( zvk._VidTr ) );
								break;
							case Kesco.Lib.Web.DocTypes.DocType._Response:
								Response rsp = new Response( _id );
								if( !rsp.Unavailable && !rsp.DataUnavailable )
									w.Write( rsp.GetText_Response( rsp._TypeResponse ) );
								break;
						}
					}
					else
						w.Write( d._TextDoc.Replace(@"class=""field""","")  );
				}

				w.Write( "</body>" );
				w.Write( "</html>" );
			}
			else
			{
				Doc d = new Doc( _id );
				switch( d._Type )
				{
					case Kesco.Lib.Web.DocTypes.DocType._ZVKShipment:
						ZVKShipment zvk = new ZVKShipment( _id );
						if( zvk._VidTr == "1" )
							context.Response.Output.Write( "landscape" );
						else
							context.Response.Output.Write( "portrait" );
						break;
					case Kesco.Lib.Web.DocTypes.DocType._ZVKZdPlan:
						ZVKZdPlan zvkZD = new ZVKZdPlan( _id );
						context.Response.Output.Write( zvkZD.GetOrientation() );
						break;
					default:
						context.Response.Output.Write( "portrait" );
						break;
				}
			}
			context.Response.CacheControl = "no-cache";
		}


		public bool IsReusable
		{
			get { return false; }
		}
	}
}