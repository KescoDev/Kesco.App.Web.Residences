using System;
using System.Collections.Specialized;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Deliveries;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Shipment;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Persons;
using Kesco.Lib.Web.DataObjectModel.Web.V3;
using Area = Kesco.Lib.Web.DataObjectModel.Business.V2.Corporate.Area;
using Resource = Kesco.Lib.Web.DataObjectModel.Business.V2.Resources.Resource;
using Unit = Kesco.Lib.Web.DataObjectModel.Business.V2.Resources.Unit;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.MRIS
{
	public class MRIS : Kesco.Lib.Web.Entities.Entity
	{
		private static StringDictionary defaultMapping;

		public static StringDictionary DefaultMapping
		{
			get { return defaultMapping; }
		}

		public string _Document
		{
			get { return GetProp( "document" ); }
			set { SetProp( "document", value ); }
		}

		public string _DocumentType
		{
			get
			{
				if( !props.ContainsKey( "idt" ) )
				{
					props[ "idt" ] = ( _Document.Length > 0 ) ? Document._Type : "";
				}
				return props[ "idt" ];
			}
			set { props[ "idt" ] = value; }
		}

		public string _ResourceRus
		{
			get { return GetProp( "resourcerus" ); }
			set { SetProp( "resourcerus", value ); }
		}

		public string _ResourceLat
		{
			get { return GetProp( "resourcelat" ); }
			set { SetProp( "resourcelat", value ); }
		}

		public string _SkladFrom
		{
			get { return GetProp( "skladfrom" ); }
			set { SetProp( "skladfrom", value ); }
		}

		public string _SkladTo
		{
			get { return GetProp( "skladto" ); }
			set { SetProp( "skladto", value ); }
		}

		//mcoef
		//mbrutto
		public string _Resource
		{
			get { return GetProp( "resource" ); }
			set { SetProp( "resource", value ); }
		}
		/// <summary>
		/// Родительский ресурс - нужен при заведении ТТН для ОАО Сланцы
		/// </summary>
		public string _ResourceParent
		{
			get { return GetProp( "resp" ); }
			set { SetProp( "resp", value ); }
		}


		public string _GTD
		{
			get { return GetProp( "gtd" ); }
			set { SetProp( "gtd", value ); }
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

		public string _MCoef
		{
			get { return GetProp( "mcoef" ); }
			set { SetProp( "mcoef", value ); }
		}

		public string _Upakovka
		{
			get { return GetProp( "upk" ); }
			set { SetProp( "upk", value ); }
		}

		//public string _MBrutto			{get{return GetProp("mbrutto");} set{ SetProp("mbrutto",value);}}

		public string _Order
		{
			get { return GetProp( "order" ); }
			set { SetProp( "order", value ); }
		}

		public string _TypeTransaction
		{
			get { return GetProp( "ttr" ); }
			set { SetProp( "ttr", value ); }
		}

		public string _Country
		{
			get { return GetProp( "country" ); }
			set { SetProp( "country", value ); }
		}

		public string _Delivery
		{
			get { return GetProp( "shipment" ); }
			set { SetProp( "shipment", value ); }
		}

		public Corporate.Area Country
		{
			get { return _Country.Length == 0 ? null : new Corporate.Area( _Country ); }
		}

		public Doc Document
		{
			get { return _Document.Length == 0 ? null : new Doc( _Document ); }
		}

		public Sklad2 SkladFrom
		{
			get { return _SkladFrom.Length == 0 ? null : new Sklad2( _SkladFrom ); }
		}

		public Sklad2 SkladTo
		{
			get { return _SkladTo.Length == 0 ? null : new Sklad2( _SkladTo ); }
		}

		public TypeTransaction TypeTransaction
		{
			get { return _TypeTransaction.Length == 0 ? null : new TypeTransaction( _TypeTransaction ); }
		}

		public Doc GTD
		{
			get { return _GTD.Length == 0 ? null : new Doc( _GTD ); }
		}

		public Resources.Resource Resource
		{
			get
			{
				return _Resource.Length == 0 ? null : new Resources.Resource( _Resource );
			}
		}

		public Resources.Resource ResourceParent
		{
			get
			{
				return _ResourceParent.Length == 0 ? null : new Resources.Resource( _ResourceParent );
			}
		}

		public Delivery Delivery
		{
			get { return _Delivery.Length == 0 ? null : new Delivery( _Delivery ); }
		}

		public double Kolichestvo
		{
			get { return Kesco.Lib.Web.ConvertExtention.Convert.Str2Double( _Kolichestvo, 0d ); }
		}

		public double KolichestvoUpakovka
		{
			get
			{
				if( _Upakovka.Length == 0 || _Resource.Length == 0 || _Unit.Length == 0 ) return 0d;
				return Kolichestvo / Resource.ConvertionCoefficient( Unit, Upakovka.Unit );
			}
		}

		public Resources.Unit Unit
		{
			get { return _Unit.Length == 0 ? null : new Resources.Unit( _Unit ); }
		}

		public Resources.Unit UnitEx
		{
			get { return _UnitEx.Length == 0 ? null : new Resources.Unit( _UnitEx ); }
		}

		public string _UnitEx
		{
			get
			{
				string _ret = "";
				if( _Unit.Length > 0 /*&& _MCoef.Length>0*/ )
					if( _Resource.Length > 0 )
					{
						Resources.Resource r = new Resources.Resource( _Resource );
						if( r._Unit.Equals( _Unit ) )
							_ret = Resources.Unit.SysIdOsnUnit;
						else
							foreach( Resources.Resource.RcExUnit u in r.ExUnits )
								if( /*u._Coef.Equals(_MCoef) &&*/ u._Unit.Equals( _Unit ) )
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
						//_MCoef = "1";
					}
					else
					{
						Resources.Resource.RcExUnit rex = new Resources.Resource.RcExUnit( value );
						_Unit = rex._Unit;
						//_MCoef = rex._Coef;
					}
				}
			}
		}

		public Resources.Resource.RcExUnit Upakovka
		{
			get { return _Upakovka.Length == 0 ? null : new Resources.Resource.RcExUnit( _Upakovka ); }
		}

		public int Order
		{
			get { return int.Parse( _Order ); }
		}


		/// <summary>
		/// Дата перемещения
		/// </summary>
		public string _DateMove
		{
			get { return GetProp( "datemove" ); }
			set { SetProp( "datemove", value ); }
		}
		/// <summary>
		/// Дата перемещения
		/// </summary>
		public DateTime DateMove
		{
			get { return Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime( _DateMove, DateTime.MinValue ); }
			set { _DateMove = Kesco.Lib.Web.ConvertExtention.Convert.DateTime2Str( value ); }
		}


		public string _RWVagons
		{
			get { return GetProp( "vagons", new Kesco.Lib.Web.Entities.LoadDelegate( LoadVagons ) ); }
			set { SetProp( "vagons", value ); }
		}

		public string _RWVagonsOriginal
		{
			get { return props.ContainsKey( "vagons" ) ? props[ "vagons" ] : ""; }
		}

		public RWVagon[] RWVagons
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _RWVagons );
				RWVagon[] arr = new RWVagon[col.Count];
				for( int i = 0; i < col.Count; i++ ) arr[ i ] = new RWVagon( col[ i ] );
				return arr;
			}
		}


		public void LoadVagons()
		{
			DataTable dt = new DataTable();
			Env.Docs.Find( "SELECT * FROM ЖДВагоны WHERE КодДвиженияНаСкладе=" + _ID, dt );

			RWVagon rwv;
			StringCollection col = new StringCollection();

			for( int i = 0; i < dt.Rows.Count; i++ )
			{
				rwv = new RWVagon( dt.Rows[ i ][ "КодЖДВагона" ].ToString() );
				rwv.Populate( dt.Rows[ i ], RWVagon.DefaultMapping );
				col.Add( rwv._ID );
			}

			props[ "vagons" ] = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str( col );
		}


		public void RenderDetails( TextWriter w, int colspan1, int colspan2, string _w2, string _w3, bool advTD )
		{
			RenderDetails( w, "", colspan1, colspan2, 0, _w2, _w3, advTD, false );
		}


		public void RenderDetails( TextWriter w, string _bc, int colspan1, int colspan2, int colspan3, string _w2, string _w3, bool advTD, bool lastTD )
		{
			Page page = Page.GetFromContext();
			int scale = 3;
			double coef = 1;
			string _resUnit = "";

			if( _Resource.Length > 0 && !Resource.Unavailable && _Unit.Length > 0 && !Unit.Unavailable )
			{
				scale = Resource.GetScale4Unit( _Unit, scale );
				if( Resource._Unit.Length > 0 && !Resource.Unit.Unavailable )
				{
					coef = Resource.ConvertionCoefficient( Resource.Unit, Unit );
					_resUnit = Resource._Unit;
				}
			}

			foreach( Nabor nabor in this.Nabors )
			{
				w.Write( "<tr>" );

				if( advTD ) w.Write( "<td colspan={0}>&nbsp;</td>", colspan1.ToString() );

				w.Write( "<td align='right' colspan={0} ", colspan2.ToString() );
				if( _w2.Length > 0 ) w.Write( " width='{0}'", _w2 );
				if( _bc.Length > 0 ) w.Write( " style='BACKGROUND-COLOR:{0};'", _bc );
				w.Write( ">" );

				if( nabor.MoveTo.Unavailable ) //Если документ не доступен, то не доступна и позиция документа, поэтому выводим код позиции а не код документа
					w.Write( "#" + nabor._MoveTo + " (код позиции документа)" );
				else
				{
					page.RenderLinkDoc( w, nabor.MoveTo._Document );
					w.Write( nabor.MoveTo.Document.FullName );
					page.RenderLinkEnd( w );
				}

				w.Write( "</td>" );

				w.Write( "<td align='right' " );
				if( _w2.Length > 0 ) w.Write( " width='{0}'", _w2 );
				if( _bc.Length > 0 ) w.Write( " style='BACKGROUND-COLOR:{0};'", _bc );
				w.Write( ">" );

				if( _Unit.Equals( _resUnit ) || nabor._Kolichestvo.Length == 0 )
					Page.RenderNumber( w, nabor._Kolichestvo, scale );
				else
					Page.RenderNumber( w, Kesco.Lib.Web.ConvertExtention.Convert.Double2Str( nabor.Kolichestvo / coef, scale ), scale );

				w.Write( "</td>" );

				if( lastTD ) w.Write( "<td colspan={0}>&nbsp;</td>", colspan3.ToString() );

				w.Write( "</tr>" );
			}
		}

		#region Наборы

		public string _Nabors
		{
			get { return GetProp( "nabors", new Kesco.Lib.Web.Entities.LoadDelegate( LoadNabors ) ); }
			set { SetProp( "nabors", value ); }
		}

		public Nabor[] Nabors
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _Nabors );
				Nabor[] arr = new Nabor[col.Count];
				for( int i = 0; i < col.Count; i++ ) arr[ i ] = new Nabor( col[ i ] );
				return arr;
			}
		}

		public string _NaborsOriginal
		{
			get { return props.ContainsKey( "nabors" ) ? props[ "nabors" ] : ""; }
		}


		public void LoadNabors()
		{
			DataTable dt = new DataTable();
			Env.Docs.Find( "SELECT * FROM Наборы WHERE КодДвиженияСоСклада=" + _ID, dt );

			Nabor n;
			StringCollection col = new StringCollection();

			for( int i = 0; i < dt.Rows.Count; i++ )
			{
				n = new Nabor( dt.Rows[ i ][ "КодНабора" ].ToString() );
				n.Populate( dt.Rows[ i ], Nabor.DefaultMapping );
				col.Add( n._ID );
			}

			props[ "nabors" ] = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str( col );

		}

		#endregion

		#region НаборыРасход

		public string _NaborsRashod
		{
			get { return GetProp( "naborsR", new Kesco.Lib.Web.Entities.LoadDelegate( LoadNaborsRashod ) ); }
			set { SetProp( "naborsR", value ); }
		}

		public Nabor[] NaborsRashod
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _NaborsRashod );
				Nabor[] arr = new Nabor[col.Count];
				for( int i = 0; i < col.Count; i++ ) arr[ i ] = new Nabor( col[ i ] );
				return arr;
			}
		}


		public void LoadNaborsRashod()
		{
			DataTable dt = new DataTable();
			Env.Docs.Find( "SELECT * FROM Наборы WHERE КодДвиженияНаСклад=" + _ID, dt );

			Nabor n;
			StringCollection col = new StringCollection();

			for( int i = 0; i < dt.Rows.Count; i++ )
			{
				n = new Nabor( dt.Rows[ i ][ "КодНабора" ].ToString() );
				n.Populate( dt.Rows[ i ], Nabor.DefaultMapping );
				col.Add( n._ID );
			}

			props[ "naborsR" ] = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str( col );

		}

		#endregion

		public override void Load()
		{
			DataTable dt = new DataTable();
			Env.Docs.Find( "SELECT * FROM vwДвиженияНаСкладах (nolock) WHERE КодДвиженияНаСкладе=" + _ID, dt );
			if( dt.Rows.Count == 1 ) Populate( dt.Rows[ 0 ], defaultMapping );
			else props[ "unavailable" ] = "1";
		}


		public void CopyTo( MRIS dst )
		{
			dst._Document = _Document;
			dst._Document = _Document;
			dst._TypeTransaction = _TypeTransaction;
			dst._SkladFrom = _SkladFrom;
			dst._SkladTo = _SkladTo;
			dst._Resource = _Resource;
			dst._Kolichestvo = _Kolichestvo;
			dst._Unit = _Unit;

			dst._Country = _Country;
			dst._GTD = _GTD;
			dst._Order = _Order;
		}


		static MRIS()
		{
			defaultMapping = new StringDictionary();
			defaultMapping.Add( "КодДвиженияНаСкладе", "id" );
			defaultMapping.Add( "КодДокумента", "document" );
			defaultMapping.Add( "ТипТранзакции", "ttr" );
			defaultMapping.Add( "КодСкладаОтправителя", "skladfrom" );
			defaultMapping.Add( "КодСкладаПолучателя", "skladto" );
			defaultMapping.Add( "КодРесурса", "resource" );
			defaultMapping.Add( "Количество", "kolichestvo" );
			defaultMapping.Add( "КодЕдиницыИзмерения", "unit" );
			defaultMapping.Add( "Коэффициент", "mcoef" );
			defaultMapping.Add( "КодУпаковки", "upk" );
			//defaultMapping.Add("МассаБрутто","mbrutto");
			defaultMapping.Add( "РесурсРус", "resourcerus" );
			defaultMapping.Add( "РесурсЛат", "resourcelat" );
			defaultMapping.Add( "ЦенаБезНДС", "costoutnds" );
			defaultMapping.Add( "КодСтавкиНДС", "stavkands" );
			defaultMapping.Add( "Акциз", "aktsiz" );
			defaultMapping.Add( "СуммаНДС", "summands" );
			defaultMapping.Add( "СуммаБезНДС", "summaoutnds" );
			defaultMapping.Add( "Всего", "vsego" );
			defaultMapping.Add( "КодСтраныПроисхождения", "country" );
			defaultMapping.Add( "КодТаможеннойДекларации", "gtd" );
			defaultMapping.Add( "Порядок", "order" );
			defaultMapping.Add( "КодОтправкиВагона", "shipment" );
			defaultMapping.Add( "ДатаДвижения", "datemove" );
		}


		public MRIS( string id ) : base( id, "MRIS", Env.Docs )
		{
		}


		public static DataTable GetOstatkiSklad( int IdResOwner, int IdPlace, int IdRes, int IdUnit )
		{
			DataTable dt = new DataTable( "dt" );
			SqlCommand cmd = new SqlCommand( "sp_СостояниеНаСкладах" );
			cmd.CommandType = CommandType.StoredProcedure;
			cmd.Parameters.Add( "@КодРесурса", IdRes );
			cmd.Parameters.Add( "@КодВладельцаРесурса", IdResOwner );
			cmd.Parameters.Add( "@КодМестаХранения", IdPlace );
			cmd.Parameters.Add( "@КодЕдиницыИзмерения", IdUnit );
			Env.Docs.Find( cmd, dt );

			return dt;
		}


		public static DataTable GetOstatkiPlace( int IdResOwner, int IdRes, int IdUnit )
		{
			DataTable dt = new DataTable( "dt" );
			SqlCommand cmd = new SqlCommand( "sp_СостояниеНаМестахХранения" );
			cmd.CommandType = CommandType.StoredProcedure;
			cmd.Parameters.Add( "@КодРесурса", IdRes );
			cmd.Parameters.Add( "@КодВладельцаРесурса", IdResOwner );
			cmd.Parameters.Add( "@КодЕдиницыИзмерения", IdUnit );
			Env.Docs.Find( cmd, dt );

			return dt;
		}


		public static DataTable GetOstatkiDoc( int IdSklad, bool Type, int IdRes, int IdUnit, int IdDoc, DateTime date )
		{
			DataTable dt = new DataTable( "dt" );
			DataColumn pk=dt.Columns.Add("КодДвиженияНаСкладе",typeof(int));
			dt.Columns.Add("ТипТранзакции",typeof(int));
			dt.Columns.Add("КодДокумента",typeof(int));
			dt.Columns.Add("КодОтправкиВагона",typeof(int));
			dt.Columns.Add("ОтправкаВагона",typeof(string));
			dt.Columns.Add("ТипПодписи",typeof(int));
			dt.Columns.Add("Приход",typeof(decimal));
			dt.Columns.Add("Факт",typeof(decimal));
			dt.Columns.Add("Расчет",typeof(decimal));
			dt.Constraints.Add("pk",pk,true);

			SqlCommand cmd = new SqlCommand( "sp_ОстаткиДляНабора" );
			cmd.CommandType = CommandType.StoredProcedure;
			cmd.Parameters.Add( "@КодРесурса", IdRes );
			cmd.Parameters.Add( "@КодСклада", IdSklad );
			cmd.Parameters.Add( "@КодЕдиницыИзмерения", IdUnit );
			cmd.Parameters.Add( "@Дата", date );
			cmd.Parameters.Add( "@ТипНабора", Type );
			if( IdDoc > 0 )
				cmd.Parameters.Add( "@КодДокумента", IdDoc );
			Env.Docs.Find( cmd, dt );

			return dt;
		}


		public static decimal GetOstatokRaschet( int IdSklad, int IdRes, int IdUnit, int IdDv, DateTime date )
		{
			DataTable dt = GetOstatkiDoc( IdSklad, false, IdRes, IdUnit, IdDv, date );
			if( dt.Rows.Count != 0 ) return (decimal) (double) dt.Compute( "Sum(Расчет)", "" );
			return 0M;
		}


		public static DataTable GetOstatkiTypeTran( int IdResOwner, int IdSklad, int IdRes, int IdUnit )
		{
			DataTable dt = new DataTable();
			string q = string.Format( "SELECT ТипТранзакции,Количество FROM fn_РасчетноеСостояниеНаСкладах({0},{1},{2}) WHERE КодСклада={3}", IdResOwner.ToString(), IdRes.ToString(), IdUnit.ToString(), IdSklad.ToString() );
			Env.Docs.Find( q, dt );
			return dt;
		}


		#region Сохранение наборов

		private void RenderCmdTextSaveNabors( StringWriter w )
		{
			StringCollection del = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( this._NaborsOriginal ); //deleted (по аналогии с тригерами)
			StringCollection ins = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( this._Nabors ); //inserted

			foreach( string _pos in del )
				if( !ins.Contains( _pos ) )
					RenderCmdTextSaveNaborDelete( w, _pos );

			foreach( string _pos in ins )
				if( del.Contains( _pos ) ) RenderCmdTextSaveNaborUpdate( w, _pos );
				else RenderCmdTextSaveNaborInsert( w, _pos );

		}


		private void RenderCmdTextSaveNaborInsert( StringWriter w, string _Nabor )
		{
			int n = 0;
			int colpos = -1;
			int pos = w.GetStringBuilder().Length;

			w.Write( "\nINSERT Наборы(" );
			colpos = w.GetStringBuilder().Length;
			w.Write( "\n)VALUES(" );
			RenderCmdTextSaveNaborInsertUpdateParameters( w, ref colpos, ref n, _Nabor );
			w.Write( ")" );
			RenderCmdTextOnError( w );

			if( n > 0 ) modifiedCounter += n;
			else w.GetStringBuilder().Length = pos;

		}


		private void RenderCmdTextSaveNaborUpdate( StringWriter w, string _Nabor )
		{
			int n = 0;
			int colpos = -1;
			int pos = w.GetStringBuilder().Length;

			w.Write( "\nUPDATE Наборы SET" );
			RenderCmdTextSaveNaborInsertUpdateParameters( w, ref colpos, ref n, _Nabor );
			w.Write( "\nWHERE КодНабора=" + _Nabor );
			RenderCmdTextOnError( w );
			if( n == 0 ) w.GetStringBuilder().Length = pos; //отменяем чего записали
			else modifiedCounter += n;
		}


		private void RenderCmdTextSaveNaborDelete( StringWriter w, string _Nabor )
		{
			if( this._ID.Length > 0 )
			{
				w.Write( "\nSET @moveID=" + this._ID );
				w.Write( "\nDELETE Наборы WHERE КодДвиженияСоСклада=@moveID" );
			}
			else
				w.Write( "\nDELETE Наборы WHERE КодНабора=" + _Nabor );
			RenderCmdTextOnError( w );
			modifiedCounter++;
		}


		private void RenderCmdTextSaveNaborInsertUpdateParameters( StringWriter w, ref int colpos, ref int n, string _Nabor )
		{
			Nabor Nabor = new Nabor( _Nabor );
			Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();

			RenderCmdTextParameter( w, ref colpos, ref n, "КодДвиженияСоСклада", "@moveID" );
			if( Nabor.IsPropModified( "moveto" ) ) RenderCmdTextParameter( w, ref colpos, ref n, "КодДвиженияНаСклад", Nabor._MoveTo );
			//if(Nabor.IsPropModified("movefrom"))		RenderCmdTextParameter(w,ref colpos,ref n,	"КодДвиженияСоСклада",Nabor._MoveFrom);
			if( Nabor.IsPropModified( "kol" ) ) RenderCmdTextParameter( w, ref colpos, ref n, "Количество", Nabor._Kolichestvo );

			RenderCmdTextParameter( w, ref colpos, ref n, "Изменил", p._CurrentEmployee ); //добавляем всегда
			RenderCmdTextParameter( w, ref colpos, ref n, "Изменено", "GetUTCDate()" ); //добавляем всегда

			n -= 3;
		}

		#endregion

		public static double GetRezerv( int IdRes, int IdPlace )
		{
			SqlConnection conn = new SqlConnection();
			SqlCommand cm = new SqlCommand( "SELECT Количество FROM vwЗарезервировано WHERE КодМестаХранения=@КодМестаХранения AND КодРесурса=@КодРесурса", conn );
			cm.Parameters.Add( "@КодМестаХранения", IdPlace );
			cm.Parameters.Add( "@КодРесурса", IdRes );
			double rezult = 0d;
			try
			{
				conn.ConnectionString = Env.Docs.ConnectionString;
				conn.Open();
				object rez = cm.ExecuteScalar();
				if( rez != DBNull.Value )
					rezult = (double) rez;
			}
			catch( Exception ex )
			{
				throw new Kesco.Lib.Log.DetailedException( ex.Message, ex, cm );
			}
			finally
			{
				conn.Close();
				conn.Dispose();
			}

			return rezult;
		}


		public static void GetDebit( int IdSklad, int IdRes, int IdUnit, int IdDoc, DateTime date, out decimal Fakt, out decimal Raschet )
		{
			SqlConnection conn = new SqlConnection();
			SqlCommand cm = new SqlCommand( "sp_РасходыБезНаборов", conn );
			cm.Parameters.Add( "@КодСклада", IdSklad );
			cm.Parameters.Add( "@КодРесурса", IdRes );
			cm.Parameters.Add( "@КодЕдиницыИзмерения", IdUnit );
			cm.Parameters.Add( "@Дата", date );
			if( IdDoc != -1 )
				cm.Parameters.Add( "@КодДокумента", IdDoc );

			SqlParameter pFakt = cm.Parameters.Add( "@Факт", SqlDbType.Float );
			pFakt.Direction = ParameterDirection.Output;

			SqlParameter pRaschet = cm.Parameters.Add( "@Расчет", SqlDbType.Float );
			pRaschet.Direction = ParameterDirection.Output;

			cm.CommandType = CommandType.StoredProcedure;

			try
			{
				conn.ConnectionString = Env.Docs.ConnectionString;
				conn.Open();
				cm.ExecuteNonQuery();
			}
			catch( Exception ex )
			{
				throw new Kesco.Lib.Log.DetailedException( ex.Message, ex, cm );
			}
			finally
			{
				conn.Close();
				conn.Dispose();
			}

			if(pFakt.Value==DBNull.Value)
				Fakt = 0m;
			else
				Fakt = (decimal) (double) pFakt.Value;

			if(pRaschet.Value==DBNull.Value)
				Raschet = 0m;
			else
				Raschet = (decimal) (double) pRaschet.Value;
		}


		public static decimal GetKolichestvoMest( string _docID )
		{
			decimal ret = 0M;
			DataTable dt = new DataTable();
			Env.Docs.Find( @"
SELECT КодДокумента, КоличествоМест=SUM(CASE WHEN ДНС.КодУпаковки IS NULL THEN 0
		ELSE -1*floor(-1*Количество*Справочники.dbo.fn_UnitConverter(ДНС.КодРесурса,ДНС.КодЕдиницыИзмерения,ДопЕд.КодЕдиницыИзмерения))
		END)
FROM vwДвиженияНаСкладах ДНС
	LEFT JOIN Справочники.dbo.ЕдиницыИзмеренияДополнительные ДопЕд ON КодУпаковки=ДопЕд.КодЕдиницыИзмеренияДополнительной
WHERE КодДокумента=" + _docID + @"
GROUP BY КодДокумента", dt );
			if( dt.Rows.Count > 0 )
				return Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal( dt.Rows[ 0 ][ "КоличествоМест" ].ToString() );

			return ret;
		}
	}


	public class TypeTransaction : Kesco.Lib.Web.Entities.Entity
	{
		private static StringDictionary defaultMapping;

		public static StringDictionary DefaultMapping
		{
			get { return defaultMapping; }
		}


		public string _Name
		{
			get { return GetProp( "name" ); }
			set { SetProp( "name", value ); }
		}


		public TypeTransaction( string id ) : base( id, "TypeTran", Env.Docs )
		{
		}


		static TypeTransaction()
		{
			defaultMapping = new StringDictionary();
			defaultMapping.Add( "КодТипаТранзакции", "id" );
			defaultMapping.Add( "ТипТранзакции", "name" );
		}


		public override void Load()
		{
			DataTable dt = new DataTable();
			Env.Docs.Find( "SELECT * FROM ТипыТранзакций WHERE КодТипаТранзакции=" + _ID, dt );
			if( dt.Rows.Count == 1 ) Populate( dt.Rows[ 0 ], defaultMapping );
			else props[ "unavailable" ] = "1";
		}

	}


	public class Nabor : Kesco.Lib.Web.Entities.Entity
	{
		private static StringDictionary defaultMapping;

		public static StringDictionary DefaultMapping
		{
			get { return defaultMapping; }
		}


		public string _Kolichestvo
		{
			get { return GetProp( "kol" ); }
			set { SetProp( "kol", value ); }
		}

		public double Kolichestvo
		{
			get { return _Kolichestvo.Length == 0 ? 0 :Kesco.Lib.Web.ConvertExtention.Convert.Str2Double( _Kolichestvo ); }
		}

		public string _MoveTo
		{
			get { return GetProp( "moveto" ); }
			set { SetProp( "moveto", value ); }
		}

		public MRIS MoveTo
		{
			get { return _MoveTo.Length == 0 ? null : new MRIS( _MoveTo ); }
		}

		public string _MoveFrom
		{
			get { return GetProp( "movefrom" ); }
			set { SetProp( "movefrom", value ); }
		}

		public MRIS MoveFrom
		{
			get { return _MoveFrom.Length == 0 ? null : new MRIS( _MoveFrom ); }
		}


		public Nabor( string id ) : base( id, "Nabor", Env.Docs )
		{
		}


		static Nabor()
		{
			defaultMapping = new StringDictionary();
			defaultMapping.Add( "КодНабора", "id" );
			defaultMapping.Add( "Количество", "kol" );
			defaultMapping.Add( "КодДвиженияНаСклад", "moveto" );
			defaultMapping.Add( "КодДвиженияСоСклада", "movefrom" );
		}


		public override void Load()
		{
			DataTable dt = new DataTable();
			Env.Docs.Find( "SELECT * FROM Наборы WHERE КодНабора=" + _ID, dt );
			if( dt.Rows.Count == 1 ) Populate( dt.Rows[ 0 ], defaultMapping );
			else props[ "unavailable" ] = "1";
		}

		#region Сохранение набора

		public override void Delete()
		{
			SqlConnection cn = new SqlConnection( Kesco.Lib.Web.Config.Settings.DS_document );
			SqlCommand cm = new SqlCommand( "DELETE Наборы WHERE КодНабора=" + _ID, cn );
			try
			{
				cn.Open();
				cm.ExecuteNonQuery();
			}
			finally
			{
				cn.Close();
			}
		}


		protected override void RenderCmdTextInsert( StringWriter w )
		{
			base.RenderCmdTextInsert( w );
			int n = 0;
			int colpos = -1;
			int pos = w.GetStringBuilder().Length;

			w.Write( "\nINSERT Наборы(" );
			colpos = w.GetStringBuilder().Length;
			w.Write( "\n)VALUES(" );
			RenderCmdTextInsertUpdateParameters( w, ref colpos, ref n );
			w.Write( ")" );
			RenderCmdTextOnError( w );

			if( n > 0 ) modifiedCounter += n;
			else w.GetStringBuilder().Length = pos;
		}


		protected override void RenderCmdTextUpdate( StringWriter w )
		{
			int n = 0;
			int colpos = -1;
			int pos = w.GetStringBuilder().Length;

			w.Write( "\nUPDATE Наборы SET" );
			RenderCmdTextInsertUpdateParameters( w, ref colpos, ref n );
			w.Write( "\nWHERE КодНабора=" + _ID );
			RenderCmdTextOnError( w );
			if( n == 0 ) w.GetStringBuilder().Length = pos; //отменяем чего записали
			else modifiedCounter += n;
		}


		public override void RenderCmdTextDelete( StringWriter w )
		{
			if( this._ID.Length > 0 )
			{
				w.Write( "\nDELETE Наборы WHERE КодНабора=@id" );
			}
			else
				w.Write( "\nDELETE Наборы WHERE КодНабора=" + _ID );
			RenderCmdTextOnError( w );
			modifiedCounter++;
		}


		protected override void RenderCmdTextInsertUpdateParameters( StringWriter w, ref int colpos, ref int n )
		{
			Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();

			//RenderCmdTextParameter(w,ref colpos,ref n,	"КодНабора","@id");
			if( IsPropModified( "moveto" ) ) RenderCmdTextParameter( w, ref colpos, ref n, "КодДвиженияНаСклад", _MoveTo );
			if( IsPropModified( "movefrom" ) ) RenderCmdTextParameter( w, ref colpos, ref n, "КодДвиженияСоСклада", _MoveFrom );
			if( IsPropModified( "kol" ) ) RenderCmdTextParameter( w, ref colpos, ref n, "Количество", _Kolichestvo );

			RenderCmdTextParameter( w, ref colpos, ref n, "Изменил", p._CurrentEmployee ); //добавляем всегда
			RenderCmdTextParameter( w, ref colpos, ref n, "Изменено", "GetUTCDate()" ); //добавляем всегда

			n -= 2;
		}

		#endregion
	}
}