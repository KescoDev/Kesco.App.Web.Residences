using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using System.Xml;
using System.IO;
using Kesco.Lib.Log;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;
using V3 = Kesco.Lib.Web.DataObjectModel.Web.V3;
using System.Text.RegularExpressions;


namespace Kesco.Lib.Web.DataObjectModel.Web.Handlers
{
	public class ExportScaDictPage : V3.Page
	{
		protected V3.List filter;

		private XmlDocument xmlDoc = new XmlDocument();


		public static string GetReference( int id, int dirou )
		{
			return GetReference( id, dirou, 0 );
		}


		public static string GetReference( int id, int dirou, int dirSca )
		{
			return string.Format( "?_rc=exportScadict&id={0}&dirou={1}&dirSca={2}", id, dirou, dirSca );
		}


		private int dirOU;
		private int dirSca;

		private int id
		{
			get
			{
				if( Request.QueryString[ "id" ] == null ) return 0;
				if( !Regex.IsMatch( Request.QueryString[ "id" ], "^\\d+$", RegexOptions.IgnoreCase ) ) return 0;
				return int.Parse( Request.QueryString[ "id" ] );
			}
		}

		private int DirOU
		{
			get
			{
				if( Request.QueryString[ "DirOU" ] == null ) return 0;
				if( !Regex.IsMatch( Request.QueryString[ "DirOU" ], "^\\d+$", RegexOptions.IgnoreCase ) ) return 0;
				return int.Parse( Request.QueryString[ "DirOU" ] );
			}
		}

		private int DirSca
		{
			get
			{
				if( Request.QueryString[ "DirSca" ] == null ) return 0;
				if( !Regex.IsMatch( Request.QueryString[ "DirSca" ], "^\\d+$", RegexOptions.IgnoreCase ) ) return 0;
				return int.Parse( Request.QueryString[ "DirSca" ] );
			}
		}

		private int PersonId
		{
			get
			{
				if( Request.QueryString[ "PersonId" ] == null ) return 0;
				if( !Regex.IsMatch( Request.QueryString[ "PersonId" ], "^\\d+$", RegexOptions.IgnoreCase ) ) return 0;
				return int.Parse( Request.QueryString[ "PersonId" ] );
			}
		}


		public override void RenderTitle( TextWriter w )
		{
			w.Write( "Экспорт справочников в Scala..." );
		}


		protected override void Render( System.Web.UI.HtmlTextWriter w )
		{
			base.Render2( w );
			w.Write( "<LINK href=\"/STYLES/styles.css\" type=text/css rel=stylesheet >" );
		}


		public override void RenderBody( TextWriter w )
		{
			dirSca = DirSca;
			dirOU = DirOU;

			bool ret = true;

			RenderMenu( w );

			ret = RenderHeader( w );
			if( !ret ) return;

			ret = RenderFilter( w );
			if( !ret ) return;

			w.Write( "<div id=\"divData\">" );
			RenderTable( w );
			w.Write( "</div>" );
		}


		protected override void V3_Init()
		{
			Kesco.Lib.Web.DataObjectModel.Env._scala = new V2._SCALA.scalaModule();
			base.V3_Init();

			filter = new V3.List();

			filter.Width = new Unit( "200px" );
			filter.ID = "filter";
			filter.Page = this;

			filter.V3EV_Changed += new V3.ChangedEventHandler( filter_V3EV_Changed );
			v3Controls.Add( filter.ID, filter );
			if( !postRequest )
			{
				JS.Write( "window.focus();" );
				XmlElement root = xmlDoc.CreateElement( "root" );
				xmlDoc.AppendChild( root );
			}
		}


		protected override void V3_LoadState()
		{
			base.V3_LoadState();
			xmlDoc.LoadXml( El.GetAttribute( "nabor" ) );
		}


		protected override void V3_SaveState()
		{
			base.V3_SaveState();
			El.SetAttribute( "nabor", xmlDoc.OuterXml );
		}


