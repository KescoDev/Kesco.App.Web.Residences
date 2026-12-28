using System.IO;
using System.Text.RegularExpressions;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs
{
	public class ProtocolHtmlHandler : System.Web.IHttpHandler
	{
		public void ProcessRequest( System.Web.HttpContext context )
		{
			string _id = context.Request.QueryString[ "id" ];

			context.Response.CacheControl = "no-cache";

			TextWriter w = context.Response.Output;

			w.Write( @"
<html>
<head>
	<title>Просмотр текста документа...</title>
	<style>
		.spnRq {text-indent:0px; border:0; }
		.spn { text-indent:25px }
	</style>
	<script language=javascript>
		<!--
		window.attachEvent('onload',function(){window.focus();});
		//-->
	</script>
</head>
<body>" );

			if( ( _id == null ) || ( !Regex.IsMatch( _id, "^\\d+$", RegexOptions.IgnoreCase ) ) || int.Parse( _id ) <= 0 )
				w.Write( "<font color='red'>Ошибка</font>!<br>Не указан код документа." );
			else
			{
				V2.Docs.Dogovora.Dogovor d = new V2.Docs.Dogovora.Dogovor( _id );
				if( d.Unavailable )
					w.Write( "<font color='red'>Ошибка</font>!<br>Нет доступа к документу с кодом #{0}", _id );
				else if( d.DataUnavailable )
					w.Write( "<font color='red'>Ошибка</font>!<br>У документа с кодом #{0} нет электоронной формы.", _id );
				else if( d._Positions.Length > 0 )
					d.RenderProtocol( w );
			}

			w.Write( "</body>" );
			w.Write( "</html>" );
			context.Response.CacheControl = "no-cache";
		}


		public bool IsReusable
		{
			get { return false; }
		}
	}
}