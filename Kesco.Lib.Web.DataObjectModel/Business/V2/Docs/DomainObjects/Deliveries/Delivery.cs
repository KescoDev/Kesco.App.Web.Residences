using System;
using System.Collections;
using System.Collections.Specialized;
using System.Data;
using System.IO;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Filter;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Shipment;
using Page = Kesco.Lib.Web.DataObjectModel.Web.V3.Page;
using Resource = Kesco.Lib.Web.DataObjectModel.Business.V2.Resources.Resource;
using String = System.String;
using Unit = Kesco.Lib.Web.DataObjectModel.Business.V2.Resources.Unit;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Deliveries
{
	public class Delivery : Kesco.Lib.Web.Entities.Entity
	{
		private static StringDictionary defaultMapping;

		public static StringDictionary DefaultMapping
		{
			get { return defaultMapping; }
		}


		public bool IsDirty
		{
			get
			{
				bool res = false;
				foreach( DictionaryEntry s in props )
				{
					string key = s.Key as string;

					res = key[ 0 ] == '@';
					if( res ) break;
				}
				return res;
			}
		}


		public static bool ValidateNumVagon( string num )
		{
			return Regex.IsMatch( num, "^(5|6|7|9)[0-9]{7}$" );
		}


		public string _Delivery
		{
			get { return GetProp( "delivery" ); }
			set { SetProp( "delivery", value ); }
		}

		public string _NumVagon
		{
			get { return GetProp( "numVagon" ); }
			set { SetProp( "numVagon", value ); }
		}

		public string _DateDep
		{
			get { return GetProp( "dateDep" ); }
			set { SetProp( "dateDep", value ); }
		}


		public string _Resource
		{
			get { return GetProp( "resource" ); }
			set { SetProp( "resource", value ); }
		}

		public Resources.Resource Resource
		{
			get { return _Resource.Length == 0 ? null : new Resources.Resource( _Resource ); }
		}

		public string _ResourceName
		{
			get { return GetProp( "product" ); }
			set { SetProp( "product", value ); }
		}

		public string _Kolichestvo
		{
			get { return GetProp( "kolichestvo" ); }
			set { SetProp( "kolichestvo", value ); }
		}

		public string _Unit
		{
			get { return GetProp( "unit" ); }
			set { SetProp( "unit", value ); }
		}

		public Resources.Unit Unit
		{
			get { return _Unit.Length == 0 ? null : new Resources.Unit( _Unit ); }
		}

		public string _Change
		{
			get { return GetProp( "change" ); }
			set { SetProp( "change", value ); }
		}

		public string _Changed
		{
			get { return GetProp( "changed" ); }
			set { SetProp( "changed", value ); }
		}

		public string _UnitEx
		{
			get
			{
				string _ret = "";
				if( _Unit.Length > 0 )
					if( _Resource.Length > 0 )
					{
						Resources.Resource r = new Resources.Resource( _Resource );
						if( r._Unit.Equals( _Unit ) )
							_ret = Resources.Unit.SysIdOsnUnit;
						else
							foreach( Resources.Resource.RcExUnit u in r.ExUnits )
								if( u._Unit.Equals( _Unit ) )
									_ret = u._ID;
					}
				return _ret;
			}
			set
			{
				if( _Resource.Length > 0 )
				{
					Resources.Resource r = new Resources.Resource( _Resource );
					if( value.Equals( Resources.Unit.SysIdOsnUnit ) )
					{
						_Unit = r._Unit;
					}
					else
					{
						Resources.Resource.RcExUnit rex = new Resources.Resource.RcExUnit( value );
						_Unit = rex._Unit;
					}
				}
			}
		}

		public string _Note
		{
			get { return GetProp( "note" ); }
			set { SetProp( "note", value ); }
		}

		#region Участки отправки

		public string _Positions
		{
			get { return GetProp("pos", new Kesco.Lib.Web.Entities.LoadDelegate(LoadPositions)); }
			set { SetProp( "pos", value ); }
		}

		public DeliveryPosition[] Positions
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _Positions );
				DeliveryPosition[] arr = new DeliveryPosition[col.Count];

				for( int i = 0; i < col.Count; i++ )
				{
					arr[ i ] = new DeliveryPosition( col[ i ] );
				}

				return arr;
			}
		}


		private void LoadPositions()
		{
			DataTable dt = new DataTable();
			Env.Docs.Find(String.Format("SELECT * FROM vwОтправкаВагоновУчастки WHERE КодОтправкиВагона={0} ORDER BY ДатаОтправления", _ID), dt);

			DeliveryPosition ns;
			StringCollection col = new StringCollection();

			foreach( DataRow row in dt.Rows )
			{
				ns = new DeliveryPosition( row[ "КодУчасткаОтправкиВагона" ].ToString() );
				ns.Populate( row, DeliveryPosition.DefaultMapping );
				col.Add( ns._ID );
			}
			props[ "pos" ] = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str( col );
		}


		public void ReloadPositions()
		{
			this.LoadPositions();
			this._Positions = props[ "pos" ];
		}

		#endregion

		public override void Load()
		{
			DataTable dt = new DataTable();

			Env.Docs.Find( "SELECT * FROM vwОтправкаВагонов (nolock) WHERE КодОтправкиВагона=" + _ID, dt );
			if( dt.Rows.Count == 1 ) Populate( dt.Rows[ 0 ], DefaultMapping );
			else props[ "unavailable" ] = "1";
		}

		#region Сохранение отправки

		protected override void RenderCmdTextUpdate( StringWriter w )
		{
			w.Write( string.Format( "\nEXEC sp_ОтправкаВагонов_Upd @КодОтправкиВагона=@id,@НомерВагона={1},@Примечание=N'{2}'", _ID, _NumVagon, _Note ) );
		}


		protected override void RenderCmdTextSave( StringWriter w )
		{
			if( Unavailable )
			{
				// поля которые надо сохранить
				StringDictionary props2save = new StringDictionary();
				// поля которые надо обновить из Д
				foreach( DictionaryEntry de in defaultMapping )
					props2save.Add( (string) de.Value, (string) de.Key );

				props2save.Remove( "delivery" );
				props2save.Remove( "id" );
				props2save.Remove( "DepTu" );
				props2save.Remove( "DesTu" );
				props2save.Remove( "Product" );
				props2save.Remove( "resource" );
				props2save.Remove( "unit" );
				props2save.Remove( "сhange" );
				props2save.Remove( "сhanged" );

				if( props2save.Count == 0 && !New && Positions.Length > 0 ) return;

				w.Write( "\nDECLARE  @id int" );
				if( !New ) w.Write( "\nSET @id={0}", _ID );

				w.Write( "\n\nEXEC sp_ОтправкаВагоновУчасток_InsUpd" );
				w.Write( "\n\t@КодОтправкиВагона=@id OUT" );

				foreach( DictionaryEntry de in props2save )
				{
					w.Write( ",\n\t@" );
					RenderSqlAssignment( w, de );
				}

				RenderCmdTextOnError( w );
				modifiedCounter++;
			}
			else
			{
				w.Write( "\nDECLARE  @id int\n" );
				w.Write( "\nSET @id={0}", _ID );

				RenderCmdTextUpdate( w );

				RenderCmdTextOnError( w );
			}
			w.Write( "\nSELECT @id" );
		}


		protected override void RenderCmdTextInsertUpdateParameters( StringWriter w, ref int colpos, ref int n )
		{
			if( IsPropModified( "delivery" ) ) RenderCmdTextParameter( w, ref colpos, ref n, "Отправка", _Delivery );
			if( IsPropModified( "numVagon" ) ) RenderCmdTextParameter( w, ref colpos, ref n, "НомерВагона", _NumVagon );
			if( IsPropModified( "resourceId" ) ) RenderCmdTextParameter( w, ref colpos, ref n, "КодРесурса", _Resource );

			if( IsPropModified( "count" ) ) RenderCmdTextParameter( w, ref colpos, ref n, "Количество", _Kolichestvo );
			if( IsPropModified( "unit" ) ) RenderCmdTextParameter( w, ref colpos, ref n, "КодЕдиницыИзмерения", _Unit );
			if( IsPropModified( "note" ) ) RenderCmdTextParameter( w, ref colpos, ref n, "Примечание", _Note.Length == 0 ? "" : _Note, "st" );

			n -= 2;
		}

		#endregion

		#region Render связанных с отправкой документов

		public void RenderLinkedDocs(Page page, TextWriter w)
		{
			RenderMrisDoc(page, w);

			for (int i = 0; i < Positions.Length; i++)
				Positions[i].RenderUslDoc(page, w);
		}


		public void RenderMrisDoc(Page page, TextWriter w)
		{
			DataTable dt = new DataTable( "TTN" );
			Kesco.Lib.Web.DataObjectModel.Env.Docs.Find( String.Format( RWReportQueries.TtnReport, _ID ), dt );

			DataView dv = new DataView();
			dv.Table = dt;
			dv.Sort = "ДатаДокумента, КодТипаДокумента, КодДокумента";

			if( dt.Rows.Count == 0 )
			{
				w.Write("<br><img src='/styles/Warning.gif' border=0/> По данной отправке нет документов движения на складах!");
				w.Write("<br><hr size=1 width='100%'>") ;
				return;
			}

			Table table = new Table();
			table.ID = "divTtnTbl";
			table.Visible = true;
			table.BorderStyle = BorderStyle.None;

			#region Шапка таблицы

			TableRow row = page.AddNewRow(
				new HTML_TCell( "Документ", false ),
				new HTML_TCell( "Поставщик", false ),
				new HTML_TCell( "Получатель", false ),
				new HTML_TCell( "Количество", false ),
				new HTML_TCell( "Ед.изм.", false ),
				new HTML_TCell( "Сумма без НДС", false ),
				new HTML_TCell( "Сумма НДС", false ),
				new HTML_TCell( "Всего", false ),
				new HTML_TCell( "Валюта", false )
				);
			row.CssClass = "gridHeader";
			table.Rows.Add( row );

			#endregion

			for( int i = 0; i < dv.Count; i++ )
			{
				TableCell cell;
				StringWriter sw;

				if( i == 0 || ( i > 0 && !dv[ i ][ "КодДокумента" ].Equals( dv[ i - 1 ][ "КодДокумента" ] ) ) )
				{
					#region При переходе к новому документу рендерим группирующую строку по новому документу

					row = new TableRow();
					row.CssClass = "gridItemA";
					//row.Style.Add( "line-height", "25px" );

					// НомерДокумента
					cell = new TableCell();
					sw = new StringWriter();
					page.RenderLinkDoc( sw, dv[ i ][ "КодДокумента" ].ToString() );
					sw.Write( dv[ i ][ "ТипДокумента" ].ToString() + " " );
					sw.Write( dv[ i ][ "НомерДокумента" ].ToString() + " от " );
					sw.Write( DateTime.Parse( dv[ i ][ "ДатаДокумента" ].ToString() ).ToString( "dd.MM.yyyy" ) );
					page.RenderLinkEnd( sw );
					cell.VerticalAlign = VerticalAlign.Top;
					cell.Text = sw.ToString();
					row.Cells.Add( cell );

					// Поставщик
					cell = new TableCell();
					sw = new StringWriter();
					page.RenderLinkPerson( sw, dv[ i ][ "КодПоставщика" ].ToString() );
					sw.Write( dv[ i ][ "Поставщик" ].ToString() );
					page.RenderLinkEnd( sw );
					cell.Wrap = false;
					cell.VerticalAlign = VerticalAlign.Top;
					cell.Text = sw.ToString();
					row.Cells.Add( cell );

					// Получатель
					cell = new TableCell();
					sw = new StringWriter();
					page.RenderLinkPerson( sw, dv[ i ][ "КодПолучателя" ].ToString() );
					sw.Write( dv[ i ][ "Получатель" ].ToString() );
					page.RenderLinkEnd( sw );
					cell.Wrap = false;
					cell.VerticalAlign = VerticalAlign.Top;
					cell.Text = sw.ToString();
					row.Cells.Add( cell );

					// Количество - выводим если ресурсы в группе совпадают
					cell = new TableCell();
					sw = new StringWriter();
					Page.RenderNumber( sw, Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str( (decimal) dt.Compute( "SUM(Количество)", "КодДокумента=" + dv[ i ][ "КодДокумента" ] ), 3 ), 3 );
					cell.Wrap = false;
					cell.HorizontalAlign = HorizontalAlign.Right;
					cell.VerticalAlign = VerticalAlign.Top;
					cell.Font.Bold = true;
					cell.Text = sw.ToString();
					row.Cells.Add( cell );

					// Единица измерения
					cell = new TableCell();
					cell.Wrap = false;
					cell.VerticalAlign = VerticalAlign.Top;
					cell.Text = dv[ i ][ "ЕдиницаИзмерения" ].ToString();
					row.Cells.Add( cell );

					// Сумма без НДС, Сумма НДС
					cell = new TableCell();
					cell.Text = "&nbsp;";
					row.Cells.Add( cell );
					cell = new TableCell();
					cell.Text = "&nbsp;";
					row.Cells.Add( cell );

					// Всего
					cell = new TableCell();
					sw = new StringWriter();
					Page.RenderNumber( sw, Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str( (decimal) dt.Compute( "SUM(Всего)", "КодДокумента=" + dv[ i ][ "КодДокумента" ] ), 2 ), 2 );
					cell.Wrap = false;
					cell.HorizontalAlign = HorizontalAlign.Right;
					cell.VerticalAlign = VerticalAlign.Bottom;
					cell.Font.Bold = true;
					cell.Text = sw.ToString();
					row.Cells.Add( cell );

					// Валюта
					cell = new TableCell();
					cell.Wrap = false;
					cell.VerticalAlign = VerticalAlign.Top;
					cell.Text = dv[ i ][ "Валюта" ].ToString();
					row.Cells.Add( cell );

					table.Rows.Add( row );

					#endregion
				}

				#region Рендерим детализирующую часть по ресурсам документа

				row = new TableRow();

				// Ресурс
				cell = new TableCell();
				sw = new StringWriter();
				page.RenderLinkResource( sw, dv[ i ][ "КодРесурса" ].ToString() );
				sw.Write( dv[ i ][ "Ресурс" ].ToString() );
				page.RenderLinkEnd( sw );
				cell.ColumnSpan = 3;
				cell.Style.Add( "padding-left", "50px" );
				cell.Text = sw.ToString();
				row.Cells.Add( cell );

				// Количество
				cell = new TableCell();
				sw = new StringWriter();
				Page.RenderNumber( sw, Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str( (decimal) dv[ i ][ "Количество" ], 3 ), 3 );
				cell.Wrap = false;
				cell.HorizontalAlign = HorizontalAlign.Right;
				cell.Text = sw.ToString();
				row.Cells.Add( cell );

				// Единица измерения
				cell = new TableCell();
				cell.Wrap = false;
				cell.VerticalAlign = VerticalAlign.Bottom;
				cell.Text = dv[ i ][ "ЕдиницаИзмерения" ].ToString();
				row.Cells.Add( cell );

				// Сумма без НДС, Сумма НДС
				cell = new TableCell();
				sw = new StringWriter();
				Page.RenderNumber( sw, Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str( (decimal) dv[ i ][ "СуммаБезНДС" ], 2 ), 2 );
				cell.Wrap = false;
				cell.HorizontalAlign = HorizontalAlign.Right;
				cell.Text = sw.ToString();
				row.Cells.Add( cell );

				cell = new TableCell();
				sw = new StringWriter();
				Page.RenderNumber( sw, Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str( (decimal) dv[ i ][ "СуммаНДС" ], 2 ), 2 );
				cell.Wrap = false;
				cell.HorizontalAlign = HorizontalAlign.Right;
				cell.Text = sw.ToString();
				row.Cells.Add( cell );

				// Всего
				cell = new TableCell();
				sw = new StringWriter();
				Page.RenderNumber( sw, Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str( (decimal) dv[ i ][ "Всего" ], 2 ), 2 );
				cell.Wrap = false;
				cell.HorizontalAlign = HorizontalAlign.Right;
				cell.Text = sw.ToString();
				row.Cells.Add( cell );

				cell = new TableCell();
				cell.Text = "&nbsp;";
				row.Cells.Add( cell );

				table.Rows.Add( row );

				#endregion
			}

			HtmlTextWriter htmlw = new HtmlTextWriter( w );
			table.RenderControl( htmlw );
			
		}

		#endregion

		static Delivery()
		{
			defaultMapping = new StringDictionary();
			defaultMapping.Add( "КодОтправкиВагона", "id" );
			defaultMapping.Add( "ОтправкаВагона", "delivery" );
			defaultMapping.Add( "НомерВагона", "numVagon" );
			defaultMapping.Add( "ДатаОтправления", "dateDep" );
			defaultMapping.Add( "КодРесурса", "resource" );
			defaultMapping.Add( "Ресурс", "product" );
			defaultMapping.Add( "Количество", "kolichestvo" );
			defaultMapping.Add( "КодЕдиницыИзмерения", "unit" );
			defaultMapping.Add( "Примечание", "note" );
			defaultMapping.Add( "Изменил", "change" );
			defaultMapping.Add( "Изменено", "changed" );
		}


		public Delivery( string id ) : base( id, "Delivery", Env.Docs )
		{
		}
	}
}