		protected override void V3_ProcessClientCommand( string name )
		{
			switch( name )
			{
				case "SaveSca":
					SaveSca();
					break;
				case "PreSaveSca":
					PreSaveSca();
					break;
				case "Nabor":
					SaveNabor( ElCmd.GetAttribute( "arg0" ),
							   ElCmd.GetAttribute( "arg1" ),
							   ElCmd.GetAttribute( "arg2" ),
							   ElCmd.GetAttribute( "arg3" ),
							   ElCmd.GetAttribute( "arg4" ),
							   ElCmd.GetAttribute( "arg5" ),
							   ElCmd.GetAttribute( "arg6" ) );
					break;
				default:
					base.V3_ProcessClientCommand( name );
					break;
			}
		}


		private void SaveSca()
		{
			XmlElement root = (XmlElement) xmlDoc.SelectSingleNode( "root" );
			XmlElement elm;

			string _buhId = "";
			string _type = "";

			foreach( XmlNode node in root.ChildNodes )
			{
				elm = (XmlElement) node;
				_buhId = elm.GetAttribute( "idBuh" );
				_type = elm.GetAttribute( "typeSca" );

				if( _buhId.Length == 0 || _type.Length == 0 ) continue;

				switch( (V2.Buh.СправочникиSca) int.Parse( elm.GetAttribute( "idDirSca" ) ) )
				{
					case V2.Buh.СправочникиSca.Склады:
						Kesco.Lib.Web.DataObjectModel.Env._scala.syncWareHouse( id.ToString(), _buhId );
						break;
					case V2.Buh.СправочникиSca.Поставщики:
						Kesco.Lib.Web.DataObjectModel.Env._scala.syncPersonPL( id.ToString(), _buhId );
						break;
					case V2.Buh.СправочникиSca.Покупатели:
						Kesco.Lib.Web.DataObjectModel.Env._scala.syncPersonSL( id.ToString(), _buhId );
						break;
					case V2.Buh.СправочникиSca.Ресурсы:
						Kesco.Lib.Web.DataObjectModel.Env._scala.syncResource( id.ToString(), _buhId );
						break;
					case V2.Buh.СправочникиSca.Валюты:
						Kesco.Lib.Web.DataObjectModel.Env._scala.syncCurrency( id.ToString() );
						break;
						//case V2.Buh.СправочникиSca.СтавкиНДС:		Kesco.Lib.Web.DataObjectModel.Env._1s.Sync_Справочник_Контрагенты(int.Parse(_buhId),id,_type.Equals("1"));break;//контрагенты
					case V2.Buh.СправочникиSca.Банки:
						Kesco.Lib.Web.DataObjectModel.Env._scala.syncBank( id.ToString(), _buhId );
						break;
						//case V2.Buh.СправочникиSca.СтатьиЗатрат:	Kesco.Lib.Web.DataObjectModel.Env._1s.Sync_Справочник_Валюты(int.Parse(_buhId),id);break;//физические лица
						//case V2.Buh.СправочникиSca.СтраныМира:	Kesco.Lib.Web.DataObjectModel.Env._1s.Sync_Справочник_ДоговорыВзаиморасчетов(int.Parse(_buhId),PersonId, id );break;//договора общепит
				}
			}

			dirOU = DirOU;
			try
			{
				dirSca = int.Parse( filter.Value );
			}
			catch( Exception )
			{
				dirSca = 0;
				filter.Value = "0";

			}
			if( postRequest && filter.Items.Count == 0 ) FillFilter();
			Refresh( "divData", new V3.RenderDelegate( RenderTable ) );

		}


