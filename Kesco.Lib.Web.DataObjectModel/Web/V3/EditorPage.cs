using System;
using System.IO;
using System.Runtime.Remoting;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.UI;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.AKTS;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	public class EditorPage : EntityPage
	{
		protected Control fkEditor = null;

		private Business.V2.Docs.Doc d;


		private string TypeDoc
		{
			get
			{
				if( Request.QueryString[ "type" ] == null )
					throw new Exception( "Не указан тип документа." );
				if( !Regex.IsMatch( Request.QueryString[ "type" ], "^\\d+$", RegexOptions.IgnoreCase ) )
					throw new Exception( "Не корректно указан тип документа." );
				return Request.QueryString[ "type" ];
			}
		}

		#region Переопределенные методы

		protected override void V3_Init()
		{
			base.V3_Init();

			if( !postRequest )
			{
				ChannelRead();
				ChannelClose();

				fkEditor.GetType().GetProperty( "Height" ).SetValue( fkEditor, System.Web.UI.WebControls.Unit.Pixel( 500 ), null );
				//fkEditor.Height=System.Web.UI.WebControls.Unit.Pixel(500);
			}

			d = new Business.V2.Docs.Doc( entityID.ToString() );

			if( !postRequest )
			{
				if( d._TextDoc.Length > 0 )
				{
					fkEditor.GetType().GetProperty( "Value" ).SetValue( fkEditor, "hello", null );
					//fkEditor.Value=d._TextDoc;
				}
				else
				{
					switch( TypeDoc )
					{
						case Kesco.Lib.Web.DocTypes.DocType._ActUSL:
							AktUsl akt = new AktUsl( entityID.ToString() );
							fkEditor.GetType().GetProperty( "Value" ).SetValue( fkEditor, "hello", null );

							//fkEditor.Value=akt.GetText_AktUsl(); 
							break;
					}
				}
			}
		}


		protected override void V3_ProcessClientCommand( string name )
		{
			switch( name )
			{
				case "Accept":
					Accept( ElCmd.GetAttribute( "arg0" ) );
					break;
				case "Refresh":
					Refresh();
					break;
				case "UnLoad":
					UnLoad( ElCmd.GetAttribute( "arg0" ) );
					break;
				default:
					base.V3_ProcessClientCommand( name );
					break;
			}
		}

		#endregion

		#region Обработка серверных команд

		private void Accept( string _textDoc )
		{
			switch( TypeDoc )
			{
				case Kesco.Lib.Web.DocTypes.DocType._ActUSL:
					AktUsl akt = new AktUsl( entityID.ToString() );
					akt._HTMLText = GetUnicodeText( _textDoc );
					break;
			}

			ChannelWrite();
			Close();
		}


		private void Close()
		{
			JS.Write( "window.returnValue='1';window.close();" );
		}


		private void Refresh()
		{
			string _text = "";
			switch( TypeDoc )
			{
				case Kesco.Lib.Web.DocTypes.DocType._ActUSL:
					AktUsl akt = new AktUsl( entityID.ToString() );
					_text = akt.GetText_AktUsl();
					break;
			}
			JS.Write( "KescoRefresh({0});", AddJSArg( _text ) );
		}


		private void UnLoad( string _textDoc )
		{
			_textDoc = GetUnicodeText( _textDoc );
			switch( TypeDoc )
			{
				case Kesco.Lib.Web.DocTypes.DocType._ActUSL:
					AktUsl akt = new AktUsl( entityID.ToString() );
					if( !akt._HTMLText.Equals( _textDoc ) )
						JS.Write( @"if(confirm('Текст документа был изменен! Записать?')) KescoAccept();" );
					break;
			}
		}


		private string GetUnicodeText( string _textDoc )
		{
			StringWriter w = new StringWriter();
			byte[] bytes = Encoding.Unicode.GetBytes( _textDoc );
			byte[] wbytes = UnicodeEncoding.Convert( Encoding.Unicode, Encoding.GetEncoding( "windows-1251" ), bytes );
			Encoding enc = Encoding.GetEncoding( "windows-1251" );

			for( int i = 0; i < wbytes.Length; i++ )
			{
				if( wbytes[ i ] == 63 && bytes[ i * 2 + 1 ] > 0 ) w.Write( "&#{0};", bytes[ i * 2 ] + bytes[ i * 2 + 1 ] * 256 );
				else w.Write( enc.GetChars( wbytes, i, 1 ) );
			}

			return w.ToString().Replace( "<P>&nbsp;</P>", "" );
		}

		#endregion

		#region Методы рендеринга

		protected override void Render( HtmlTextWriter w )
		{
			Render2( w );
		}


		public override void RenderTitle( TextWriter w )
		{
			w.Write( "Редактор текста" );
		}


		protected override void RenderJS( TextWriter w )
		{
			base.RenderJS( w );

			w.Write( @"
function GetText()
{
	return document.all('fkEditor___Frame').contentWindow.document.all('xEditingArea').all(0).contentWindow.document.body.innerHTML;
}

function KescoAccept()
{
	var _textDoc=GetText();
	doSrvCmd('Accept',_textDoc);
}

function KescoRefresh(_textDoc)
{
	document.all('fkEditor___Frame').contentWindow.document.all('xEditingArea').all(0).contentWindow.document.body.innerHTML=_textDoc;
}

window.attachEvent('onunload',function(){doSrvCmd('UnLoad',GetText());});" );
		}


		public override void RenderBody( TextWriter w )
		{
			try
			{
				ObjectHandle hndl = Activator.CreateInstance( "FredCK.FCKeditorV2", "FredCK.FCKeditorV2.FCKeditor" );

				fkEditor = (Control) hndl.Unwrap();
				fkEditor.ID = "fkEditor";
				this.Controls.Add( fkEditor );
				RenderBodyWithEditor( w );
			}
			catch
			{
				w.Write( "не удалось создать компонент FredCK.FCKeditorV2.FCKeditor" );
			}

			//<FCKeditorV2:FCKeditor id="fkEditor" BasePath="~/FCKeditor/" runat="server"></FCKeditorV2:FCKeditor>
		}


		public void RenderBodyWithEditor( TextWriter w )
		{
			fkEditor.RenderControl( (HtmlTextWriter) w );

			w.Write( "<input type=\"button\" id=\"btAccept\" style=\"BACKGROUND: url(/Styles/ok.gif) buttonface no-repeat left center; HEIGHT: 25px\" value=\"Подтверждаю\" onclick=\"if(document.activeElement==this) KescoAccept();\">" );
			w.Write( "<input type=\"button\" id=\"btRefresh\" style=\"BACKGROUND: url(/Styles/Refresh.gif) buttonface no-repeat left center; HEIGHT: 25px\" value=\" Сформировать заново\" onclick=\"if(document.activeElement==this) doSrvCmd('Refresh');\">" );
			w.Write( "<input type=\"button\" id=\"btCancel\" style=\"BACKGROUND: url(/Styles/cancel.gif) buttonface no-repeat left center; HEIGHT: 25px\" value=\"  Закрыть\" onclick=\"if(document.activeElement==this) window.close();\">" );
			w.Write("<input type=\"button\" id=\"btHelp\" style=\"BACKGROUND: url(/Styles/information.gif) buttonface no-repeat left center; HEIGHT: 25px\" value=\"  Справка\" onclick=\"if(document.activeElement==this) Kesco.windowOpen('hlp/FCKEditorRUS.htm','_blank');\">");
		}

		#endregion
	}
}