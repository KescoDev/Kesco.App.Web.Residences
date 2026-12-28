using System;
using System.Collections;
using System.Collections.Specialized;
using System.Data;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Deliveries;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Dogovora;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Filter;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Resources;
using Kesco.Lib.Web.Entities;
using Page = Kesco.Lib.Web.DataObjectModel.Web.V3.Page;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Shipment
{
	/// <summary>
	/// Базовый класс железнодорожных документов
	/// </summary>
	public abstract class RWDocument : Doc, IRWDocument
	{
		#region Абстрактные и виртуальные свойства - поля документа

		/// <summary>
		/// Поле документа "Грузоотправитель"
		/// </summary>
		public abstract Kesco.Lib.Web.DocTypes.Field GOPersonField { get; }
		/// <summary>
		/// Поле документа "Пункт отправления"
		/// </summary>
		public abstract Kesco.Lib.Web.DocTypes.Field GOPersonWeselField { get; }
		/// <summary>
		/// Поле документа "Отметки грузоотправителя"
		/// </summary>
		public abstract Kesco.Lib.Web.DocTypes.Field GOPersonNoteField { get; }
		/// <summary>
		/// Поле документа "Реквизиты грузотправителя"
		/// </summary>
		public abstract Kesco.Lib.Web.DocTypes.Field GOPersonDataField { get; }
		/// <summary>
		/// Поле документа "Грузополучатель"
		/// </summary>
		public abstract Kesco.Lib.Web.DocTypes.Field GPPersonField { get; }
		/// <summary>
		/// Поле документа "Пункт назначения"
		/// </summary>
		public abstract Kesco.Lib.Web.DocTypes.Field GPPersonWeselField { get; }
		/// <summary>
		/// Поле документа "Отметки грузополучателя"
		/// </summary>
		public abstract Kesco.Lib.Web.DocTypes.Field GPPersonNoteField { get; }
		/// <summary>
		/// Поле документа "Реквизиты грузополучателя"
		/// </summary>
		public abstract Kesco.Lib.Web.DocTypes.Field GPPersonDataField { get; }
		/// <summary>
		/// Поле документа "Примечание"
		/// </summary>
		public abstract Kesco.Lib.Web.DocTypes.Field PrimechanieField { get; }
		/// <summary>
		/// Поле документа "Договор"
		/// </summary>
		public abstract Kesco.Lib.Web.DocTypes.Field DogovorField { get; }
		/// <summary>
		/// Поле документа "Приложение"
		/// </summary>
		public abstract Kesco.Lib.Web.DocTypes.Field PrilozhenieField { get; }
		/// <summary>
		/// Поле документа "Продавец"
		/// </summary>
		public virtual Kesco.Lib.Web.DocTypes.Field VendorField
		{
			get{ return null; }
		}
		/// <summary>
		/// Поле документа "Покупатель"
		/// </summary>
		public virtual Kesco.Lib.Web.DocTypes.Field CustomerField
		{
			get{ return null; }
		}
		/// <summary>
		/// Поле документа "Заявка на отгрузку"
		/// </summary>
		public virtual Kesco.Lib.Web.DocTypes.Field ZvkShipmentField
		{
			get{ return null; }
		}
		/// <summary>
		/// Поле документа "Заявка на покупку"
		/// </summary>
		public virtual Kesco.Lib.Web.DocTypes.Field ZvkBuyField
		{
			get{ return null; }
		}

		#endregion

		#region Свойства ЖД документа

		/// <summary>
		/// Грузоотправитель
		/// </summary>
		public string _GOPerson
		{
			get { return GetPropData( GOPersonField ); }
			set { SetProp( GOPersonField, value ); }
		}


		/// <summary>
		/// Контрол выбора грузоотправителя
		/// </summary>
		public Person GOPerson
		{
			get { return _GOPerson.Length == 0 ? null : new Person( _GOPerson ); }
		}


		/// <summary>
		/// Пункт отправления
		/// </summary>
		public string _GOPersonWesel
		{
			get { return GetPropData( GOPersonWeselField ); }
			set { SetProp( GOPersonWeselField, value ); }
		}


		/// <summary>
		/// Контрол выбора пункта отправления
		/// </summary>
		public TRWesel GOPersonWesel
		{
			get { return _GOPersonWesel.Length == 0 ? null : new TRWesel( _GOPersonWesel ); }
		}


		/// <summary>
		/// Отметки грузоотправителя
		/// </summary>
		public string _GOPersonNote
		{
			get { return GetPropData( GOPersonNoteField ); }
			set { SetProp( GOPersonNoteField, value ); }
		}


		/// <summary>
		/// Реквизиты грузотправителя
		/// </summary>
		public string _GOPersonData
		{
			get { return GetPropData( GOPersonDataField ); }
			set { SetProp( GOPersonDataField, value ); }
		}


		/// <summary>
		/// Грузополучатель
		/// </summary>
		public string _GPPerson
		{
			get { return GetPropData( GPPersonField ); }
			set { SetProp( GPPersonField, value ); }
		}


		/// <summary>
		/// Контрол выбора грузополучателя
		/// </summary>
		public Person GPPerson
		{
			get { return _GPPerson.Length == 0 ? null : new Person( _GPPerson ); }
		}


		/// <summary>
		/// Пункт назначения
		/// </summary>
		public string _GPPersonWesel
		{
			get { return GetPropData( GPPersonWeselField ); }
			set { SetProp( GPPersonWeselField, value ); }
		}


		/// <summary>
		/// Контрол выбора пункта назначения
		/// </summary>
		public TRWesel GPPersonWesel
		{
			get { return _GPPersonWesel.Length == 0 ? null : new TRWesel( _GPPersonWesel ); }
		}


		/// <summary>
		/// Отметки грузополучателя
		/// </summary>
		public string _GPPersonNote
		{
			get { return GetPropData( GPPersonNoteField ); }
			set { SetProp( GPPersonNoteField, value ); }
		}


		/// <summary>
		/// Реквизиты грузополучателя
		/// </summary>
		public string _GPPersonData
		{
			get { return GetPropData( GPPersonDataField ); }
			set { SetProp( GPPersonDataField, value ); }
		}


		/// <summary>
		/// Примечание
		/// </summary>
		public string _Primechanie
		{
			get { return GetPropData( PrimechanieField ); }
			set { SetProp( PrimechanieField, value ); }
		}


		/// <summary>
		/// Продавец
		/// </summary>
		public string _Vendor
		{
			get { return GetPropData( VendorField ); }
			set { SetProp( VendorField, value ); }
		}


		/// <summary>
		/// Контрол выбора продавца
		/// </summary>
		public Person Vendor
		{
			get { return _Vendor.Length == 0 ? null : new Person( _Vendor ); }
		}


		/// <summary>
		/// Покупатель
		/// </summary>
		public string _Customer
		{
			get { return GetPropData( CustomerField ); }
			set { SetProp( CustomerField, value ); }
		}


		/// <summary>
		/// Контрол выбора покупателя
		/// </summary>
		public Person Customer
		{
			get { return _Customer.Length == 0 ? null : new Person( _Customer ); }
		}


		public string _Dogovor
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _GetBaseDocs( DogovorField._ID ) );
				return col.Count > 0 ? col[ 0 ] : "";
			}
			set
			{
				RemoveAllBaseDocs( DogovorField._ID );
				if( value.Length > 0 ) AddBaseDoc( value, DogovorField._ID );
			}
		}

		public Dogovor Dogovor
		{
			get { return _Dogovor.Length == 0 ? null : new Dogovor( _Dogovor ); }
		}


		public string _Prilozhenie
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _GetBaseDocs( PrilozhenieField._ID ) );
				return col.Count > 0 ? col[ 0 ] : "";
			}
			set
			{
				RemoveAllBaseDocs( PrilozhenieField._ID );
				if( value.Length > 0 ) AddBaseDoc( value, PrilozhenieField._ID );
			}
		}

		public Prilozhenie Prilozhenie
		{
			get { return _Prilozhenie.Length == 0 ? null : new Prilozhenie( _Prilozhenie ); }
		}


		/// <summary>
		/// Код заявки на отгрузку
		/// </summary>
		public string _ZvkShipment
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _GetBaseDocs( ZvkShipmentField._ID ) );
				return col.Count > 0 ? col[ 0 ] : "";
			}
			set
			{
				RemoveAllBaseDocs( ZvkShipmentField._ID );
				if( value.Length > 0 ) AddBaseDoc( value, ZvkShipmentField._ID );
			}
		}


		/// <summary>
		/// Заявка на отгрузку
		/// </summary>
		public V2.Docs.ZVK.ZVKShipment ZvkShipment
		{
			get { return _ZvkShipment.Length == 0 ? null : new V2.Docs.ZVK.ZVKShipment( _ZvkShipment ); }
		}


		/// <summary>
		/// Код заявки на покупку
		/// </summary>
		public string _ZvkBuy
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _GetBaseDocs( ZvkBuyField._ID ) );
				return col.Count > 0 ? col[ 0 ] : "";
			}
			set
			{
				RemoveAllBaseDocs( ZvkBuyField._ID );
				if( value.Length > 0 ) AddBaseDoc( value, ZvkBuyField._ID );
			}
		}


		/// <summary>
		/// Заявка на покупку
		/// </summary>
		public V2.Docs.ZVK.ZVKBuy ZvkBuy
		{
			get { return _ZvkBuy.Length == 0 ? null : new V2.Docs.ZVK.ZVKBuy( _ZvkBuy ); }
		}

		#endregion

		private string __Resource = "";

		public virtual string _Resource
		{
			get
			{
				if( __Resource.Length == 0 )
					if( _NS.Length > 0 )
						if( !NS[ 0 ].Unavailable && NS[ 0 ]._DeliveryId.Length > 0 && NS[ 0 ].Delivery._Resource.Length > 0 )
							__Resource = NS[ 0 ].Delivery._Resource;
				return __Resource;
			}
			set
			{
				if( __Resource == value ) return;
				__Resource = value;
				if( _NS.Length > 0 && !NS[ 0 ].Unavailable && NS[ 0 ]._DeliveryId.Length > 0 )
					NS[ 0 ].Delivery._Resource = __Resource;
			}
		}


		private string __UnitEx = "";

		public string _UnitEx
		{
			get
			{
				if( __UnitEx.Length == 0 )
					if( _NS.Length > 0 )
						if( !NS[ 0 ].Unavailable && NS[ 0 ]._DeliveryId.Length > 0 && NS[ 0 ].Delivery._UnitEx.Length > 0 )
							__UnitEx = NS[ 0 ].Delivery._UnitEx;
				return __UnitEx;
			}
			set
			{
				if( __UnitEx == value ) return;
				__UnitEx = value;
				if( _NS.Length > 0 && !NS[ 0 ].Unavailable && NS[ 0 ]._DeliveryId.Length > 0 )
					NS[ 0 ].Delivery._UnitEx = __UnitEx;
			}
		}


		private string __Unit = "";

		public string _UnitR
		{
			get
			{
				if( __Unit.Length == 0 )
					if( _NS.Length > 0 )
						if( !NS[ 0 ].Unavailable && NS[ 0 ]._DeliveryId.Length > 0 && NS[ 0 ].Delivery._Unit.Length > 0 )
							__Unit = NS[ 0 ].Delivery._Unit;
				return __Unit;
			}
			set
			{
				if( __Unit == value ) return;
				__Unit = value;
				if( _NS.Length > 0 && !NS[ 0 ].Unavailable && NS[ 0 ]._DeliveryId.Length > 0 )
					NS[ 0 ].Delivery._Unit = __Unit;
			}
		}


		/// <summary>
		/// Коды связанных отправок вагонов
		/// </summary>
		public string _Shipments
		{
			get { return GetProp( "ships", new Kesco.Lib.Web.Entities.LoadDelegate( LoadShipments ) ); }
			set { SetProp( "ships", value ); }
		}


		public string _ShipmentsOriginal
		{
			get { return props.ContainsKey( "ships" ) ? props[ "ships" ] : ""; }
		}


		/// <summary>
		/// Загрузка отправок по номеру накладной
		/// </summary>
		public virtual void LoadShipments()
		{
			StringCollection col = new StringCollection();

			if( _Number != "" )
			{
				DataTable dt = new DataTable();
				Env.Docs.Find( @"
SELECT * FROM vwОтправкаВагонов (nolock)
WHERE КодОтправкиВагона IN (
	SELECT ОВУ.КодОтправкиВагона FROM vwОтправкаВагоновУчастки ОВУ (nolock)
	WHERE ОВУ.НомерДокумента = " + Entity.GetSqlLiteral( _Number ) + @"
)
ORDER BY КодОтправкиВагона", dt );

				for( int i = 0; i < dt.Rows.Count; i++ )
				{
					Delivery position = new Delivery( dt.Rows[ i ][ "КодОтправкиВагона" ].ToString() );
					position.Populate( dt.Rows[ i ], V2.Docs.Deliveries.Delivery.DefaultMapping );
					col.Add( position._ID );
				}
			}

			props[ "ships" ] = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str( col );
		}


		public V2.Docs.Deliveries.Delivery[] Deliveries
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _Shipments );
				Delivery[] arr = new Delivery[col.Count];
				for( int i = 0; i < col.Count; i++ ) arr[ i ] = new Delivery( col[ i ] );
				return arr;
			}
		}


		/// <summary>
		/// Коды связанных участков отправок
		/// </summary>
		public virtual string _NS
		{
			get { return GetProp( "ns", new Kesco.Lib.Web.Entities.LoadDelegate( LoadNS ) ); }
			set { SetProp( "ns", value ); }
		}


		public virtual string _NSOriginal
		{
			get { return props.ContainsKey( "ns" ) ? props[ "ns" ] : ""; }
		}


		/// <summary>
		/// Загрузка участков отправок по номеру накладной
		/// </summary>
		public virtual void LoadNS()
		{
			StringCollection col = new StringCollection();

			if( _Number != "" )
			{
				DataTable dt = new DataTable();
				Env.Docs.Find( @"
SELECT * FROM vwОтправкаВагоновУчастки
WHERE НомерДокумента = " + Entity.GetSqlLiteral( _Number ) + @"
ORDER BY КодУчасткаОтправкиВагона", dt );

				for( int i = 0; i < dt.Rows.Count; i++ )
				{
					DeliveryPosition ns = new DeliveryPosition( dt.Rows[ i ][ "КодУчасткаОтправкиВагона" ].ToString() );
					ns.Populate( dt.Rows[ i ], DeliveryPosition.DefaultMapping );
					col.Add( ns._ID );
				}
			}
			props[ "ns" ] = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str( col );
		}


		/// <summary>
		/// Получение Id накладной соответствующей введенному номеру
		/// </summary>
		/// <param name="Number">номер накладной</param>
		/// <returns>Id найденной накладной</returns>
		public string GetUniqueNaklIdByNumber( string Number )
		{
			DataTable dt = new DataTable();
			Env.Docs.Find( @"SELECT TOP 1 КодДокумента FROM vwДокументы
				WHERE НомерДокумента = " + Entity.GetSqlLiteral( Number ) +
				" AND КодТипаДокумента = " + Kesco.Lib.Web.DocTypes.DocType._RWNakladnaya, dt );

			string Id = "";
			if( dt.Rows.Count > 0 )
				Id = dt.Rows[ 0 ][ "КодДокумента" ].ToString();

			return Id;
		}


		public DeliveryPosition[] NS
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _NS );
				DeliveryPosition[] arr = new DeliveryPosition[ col.Count ];
				for( int i = 0; i < col.Count; i++ )
					arr[ i ] = new DeliveryPosition( col[ i ] );
				return arr;
			}
		}


		/// <summary>
		/// Рендеринг или скрытие табличной части с оказанными услугами по отправкам ЖД документа.
		/// </summary>
		/// <param name="action">действие над дивом - отобразить или спрятать (show или hide)</param>
		public void RenderLinkedUslDocs( Page page, TextWriter w, string action )
		{
			w.Write( "<span id=\"divUslugiSp\" style=\"cursor:pointer; font-weight:bold;\"" );
			if( action == "" )
			{
				w.Write( " onclick=\"doSrvCmd('RenderUslugi', 'show');\"" );
				w.Write( " title=\"Отобразить таблицу\"" );
			}
			else
			{
				w.Write( " onclick=\"if(document.all('divUslugiTbl').style.display=='none'){document.all('divUslugiTbl').style.display='block'; document.all('divUslugiSp').title='Скрыть таблицу';}" );
				w.Write( " else{document.all('divUslugiTbl').style.display='none';document.all('divUslugiSp').title='Отобразить таблицу';}\"" );
			}
			w.Write( "><img align=\"absMiddle\" src=\"/styles/file.gif\"/>" );
			w.Write( " Акты выполненных работ</span>" );

			if( action == "show" )
			{
				DataTable dt = new DataTable( "USL" );
				Kesco.Lib.Web.DataObjectModel.Env.Docs.Find( String.Format( RWReportQueries.AktUslReport, _NS ), dt );

				DataView dv = new DataView();
				dv.Table = dt;
				dv.Sort = "ДатаДокумента, КодДокумента";

				if( dt.Rows.Count > 0 )
				{
					Table uslugi = new Table();
					uslugi.ID = "divUslugiTbl";
					uslugi.Visible = true;

					#region Шапка таблицы

					TableRow row = page.AddNewRow(
						new HTML_TCell( "Акт выполненных работ", false ),
						new HTML_TCell( "Исполнитель", false ),
						new HTML_TCell( "Заказчик", false ),
						new HTML_TCell( "Всего", false ),
						new HTML_TCell( "Валюта", false )
						);
					row.CssClass = "gridHeader";
					uslugi.Rows.Add( row );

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
							row.Style.Add( "line-height", "20px" );

							// НомерДокумента
							cell = new TableCell();
							sw = new StringWriter();
							page.RenderLinkDoc( sw, dv[ i ][ "КодДокумента" ].ToString() );
							sw.Write( dv[ i ][ "НомерДокумента" ].ToString() + " от " );
							sw.Write( DateTime.Parse( dv[ i ][ "ДатаДокумента" ].ToString() ).ToString( "dd.MM.yyyy" ) );
							page.RenderLinkEnd( sw );
							cell.Wrap = false;
							cell.VerticalAlign = VerticalAlign.Bottom;
							cell.Text = sw.ToString();
							row.Cells.Add( cell );

							// Исполнитель
							cell = new TableCell();
							sw = new StringWriter();
							page.RenderLinkPerson( sw, dv[ i ][ "КодИсполнителя" ].ToString() );
							sw.Write( dv[ i ][ "Исполнитель" ].ToString() );
							page.RenderLinkEnd( sw );
							cell.Wrap = false;
							cell.VerticalAlign = VerticalAlign.Bottom;
							cell.Text = sw.ToString();
							row.Cells.Add( cell );

							// Заказчик
							cell = new TableCell();
							sw = new StringWriter();
							page.RenderLinkPerson( sw, dv[ i ][ "КодЗаказчика" ].ToString() );
							sw.Write( dv[ i ][ "Заказчик" ].ToString() );
							page.RenderLinkEnd( sw );
							cell.Wrap = false;
							cell.VerticalAlign = VerticalAlign.Bottom;
							cell.Text = sw.ToString();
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
							cell.VerticalAlign = VerticalAlign.Bottom;
							cell.Text = dv[ i ][ "Валюта" ].ToString();
							row.Cells.Add( cell );

							uslugi.Rows.Add( row );

							#endregion
						}

						#region Рендерим детализирующую часть по ресурсам документа

						row = new TableRow();

						// Услуга
						cell = new TableCell();
						sw = new StringWriter();
						page.RenderLinkResource( sw, dv[ i ][ "КодРесурса" ].ToString() );
						sw.Write( dv[ i ][ "Ресурс" ].ToString() );
						page.RenderLinkEnd( sw );
						cell.ColumnSpan = 3;
						cell.Style.Add( "padding-left", "50px" );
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

						uslugi.Rows.Add( row );

						#endregion
					}

					HtmlTextWriter htmlw = new HtmlTextWriter( w );
					uslugi.RenderControl( htmlw );
				}
				else
					w.Write( "<p id=\"divUslugiTbl\">нет оказанных услуг</p>" );
			}
		}


		/// <summary>
		/// Рендеринг табличной части с документами, порождающими движения по отправкам ЖД документа.
		/// </summary>
		/// <param name="action">действие над дивом - отобразить или спрятать (show или hide)</param>
		public void RenderLinkedTtnDocs( Page page, TextWriter w, string action )
		{
			w.Write( "<span id=\"divTtnSp\" style=\"cursor:pointer; font-weight:bold;\"" );
			if( action == "" )
			{
				w.Write( " onclick=\"doSrvCmd('RenderTtn', 'show');\"" );
				w.Write( " title=\"Отобразить таблицу\"" );
			}
			else
			{
				w.Write( " onclick=\"if(document.all('divTtnTbl').style.display=='none'){document.all('divTtnTbl').style.display='block'; document.all('divTtnSp').title='Скрыть таблицу';}" );
				w.Write( " else{document.all('divTtnTbl').style.display='none';document.all('divTtnSp').title='Отобразить таблицу';}\"" );
			}
			w.Write( "><img align=\"absMiddle\" src=\"/styles/file.gif\"/>" );
			w.Write( " Документы реализации и перемещения</span>" );

			if( action == "show" )
			{
				DataTable dt = new DataTable( "TTN" );
				Kesco.Lib.Web.DataObjectModel.Env.Docs.Find( String.Format( RWReportQueries.TtnReport, String.Format(RWReportQueries.TtnReport_WhereClause,_NS)), dt );

				DataView dv = new DataView();
				dv.Table = dt;
				dv.Sort = "ДатаДокумента, КодТипаДокумента, КодДокумента";

				if( dt.Rows.Count > 0 )
				{
					Table table = new Table();
					table.ID = "divTtnTbl";
					table.Visible = true;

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
						V2.Resources.Resource res = new Resource( dv[ i ][ "КодРесурса" ].ToString() );
						int scaleKol = res.GetScale4Unit( dv[ i ][ "КодЕдиницыИзмерения" ].ToString(), 3 );

						if( i == 0 || ( i > 0 && !dv[ i ][ "КодДокумента" ].Equals( dv[ i - 1 ][ "КодДокумента" ] ) ) )
						{
							#region При переходе к новому документу рендерим группирующую строку по новому документу

							row = new TableRow();
							row.CssClass = "gridItemA";
							row.Style.Add( "line-height", "20px" );

							// НомерДокумента
							cell = new TableCell();
							sw = new StringWriter();
							page.RenderLinkDoc( sw, dv[ i ][ "КодДокумента" ].ToString() );
							sw.Write( dv[ i ][ "ТипДокумента" ].ToString() + " " );
							sw.Write( dv[ i ][ "НомерДокумента" ].ToString() + " от " );
							sw.Write( DateTime.Parse( dv[ i ][ "ДатаДокумента" ].ToString() ).ToString( "dd.MM.yyyy" ) );
							page.RenderLinkEnd( sw );
							cell.VerticalAlign = VerticalAlign.Bottom;
							cell.Text = sw.ToString();
							row.Cells.Add( cell );

							// Поставщик
							cell = new TableCell();
							sw = new StringWriter();
							page.RenderLinkPerson( sw, dv[ i ][ "КодПоставщика" ].ToString() );
							sw.Write( dv[ i ][ "Поставщик" ].ToString() );
							page.RenderLinkEnd( sw );
							cell.Wrap = false;
							cell.VerticalAlign = VerticalAlign.Bottom;
							cell.Text = sw.ToString();
							row.Cells.Add( cell );

							// Получатель
							cell = new TableCell();
							sw = new StringWriter();
							page.RenderLinkPerson( sw, dv[ i ][ "КодПолучателя" ].ToString() );
							sw.Write( dv[ i ][ "Получатель" ].ToString() );
							page.RenderLinkEnd( sw );
							cell.Wrap = false;
							cell.VerticalAlign = VerticalAlign.Bottom;
							cell.Text = sw.ToString();
							row.Cells.Add( cell );

							// Количество - выводим если ресурсы в группе совпадают
							cell = new TableCell();
							sw = new StringWriter();

							Page.RenderNumber( sw, Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str( (decimal) dt.Compute( "SUM(Количество)", "КодДокумента=" + dv[ i ][ "КодДокумента" ] ), scaleKol ), scaleKol );
							cell.Wrap = false;
							cell.HorizontalAlign = HorizontalAlign.Right;
							cell.VerticalAlign = VerticalAlign.Bottom;
							cell.Font.Bold = true;
							cell.Text = sw.ToString();
							row.Cells.Add( cell );

							// Единица измерения
							cell = new TableCell();
							cell.Wrap = false;
							cell.VerticalAlign = VerticalAlign.Bottom;
							//cell.Text = dv[ i ][ "ЕдиницаИзмерения" ].ToString();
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
							cell.VerticalAlign = VerticalAlign.Bottom;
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
						Page.RenderNumber( sw, Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str( (decimal) dv[ i ][ "Количество" ], scaleKol ), scaleKol );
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
				else
					w.Write( "<p id=\"divTtnTbl\">нет перемещений товара</p>" );
			}
		}


		protected override void RenderCmdTextSavePositions( StringWriter w )
		{
			RenderCmdTextSaveShipments( w );
		}


		protected void RenderCmdTextInsUpdDelShipments( StringWriter w, string _pos, string _do )
		{
			bool ch = false;

			DeliveryPosition ns = new DeliveryPosition( _pos );

			// В случае срабатывания события V3EV_Closing м.б. незаполнено поле с отправкой
			if( ns._DeliveryId.Length == 0 ) return;

			// поля которые надо сохранить
			StringDictionary props2save = new StringDictionary();
			// поля которые надо обновить
			foreach( DictionaryEntry de in V2.Docs.Deliveries.Delivery.DefaultMapping )
			{
				if( ns.Delivery != null && ns.Delivery.IsPropModified( (string) de.Value ) )
					ch = true;
				props2save.Add( (string) de.Value, (string) de.Key );
			}

			// поля которые надо обновить
			foreach( DictionaryEntry de in DeliveryPosition.DefaultMapping )
			{
				if( !ns.Unavailable && ns.IsPropModified( (string) de.Value ) )
					ch = true;
				if( !props2save.ContainsKey( (string) de.Value ) )
					props2save.Add( (string) de.Value, (string) de.Key );
			}

			if( !ch ) return;

			props2save.Remove( "DocId" );
			props2save.Remove( "change" );
			props2save.Remove( "changed" );
			props2save.Remove( "product" );
			props2save.Remove( "nakl" );
			props2save.Remove( "DepTu" );
			props2save.Remove( "DesTu" );
			props2save.Remove( "delivery" );
			props2save.Remove( "id" );

			if( !ns.Delivery.New )
				w.Write( "\nSET @otgID={0}", ns._DeliveryId );

			if( !ns.New )
				w.Write( "\nSET @posId = {0}", ns._ID );
			else
				w.Write( "\nSET @posId = null" );

			w.Write( "\n\nEXEC sp_ОтправкаВагоновУчасток_InsUpd" );
			w.Write( "\n\t@КодОтправкиВагона=@otgID OUT" );
			w.Write( ",\n\t@КодУчасткаОтправкиВагона = @posId OUT" );
			w.Write( ",\n\t@НомерВагона=" );
			RenderSqlValueText( w, ns.Delivery._NumVagon );
			w.Write( ",\n\t@НомерДокумента=" );
			RenderSqlValueText( w, ns._NumDoc );
			w.Write( ",\n\t@ДатаОтправления=" );
			RenderSqlValueDate( w, ns._DateDep );
			w.Write( ",\n\t@КодТУзлаОтправления=" );
			RenderSqlValue( w, ns._DepTuId );
			w.Write( ",\n\t@КодТУзлаНазначения=" );
			RenderSqlValue( w, ns._DesTuId );
			w.Write( ",\n\t@КодРесурса=" );
			RenderSqlValue( w, ns._Resource );
			w.Write( ",\n\t@Количество=" );
			RenderSqlValue( w, ns._Kolichestvo );
			w.Write( ",\n\t@КодЕдиницыИзмерения=" );
			RenderSqlValue( w, ns._Unit );

			RenderCmdTextOnError( w );

			modifiedCounter++;
		}


		protected void RenderCmdTextSaveShipments( StringWriter w )
		{
			w.Write( "\nDECLARE @otgID int" );
			w.Write( "\nDECLARE @posId int" );

			StringCollection ins = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _NS );			//inserted
			StringCollection del = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _NSOriginal );	//deleted (по аналогии с тригерами)

			foreach( string _pos in ins )
			{
				if( del.Contains( _pos ) ) RenderCmdTextInsUpdDelShipments( w, _pos, "1" );
				else RenderCmdTextInsUpdDelShipments( w, _pos, "0" );
			}
		}


		public RWDocument( string id ) : base( id )
		{
		}
	}
}