		private void PreSaveSca()
		{
			XmlElement root = (XmlElement) xmlDoc.SelectSingleNode( "root" );

			if( !root.HasChildNodes )
			{
				V3CS_Alert( "Нет данных для сохранения" );
				return;
			}

			System.Text.StringBuilder sb = new System.Text.StringBuilder();
			System.Text.StringBuilder sbNew = new System.Text.StringBuilder();
			System.Text.StringBuilder sbUpd = new System.Text.StringBuilder();

			XmlElement elm;
			foreach( XmlNode node in root.ChildNodes )
			{
				elm = (XmlElement) node;
				if( elm.GetAttribute( "cmdName" ).Equals( "0" ) ) sbNew.Append( "\t\t\n" + elm.GetAttribute( "buhName" ) + " в справочник '" + elm.GetAttribute( "dirScaName" ) + "'" );
				else if( elm.GetAttribute( "cmdName" ).Equals( "1" ) ) sbUpd.Append( "\t\t\n" + elm.GetAttribute( "buhName" ) + " в справочнике '" + elm.GetAttribute( "dirScaName" ) + "'" );
			}

			if( sbNew.Length + sbUpd.Length == 0 )
			{
				V3CS_Alert( "Нет данных для сохранения" );
				return;
			}
			System.IO.StringWriter w = new System.IO.StringWriter();
			GetName( w );

			sb.Append( w.ToString() );

			if( sbNew.Length > 0 )
			{
				sb.Append( "\n\n - будет добавлен(о) в справочники для использования в бухгалтерском учёте организаций:" );
				sb.Append( sbNew.ToString() );
			}
			if( sbUpd.Length > 0 )
			{
				sb.Append( "\n\n - будут обновлены данные в справочниках в бухгалтерском учёте организаций:" );
				sb.Append( sbUpd.ToString() );
			}

			sb.Append( "\n\nВнимание:\nДанная операция не сможет быть отменена в дальнейшем.\n\nПодтвердите правильность выполняемых действий!" );

			//V3CS_Alert(xmlDoc.OuterXml);
			JS.Write( "if (confirm({0})) doSrvCmdAsync(\"SaveSca\");", AddJSArg( sb.ToString() ) );
		}


		private void SaveNabor( string _idBuh, string _buhName, string _idDirSca, string _dirScaName, string _typeSca, string _cmdName, string _checked )
		{
			string pat = string.Format( "root/row[@idBuh='{0}' and @idDirSca='{1}' and @typeSca='{2}']", _idBuh, _idDirSca, _typeSca );

			XmlElement dEl = (XmlElement) xmlDoc.SelectSingleNode( pat );
			if( dEl != null )
			{
				dEl.RemoveAll();
				return;
			}

			XmlElement root = (XmlElement) xmlDoc.SelectSingleNode( "root" );

			XmlElement el;

			el = xmlDoc.CreateElement( "row" );
			el.SetAttribute( "idBuh", _idBuh );
			el.SetAttribute( "buhName", _buhName );

			el.SetAttribute( "idDirSca", _idDirSca );
			el.SetAttribute( "dirScaName", _dirScaName );
			el.SetAttribute( "typeSca", _typeSca );
			el.SetAttribute( "cmdName", _cmdName );

			root.AppendChild( el );
		}


		private void ClearNabor()
		{
			XmlElement root = (XmlElement) xmlDoc.SelectSingleNode( "root" );
			root.RemoveAll();
		}


