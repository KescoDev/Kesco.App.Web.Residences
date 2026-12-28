using System;
using System.Collections.Specialized;
using System.Data;
using System.Globalization;
using System.IO;
using System.Text;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Dogovora;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.SZ;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Persons;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Resources;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.ZVK
{
	/// <summary>
	/// Объект документа "Заявка на отгрузку"
	/// </summary>
	public class ZVKShipment : Doc
	{
		public class Position : Kesco.Lib.Web.Entities.Entity
		{
			private static StringDictionary defaultMapping;

			public static StringDictionary DefaultMapping
			{
				get { return defaultMapping; }
			}

			public string _ZVK
			{
				get { return GetProp( "zvk" ); }
				set { SetProp( "zvk", value ); }
			}

			public string _Sz
			{
				get { return GetProp( "sz" ); }
				set { SetProp( "sz", value ); }
			}

			public string _SkladZ
			{
				get { return GetProp( "skladz" ); }
				set { SetProp( "skladz", value ); }
			}

			public string _Resource
			{
				get { return GetProp( "resource" ); }
				set { SetProp( "resource", value ); }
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

			public string _Order
			{
				get { return GetProp( "order" ); }
				set { SetProp( "order", value ); }
			}

			public Doc Document
			{
				get { return _Document.Length == 0 ? null : new Doc( _Document ); }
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

			public OTG Sz
			{
				get { return _Sz.Length == 0 ? null : new OTG( _Sz ); }
			}

			public Sklad2 SkladZ
			{
				get { return _SkladZ.Length == 0 ? null : new Sklad2( _SkladZ ); }
			}

			public Resource Resource
			{
				get { return _Resource.Length == 0 ? null : new Resource( _Resource ); }
			}

			public double Kolichestvo
			{
				get { return Kesco.Lib.Web.ConvertExtention.Convert.Str2Double( _Kolichestvo ); }
			}

			public Unit Unit
			{
				get { return _Unit.Length == 0 ? null : new Unit( _Unit ); }
			}

			public int Order
			{
				get { return int.Parse( _Order ); }
			}


			public override void Load()
			{
				DataTable dt = new DataTable();
				Env.Docs.Find( "SELECT * FROM vwПозицииЗаявокНаОтгрузку WHERE КодПозицииЗаявкиНаОтгрузку=" + _ID, dt );
				if( dt.Rows.Count == 1 ) Populate( dt.Rows[ 0 ], DefaultMapping );
				else props[ "unavailable" ] = "1";
			}


			static Position()
			{
				defaultMapping = new StringDictionary();
				defaultMapping.Add( "КодПозицииЗаявкиНаОтгрузку", "id" );
				defaultMapping.Add( "КодДокумента", "zvk" );
				defaultMapping.Add( "КодСлужебкиНаОтгрузку", "sz" );
				defaultMapping.Add( "КодСкладаЗаказчика", "skladz" );

				defaultMapping.Add( "КодРесурса", "resource" );
				defaultMapping.Add( "Количество", "kolichestvo" );
				defaultMapping.Add( "КодЕдиницыИзмерения", "unit" );
				defaultMapping.Add( "Порядок", "order" );
			}


			public Position( string id ) : base( id, "Position", Env.Docs )
			{
			}
		}

		#region ПозицииЗавокНаОтгрузку

		public string _Positions
		{
			get { return GetProp( "positions", new Kesco.Lib.Web.Entities.LoadDelegate( LoadPositions ) ); }
			set { SetProp( "positions", value ); }
		}

		/// <summary>
		/// позиции
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   PositionField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "1027" ); }
		}

		public Position[] Positions
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _Positions );
				Position[] arr = new Position[col.Count];
				for( int i = 0; i < col.Count; i++ ) arr[ i ] = new Position( col[ i ] );
				return arr;
			}
		}


		public void LoadPositions()
		{
			DataTable dt = new DataTable();
			Env.Docs.Find( "SELECT * FROM vwПозицииЗаявокНаОтгрузку WHERE КодДокумента=" + _ID + " ORDER BY Порядок", dt );

			Position pos;
			StringCollection col = new StringCollection();

			for( int i = 0; i < dt.Rows.Count; i++ )
			{
				pos = new Position( dt.Rows[ i ][ "КодПозицииЗаявкиНаОтгрузку" ].ToString() );
				pos.Populate( dt.Rows[ i ], Position.DefaultMapping );
				col.Add( pos._ID );
			}

			props[ "positions" ] = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str( col );
		}


		protected override void RenderCmdTextSavePositions( StringWriter w )
		{
			int order = 0;

			StringCollection del = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( props.ContainsKey( "positions" ) ? props[ "positions" ] : "" ); //deleted (по аналогии с тригерами)
			StringCollection ins = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _Positions ); //inserted

			order = 0;

			foreach( string _pos in del )
				if( !ins.Contains( _pos ) )
					RenderCmdTextSavePositionDelete( w, _pos );
			foreach( string _pos in ins )
				if( del.Contains( _pos ) ) RenderCmdTextSavePositionUpdate( w, _pos, ref order );
				else RenderCmdTextSavePositionInsert( w, _pos, ref order );
		}


		private void RenderCmdTextSavePositionInsert( StringWriter w, string _position, ref int order )
		{
			int n = 0;
			int colpos = -1;
			int pos = w.GetStringBuilder().Length;

			w.Write( "\nINSERT vwПозицииЗаявокНаОтгрузку(" );
			colpos = w.GetStringBuilder().Length;
			w.Write( "\n)VALUES(" );
			RenderCmdTextSavePositionInsertUpdateParameters( w, ref colpos, ref n, _position, ref order );
			w.Write( ")" );
			RenderCmdTextOnError( w );

			if( n > 0 ) modifiedCounter += n;
			else w.GetStringBuilder().Length = pos;
		}


		private void RenderCmdTextSavePositionUpdate( StringWriter w, string _position, ref int order )
		{
			int n = 0;
			int colpos = -1;
			int pos = w.GetStringBuilder().Length;

			w.Write( "\nUPDATE vwПозицииЗаявокНаОтгрузку SET" );
			RenderCmdTextSavePositionInsertUpdateParameters( w, ref colpos, ref n, _position, ref order );
			w.Write( "\nWHERE КодПозицииЗаявкиНаОтгрузку=" + _position );
			RenderCmdTextOnError( w );

			if( n == 0 ) w.GetStringBuilder().Length = pos; //отменяем чего записали
			else modifiedCounter += n;
		}


		private void RenderCmdTextSavePositionDelete( StringWriter w, string _position )
		{
			w.Write( "\nDELETE vwПозицииЗаявокНаОтгрузку WHERE КодПозицииЗаявкиНаОтгрузку=" + _position );
			RenderCmdTextOnError( w );
			modifiedCounter++;
		}


		private void RenderCmdTextSavePositionInsertUpdateParameters( StringWriter w, ref int colpos, ref int n, string _position, ref int order )
		{
			order++;

			Position pos = new Position( _position );
			Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();

			RenderCmdTextParameter( w, ref colpos, ref n, "КодДокумента", "@id" );

			if( pos.IsPropModified( "sz" ) ) RenderCmdTextParameter( w, ref colpos, ref n, "КодСлужебкиНаОтгрузку", pos._Sz );
			if( pos.IsPropModified( "skladz" ) ) RenderCmdTextParameter( w, ref colpos, ref n, "КодСкладаЗаказчика", pos._SkladZ );
			if( pos.IsPropModified( "resource" ) ) RenderCmdTextParameter( w, ref colpos, ref n, "КодРесурса", pos._Resource );
			if( pos.IsPropModified( "kolichestvo" ) ) RenderCmdTextParameter( w, ref colpos, ref n, "Количество", pos._Kolichestvo );
			if( pos.IsPropModified( "unit" ) ) RenderCmdTextParameter( w, ref colpos, ref n, "КодЕдиницыИзмерения", pos._Unit );
			if( !pos._Order.Equals( order.ToString() ) ) RenderCmdTextParameter( w, ref colpos, ref n, "Порядок", order.ToString() );

			RenderCmdTextParameter( w, ref colpos, ref n, "Изменил", p._CurrentEmployee ); //добавляем всегда
			RenderCmdTextParameter( w, ref colpos, ref n, "Изменено", "GetUTCDate()" ); //добавляем всегда

			n -= 3;
		}

		#endregion

		/// <summary>
		/// Дата проводки
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   VidTrField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "809" ); }
		}

		public string _VidTr
		{
			get { return GetPropData( VidTrField ); }
			set { SetProp( VidTrField, value ); }
		}

		public VidTransporta VidTr
		{
			get { return _VidTr.Length == 0 ? null : new VidTransporta( _VidTr ); }
		}

		/// <summary>
		/// Дата проводки
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   MonthResourceField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "818" ); }
		}

		public string _MonthResource
		{
			get { return GetPropData( MonthResourceField ); }
			set { SetProp( MonthResourceField, value ); }
		}

		#region Поставщик

		/// <summary>
		/// Исполнитель
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   PostavschikField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "810" ); }
		}

		public string _Postavschik
		{
			get { return GetPropData( PostavschikField ); }
			set { SetProp( PostavschikField, value ); }
		}

		public Person Postavschik
		{
			get { return _Postavschik.Length == 0 ? null : new Person( _Postavschik ); }
		}

		/// <summary>
		/// название исполнителя
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   PostavschikNameField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "811" ); }
		}

		public string _PostavschikName
		{
			get { return GetPropData( PostavschikNameField ); }
			set { SetProp( PostavschikNameField, value ); }
		}

		/// <summary>
		/// название исполнителя
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   PostavschikEmployeeField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "814" ); }
		}

		public string _PostavschikEmployee
		{
			get { return GetPropData( PostavschikEmployeeField ); }
			set { SetProp( PostavschikEmployeeField, value ); }
		}

		public Person PostavschikEmployee
		{
			get { return _PostavschikEmployee.Length == 0 ? null : new Person( _PostavschikEmployee ); }
		}

		/// <summary>
		/// Поле "ФИО сотрудника завода"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   PostavschikEmployeeNameField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "1608" ); }
		}
		/// <summary>
		/// ФИО сотрудника завода
		/// </summary>
		public string _PostavschikEmployeeName
		{
			get { return GetPropData( PostavschikEmployeeNameField ); }
			set { SetProp( PostavschikEmployeeNameField, value ); }
		}

		/// <summary>
		/// Поле "Должность сотрудника завода"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   PostavschikEmployeePostField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "1609" ); }
		}
		/// <summary>
		/// Должность сотрудника завода
		/// </summary>
		public string _PostavschikEmployeePost
		{
			get { return GetPropData( PostavschikEmployeePostField ); }
			set { SetProp( PostavschikEmployeePostField, value ); }
		}

		/// <summary>
		/// Пункт отправления
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   PostavschikWeselField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "1078" ); }
		}

		public string _PostavschikWesel
		{
			get { return GetPropData( PostavschikWeselField ); }
			set { SetProp( PostavschikWeselField, value ); }
		}

		public TRWesel PostavschikWesel
		{
			get { return _PostavschikWesel.Length == 0 ? null : new TRWesel( _PostavschikWesel ); }
		}

		#endregion

		#region Заказчик

		/// <summary>
		/// Заказчик
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   ZakazchikField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "812" ); }
		}

		public string _Zakazchik
		{
			get { return GetPropData( ZakazchikField ); }
			set { SetProp( ZakazchikField, value ); }
		}

		public Person Zakazchik
		{
			get { return _Zakazchik.Length == 0 ? null : new Person( _Zakazchik ); }
		}

		/// <summary>
		/// название заказчика
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   ZakazchikNameField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "813" ); }
		}

		public string _ZakazchikName
		{
			get { return GetPropData( ZakazchikNameField ); }
			set { SetProp( ZakazchikNameField, value ); }
		}

		/// <summary>
		/// сотрудник заказчика
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   ZakazchikEmployeeField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "823" ); }
		}

		public string _ZakazchikEmployee
		{
			get { return GetPropData( ZakazchikEmployeeField ); }
			set { SetProp( ZakazchikEmployeeField, value ); }
		}

		public Person ZakazchikEmployee
		{
			get { return _ZakazchikEmployee.Length == 0 ? null : new Person( _ZakazchikEmployee ); }
		}


		/// <summary>
		/// Поле "ФИО сотрудника заказчика"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   ZakazchikEmployeeNameField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "1610" ); }
		}
		/// <summary>
		/// ФИО сотрудника заказчика
		/// </summary>
		public string _ZakazchikEmployeeName
		{
			get { return GetPropData( ZakazchikEmployeeNameField ); }
			set { SetProp( ZakazchikEmployeeNameField, value ); }
		}

		/// <summary>
		/// Поле "Должность сотрудника заказчика"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   ZakazchikEmployeePostField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "1611" ); }
		}
		/// <summary>
		/// Должность сотрудника заказчика
		/// </summary>
		public string _ZakazchikEmployeePost
		{
			get { return GetPropData( ZakazchikEmployeePostField ); }
			set { SetProp( ZakazchikEmployeePostField, value ); }
		}

		#endregion

		#region Договора

		public Kesco.Lib.Web.DocTypes.Field   DogovorField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "816" ); }
		}
		public string _Dogovors
		{
			get { return _GetBaseDocs( DogovorField._ID ); }
			set { _SetBaseDocs( DogovorField._ID, value ); }
		}

		public Doc[] Dogovors
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _Dogovors );
				Doc[] arr = new Doc[col.Count];
				for( int i = 0; i < arr.Length; i++ ) arr[ i ] = new Doc( col[ i ] );
				return arr;
			}
		}


		/// <summary>
		/// Поле документа "Счет на предоплату"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   SchetField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "1575" ); }
		}
		/// <summary>
		/// Счет на предоплату
		/// </summary>
		public string _Schets
		{
			get { return _GetBaseDocs( SchetField._ID ); }
			set { _SetBaseDocs( SchetField._ID, value ); }
		}

		public Docs.SCH.Predoplata[] Schets
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _Schets );
				Docs.SCH.Predoplata[] arr = new Docs.SCH.Predoplata[col.Count];
				for( int i = 0; i < arr.Length; i++ ) arr[ i ] = new Docs.SCH.Predoplata( col[ i ] );
				return arr;
			}
		}


		/// <summary>
		/// Поле документа "Заявка на покупку"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   ZvkBuyField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "1578" ); }
		}
		/// <summary>
		/// Заявка на покупку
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

		public ZVKBuy ZvkBuy
		{
			get { return _ZvkBuy.Length == 0 ? null : new ZVKBuy( _ZvkBuy ); }
		}


		/// <summary>
		/// Договор с трубой
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   DogovorMNTPField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "1080" ); }
		}

		public string _DogovorMNTP
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _GetBaseDocs( DogovorMNTPField._ID ) );
				return col.Count > 0 ? col[ 0 ] : "";
			}
			set
			{
				RemoveAllBaseDocs( DogovorMNTPField._ID );
				if( value.Length > 0 ) AddBaseDoc( value, DogovorMNTPField._ID );
			}
		}

		public Dogovor DogovorMNTP
		{
			get { return _DogovorMNTP.Length == 0 ? null : new Dogovor( _DogovorMNTP ); }
		}


		/// <summary>
		/// Поле документа "Заявка на жд план"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   RWPlanField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "1663" ); }
		}

		/// <summary>
		/// Id заявки на жд план
		/// </summary>
		public string _RWPlan
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _GetBaseDocs( RWPlanField._ID ) );
				return col.Count > 0 ? col[ 0 ] : "";
			}
			set
			{
				RemoveAllBaseDocs( RWPlanField._ID );
				if( value.Length > 0 ) AddBaseDoc( value, RWPlanField._ID );
			}
		}

		/// <summary>
		/// Заявка на жд план
		/// </summary>
		public ZVKZdPlan RWPlan
		{
			get { return _RWPlan.Length == 0 ? null : new ZVKZdPlan( _RWPlan ); }
		}


		/// <summary>
		/// Поле документа "Дата отгрузки"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   ShipmentDateField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field("1603"); }
		}
		/// <summary>
		/// Дата отгрузки
		/// </summary>
		public string _ShipmentDate
		{
			get { return GetPropData(ShipmentDateField); }
			set { SetProp(ShipmentDateField, value); }
		}

		#endregion

		#region Транспортный Раздел

		/// <summary>
		/// Поле документа "Водитель"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   DriverField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field("1570"); }
		}
		/// <summary>
		/// Водитель
		/// </summary>
		public string _Driver
		{
			get { return GetPropData(DriverField); }
			set { SetProp(DriverField, value); }
		}

		/// <summary>
		/// Поле документа "Серия паспорта"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   PassportSeriesField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field("1580"); }
		}
		/// <summary>
		/// Серия паспорта
		/// </summary>
		public string _PassportSeries
		{
			get { return GetPropData(PassportSeriesField); }
			set { SetProp(PassportSeriesField, value); }
		}

		/// <summary>
		/// Поле документа "Номер паспорта"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   PassportNumberField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field("1581"); }
		}
		/// <summary>
		/// Номер паспорта
		/// </summary>
		public string _PassportNumber
		{
			get { return GetPropData(PassportNumberField); }
			set { SetProp(PassportNumberField, value); }
		}

		/// <summary>
		/// Поле документа "Кем выдан"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   PassportOVDField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field("1582"); }
		}
		/// <summary>
		/// Кем выдан паспорт
		/// </summary>
		public string _PassportOVD
		{
			get { return GetPropData(PassportOVDField); }
			set { SetProp(PassportOVDField, value); }
		}

		/// <summary>
		/// Поле документа "Дата выдачи"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   PassportDateField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field("1583"); }
		}
		/// <summary>
		/// Дата выдачи
		/// </summary>
		public string _PassportDate
		{
			get { return GetPropData(PassportDateField); }
			set { SetProp(PassportDateField, value); }
		}

		/// <summary>
		/// Поле документа "Автомобиль"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   AutoField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field("1569"); }
		}
		/// <summary>
		/// Автомобиль
		/// </summary>
		public string _Auto
		{
			get { return GetPropData(AutoField); }
			set { SetProp(AutoField, value); }
		}

		/// <summary>
		/// Поле документа "Номер автомобиля"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   AutoNumberField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field("1572"); }
		}
		/// <summary>
		/// Номер автомобиля
		/// </summary>
		public string _AutoNumber
		{
			get { return GetPropData(AutoNumberField); }
			set { SetProp(AutoNumberField, value); }
		}

		/// <summary>
		/// Поле документа "Номер прицепа"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   TrailerNumberField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field("1573"); }
		}
		/// <summary>
		/// Номер прицепа
		/// </summary>
		public string _TrailerNumber
		{
			get { return GetPropData(TrailerNumberField); }
			set { SetProp(TrailerNumberField, value); }
		}

		#endregion

		#region Грузополучатель и плательщик

		/// <summary>
		/// Поле документа "Грузополучатель"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   GPPersonField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "1586" ); }
		}
		/// <summary>
		/// Грузополучатель Id
		/// </summary>
		public string _GPPerson
		{
			get { return GetPropData( GPPersonField ); }
			set { SetProp( GPPersonField, value ); }
		}
		/// <summary>
		/// Грузополучатель
		/// </summary>
		public Person GPPerson
		{
			get { return _GPPerson.Length == 0 ? null : new Person( _GPPerson ); }
		}

		/// <summary>
		/// Поле документа "Данные ГП"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   GPPersonDataField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "1587" ); }
		}
		/// <summary>
		/// Данные ГП
		/// </summary>
		public string _GPPersonData
		{
			get { return GetPropData( GPPersonDataField ); }
			set { SetProp( GPPersonDataField, value ); }
		}

		/// <summary>
		/// Поле документа "Юридический адрес ГП (рус)"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   GPAddressRusField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "1606" ); }
		}
		/// <summary>
		/// Юридический адрес ГП (рус)
		/// </summary>
		public string _GPAddressRus
		{
			get { return GetPropData( GPAddressRusField ); }
			set { SetProp( GPAddressRusField, value ); }
		}

		/// <summary>
		/// Поле документа "Юридический адрес ГП (лат)"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   GPAddressLatField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "1607" ); }
		}
		/// <summary>
		/// Юридический адрес ГП (лат)
		/// </summary>
		public string _GPAddressLat
		{
			get { return GetPropData( GPAddressLatField ); }
			set { SetProp( GPAddressLatField, value ); }
		}

		/// <summary>
		/// Поле документа "Пункт назначения"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   DestinationWeselField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "1602" ); }
		}
		/// <summary>
		/// Пункт назначения Id
		/// </summary>
		public string _DestinationWesel
		{
			get { return GetPropData( DestinationWeselField ); }
			set { SetProp( DestinationWeselField, value ); }
		}
		/// <summary>
		/// Пункт назначения
		/// </summary>
		public TRWesel DestinationWesel
		{
			get { return _DestinationWesel.Length == 0 ? null : new TRWesel( _DestinationWesel ); }
		}

		/// <summary>
		/// Поле документа "Плательщик"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   PlatelschikField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "1588" ); }
		}
		/// <summary>
		/// Плательщик Id
		/// </summary>
		public string _Platelschik
		{
			get { return GetPropData( PlatelschikField ); }
			set { SetProp( PlatelschikField, value ); }
		}
		/// <summary>
		/// Плательщик
		/// </summary>
		public Person Platelschik
		{
			get { return _Platelschik.Length == 0 ? null : new Person( _Platelschik ); }
		}

		/// <summary>
		/// Поле документа "Данные плательщика"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   PlatelschikDataField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "1589" ); }
		}
		/// <summary>
		/// Данные плательщика
		/// </summary>
		public string _PlatelschikData
		{
			get { return GetPropData( PlatelschikDataField ); }
			set { SetProp( PlatelschikDataField, value ); }
		}


		#endregion

		/// <summary>
		/// Примечание
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   PrimechanieField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "820" ); }
		}

		public string _Primechanie
		{
			get { return GetPropData( PrimechanieField ); }
			set { SetProp( PrimechanieField, value ); }
		}

		/// <summary>
		/// текст
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   HTMLTextField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "1076" ); }
		}

		public override string _HTMLText
		{
			get { return GetPropData( HTMLTextField ); }
			set { SetProp( HTMLTextField, value ); }
		}


		public ZVKShipment( string id ) : base( id )
		{
			_Type = Kesco.Lib.Web.DocTypes.DocType._ZVKShipment;
		}

		#region TextHTML

		private void BarCode( StringBuilder sb )
		{
			sb.Append( "<tr>" );
			sb.Append( "<td align='right'>" );
			sb.Append( "<img border=0 src='barcode.ashx?id=" + _ID + "'>" );
			sb.Append( "</td>" );
			sb.Append( "</tr>" );
		}


		public string GetText_ZvkShipment( string vidTr )
		{
			string ret = "не реализовано";
			switch( vidTr )
			{
				case "1":
					ret = GetRWText();
					break;
				case "2":
					break;
				case "3":
					ret = GetMNTPText();
					break;
				case "4":
					ret = GetAutoText();
					break;
			}
			return ret;
		}

		private void RenderHeader( StringBuilder sb, bool showLogo )
		{
			sb.Append( "<tr>" );
			sb.Append( "<td>" );
			sb.Append( "<table cellpadding='0' cellspacing='0' border='0' width='100%'>" );
			sb.Append( "<tr>" );
			if( showLogo ) Logotip_TD( sb );
			sb.Append( "<td style='WIDTH:" + (showLogo ? "30" : "60" ) + "%'>&nbsp;</td>" );
			Adresat_TD( sb );
			sb.Append( "</tr>" );
			sb.Append( "</table>" );
			sb.Append( "</td>" );
			sb.Append( "</tr>" );
		}

		private void Logotip_TD( StringBuilder sb )
		{
			sb.Append( "<td style='WIDTH:30%'>" );
			if( _Zakazchik.Length > 0 )
				sb.Append( "<img src='logotip.ashx?personid=" + _Zakazchik + "'>" );
			sb.Append( "</td>" );
		}


		private void Adresat_TD( StringBuilder sb )
		{
			sb.Append( "<td style=\"width:40%; padding-top:20px;font-family:Verdana;font-size:10pt;font-weight: bold;\" valign=\"top\">" );
			if( _PostavschikEmployee.Length > 0 && !PostavschikEmployee.Unavailable
				&& _Postavschik.Length > 0 && _Date.Length > 0 )
			{
				if( _PostavschikEmployeePost != "" )
					sb.Append( "<span style=\"clear:both; float:right; padding:5px 0; margin:0;width:100%;\"><nobr>" +
						Person.GetPostDatelPadeg( _PostavschikEmployeePost ) + "</nobr></span>" );
				else
					sb.Append( "<span style=\"clear:both; float:right; padding:5px 0; margin:0;width:100%;\"><nobr>" +
						PostavschikEmployee.PersonNP_GetPostDatelPadeg( _Postavschik, _Date ) + "</nobr></span>" );
			}

			if( _Postavschik.Length > 0 && !Postavschik.Unavailable )
			{
				Person.Card crd = Postavschik.GetCard( _Date.Length == 0 ? DateTime.Today : Date );
				if( crd != null )
					sb.Append( "<span style=\"clear:both; float:right; padding:5px 0; margin:0;width:100%;\"><nobr>" +
						(crd.NameRus.Length > 0 ? crd.NameRus : crd.NameLat) + "</nobr></span>" );
			}

			if( _PostavschikEmployee.Length > 0 && !PostavschikEmployee.Unavailable )
				sb.Append( "<span style=\"clear:both; float:right; padding:5px 0; margin:0;width:100%;\"><nobr>" +
					PostavschikEmployee.PersonNP_GetFIODadelPareg( _Date.Length == 0 ? DateTime.Today : Date, true ) +
					"</nobr></span>" );

			sb.Append( "</td>" );
		}


		private void RenderFooter_Prim( StringBuilder sb )
		{
			sb.Append( "<tr><td>" );
			sb.Append( "<p style=\"padding-left: 25px;\">" + _Primechanie.Replace( "\n", "<br/>" ) + "</p>" );
			sb.Append( "</td></tr>" );
		}


		private void Footer_Sign( StringBuilder sb )
		{
			string _post = "";
			string _iof = "";
			if( _ZakazchikEmployee.Length > 0 && !ZakazchikEmployee.Unavailable
				&& _Zakazchik.Length > 0 && !Zakazchik.Unavailable )
			{
				if( _ZakazchikEmployeePost != "" )
					_post = _ZakazchikEmployeePost;
				else
					_post = ZakazchikEmployee.PersonNP_GetPostImenPadeg( _Zakazchik, _Date );

				Person.CardN crd = (Person.CardN) ZakazchikEmployee.GetCard( _Date.Length > 0 ? DateTime.Today : Date );
				if( crd != null ) _iof = crd._IofRus;
			}

			sb.Append( "<tr>" );
			sb.Append( "<td style=\"font-family:Verdana;font-size:10pt;font-weight: bold;\">" );
			sb.Append( "<span style=\"float: left;\">" + _post + "</span>" );
			sb.Append( "<span style=\"float: right;\">" + _iof + "</span>" );
			sb.Append( "</td>" );
			sb.Append( "</tr>" );
		}


		#region Редактор печатной формы заявки на отгрузку для вида транспорта "МНТП"

		private string GetMNTPText()
		{
			StringBuilder sb = new StringBuilder();
			string _sep = "<tr><td>&nbsp;</td></tr>";

			sb.Append( "<table cellpadding='0' cellspacing='0' style= 'BORDER: white 1px solid; FONT-SIZE: 10pt; WIDTH: 19cm; FONT-FAMILY: Verdana; BORDER-COLLAPSE: collapse; MARGIN-LEFT:30px' >" );
			MNTPLogotip( sb );
			sb.Append( _sep );
			MNTPHeader( sb );
			RenderHeader( sb, false );
			sb.Append( _sep );
			sb.Append( _sep );
			sb.Append( _sep );
			sb.Append( _sep );
			MNTPBody( sb );
			sb.Append( _sep );
			sb.Append( _sep );
			sb.Append( _sep );
			sb.Append( _sep );
			sb.Append( _sep );
			sb.Append( _sep );
			sb.Append( _sep );
			sb.Append( _sep );
			Footer_Sign( sb );
			sb.Append( _sep );
			BarCode( sb );
			sb.Append( "</table>" );
			return sb.ToString();
		}


		private void MNTPLogotip( StringBuilder sb )
		{
			sb.Append( "<tr>" );
			Logotip_TD( sb );
			sb.Append( "</tr>" );
		}


		private void MNTPHeader( StringBuilder sb )
		{
			sb.Append( "<tr>" );
			sb.Append( "<td>" );
			sb.Append( "№ " + _Number + " от " + Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime( _Date ).ToString( "dd.MM.yyyy г." ) );
			sb.Append( "</td>" );
			sb.Append( "</tr>" );
		}


		private void MNTPBody( StringBuilder sb )
		{
			sb.Append( "<tr>" );
			sb.Append( "<td>" );
			sb.Append( "<p style='TEXT-INDENT: 25px'>" );
			sb.Append( "Просим Вас на основани " );

			if( _Dogovors.Length > 0 )
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _Dogovors );
				if( col.Count == 1 )
					MNTPBody_DogovorSingle( sb );
				else
					MNTPBody_DogovorMulti( col, sb );
			}
			else
			{
				sb.Append( "!!!договор не указан!!!" );
			}

			sb.Append( "</p>" );
			MNTPBody_MNTPDogovor( sb );

			sb.Append( "</td>" );
			sb.Append( "</tr>" );
		}


		private void MNTPBody_DogovorSingle( StringBuilder sb )
		{
			sb.Append( "договора " );
			Dogovor dog = new Dogovor( _Dogovors );
			if( dog == null || dog.Unavailable )
				sb.Append( "#" + _Dogovors );
			else
				sb.Append( "№ " + dog._Number + ( ( dog._Date.Length > 0 ) ? " от " + Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime( dog._Date ).ToString( "dd.MM.yyyy г. " ) : "" ) );

			sb.Append( "сдать " );
			if( _MonthResource.Length > 0 )
			{
				DateTime dateM = Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime( _MonthResource );
				sb.Append( "в <b>" + Env.MonthWhen[ dateM.Month - 1 ].ToLower() + "</b> " + dateM.Year + " года " );
			}

			sb.Append( "в магистральный трубопровод " );

			if( _PostavschikWesel.Length > 0 && !PostavschikWesel.Unavailable )
				sb.Append( "на " + PostavschikWesel._Name + " " );

			if( _ZakazchikName.Length > 0 )
				sb.Append( "для " + _ZakazchikName + " " );

			if( _Zakazchik.Length > 0 && !Zakazchik.Unavailable )
			{
				Person.Card card = Zakazchik.GetCard( ( _Date.Length > 0 ) ? Date : DateTime.Today );
				if( card != null )
					sb.Append( "(" + card._Address + ") " );
			}

			NumberFormatInfo nfiDouble = (NumberFormatInfo) NumberFormatInfo.CurrentInfo.Clone();
			nfiDouble.CurrencySymbol = "";
			nfiDouble.CurrencyDecimalDigits = 3;

			if( _Positions.Length > 0 )
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _Positions );
				Position pos = null;
				for( int i = 0; i < col.Count; i++ )
				{
					pos = new Position( col[ i ] );

					sb.Append( "<b>" );
					if( pos._Resource.Length > 0 && !pos.Resource.Unavailable )
					{
						nfiDouble.CurrencyDecimalDigits = pos.Resource.GetScale4Unit( pos._Unit, 3 );
						sb.Append( pos.Resource._Name );
					}
					sb.Append( "</b> " );

					sb.Append( "в количестве <b>" );
					if( pos._Kolichestvo.Length > 0 )
					{
						sb.Append( pos.Kolichestvo.ToString( "C", nfiDouble ) + " " );
						sb.Append( "(" + NumberInWords.GetNumberInWords( pos.Kolichestvo, 2 ).ToLower().Trim() + ") " );
					}
					if( pos._Unit.Length > 0 && !pos.Unit.Unavailable )
						sb.Append( pos.Unit._SymbolRus + " " );
					sb.Append( "</b>" );

					if( pos._Sz.Length > 0 && !pos.Sz.Unavailable && !pos.Sz.DataUnavailable )
					{
						if( pos.Sz._GPPersonWesel.Length > 0 && !pos.Sz.GPPersonWesel.Unavailable )
							sb.Append( "c прокачкой на " + pos.Sz.GPPersonWesel._Name );
					}

					if( i == col.Count - 1 ) sb.Append( "." );
					else sb.Append( "; " );
				}
			}
		}


		private void MNTPBody_DogovorMulti( StringCollection col, StringBuilder sb )
		{
		}


		private void MNTPBody_MNTPDogovor( StringBuilder sb )
		{
			if( _DogovorMNTP.Length == 0 || DogovorMNTP.Unavailable || DogovorMNTP.DataUnavailable ) return;

			sb.Append( "<p style='TEXT-INDENT: 25px'>" );
			sb.Append( "Договор между " );
			sb.Append( _ZakazchikName + " " );

			Person p = null;

			if( DogovorMNTP._Person1.Length > 0 && DogovorMNTP._Person1.Equals( _Zakazchik ) ) p = DogovorMNTP.Person2;
			else if( DogovorMNTP._Person2.Length > 0 && DogovorMNTP._Person2.Equals( _Zakazchik ) ) p = DogovorMNTP.Person1;

			if( !p.Unavailable )
			{
				Person.Card crd = p.GetCard( ( _Date.Length > 0 ) ? Date : DateTime.Today );
				if( crd != null )
					sb.Append( "и " + ( crd.NameRus.Length > 0 ? crd.NameRus : crd.NameLat ) + " " );
			}

			// Документ типа "Сделка" не должен отображаться на ПФ
			if( DogovorMNTP._Type != Kesco.Lib.Web.DocTypes.DocType._DogovorDeal )
				sb.Append( "№ " + DogovorMNTP._Number + " от " + DogovorMNTP.Date.ToString( "dd.MM.yyyy г." ) );

			sb.Append( "</p>" );
		}

		#endregion

		#region Редактор печатной формы заявки на отгрузку для вида транспорта "Железная дорога"

		private string GetRWText()
		{
			StringBuilder sb = new StringBuilder();
			string _sep = "<tr><td>&nbsp;</td></tr>";

			sb.Append( "<table cellpadding=\"0\" cellspacing=\"0\" style= \"BORDER: white 1px solid; FONT-SIZE: 10pt; WIDTH: 27cm; FONT-FAMILY: Verdana; BORDER-COLLAPSE: collapse; MARGIN-LEFT:30px\">" );
			RenderHeader( sb, true );
			sb.Append( _sep );
			sb.Append( _sep );
			sb.Append( _sep );
			RWSubHeader( sb );
			sb.Append( _sep );
			RWBody( sb );
			sb.Append( _sep );
			RWFooter( sb );
			RenderFooter_Prim( sb );
			sb.Append( _sep );
			sb.Append( _sep );
			sb.Append( _sep );
			Footer_Sign( sb );
			sb.Append( _sep );
			BarCode( sb );
			sb.Append( "</table>" );
			return sb.ToString();
		}


		private void RWSubHeader( StringBuilder sb )
		{
			sb.Append( "<tr>" );
			sb.Append( "<td>" );
			sb.Append( "<p style=\"TEXT-INDENT: 25px;\">Просим Вас отгрузить из ресурсов <b>" );
			if( _MonthResource.Length > 0 )
				sb.Append( Env.MonthRP[ Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime( _MonthResource ).Month - 1 ] );

			sb.Append( "</b> следующие нефтепродукты:</p>" );
			sb.Append( "</td>" );
			sb.Append( "</tr>" );
		}


		private void RWBody( StringBuilder sb )
		{
			sb.Append( "<tr>" );
			sb.Append( "<td>" );
			sb.Append( "<table cellpadding=\"0\" cellspacing=\"0\" style=\"FONT-SIZE: 10pt; WIDTH: 27cm; FONT-FAMILY: Verdana; BORDER-COLLAPSE: collapse;\" border=\"1\">" );
			RWBodyHeader( sb );
			RWBodyDetails( sb );
			sb.Append( "</table>" );
			sb.Append( "</td>" );
			sb.Append( "</tr>" );
		}


		private void RWBodyHeader( StringBuilder sb )
		{
			sb.Append( "<tr style=\"FONT-WEIGHT: bold;TEXT-ALIGN: center;\">" );
			sb.Append( "<td style=\"WIDTH: 3cm;\">Номер<br>договора,<br>дата</td>" );
			sb.Append( "<td style=\"WIDTH: 3cm;\">Наим.<br>продукции</td>" );
			sb.Append( "<td style=\"WIDTH: 2cm;\"><nobr>Кол-во</nobr></td>" );
			sb.Append( "<td style=\"WIDTH: 3cm;\">Станция<br>назначения</td>" );
			sb.Append( "<td style=\"WIDTH: 2cm;\">Код<br>cтанции</td>" );
			sb.Append( "<td style=\"WIDTH: 3cm;\"><nobr>Наим. ж/д</nobr></td>" );
			sb.Append( "<td style=\"WIDTH: 6cm;\"><nobr>Наименование получателя<br/>(для CMR, графа 2)</nobr></td>" );
			sb.Append( "<td style=\"WIDTH: 2cm;\">Код<br>получат.</td>" );
			sb.Append( "<td style=\"WIDTH: 3cm;\">Номер заявки,<br>дата</td>" );
			sb.Append( "</tr>" );
		}


		private void RWBodyDetails( StringBuilder sb )
		{
			StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _Positions );
			Position pos = null;

			for( int i = 0; i < col.Count; i++ )
			{
				pos = new Position( col[ i ] );
				sb.Append( "<tr>" );
				RWBodyDetails_Dogovor( pos, sb );
				RWBodyDetails_Product( pos, sb );
				RWBodyDetails_Kolichestvo( pos, sb );
				RWBodyDetails_Wesel( sb );
				RWBodyDetails_GP( sb );
				RWBodyDetails_ZVK( sb );
				sb.Append( "</tr>" );
			}
		}


		private void RWBodyDetails_Dogovor( Position pos, StringBuilder sb )
		{
			string _dogId = "";
			string _dogText = "";

			StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _Dogovors );

			if( col.Count == 1 ) _dogId = col[ 0 ];
			else
			{
				if( pos._SkladZ.Length > 0 && pos.SkladZ.Unavailable )
				{
					for( int i = 0; i < col.Count; i++ )
						if( pos.SkladZ._Dogovor.Equals( col[ i ] ) )
						{
							_dogId = col[ i ];
							break;
						}
				}
			}

			if( _dogId.Length == 0 ) _dogText = "!!!ни один из складов не соответствует договору";
			else
			{
				Dogovor d = new Dogovor( _dogId );
				if( d.Unavailable ) _dogText = "!!!договор не доступен";
				else
					_dogText = d._Number + "<br>от<br>" + Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime( d._Date ).ToString( "dd.MM.yyyy" );
			}

			sb.Append( "<td align=\"center\">" );
			sb.Append( _dogText );
			sb.Append( "</td>" );
		}


		private void RWBodyDetails_Product( Position pos, StringBuilder sb )
		{
			sb.Append( "<td align=\"center\">" );
			if( pos._Resource.Length > 0 && !pos.Unavailable )
				sb.Append( pos.Resource.Name );
			sb.Append( "</td>" );
		}


		private void RWBodyDetails_Kolichestvo( Position pos, StringBuilder sb )
		{
			NumberFormatInfo nfiDouble = (NumberFormatInfo) NumberFormatInfo.CurrentInfo.Clone();
			nfiDouble.CurrencySymbol = "";
			nfiDouble.CurrencyDecimalDigits = 3;
			if( pos._Resource.Length > 0 && pos.Resource.Unavailable )
				nfiDouble.CurrencyDecimalDigits = pos.Resource.GetScale4Unit( pos._Unit, 3 );

			sb.Append( "<td align=\"center\">" );
			if( pos._Kolichestvo.Length > 0 )
				sb.Append( Kesco.Lib.Web.ConvertExtention.Convert.Str2Double( pos._Kolichestvo ).ToString( "C", nfiDouble )+
				" " + pos.Unit.SymbolRus );
			sb.Append( "</td>" );
		}


		private void RWBodyDetails_Wesel( StringBuilder sb )
		{
			string _name = "";
			string _idW = "";
			string _rw = "";
			if( _DestinationWesel.Length > 0 )
			{
				_name = DestinationWesel._Name;
				_idW = DestinationWesel._ID;

				if( DestinationWesel._RW.Length > 0 )
				{
					RailWay rw = new RailWay( DestinationWesel._RW );
					_rw = rw._Name.ToLower();
				}
			}

			sb.Append( "<td align=\"center\">" );
			sb.Append( _name );
			sb.Append( "</td>" );
			sb.Append( "<td align=\"center\">" );
			sb.Append( _idW.PadLeft( 6, '0' ) );
			sb.Append( "</td >" );
			sb.Append( "<td align=\"center\">" );
			sb.Append( _rw );
			sb.Append( "</td >" );
		}


		private void RWBodyDetails_GP( StringBuilder sb )
		{
			string _text = "";
			string _id = "";

			if( _GPPerson.Length > 0 )
			{
				Person.Card crd = GPPerson.GetCard( _Date.Length == 0 ? DateTime.Today : Date );
				if( crd != null )
				{
					_text = crd.NameRus.Length > 0 ? crd.NameRus : crd.NameLat;
					_id = crd._KodRW;
				}
				else
					_text = GPPerson._Name;
			}

			sb.Append( "<td align=\"center\">" );
			sb.Append( _text );
			sb.Append( "</td>" );
			sb.Append( "<td align=\"center\">" );
			sb.Append( _id );
			sb.Append( "</td>" );
		}


		private void RWBodyDetails_ZVK( StringBuilder sb )
		{
			sb.Append( "<td align=\"center\">" );
			sb.Append( "№ " + _Number + "<br>от<br>" + Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime( _Date ).ToString( "dd.MM.yyyy" ) );
			sb.Append( "</td>" );
		}


		private void RWFooter( StringBuilder sb )
		{
			string sep = "<tr><td>&nbsp;</td></tr>";

			// базис поставки
			if( ZvkBuy != null && ZvkBuy._BasisName.Length > 0 )
			{
				sb.Append( "<tr><td><p style=\"padding-left: 25px;\">" + ZvkBuy._BasisName + "</p></td></tr>" );
				sb.Append( sep );
			}

			// дата отгрузки
			string datePeriod = "Дата отгрузки c " + Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime( _Date ).ToString( "dd.MM.yyyy" );

			if( _ShipmentDate != "" )
				datePeriod += " по " + Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime( _ShipmentDate ).ToString( "dd.MM.yyyy" );

			sb.Append( "<tr><td>" );
			sb.Append( "<p style=\"padding-left: 25px;\">" + datePeriod + "</p>" );
			sb.Append( "</td></tr>" );
			sb.Append( sep );

			// грузополучатель
			if( _GPPerson.Length > 0 )
			{
				string GPName = "";
				Person.Card crd = GPPerson.GetCard( _Date.Length == 0 ? DateTime.Today : Date );
				if( crd != null )
					GPName = crd.NameRus.Length > 0 ? crd.NameRus : crd.NameLat;
				else
					GPName = GPPerson._Name;

				sb.Append( "<tr><td>" );
				sb.Append( "<p style=\"padding-left: 25px;\">Грузополучатель " + GPName );
				if( _GPAddressRus.Length > 0 )
					sb.Append( "<br/>" + _GPAddressRus );
				if( _GPAddressLat.Length > 0 )
					sb.Append( "<br/>" + _GPAddressLat );
				sb.Append( "</p>" );
				sb.Append( "</td></tr>" );
				sb.Append( sep );
			}

			// плательщик
			sb.Append( "<tr><td>" );
			sb.Append( "<p style=\"padding-left: 25px;\">Плательщик " + _PlatelschikData + "</p>" );
			sb.Append( "</td></tr>" );
			sb.Append( sep );
		}

		#endregion

		#region Редактор печатной формы заявки на отгрузку для вида транспорта "Автомобильный транспорт"

		private string GetAutoText()
		{
			StringBuilder sb = new StringBuilder();
			string _sep = "<tr><td><span style=\"height:{0}px;\">&nbsp;</span></td></tr>";

			sb.Append( "<table cellpadding='0' cellspacing='0' style= 'BORDER: white 1px solid; FONT-SIZE: 10pt; WIDTH: 18cm; FONT-FAMILY: Verdana; BORDER-COLLAPSE: collapse; MARGIN-LEFT:30px' >" );
			RenderHeader( sb, true );
			AutoSubHeader( sb );
			AutoBody( sb );
			sb.Append( String.Format( _sep, 10 ) );
			if( _Primechanie != "" ) RenderFooter_Prim( sb );
			sb.Append( String.Format( _sep, 80 ) );
			Footer_Sign( sb );
			sb.Append( String.Format( _sep, 60 ) );
			BarCode( sb );
			sb.Append( "</table>" );
			return sb.ToString();
		}


		private void AutoSubHeader( StringBuilder sb )
		{
			// номер заявки на отгрузку
			sb.Append( "<tr>" );
			sb.Append( "<td align=\"left\">" );
			sb.Append( "<p style=\"padding: 25px 0;\">Исх. № <b>" +
				_Number + "</b> от " + Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime( _Date ).ToString( "dd.MM.yyyy" ) + "</p>" );
			sb.Append( "</td>" );
			sb.Append( "</tr>" );

			// номер договора-основания
			sb.Append( "<tr>" );
			sb.Append( "<td>" );
			sb.Append( "<p style=\"text-indent: 25px;padding-bottom:15px;\">В соответствии с договором подряда № <b>" );
			sb.Append( Dogovors[0]._Number );
			sb.Append( "</b> от <b>" );
			sb.Append( Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime( Dogovors[0]._Date ).ToString( "dd.MM.yyyy" ) );
			sb.Append( "</b> просим Вас произвести отгрузку следующей продукции:</p>" );
			sb.Append( "</td>" );
			sb.Append( "</tr>" );
		}


		private void AutoBody( StringBuilder sb )
		{
			sb.Append( "<tr>" );
			sb.Append( "<td>" );
			AutoBodyPositions( sb );
			sb.Append( "<br/>" );
			AutoBodyDetails( sb );
			sb.Append( "</td>" );
			sb.Append( "</tr>" );
		}


		private void AutoBodyPositions( StringBuilder sb )
		{
			sb.Append( "<table cellpadding=\"0\" cellspacing=\"0\" border=\"1\" style=\"font-size: 10pt; width: 18cm; font-family: Verdana; padding:3px;\">" );
			sb.Append( "<tr style=\"font-weight: bold;\">" );
			sb.Append( "<td style=\"width: 50%;\">Наименование продукции</td>" );
			sb.Append( "<td style=\"width: 50%;\">Количество</td>" );
			sb.Append( "</tr>" );

			StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _Positions );
			Position pos = null;

			for( int i = 0; i < col.Count; i++ )
			{
				pos = new Position( col[ i ] );
				sb.Append( "<tr>" );
				RWBodyDetails_Product( pos, sb );
				AutoBodyDetails_Kolichestvo( pos, sb );
				sb.Append( "</tr>" );
			}
			sb.Append( "</table>" );
		}


		private void AutoBodyDetails_Kolichestvo( Position pos, StringBuilder sb )
		{
			NumberFormatInfo nfiDouble = (NumberFormatInfo) NumberFormatInfo.CurrentInfo.Clone();
			nfiDouble.CurrencySymbol = "";
			nfiDouble.CurrencyDecimalDigits = 3;
			if( pos._Resource.Length > 0 && pos.Resource.Unavailable )
				nfiDouble.CurrencyDecimalDigits = pos.Resource.GetScale4Unit( pos._Unit, 3 );

			sb.Append( "<td align=\"center\" >" );
			if( pos._Kolichestvo.Length > 0 )
				sb.Append( Kesco.Lib.Web.ConvertExtention.Convert.Str2Double( pos._Kolichestvo ).ToString( "C", nfiDouble ) +
				" " + pos.Unit.SymbolRus);
			sb.Append( "</td>" );
		}


		private void AutoBodyDetails( StringBuilder sb )
		{
			sb.Append( "<table cellpadding=\"0\" cellspacing=\"0\" border=\"1\" style=\"font-size: 10pt; width: 18cm; font-family: Verdana; padding:3px;\">" );

			sb.Append( "<tr>" );
			sb.Append( "<td style=\"width: 50%;font-weight: bold;\">Дата отгрузки</td>" );
			sb.Append( "<td style=\"width: 50%;\">" + ( _ShipmentDate == "" ? "&nbsp;" : Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime( _ShipmentDate ).ToString( "dd.MM.yyyy" ) ) + "</td>" );
			sb.Append( "</tr>" );
			sb.Append( "<tr>" );
			sb.Append( "<td style=\"font-weight: bold;\">Автомобиль</td>" );
			sb.Append( "<td>" + ( _Auto == "" ? "&nbsp;" : _Auto ) + "</td>" );
			sb.Append( "</tr>" );
			sb.Append( "<tr>" );
			sb.Append( "<td style=\"font-weight: bold;\">Номер транспортного средства</td>" );
			sb.Append( "<td>" + ( _AutoNumber == "" ? "&nbsp;" : _AutoNumber ) + "</td>" );
			sb.Append( "</tr>" );
			sb.Append( "<tr>" );
			sb.Append( "<td style=\"font-weight: bold;\">Номер прицепа</td>" );
			sb.Append( "<td>" + ( _TrailerNumber == "" ? "&nbsp;" : _TrailerNumber ) + "</td>" );
			sb.Append( "</tr>" );
			sb.Append( "<tr>" );

			string Driver = "";
			Driver += _Driver + "<br/>Паспорт серии " + _PassportSeries + " номер " + _PassportNumber +
				"<br/>Выдан " + _PassportOVD +
				( _PassportDate == "" ? "" : " " + Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime( _PassportDate ).ToString( "dd.MM.yyyy" ) );

			sb.Append( "<td style=\"font-weight: bold;\">Водитель, паспортные данные</td>" );
			sb.Append( "<td>" + Driver + "</td>" );
			sb.Append( "</tr>" );
			sb.Append( "</table>" );

			sb.Append( "<br/>" );
			sb.Append( "<table cellpadding=\"0\" cellspacing=\"0\" border=\"1\" style=\"font-size: 10pt; width: 18cm; font-family: Verdana; padding:3px;\">" );
			sb.Append( "<tr>" );
			sb.Append( "<td style=\"width: 50%;font-weight: bold;\">Грузополучатель для ТТН</td>" );
			sb.Append( "<td style=\"width: 50%;\">" + ( _GPPersonData == "" ? "&nbsp;" : _GPPersonData ) + "</td>" );
			sb.Append( "</tr>" );

			sb.Append( "<tr>" );
			sb.Append( "<td style=\"width: 50%;font-weight: bold;\">Плательщик, заказчик для ТТН</td>" );
			sb.Append( "<td style=\"width: 50%;\">" + ( _PlatelschikData == "" ? "&nbsp;" : _PlatelschikData ) + "</td>" );
			sb.Append( "</tr>" );
			sb.Append( "</table>" );
		}

		#endregion

		#endregion
	}
}