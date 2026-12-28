using System;
using System.Collections.Specialized;
using System.Data;
using System.IO;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs
{
	/// <summary>
	/// Базовый класс для служебки и заявки на заказ ЖД плана
	/// </summary>
	public abstract class BaseRWPlan : Doc
	{
		/// <summary>
		/// Позиция поля "Станции Погранперехода"
		/// </summary>
		public class PositionWesel : Kesco.Lib.Web.Entities.Entity
		{
			private static StringDictionary defaultMapping;

			public static StringDictionary DefaultMapping
			{
				get { return defaultMapping; }
			}


			/// <summary>
			/// Код документа
			/// </summary>
			public string _Doc
			{
				get { return GetProp( "iddoc" ); }
				set { SetProp( "iddoc", value ); }
			}
			public V2.Docs.SZ.OTG Doc
			{
				get { return _Doc.Length == 0 ? null : new V2.Docs.SZ.OTG( _Doc ); }
			}


			/// <summary>
			/// КодТранспортногоУзла
			/// </summary>
			public string _GPBorderWesel
			{
				get { return GetProp( "wesel" ); }
				set { SetProp( "wesel", value ); }
			}
			public V2.TRWesel GPBorderWesel
			{
				get { return _GPBorderWesel.Length == 0 ? null : new V2.TRWesel( _GPBorderWesel ); }
			}


			public override void Load()
			{
				DataTable dt = new DataTable();
				Kesco.Lib.Web.DataObjectModel.Env.Docs.Find( "SELECT * FROM vwЖДСтанцииПогранперехода WHERE КодДокумента=" + _ID, dt );
				if( dt.Rows.Count == 1 ) Populate( dt.Rows[ 0 ], DefaultMapping );
				else props[ "unavailable" ] = "1";
			}


			static PositionWesel()
			{
				defaultMapping = new StringDictionary();
				defaultMapping.Add( "КодЖДСтанцииПогранперехода", "id" );
				defaultMapping.Add( "КодДокумента", "iddoc" );
				defaultMapping.Add( "КодТранспортногоУзла", "wesel" );
			}


			public PositionWesel( string id ) : base( id, "PosWesel", Kesco.Lib.Web.DataObjectModel.Env.Docs )
			{
			}
		}


		/// <summary>
		/// Позиция поля "Экспедиторы за границей"
		/// </summary>
		public class PositionAgentAbroad : Kesco.Lib.Web.Entities.Entity
		{
			private static StringDictionary defaultMapping;

			public static StringDictionary DefaultMapping
			{
				get { return defaultMapping; }
			}


			/// <summary>
			/// Код документа
			/// </summary>
			public string _Doc
			{
				get { return GetProp( "iddoc" ); }
				set { SetProp( "iddoc", value ); }
			}
			public V2.Docs.SZ.OTG Doc
			{
				get { return _Doc.Length == 0 ? null : new V2.Docs.SZ.OTG( _Doc ); }
			}


			/// <summary>
			/// Код лица
			/// </summary>
			public string _AgentBorder
			{
				get { return GetProp( "person" ); }
				set { SetProp( "person", value ); }
			}
			public V2.Person Agent
			{
				get { return _AgentBorder.Length == 0 ? null : new V2.Person( _AgentBorder ); }
			}


			public override void Load()
			{
				DataTable dt = new DataTable();
				Kesco.Lib.Web.DataObjectModel.Env.Docs.Find( "SELECT * FROM vwЭкспедиторыЗаГраницей WHERE КодДокумента=" + _ID, dt );
				if( dt.Rows.Count == 1 ) Populate( dt.Rows[ 0 ], DefaultMapping );
				else props[ "unavailable" ] = "1";
			}


			static PositionAgentAbroad()
			{
				defaultMapping = new StringDictionary();
				defaultMapping.Add( "КодЭкспедитораЗаГраницей", "id" );
				defaultMapping.Add( "КодДокумента", "iddoc" );
				defaultMapping.Add( "КодЛица", "person" );
			}


			public PositionAgentAbroad( string id ) : base( id, "PosAgent", Kesco.Lib.Web.DataObjectModel.Env.Docs )
			{
			}
		}

		#region Описание полей и свойств

		/// <summary>
		/// Поле "Месяц отгрузки"
		/// </summary>
		public abstract Kesco.Lib.Web.DocTypes.Field MonthShipField { get; }
		/// <summary>
		/// Месяц отгрузки
		/// </summary>
		public string _MonthShip
		{
			get { return GetPropData( MonthShipField ); }
			set { SetProp( MonthShipField, value ); }
		}
		/// <summary>
		/// Месяц отгрузки
		/// </summary>
		public DateTime MonthShip
		{
			get { return _MonthShip.Length == 0 ? DateTime.MinValue :  Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime( _MonthShip ); }
		}


		/// <summary>
		/// Поле "Продавец" или "Исполнитель"
		/// </summary>
		public abstract Kesco.Lib.Web.DocTypes.Field ProdavetsField { get; }
		/// <summary>
		/// Id продавца (исполнителя)
		/// </summary>
		public string _Prodavets
		{
			get { return GetPropData( ProdavetsField ); }
			set { SetProp( ProdavetsField, value ); }
		}
		/// <summary>
		/// Продавец (исполнитель)
		/// </summary>
		public Person Prodavets
		{
			get { return _Prodavets.Length == 0 ? null : new V2.Person( _Prodavets ); }
		}

		/// <summary>
		/// Поле "Название продавца" (исполнителя)
		/// </summary>
		public abstract Kesco.Lib.Web.DocTypes.Field ProdavetsNameField { get; }
		/// <summary>
		/// Название продавца (исполнителя)
		/// </summary>
		public string _ProdavetsName
		{
			get { return GetPropData( ProdavetsNameField ); }
			set { SetProp( ProdavetsNameField, value ); }
		}


		/// <summary>
		/// Поле "Покупатель" или "Организация"
		/// </summary>
		public abstract Kesco.Lib.Web.DocTypes.Field PokupatelField { get; }
		/// <summary>
		/// Id покупателя (организации)
		/// </summary>
		public string _Pokupatel
		{
			get { return GetPropData( PokupatelField ); }
			set { SetProp( PokupatelField, value ); }
		}
		/// <summary>
		/// Покупатель (Организация)
		/// </summary>
		public Person Pokupatel
		{
			get { return _Pokupatel.Length == 0 ? null : new Person( _Pokupatel ); }
		}

		/// <summary>
		/// Поле "Название покупателя" (организации)
		/// </summary>
		public abstract Kesco.Lib.Web.DocTypes.Field PokupatelNameField { get; }
		/// <summary>
		/// Название покупателя (организации)
		/// </summary>
		public string _PokupatelName
		{
			get { return GetPropData( PokupatelNameField ); }
			set { SetProp( PokupatelNameField, value ); }
		}


		/// <summary>
		/// Поле "Договор"
		/// </summary>
		public abstract Kesco.Lib.Web.DocTypes.Field DogovorField { get; }
		/// <summary>
		/// Id договора
		/// </summary>
		public string _Dogovor
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _GetBaseDocs( DogovorField._ID ) );
				return col.Count > 0 ? col[ 0 ] : "";
			}
			set { _SetBaseDocs( DogovorField._ID, value ); }
		}
		/// <summary>
		/// Договор поставки, купли-продажи, контракт
		/// </summary>
		public V2.Docs.Dogovora.Dogovor Dogovor
		{
			get { return _Dogovor.Length == 0 ? null : new V2.Docs.Dogovora.Dogovor( _Dogovor ); }
		}


		/// <summary>
		/// Поле "Продукт"
		/// </summary>
		public abstract Kesco.Lib.Web.DocTypes.Field ResourceField { get; }
		/// <summary>
		/// Id продукта
		/// </summary>
		public string _Resource
		{
			get { return GetPropData( ResourceField ); }
			set { SetProp( ResourceField, value ); }
		}
		/// <summary>
		/// Продукт
		/// </summary>
		public V2.Resources.Resource Resource
		{
			get { return _Resource.Length == 0 ? null : new V2.Resources.Resource( _Resource ); }
		}


		/// <summary>
		/// Поле "Количество"
		/// </summary>
		public abstract Kesco.Lib.Web.DocTypes.Field KolichestvoField { get; }
		/// <summary>
		/// Количество
		/// </summary>
		public string _Kolichestvo
		{
			get { return GetPropData( KolichestvoField ); }
			set { SetProp( KolichestvoField, value ); }
		}
		/// <summary>
		/// Количество
		/// </summary>
		public double Kolichestvo
		{
			get { return _Kolichestvo.Length == 0 ? 0 : Kesco.Lib.Web.ConvertExtention.Convert.Str2Double( _Kolichestvo ); }
		}


		/// <summary>
		/// Поле "Единица измерения"
		/// </summary>
		public abstract Kesco.Lib.Web.DocTypes.Field UnitField { get; }
		/// <summary>
		/// Единица измерения
		/// </summary>
		public V2.Resources.Unit Unit
		{
			get { return _Unit.Length == 0 ? null : new V2.Resources.Unit( _Unit ); }
		}

		#region Грузополучатель

		/// <summary>
		/// Поле "Грузополучатель"
		/// </summary>
		public abstract Kesco.Lib.Web.DocTypes.Field GPField { get; }
		/// <summary>
		/// Id грузополучателя
		/// </summary>
		public string _GP
		{
			get { return GetPropData( GPField ); }
			set { SetProp( GPField, value ); }
		}
		/// <summary>
		/// Грузополучатель
		/// </summary>
		public Person GP
		{
			get { return _GP.Length == 0 ? null : new Person( _GP ); }
		}

		/// <summary>
		/// Поле "Название грузополучателя" (организации)
		/// </summary>
		public abstract Kesco.Lib.Web.DocTypes.Field GPNameField { get; }
		/// <summary>
		/// Название грузополучателя
		/// </summary>
		public string _GPName
		{
			get { return GetPropData( GPNameField ); }
			set { SetProp( GPNameField, value ); }
		}

		/// <summary>
		/// Поле "Код грузополучателя"
		/// </summary>
		public abstract Kesco.Lib.Web.DocTypes.Field GPRwIdField { get; }
		/// <summary>
		/// Код грузополучателя
		/// </summary>
		public string _GPRwId
		{
			get { return GetPropData( GPRwIdField ); }
			set { SetProp( GPRwIdField, value ); }
		}

		/// <summary>
		/// Поле "Код ОКПО"
		/// </summary>
		public abstract Kesco.Lib.Web.DocTypes.Field GPOkpoField { get; }
		/// <summary>
		/// Код ОКПО грузополучателя
		/// </summary>
		public string _GPOkpo
		{
			get { return GetPropData( GPOkpoField ); }
			set { SetProp( GPOkpoField, value ); }
		}

		/// <summary>
		/// Поле "Почтовый адрес"
		/// </summary>
		public abstract Kesco.Lib.Web.DocTypes.Field GPAddressField { get; }
		/// <summary>
		/// Почтовый адрес грузополучателя
		/// </summary>
		public string _GPAddress
		{
			get { return GetPropData( GPAddressField ); }
			set { SetProp( GPAddressField, value ); }
		}

		#endregion

		#region Станции

		/// <summary>
		/// Поле "Станция назначения"
		/// </summary>
		public abstract Kesco.Lib.Web.DocTypes.Field GPWeselField { get; }
		/// <summary>
		/// Id станции назначения
		/// </summary>
		public string _GPWesel
		{
			get { return GetPropData( GPWeselField ); }
			set { SetProp( GPWeselField, value ); }
		}
		/// <summary>
		/// Станция назначения
		/// </summary>
		public V2.TRWesel GPWesel
		{
			get { return _GPWesel.Length == 0 ? null : new V2.TRWesel( _GPWesel ); }
		}


		/// <summary>
		/// Поле "Станции погранперехода"
		/// </summary>
		public abstract Kesco.Lib.Web.DocTypes.Field GPBorderWeselField { get; }
		/// <summary>
		/// Ids станций погранперехода
		/// </summary>
		public string _GPBorderWesel
		{
			get { return GetProp( "positions", new Kesco.Lib.Web.Entities.LoadDelegate( LoadWesels ) ); }
			set { SetProp( "positions", value ); }
		}
		/// <summary>
		/// Станции погранперехода
		/// </summary>
		public V2.TRWesel[] GPBorderWesel
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _GPBorderWesel );
				V2.TRWesel[] arr = new V2.TRWesel[col.Count];
				for( int i = 0; i < arr.Length; i++ ) arr[ i ] = new TRWesel( col[ i ] );
				return arr;
			}
		}

		public void LoadWesels()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Docs.Find( "SELECT * FROM vwЖДСтанцииПогранперехода WHERE КодДокумента=" + _ID, dt );

			PositionWesel pos;
			StringCollection col = new StringCollection();

			for( int i = 0; i < dt.Rows.Count; i++ )
			{
				pos = new PositionWesel( dt.Rows[ i ][ "КодТранспортногоУзла" ].ToString() );
				pos.Populate( dt.Rows[ i ], PositionWesel.DefaultMapping );
				col.Add( pos._GPBorderWesel );
			}

			props[ "positions" ] = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str( col );
		}

		#endregion

		/// <summary>
		/// Поле "Особые отметки"
		/// </summary>
		public abstract Kesco.Lib.Web.DocTypes.Field GPNoteField { get; }
		/// <summary>
		/// Особые отметки
		/// </summary>
		public string _GPNote
		{
			get { return GetPropData( GPNoteField ); }
			set { SetProp( GPNoteField, value ); }
		}

		#region Экспедиторы

		/// <summary>
		/// Поле "Экспедитор по РЖД"
		/// </summary>
		public abstract Kesco.Lib.Web.DocTypes.Field AgentRFField { get; }
		/// <summary>
		/// Id экспедитора по РЖД
		/// </summary>
		public string _AgentRF
		{
			get { return GetPropData( AgentRFField ); }
			set { SetProp( AgentRFField, value ); }
		}
		/// <summary>
		/// Экспедитор по РЖД
		/// </summary>
		public Person AgentRF
		{
			get { return _AgentRF.Length == 0 ? null : new V2.Person( _AgentRF ); }
		}

		/// <summary>
		/// Поле "Название экспедитора"
		/// </summary>
		public abstract Kesco.Lib.Web.DocTypes.Field AgentRFNameField { get; }
		/// <summary>
		/// Название экспедитора
		/// </summary>
		public string _AgentRFName
		{
			get { return GetPropData( AgentRFNameField ); }
			set { SetProp( AgentRFNameField , value ); }
		}

		/// <summary>
		/// Поле "Код ОКПО экспедитора"
		/// </summary>
		public abstract Kesco.Lib.Web.DocTypes.Field AgentRFOkpoField { get; }
		/// <summary>
		/// Код ОКПО экспедитора
		/// </summary>
		public string _AgentRFOkpo
		{
			get { return GetPropData( AgentRFOkpoField  ); }
			set { SetProp( AgentRFOkpoField , value ); }
		}

		/// <summary>
		/// Поле "Адрес экспедитора по РЖД"
		/// </summary>
		public abstract Kesco.Lib.Web.DocTypes.Field AgentRFAddressField { get; }
		/// <summary>
		/// Адрес экспедитора по РЖД
		/// </summary>
		public string _AgentRFAddress
		{
			get { return GetPropData( AgentRFAddressField ); }
			set { SetProp( AgentRFAddressField, value ); }
		}


		/// <summary>
		/// Поле "Экспедиторы за границей" (таблица)
		/// </summary>
		public abstract Kesco.Lib.Web.DocTypes.Field AgentsAbroadField { get; }
		/// <summary>
		/// Ids экспедиторов за границей
		/// </summary>
		public string _AgentsAbroad
		{
			get { return GetProp( "agents", new Kesco.Lib.Web.Entities.LoadDelegate( LoadAgents ) ); }
			set { SetProp( "agents", value ); }
		}
		/// <summary>
		/// Экспедиторы за границей (таблица)
		/// </summary>
		public V2.Person[] AgentsAbroad
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _AgentsAbroad );
				V2.Person[] arr = new V2.Person[ col.Count ];
				for( int i = 0; i < arr.Length; i++ ) arr[ i ] = new Person( col[ i ] );
				return arr;
			}
		}

		public void LoadAgents()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Docs.Find( "SELECT * FROM vwЭкспедиторыЗаГраницей WHERE КодДокумента=" + _ID, dt );

			PositionAgentAbroad pos;
			StringCollection col = new StringCollection();

			for( int i = 0; i < dt.Rows.Count; i++ )
			{
				pos = new PositionAgentAbroad( dt.Rows[ i ][ "КодЛица" ].ToString() );
				pos.Populate( dt.Rows[ i ], PositionAgentAbroad.DefaultMapping );
				col.Add( pos._AgentBorder );
			}

			props[ "agents" ] = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str( col );
		}


		#endregion

		/// <summary>
		/// Поле "Страна назначения"
		/// </summary>
		public abstract Kesco.Lib.Web.DocTypes.Field CountryField { get; }
		/// <summary>
		/// Id страны назначения
		/// </summary>
		public string _Country
		{
			get { return GetPropData( CountryField ); }
			set { SetProp( CountryField, value ); }
		}
		/// <summary>
		/// Страна назначения
		/// </summary>
		public Corporate.Area Country
		{
			get { return _Country.Length == 0 ? null : new Corporate.Area( _Country ); }
		}


		/// <summary>
		/// Поле "Дополнительные сведения" (примечание)
		/// </summary>
		public abstract Kesco.Lib.Web.DocTypes.Field PrimechanieField { get; }
		/// <summary>
		/// Дополнительные сведения (примечание)
		/// </summary>
		public string _Primechanie
		{
			get { return GetPropData( PrimechanieField ); }
			set { SetProp( PrimechanieField, value ); }
		}

		/// <summary>
		/// Поле "Стандартные дополнительные сведения"
		/// </summary>
		public abstract Kesco.Lib.Web.DocTypes.Field AdvNoteStandartField { get; }
		/// <summary>
		/// Стандартные дополнительные сведения
		/// </summary>
		public string _AdvNoteStandart
		{
			get { return GetPropData( AdvNoteStandartField ); }
			set { SetProp( AdvNoteStandartField, value ); }
		}

		#endregion

		#region Методы сохранения табличных частей

		protected override void RenderCmdTextSavePositions( StringWriter w )
		{
			base.RenderCmdTextSavePositions( w );
			RenderCmdTextSaveTableParts( w, "positions" );
			RenderCmdTextSaveTableParts( w, "agents" );
		}


		/// <summary>
		/// Формирование запроса, изменяющего записи в присоединенных табличных частях
		/// </summary>
		/// <param name="w">поток, в кототрый пишем запрос</param>
		/// <param name="propName">название свойства, в которое вносим изменения</param>
		protected void RenderCmdTextSaveTableParts( StringWriter w, string propName )
		{
			StringCollection del = null;	// deleted (по аналогии с тригерами)
			StringCollection ins = null;	// inserted

			switch( propName )
			{
				case "positions":
					del = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( props.ContainsKey( "positions" ) ? props[ "positions" ] : "" );
					ins = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _GPBorderWesel );

					foreach( string _pos in del )
						if( !ins.Contains( _pos ) )
							RenderCmdTextSaveGPBorderWeselsDelete( w, _pos );

					foreach( string _pos in ins )
						if( !del.Contains( _pos ) )
							RenderCmdTextSaveGPBorderWeselsInsert( w, _pos );
					break;
				case "agents":
					del = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( props.ContainsKey( "agents" ) ? props[ "agents" ] : "" );
					ins = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _AgentsAbroad );

					foreach( string _pos in del )
						if( !ins.Contains( _pos ) )
							RenderCmdTextSaveAgentsAbroadDelete( w, _pos );

					foreach( string _pos in ins )
						if( !del.Contains( _pos ) )
							RenderCmdTextSaveAgentsAbroadInsert( w, _pos );
					break;
			}
		}


		private void RenderCmdTextSaveGPBorderWeselsInsert( StringWriter w, string _move )
		{
			w.Write( "\nINSERT vwЖДСтанцииПогранперехода(КодДокумента,КодТранспортногоУзла)" );
			w.Write( "\nVALUES(@id,{0})", _move );
			RenderCmdTextOnError( w );
			modifiedCounter++;
		}


		private void RenderCmdTextSaveGPBorderWeselsDelete( StringWriter w, string _move )
		{
			w.Write( "\nDELETE vwЖДСтанцииПогранперехода WHERE КодДокумента=@id AND КодТранспортногоУзла=" + _move );
			RenderCmdTextOnError( w );
			modifiedCounter++;
		}


		private void RenderCmdTextSaveAgentsAbroadInsert( StringWriter w, string _move )
		{
			w.Write( "\nINSERT vwЭкспедиторыЗаГраницей(КодДокумента,КодЛица)" );
			w.Write( "\nVALUES(@id,{0})", _move );
			RenderCmdTextOnError( w );
			modifiedCounter++;
		}


		private void RenderCmdTextSaveAgentsAbroadDelete( StringWriter w, string _move )
		{
			w.Write( "\nDELETE vwЭкспедиторыЗаГраницей WHERE КодДокумента=@id AND КодЛица=" + _move );
			RenderCmdTextOnError( w );
			modifiedCounter++;
		}

		#endregion

		public BaseRWPlan( string id ) : base( id ){}
	}
}