		private void RenderMenu( TextWriter w )
		{
			w.Write( "<table cellSpacing=\"0\" cellPadding=\"0\" width=\"100%\" runat=server id=\"tblMenu\">" );
			w.Write( "<tbody>" );
			w.Write( "<tr class=menu>" );
			w.Write( "<td width=\"200\" height=\"26\" id=\"bSave\">" );
			w.Write( "<A class=\"unSelectedButton\"  onmouseover=\"this.style.cursor ='hand';this.className ='selectedButton'\"" );
			w.Write( "onmouseout=\"this.className ='unSelectedButton'\" onclick=\"doSrvCmd('PreSaveSca');\">&nbsp;<IMG src=\"/styles/ok.gif\" align=\"absMiddle\">&nbsp;Добавить и обновить данные</A>" );
			w.Write( "</td>" );
			w.Write( "<td width=\"80\" height=\"26\" id=\"bCancel\">" );
			w.Write( "<A class=\"unSelectedButton\"  onmouseover=\"this.style.cursor ='hand';this.className ='selectedButton'\"" );
			w.Write( "onmouseout=\"this.className ='unSelectedButton'\" onclick=\"window.opener=this; window.close();\">&nbsp;<IMG src=\"/styles/cancel.gif\" align=\"absMiddle\">&nbsp;Закрыть</A>" );
			w.Write( "</td>" );
			w.Write( "<td>&nbsp;</td>" );
			w.Write( "</tr>" );
			w.Write( "</tbody>" );
			w.Write( "</table>" );
		}


		private bool RenderHeader( TextWriter w )
		{
			if( id == 0 )
			{
				w.WriteLine( "<br><img src=\"/styles/ErrorHand.gif\" border=0><font color=red>Не указан код элемента справочника ОУ!</font>" );
				return false;
			}
			if( dirOU == 0 )
			{
				w.WriteLine( "<br><img src=\"/styles/ErrorHand.gif\" border=0><font color=red>Не указан вид справочника ОУ!</font>" );
				return false;
			}
			V2.Buh.DirOU DOU = new V2.Buh.DirOU( dirOU.ToString() );
			if( DOU.Unavailable )
			{
				w.WriteLine( "<br><img src=\"/styles/ErrorHand.gif\" border=0><font color=red>Спраовочник ОУ не определен!</font>" );
				return false;
			}

			bool ret = GetName( w );
			if( !ret ) return false;
			w.Write( "<br>" );
			w.Write( "используется в справочниках в бухгалтерском учёте следующих организаций:" );

			return true;
		}


		private bool GetName( TextWriter w )
		{
			V2.Buh.DirOU DOU = new V2.Buh.DirOU( DirOU.ToString() );
			switch( (V2.Buh.СправочникиОУ) DirOU )
			{
				case V2.Buh.СправочникиОУ.Лица:
					V2.Person p = new V2.Person( id.ToString() );
					if( p.Unavailable )
					{
						w.WriteLine( "<br><img src=\"/styles/ErrorHand.gif\" border=0><font color=red>Лицо #{0} не доступно!</font>", id );
						return false;
					}
					w.Write( ( p._Type.Equals( "1" ) ? "Юридическое" : "Физическое" ) + " лицо: <b>" + p._Name + "</b>" );
					break;
				case V2.Buh.СправочникиОУ.Склады:
					V2.Persons.Sklad2 s = new V2.Persons.Sklad2( id.ToString() );
					if( s.Unavailable )
					{
						w.WriteLine( "<br><img src=\"/styles/ErrorHand.gif\" border=0><font color=red>Склад #{0} не доступен!</font>", id );
						return false;
					}
					w.Write( s.Type._Name + ": <b>" + s.Name + "</b>" );
					break;
				case V2.Buh.СправочникиОУ.Ресурсы:
					V2.Resources.Resource r = new V2.Resources.Resource( id.ToString() );
					if( r.Unavailable )
					{
						w.WriteLine( "<br><img src=\"/styles/ErrorHand.gif\" border=0><font color=red>Ресурс #{0} не доступен!</font>", id );
						return false;
					}
					w.Write( "Ресурс: <b>" + r.Name + "</b>" );
					break;
				case V2.Buh.СправочникиОУ.Договора:
					if( PersonId == 0 )
					{
						w.WriteLine( "<br><img src=\"/styles/ErrorHand.gif\" border=0><font color=red>В строке запроса отсутствует код контрагента!</font>", id );
						return false;
					}
					V2.Docs.Doc d = new V2.Docs.Doc( id.ToString() );
					if( d.Unavailable )
					{
						w.WriteLine( "<br><img src=\"/styles/ErrorHand.gif\" border=0><font color=red>Документ #{0} не доступен!</font>", id );
						return false;
					}
					V2.Person k = new V2.Person( PersonId.ToString() );
					if( k.Unavailable )
					{
						w.WriteLine( "<br><img src=\"/styles/ErrorHand.gif\" border=0><font color=red>Контрагент #{0} не доступен!</font>", PersonId );
						return false;
					}
					w.Write( "Контрагент: <b>" + k._Name + "</b><br>" );
					w.Write( "<b>" + d.FullName + "</b>" );
					break;
				default:
					w.WriteLine( "<br><img src=\"/styles/ErrorHand.gif\" border=0><font color=red>Интерфейс переноса для справочника ОУ:\"{0}\" не реализован!</font>", DOU._Name );
					return false;
			}

			return true;
		}


