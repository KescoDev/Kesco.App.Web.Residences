using System;
using System.Collections.Specialized;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Shipment;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Resources;
using Kesco.Lib.Web.Entities;
using V3 = Kesco.Lib.Web.DataObjectModel.Web.V3;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Deliveries
{
	/// <summary>
	/// Отправка вагонов по участкам
	/// </summary>
	public class DeliveryPosition : Kesco.Lib.Web.Entities.Entity
	{
		/// <summary>
		/// Маппинг полей таблицы на соответствующие св-ва объекта
		/// </summary>
		private static StringDictionary defaultMapping;

		/// <summary>
		/// Mapping полей таблицы на соответствующие св-ва объекта
		/// </summary>
		public static StringDictionary DefaultMapping
		{
			get { return defaultMapping; }
		}


		/// <summary>
		/// Код существующего участка отправки вагона (положительные значения)
		/// </summary>
		public string _PositionId
		{
			get { return ( _ID == "" || ID <= 0 ) ? "" : _ID; }
			set { ; }
		}

		/// <summary>
		/// Документ (первый документ с номером, совпадающим с номером документа отправки)
		/// </summary>
		public V2.Docs.Doc Doc
		{
			get { return new V2.Docs.Doc( _DocId ); }
		}

		/// <summary>
		/// Код документа (Id первого документа с номером, совпадающим с номером документа отправки)
		/// </summary>
		public string _DocId
		{
			get { return GetProp( "docId" ); }
			set { SetProp( "docId", value ); }
		}

		/// <summary>
		/// Отправка вагонов (объект)
		/// </summary>
		public Delivery Delivery
		{
			get { return _DeliveryId.Length == 0 ? null : new Delivery( _DeliveryId ); }
		}

		/// <summary>
		/// Код отправки вагона
		/// </summary>
		public string _DeliveryId
		{
			get { return GetProp( "deliveryId" ); }
			set { SetProp( "deliveryId", value ); }
		}

		/// <summary>
		/// Номер документа
		/// </summary>
		public string _NumDoc
		{
			get { return GetProp( "numDoc" ); }
			set { SetProp( "numDoc", value ); }
		}
		/// <summary>
		/// Номер вагона
		/// </summary>
		public string _NumVagon
		{
			get { return GetProp( "numVagon" ); }
			set { SetProp( "numVagon", value ); }
		}
		/// <summary>
		/// Дата отправления
		/// </summary>
		public string _DateDep
		{
			get { return GetProp( "dateDep" ); }
			set { SetProp( "dateDep", value ); }
		}

		/// <summary>
		/// Код узла отправления
		/// </summary>
		public string _DepTuId
		{
			get { return GetProp( "depTuId" ); }
			set { SetProp( "depTuId", value ); }
		}

		/// <summary>
		/// Код узла назначения
		/// </summary>
		public string _DesTuId
		{
			get { return GetProp( "desTuId" ); }
			set { SetProp( "desTuId", value ); }
		}

		/// <summary>
		/// Кто изменил
		/// </summary>
		public string _Change
		{
			get { return GetProp( "change" ); }
			set { SetProp( "change", value ); }
		}

		/// <summary>
		/// Дата изменения
		/// </summary>
		public string _Changed
		{
			get { return GetProp( "changed" ); }
			set { SetProp( "changed", value ); }
		}

		/// <summary>
		/// Ресурс
		/// </summary>
		public string _Resource
		{
			get { return GetProp( "resource" ); }
			set { SetProp( "resource", value ); }
		}

		/// <summary>
		/// Количество
		/// </summary>
		public string _Kolichestvo
		{
			get { return GetProp( "kolichestvo" ); }
			set { SetProp( "kolichestvo", value ); }
		}

		/// <summary>
		/// Единица измерения (привязанная к ресурсу)
		/// </summary>
		public string _Unit
		{
			get { return GetProp( "unit" ); }
			set { SetProp( "unit", value ); }
		}

		/// <summary>
		/// Единица измерения (дополнительно задаваемая для участка)
		/// </summary>
		public string _UnitEx
		{
			get
			{
				string _ret = "";
				if( _Unit.Length > 0 )
				{
					if( _Resource.Length > 0 )
					{
						Resource r = new Resource( _Resource );
						if( r._Unit.Equals( _Unit ) )
							_ret = Unit.SysIdOsnUnit;
						else
							foreach( Resource.RcExUnit u in r.ExUnits )
								if( u._Unit.Equals( _Unit ) )
									_ret = u._ID;
					}
				}
				return _ret;
			}
			set
			{
				if( _Resource.Length > 0 )
				{
					Resource r = new Resource( _Resource );
					if( value.Equals( Unit.SysIdOsnUnit ) )
					{
						_Unit = r._Unit;
					}
					else
					{
						Resource.RcExUnit rex = new Resource.RcExUnit( value );
						_Unit = rex._Unit;
					}
				}
			}
		}


		/// <summary>
		/// Заполнение свойств объекта значениями из БД
		/// </summary>
		public override void Load()
		{
			DataTable dt = new DataTable();

			Env.Docs.Find( String.Format(@"select * from vwОтправкаВагоновУчастки (nolock) WHERE КодУчасткаОтправкиВагона={0}", _ID ), dt );

			if( dt.Rows.Count == 1 )
			{
				Populate( dt.Rows[ 0 ], DefaultMapping );

				// Загрузка Id накладной для уже сохраненной накладной
				if( !props.ContainsKey( "docId" ) ) props.Add( "docId" , "" );
				if( _NumDoc.Length > 0 )
				{
					dt = new DataTable();
					Env.Docs.Find( String.Format( "SELECT TOP 1 КодДокумента FROM vwДокументы WHERE НомерДокумента = {0} AND КодТипаДокумента={1}", Entity.GetSqlLiteral(_NumDoc), Kesco.Lib.Web.DocTypes.DocType._RWNakladnaya ), dt );
					if( dt.Rows.Count == 1 )
					{
						props[ "docId" ] =Kesco.Lib.Web.ConvertExtention.Convert.Object2Str( dt.Rows[ 0 ][ 0 ] );
						props[ "@docId" ] =Kesco.Lib.Web.ConvertExtention.Convert.Object2Str( dt.Rows[ 0 ][ 0 ] );
					}
				}
			}
			else props[ "unavailable" ] = "1";
		}


		/// <summary>
		/// Наличие изменений в объекте
		/// </summary>
		public bool HasModifications
		{
			get
			{
				bool res = false;
				if( IsPropModified( "deliveryId" ) || IsPropModified( "numDoc" ) || IsPropModified( "dateDep" ) ||
					IsPropModified( "depTuId" ) || IsPropModified( "desTuId" ) || IsPropModified( "resource" ) ||
					IsPropModified( "kolichestvo" ) || IsPropModified( "unit" ) )
					res = true;
				return res;
			}
		}


		public string GetSectorName
		{
			get
			{
				StringBuilder sb = new StringBuilder();
				TRWesel wesel = null;
				if( _DepTuId.Length > 0 )
				{
					wesel = new TRWesel( _DepTuId );
					sb.Append( wesel._Name + " " );
				}
				if( _DateDep.Length > 0 )
					sb.Append( Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime( _DateDep ).ToString( "dd.MM.yy" ) + " -> " );

				if( _DesTuId.Length > 0 )
				{
					wesel = new TRWesel( _DesTuId );
					sb.Append( wesel._Name );
				}

				return sb.ToString();
			}
		}

		#region Save

		/// <summary>
		/// Формирование запроса удаления объекта (вызов sp_ОтправкаВагоновУчасток_Del)
		/// </summary>
		/// <param name="w">поток, в который будет выводиться текст вызова</param>
		public override void RenderCmdTextDelete( StringWriter w )
		{
			w.Write( "EXEC dbo.sp_ОтправкаВагоновУчасток_Del @КодУчасткаОтправкиВагона={0}", _ID );
			RenderCmdTextOnError( w );
			modifiedCounter++;
		}


		/// <summary>
		/// Формирование запроса сохранения/обновления данных объекта (вызов sp_ОтправкаВагоновУчасток_InsUpd)
		/// </summary>
		/// <param name="w">поток, в который будет выводиться текст вызова</param>
		protected override void RenderCmdTextSave( StringWriter w )
		{
			w.Write( "\nDECLARE @otgID int, @posId int" );
			if( !New )
				w.Write( "\nSET @posId={0} ", _ID );
			if( _DeliveryId.Length > 0 && int.Parse( _DeliveryId ) > 0 )
				w.Write( "\nSET @otgID={0} ", _DeliveryId );

			w.Write( "\n\nEXEC sp_ОтправкаВагоновУчасток_InsUpd" );
			w.Write( "\n\t@КодОтправкиВагона=@otgID OUT" );
			w.Write( ",\n\t@КодУчасткаОтправкиВагона=@posId OUT" );
			w.Write( ",\n\t@НомерВагона=" );
			RenderSqlValueText( w, Delivery._NumVagon );
			w.Write( ",\n\t@НомерДокумента=" );
			RenderSqlValue( w, _NumDoc.Length == 0 ? "''" : "N'" + _NumDoc + "'" );
			w.Write( ",\n\t@ДатаОтправления=" );
			RenderSqlValueDate( w, _DateDep );
			w.Write( ",\n\t@КодТУзлаОтправления=" );
			RenderSqlValue( w, _DepTuId );
			w.Write( ",\n\t@КодТУзлаНазначения=" );
			RenderSqlValue( w, _DesTuId );
			w.Write( ",\n\t@КодРесурса=" );
			RenderSqlValue( w, _Resource );
			w.Write( ",\n\t@Количество=" );
			RenderSqlValue( w, _Kolichestvo );
			w.Write( ",\n\t@КодЕдиницыИзмерения=" );
			RenderSqlValue( w, _Unit );

			RenderCmdTextOnError( w );
			w.Write( "\nSELECT @posId" );

			modifiedCounter++;
		}

		#endregion

		#region Render связанных с участком документов

		public void RenderUslDoc( V3.Page page, TextWriter w )
		{
			if( New ) return;
			bool fl = true;
			string exString = "";
			DataTable dt = GetUslDocs( out fl, out exString );

			if( !fl )
			{
				w.Write( "<br>" );
				w.Write( "Ошибка получения документов услуг по участку '{0}'!<br>", GetSectorName );
				w.Write( "<font color='red'>" + exString + "</font>" );
				return;
			}

			if( dt.Rows.Count == 0 )
			{
				w.Write( "<br><img src='/styles/Warning.gif' border=0/> По участку отправки '{0}' нет актов выполненных работ!", GetSectorName );
				return;
			}

			w.Write( "<br>" );
			w.Write( "<table>" );
			w.Write( "<tr class='gridHeader'>" );
			w.Write( "<td colspan=5>" );
			w.Write( GetSectorName );
			w.Write( "</td>" );
			w.Write( "</tr>" );
			w.Write( "<tr>" );
			w.Write( "<td>" );
			RenderUslDocDetails( dt, page, w );
			w.Write( "</td>" );
			w.Write( "</tr>" );
			w.Write( "</table>" );
		}


		private void RenderUslDocDetails( DataTable dt, V3.Page page, TextWriter w )
		{
			DataView dv = new DataView();
			DataView dvUsl = new DataView();
			dv.Table = dt;
			dvUsl.Table = dt;

			dv.Sort = "ДатаДокумента, КодДокумента";

			w.Write( "<table>" );
			w.Write( "<tr class='gridHeader'>" );
			w.Write( "<td>Акт выполненных работ</td>" );
			w.Write( "<td>Исполнитель</td>" );
			w.Write( "<td>Заказчик</td>" );
			w.Write( "<td noWrap>Цена без НДС</td>" );
			w.Write( "<td>Всего</td>" );
			w.Write( "<td>Валюта</td>" );
			w.Write( "</tr>" );

			for( int i = 0; i < dv.Count; i++ )
			{
				if( i > 0 && dv[ i ][ "КодДокумента" ].Equals( dv[ i - 1 ][ "КодДокумента" ] ) )
					continue;
				w.Write( "<tr class='gridItemA'>" );
				w.Write( "<td noWrap>" );
				page.RenderLinkDoc( w, dv[ i ][ "КодДокумента" ].ToString() );
				w.Write( dv[ i ][ "Документ" ].ToString() );
				page.RenderLinkEnd( w );
				w.Write( "</td>" );
				w.Write( "<td noWrap>" );
				page.RenderLinkPerson( w, dv[ i ][ "КодЛица1" ].ToString() );
				w.Write( dv[ i ][ "Исполнитель" ].ToString() );
				page.RenderLinkEnd( w );
				w.Write( "</td>" );
				w.Write( "<td noWrap>" );
				page.RenderLinkPerson( w, dv[ i ][ "КодЛица2" ].ToString() );
				w.Write( dv[ i ][ "Заказчик" ].ToString() );
				page.RenderLinkEnd( w );
				w.Write( "</td>" );
				w.Write( "<td>&nbsp;</td>" );
				w.Write( "<td noWrap align='right'><b>" );
				V3.Page.RenderNumber( w, Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str( (decimal) dt.Compute( "SUM(Всего)", "КодДокумента=" + dv[ i ][ "КодДокумента" ] ), 2 ), 2 );
				w.Write( "</b></td>" );
				w.Write( "<td noWrap>" );
				w.Write( dv[ i ][ "Валюта" ].ToString() );
				w.Write( "</td>" );
				w.Write( "</tr>" );
				dvUsl.RowFilter = "КодДокумента=" + dv[ i ][ "КодДокумента" ].ToString();
				dvUsl.Sort = "Порядок";

				for( int j = 0; j < dvUsl.Count; j++ )
				{
					w.Write( "<tr>" );
					w.Write( "<td colspan=3 style='PADDING-LEFT:50px;'>" );
					page.RenderLinkResource( w, dvUsl[ j ][ "КодУслуги" ].ToString() );
					w.Write( dvUsl[ j ][ "Услуга" ].ToString() );
					page.RenderLinkEnd( w );
					w.Write( "</td>" );
					w.Write( "<td noWrap align='right'>" );
					V3.Page.RenderNumber( w,  Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str( (decimal) dvUsl[ j ][ "ЦенаБезНДС" ], 2 ), 2 );
					w.Write( "</td>" );
					w.Write( "<td align='right'>" );
					V3.Page.RenderNumber( w,  Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str( (decimal) dvUsl[ j ][ "Всего" ], 2 ), 2 );
					w.Write( "</td>" );
					w.Write( "<td>&nbsp;</td>" );
					w.Write( "</tr>" );
				}
			}

			w.Write( "</table>" );
		}


		private DataTable GetUslDocs( out bool fl, out string exString )
		{
			exString = "";
			DataTable dt = new DataTable( "USL" );

			try
			{
				SqlCommand cmd = new SqlCommand( FQuery.UslQuery );
				cmd.Parameters.Add( "@КодУчасткаОтправкиВагона", _ID );
				Env.Docs.Find( cmd, dt );
			}
			catch( Exception ex )
			{
				Kesco.Lib.Log.Logger.WriteEx( ex );

				exString = ex.Message;
				fl = false;
				return dt;
			}
			fl = true;
			return dt;
		}

		#endregion

		static DeliveryPosition()
		{
			defaultMapping = new StringDictionary();

			defaultMapping.Add( "КодУчасткаОтправкиВагона", "id" );
			defaultMapping.Add( "КодОтправкиВагона", "deliveryId" );
			defaultMapping.Add( "НомерВагона", "numVagon" );
			defaultMapping.Add( "НомерДокумента", "numDoc" );
			defaultMapping.Add( "ДатаОтправления", "dateDep" );
			defaultMapping.Add( "КодТУзлаОтправления", "depTuId" );
			defaultMapping.Add( "КодТУзлаНазначения", "desTuId" );
			defaultMapping.Add( "КодРесурса", "resource" );
			defaultMapping.Add( "Количество", "kolichestvo" );
			defaultMapping.Add( "КодЕдиницыИзмерения", "unit" );
			defaultMapping.Add( "Изменил", "change" );
			defaultMapping.Add( "Изменено", "changed" );
			//defaultMapping.Add( "КодДокумента", "docId" );
		}


		public static string GetAdvDeliveryPositionInfo(V3.Page page, string _numDoc)
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			System.IO.StringWriter wRw = new System.IO.StringWriter();
			string sql = string.Format(@"
DECLARE @КодЖДНакладной int, @КодЖДРеестра int

IF object_id('tempdb..#Tbl') IS NOT NULL DROP TABLE #Tbl
CREATE TABLE #Tbl(КодСвязанногоДокумента int, КодТипаДокумента int,
			 ТипДокумента nvarchar(100), НомерДокумента nvarchar(50), ДатаДокумента datetime)

	INSERT #Tbl(КодСвязанногоДокумента, КодТипаДокумента)
	SELECT КодДокумента, КодТипаДокумента FROM vwДокументы (nolock) WHERE КодТипаДокумента={1} AND НомерДокумента={0}
	IF @@ROWCOUNT = 0 GOTO Sel

	SET @КодЖДНакладной = (SELECT TOP 1 КодСвязанногоДокумента FROM #Tbl)

	INSERT #Tbl (КодСвязанногоДокумента)
	SELECT CASE WHEN КодДокументаОснования=@КодЖДНакладной THEN КодДокументаВытекающего ELSE КодДокументаОснования END КодСвязанногоДокумента
	FROM vwСвязиДокументов Связи (nolock)
	WHERE @КодЖДНакладной IN (КодДокументаОснования, КодДокументаВытекающего)

	UPDATE #Tbl
	SET	КодТипаДокумента = vwДокументы.КодТипаДокумента,
		НомерДокумента = vwДокументы.НомерДокумента,
		ДатаДокумента = vwДокументы.ДатаДокумента
	FROM #Tbl
		INNER JOIN vwДокументы (nolock) ON #Tbl.КодСвязанногоДокумента=vwДокументы.КодДокумента

	SET @КодЖДРеестра = ISNULL((SELECT TOP 1 КодСвязанногоДокумента FROM #Tbl WHERE КодТипаДокумента={2}),0)
	IF @КодЖДРеестра IS NULL GOTO Sel

	INSERT #Tbl (КодСвязанногоДокумента)
	SELECT CASE WHEN КодДокументаОснования=@КодЖДРеестра THEN КодДокументаВытекающего ELSE КодДокументаОснования END КодСвязанногоДокумента
	FROM vwСвязиДокументов Связи (nolock)
	WHERE @КодЖДРеестра IN (КодДокументаОснования, КодДокументаВытекающего)


	UPDATE #Tbl
	SET КодТипаДокумента = vwДокументы.КодТипаДокумента,
		НомерДокумента = vwДокументы.НомерДокумента,
		ДатаДокумента = vwДокументы.ДатаДокумента
	FROM #Tbl
		INNER JOIN vwДокументы (nolock) ON #Tbl.КодСвязанногоДокумента=vwДокументы.КодДокумента
	WHERE #Tbl.КодТипаДокумента IS NULL

Sel:
	UPDATE #Tbl
	SET ТипДокумента = ТипыДокументов.ТипДокумента
	FROM #Tbl
		INNER JOIN ТипыДокументов (nolock) ON #Tbl.КодТипаДокумента=ТипыДокументов.КодТипаДокумента

	SELECT DISTINCT * FROM #Tbl
	IF object_id('tempdb..#Tbl') IS NOT NULL DROP TABLE #Tbl",Entity.GetSqlLiteral(_numDoc),Kesco.Lib.Web.DocTypes.DocType._RWNakladnaya,Kesco.Lib.Web.DocTypes.DocType._RWReestr);

			string sqlDocType=@"
SELECT Child.КодТипаДокумента FROM ТипыДокументов Parent
		INNER JOIN ТипыДокументов Child ON Parent.L<=Child.L AND Parent.R>=Child.R
WHERE Parent.КодТипаДокумента =2039 AND Child.ТипДокумента IS NOT NULL";


			DataTable dt=new DataTable("AdvInfo");
			DataTable dtDog = new DataTable();
			DataView dv=new DataView();
			StringCollection col=new StringCollection();
			bool fl=false;
			bool nkl = true;

			Env.Docs.Find( sql, dt);
			dv.Table=dt;
			dv.Sort="ДатаДокумента";

			w.Write("<fieldset style='WIDTH: 100%; BACKGROUND-COLOR:white;' >");
			w.Write("<legend><p>Связанные документы</p></legend>");

			Env.Docs.Find( sqlDocType, dtDog);

			for(int i=0; i<dtDog.Rows.Count; i++)
				col.Add(dtDog.Rows[i][0].ToString());

			dv.RowFilter="КодТипаДокумента IN (" +  Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col) + ")";
			fl=dv.Count>0;
			GetDocs(page, w, dv);

			if (dv.Count>0) w.Write("<hr size=1 width='100%'/>");

			dv.RowFilter="КодТипаДокумента=" + Kesco.Lib.Web.DocTypes.DocType._ZVKBuy;
			if (!fl) fl=dv.Count>0;
			GetDocs(page, w, dv);

			dv.RowFilter="КодТипаДокумента=" + Kesco.Lib.Web.DocTypes.DocType._ZVK;
			if (!fl) fl=dv.Count>0;
			GetDocs(page, w, dv);

			dv.RowFilter="КодТипаДокумента=" + Kesco.Lib.Web.DocTypes.DocType._ZVKShipment;
			if (!fl) fl=dv.Count>0;
			GetDocs(page, w, dv);

			if (dv.Count>0) w.Write("<hr size=1 width='100%'/>");

			dv.RowFilter="КодТипаДокумента=" + Kesco.Lib.Web.DocTypes.DocType._RWNakladnaya + " AND НомерДокумента='" + _numDoc + "'";
			if (!fl) fl=dv.Count>0;
			if (dv.Count > 0) GetDocs(page, w, dv, true);
			else nkl = false;

			dv.RowFilter="КодТипаДокумента=" + Kesco.Lib.Web.DocTypes.DocType._RWReestr;
			if (!fl) fl=dv.Count>0;
			GetDocs(page, w, dv);

			if (!fl)
				w.Write("<img src='/styles/warning.gif' border=0>&nbsp;Связанных документов нет или они не доступны!");

			w.Write("</fieldset>");

			if (!nkl && _numDoc.Length>0)
				wRw.Write("ЖД накладная:&nbsp;" + _numDoc + "<br/><br/>");

			wRw.Write(w.ToString());

			return wRw.ToString();
		}

		private static void GetDocs(V3.Page page, System.IO.StringWriter w, DataView dv)
		{
			GetDocs(page, w, dv, false);
		}
		private static void GetDocs(V3.Page page, System.IO.StringWriter w, DataView dv, bool rwn)
		{
			for(int i=0; i<dv.Count; i++)
			{
				page.RenderLinkDoc(w,dv[i]["КодСвязанногоДокумента"].ToString()) ;
				if (rwn) w.Write("<b>") ;

				w.Write("{0} {1} {2}",
					dv[i]["ТипДокумента"],
					dv[i]["НомерДокумента"].ToString().Equals("")?"":" № " + dv[i]["НомерДокумента"].ToString(),
					dv[i]["ДатаДокумента"].Equals(DBNull.Value)?"":" от " + System.Convert.ToDateTime(dv[i]["ДатаДокумента"]).ToString("dd.MM.yyyy")
					);
				if (rwn) w.Write("</b>") ;
				page.RenderLinkEnd(w);
				w.Write("<br/>");
				if (!rwn) continue;

				RWNakladnaya r=new RWNakladnaya(dv[i]["КодСвязанногоДокумента"].ToString());
				if (r.DataUnavailable) continue;

				if (r._Vendor.Length > 0)	RenderPerson(page, w, r.VendorField.Name, r._Vendor, r.Vendor);
				if (r._Customer.Length > 0) RenderPerson(page, w, r.CustomerField.Name, r._Customer, r.Customer);
				if (r._GOPerson.Length > 0) RenderPerson(page, w, r.GOPersonField.Name, r._GOPerson, r.GOPerson);
				if (r._GPPerson.Length > 0) RenderPerson(page, w, r.GPPersonField.Name, r._GPPerson, r.GPPerson);
			}
		}

		static void RenderPerson(V3.Page page, System.IO.StringWriter w, string _f, string _pid, V2.Person p)
		{
			w.Write("<span style='PADDING-LEFT:15px'><nobr>") ;
				w.Write("{0}:&nbsp;", _f);
				page.RenderLinkPerson(w, _pid);
					if (p.Unavailable)
						w.Write("#" + _pid);
					else
						w.Write(p._Name);
				page.RenderLinkEnd(w);
			w.Write("</nobr></span>") ;
			w.Write("<br/>");
		}

		public DeliveryPosition( string id ) : base( id, "DeliveryPosition", Env.Docs )
		{
		}

	}
}