		private void FillFilter()
		{
			DataTable dt = new DataTable();
			FillFilter( dt );

		}


		private void FillFilter( DataTable dt )
		{
			filter.Items.Clear();

			SqlCommand cmd = new SqlCommand( "SELECT КодТипаScala, Вид FROM ТипыScala WHERE КодСправочникаОУ=@DirOU AND (КодТипаScala=@DirSca OR @DirSca=0) ORDER BY Вид" );
			cmd.Parameters.Add( "@DirOU", DirOU );
			cmd.Parameters.Add( "@DirSca", DirSca );
			Env.Buh.Find( cmd, dt );

			if( dt.Rows.Count == 1 ) filter.Items.Add( dt.Rows[ 0 ][ "КодТипаScala" ].ToString(), dt.Rows[ 0 ][ "Вид" ].ToString() );
			else
			{
				filter.Items.Add( "0", "<показывать все>" );
				for( int i = 0; i < dt.Rows.Count; i++ )
					filter.Items.Add( dt.Rows[ i ][ "КодТипаScala" ].ToString(), dt.Rows[ i ][ "Вид" ].ToString() );
			}
			filter.Value = filter.Items.AllKeys[ 0 ];
			dirSca = ( filter.Value.Length > 0 ) ? int.Parse( filter.Value ) : 0;
		}


		private bool RenderFilter( TextWriter w )
		{
			DataTable dt = new DataTable();

			try
			{
				FillFilter( dt );

				if( dt.Rows.Count == 0 )
				{
					w.WriteLine( "<br><img src=\"/styles/ErrorHand.gif\" border=0><font color=red>{0}</font>", "Не найдено справочников Scala соответствующих справочнику ОУ #" + dirOU );
					return false;
				}
			}
			catch( Exception ex )
			{
				Kesco.Lib.Log.Logger.WriteEx( new DetailedException( "Невозможно получить список бухгалтерий для фильтрации", ex, Priority.Info ) );

				w.WriteLine( "<br><img src=\"/styles/ErrorHand.gif\" border=0><font color=red>{0}</font>", "Невозможно получить список бухгалтерий для фильтрации" );

				return false;
			}

			w.Write( "<br><br><table cellpadding=\"0\" cellspacing=\"0\">" );
			w.Write( "<tr>" );
			w.Write( "<td nowrap>Установить фильтр по справочникам Scala:</td>" );
			w.Write( "<td>" );
			filter.Render( w );
			w.Write( "</td>" );
			w.Write( "</tr>" );
			w.Write( "</table>" );
			return true;
		}


		private void RenderTable( TextWriter w )
		{
			ClearNabor();

			DataTable dt = new DataTable( "LIST" );
			DataView dv = new DataView();

			SqlCommand cmd = new SqlCommand( "sp_Sca_СписокЭкспортировано" );
			cmd.CommandType = CommandType.StoredProcedure;
			cmd.Parameters.Add( "@КодСправочникаОУ", dirOU );
			cmd.Parameters.Add( "@Код", id );
			cmd.Parameters.Add( "@КодСправочникаScala", dirSca == 0 ? System.DBNull.Value : (object) dirSca );
			Env.Buh.Find( cmd, dt );

			dv.Table = dt;
			string _sql = "";
			if( ( (V2.Buh.СправочникиОУ) DirOU ).Equals( V2.Buh.СправочникиОУ.Договора ) )
			{
				_sql += " КодЛица<>" + PersonId;
				V2.Docs.Doc d = new V2.Docs.Doc( id.ToString() );
				if( !d.Unavailable )
				{
					_sql += " AND КодЛица IN(" + d._Persons + ")";
				}
			}
			dv.RowFilter = _sql;
			dv.Sort = "Cnt DESC,Бухгалтерия";

			RenderTableContent( w, dv );
		}


		private void RenderTableContent( TextWriter w, DataView dv )
		{
			if( dv.Count == 0 )
			{
				w.WriteLine( "<br><img src=\"/styles/ErrorHand.gif\" border=0><font color=red>Отсутствуют бухгалтерии, подходящие для экспорта!</font>", id );
				return;
			}
			w.Write( "<br><table cellpadding=\"0\" cellspacing=\"0\" border=0 style=\"BACKGROUND-COLOR:white;\">" );

			w.Write( "<tr class=\"gridHeader gridFirstRow gridRow\">" );
			w.Write( "<td class=\"gridFirstCell gridCell\">Бухгалтерия</td>" );
			if( dirSca == 0 ) w.Write( "<td class=\"gridCell\">Справочник Scala</td>" );
			w.Write( "<td class=\"gridCell\">Добавить</td>" );
			w.Write( "<td class=\"gridCell\">Обновить</td>" );
			w.Write( "</tr>" );

			for( int i = 0; i < dv.Count; i++ )
			{
				w.Write( "<tr class=\"gridRow\">" );
				w.Write( "<td class=\"gridCell\">" );
				w.Write( dv[ i ][ "Бухгалтерия" ] );
				w.Write( "</td>" );
				if( dirSca == 0 )
				{
					w.Write( "<td class=\"gridCell\">" );
					w.Write( dv[ i ][ "Вид" ] );
					w.Write( "</td>" );
				}
				w.Write( "<td class=\"gridCell\" align=\"center\">" );
				w.Write( "<input onclick=\"doSrvCmd('Nabor','{0}','{1}','{2}','{3}','{4}','0', this.checked);\" type=\"checkbox\" {5} {6}>",
						dv[ i ][ "КодЛица" ],
						dv[ i ][ "Бухгалтерия" ],
						dv[ i ][ "КодТипаScala" ],
						dv[ i ][ "Вид" ],
						1,
						dv[ i ][ "Cnt" ].Equals( 1 ) ? "checked" : "",
						dv[ i ][ "Cnt" ].Equals( 1 ) ? "disabled" : "" );
				w.Write( "</td>" );
				w.Write( "<td class=\"gridCell\" align=\"center\">" );
				w.Write( "<input onclick=\"doSrvCmd('Nabor','{0}','{1}','{2}','{3}','{4}','1', this.checked);\" type=\"checkbox\" {5}>",
						dv[ i ][ "КодЛица" ],
						dv[ i ][ "Бухгалтерия" ],
						dv[ i ][ "КодТипаScala" ],
						dv[ i ][ "Вид" ],
						1,
						dv[ i ][ "Cnt" ].Equals( 1 ) ? "" : "disabled" );
				w.Write( "</td>" );
				w.Write( "</tr>" );
			}

			w.Write( "</table>" );
		}


		private void filter_V3EV_Changed( V3.KescoControl sender, V3.ChangedEventArgs e )
		{
			dirOU = DirOU;
			dirSca = int.Parse( e.NewValue );
			Refresh( "divData", new V3.RenderDelegate( RenderTable ) );
		}
	}
}