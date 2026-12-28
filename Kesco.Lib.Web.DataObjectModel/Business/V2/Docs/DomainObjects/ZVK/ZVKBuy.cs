using System;
using System.Collections.Specialized;
using System.Data;
using System.IO;
using System.Text.RegularExpressions;
using Kesco.Lib.Web.Corporate;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Dogovora;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Persons;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Resources;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.ZVK
{
	public class ZVKBuy : Doc
	{
		public class Position : Kesco.Lib.Web.Entities.Entity
		{
			private static StringDictionary defaultMapping;

			public static StringDictionary DefaultMapping
			{
				get { return defaultMapping; }
			}


			public string _ZVKBuy
			{
				get { return GetProp( "zvkbuy" ); }
				set { SetProp( "zvkbuy", value ); }
			}
			public ZVKBuy ZVKBuy
			{
				get { return _ZVKBuy.Length == 0 ? null : new ZVKBuy( _ZVKBuy ); }
			}


			public string _SrokIspolneniya
			{
				get { return GetProp( "srokispolneniya" ); }
				set { SetProp( "srokispolneniya", value ); }
			}
			public DateTime SrokIspolneniya
			{
				get { return Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime( _SrokIspolneniya ); }
			}


			public string _GPPerson
			{
				get { return GetProp( "gpperson" ); }
				set { SetProp( "gpperson", value ); }
			}
			public Person GPPerson
			{
				get { return _GPPerson.Length == 0 ? null : new Person( _GPPerson ); }
			}


			public string _GPTRWesel
			{
				get { return GetProp( "gptrwesel" ); }
				set { SetProp( "gptrwesel", value ); }
			}
			public TRWesel GPTRWesel
			{
				get { return _GPTRWesel.Length == 0 ? null : new TRWesel( _GPTRWesel ); }
			}


			public string _GPAddress
			{
				get { return GetProp( "gpaddress" ); }
				set { SetProp( "gpaddress", value ); }
			}
			public ContactAdv GPAddress
			{
				get { return _GPAddress.Length == 0 ? null : new ContactAdv( _GPAddress ); }
			}


			public string _GPSklad
			{
				get { return GetProp( "gpsklad" ); }
				set { SetProp( "gpsklad", value ); }
			}
			public Sklad2 GPSklad
			{
				get { return _GPSklad.Length == 0 ? null : new Sklad2( _GPSklad ); }
			}


			public string _Resource
			{
				get { return GetProp( "resource" ); }
				set { SetProp( "resource", value ); }
			}
			public Resource Resource
			{
				get { return _Resource.Length == 0 ? null : new Resource( _Resource ); }
			}


			public string _Unit
			{
				get { return GetProp( "unit" ); }
				set { SetProp( "unit", value ); }
			}
			public Unit Unit
			{
				get { return _Unit.Length == 0 ? null : new Unit( _Unit ); }
			}


			public string _Kolichestvo
			{
				get { return GetProp( "kolichestvo" ); }
				set { SetProp( "kolichestvo", value ); }
			}
			public double Kolichestvo
			{
				get { return Kesco.Lib.Web.ConvertExtention.Convert.Str2Double( _Kolichestvo ); }
			}


			public string _Cost
			{
				get
				{
					string s = GetProp( "cost" );
					//if( !Regex.IsMatch( s, "^(-){0,1}[0-9]+(\\.[0-9]{1,4})?$",RegexOptions.IgnoreCase ) )
					if( !Regex.IsMatch( s, "^(\\d|,|[.])+$", RegexOptions.IgnoreCase ) )
						return "";

					return s;
				}
				set { SetProp( "cost", value ); }
			}


			public string _Currency
			{
				get { return GetProp( "currency" ); }
				set { SetProp( "currency", value ); }
			}
			public Currency Currency
			{
				get { return _Currency.Length == 0 ? null : new Currency( _Currency ); }
			}


			public string _Editor
			{
				get { return GetProp( "editor" ); }
			}
			public Employee Editor
			{
				get { return _Editor.Length == 0 ? null : new Employee( _Editor ); }
			}


			public string _Edited
			{
				get { return GetProp( "edited" ); }
			}
			public DateTime Edited
			{
				get { return Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime( _Edited ); }
			}


			public string _Notes
			{
				get { return GetProp( "notes" ); }
				set { SetProp( "notes", value ); }
			}


			public override void Load()
			{
				DataTable dt = new DataTable();
				Env.Docs.Find( "SELECT * FROM vwПозицииЗаявокНаПокупку WHERE КодПозицииЗаявкиНаПокупку=" + _ID, dt );
				if( dt.Rows.Count == 1 ) Populate( dt.Rows[ 0 ], DefaultMapping );
				else props[ "unavailable" ] = "1";
			}


			static Position()
			{
				defaultMapping = new StringDictionary();
				defaultMapping.Add( "КодПозицииЗаявкиНаПокупку", "id" );
				defaultMapping.Add( "КодДокумента", "zvkbuy" );
				defaultMapping.Add( "СрокИсполнения", "srokispolneniya" );

				defaultMapping.Add( "КодЛицаГП", "gpperson" );
				defaultMapping.Add( "КодКонтактаГП", "gpaddress" );
				defaultMapping.Add( "КодСкладаГП", "gpsklad" );
				defaultMapping.Add( "КодТУГП", "gptrwesel" );
				defaultMapping.Add( "ОсобыеОтметки", "notes" );

				defaultMapping.Add( "КодРесурса", "resource" );

				defaultMapping.Add( "Количество", "kolichestvo" );
				defaultMapping.Add( "КодЕдиницыИзмерения", "unit" );

				defaultMapping.Add( "Цена", "cost" );
				defaultMapping.Add( "КодВалюты", "currency" );
				defaultMapping.Add( "Изменил", "editor" );
				defaultMapping.Add( "Изменено", "edited" );
			}


			public Position( string id ) : base( id, "Position", Env.Docs )
			{
			}
		}


		//Лица
		/// <summary>
		/// Продавец
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   ProdavetsField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "446" ); }
		}

		/// <summary>
		/// Покупатель
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   PokupatelField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "444" ); }
		}

		//документы-основания
		/// <summary>
		/// Договор поставки
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   DogovorField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "448" ); }
		}

		/// <summary>
		/// Приложение к договору поствки
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   PrilozhenieField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "449" ); }
		}

		//Прочее
		/// <summary>
		/// Базис поставки
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   BazisPostavkiField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "678" ); }
		}

		/// <summary>
		/// Транспортный узел
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   WeselField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "1601" ); }
		}

		/// <summary>
		/// Поле документа "Название базиса поставки"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   BasisNameField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "1698" ); }
		}

		/// <summary>
		/// Название базиса поставки
		/// </summary>
		public string _BasisName
		{
			get { return GetPropData( BasisNameField ); }
			set { SetProp( BasisNameField, value ); }
		}

		/// <summary>
		/// позиции
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   PositionField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "688" ); }
		}

		public string _Prodavets
		{
			get { return GetPropData( ProdavetsField ); }
			set { SetProp( ProdavetsField, value ); }
		}

		public string _Pokupatel
		{
			get { return GetPropData( PokupatelField ); }
			set { SetProp( PokupatelField, value ); }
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


		/// <summary>
		/// текст документа
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   DocTextField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "100001" ); }
		}

		public string _DocText
		{
			get { return GetPropData( DocTextField ); }
			set { SetProp( DocTextField, value ); }
		}

		public Person Prodavets
		{
			get { return _Prodavets.Length == 0 ? null : new Person( _Prodavets ); }
		}

		public Person Pokupatel
		{
			get { return _Pokupatel.Length == 0 ? null : new Person( _Pokupatel ); }
		}

		public Dogovor Dogovor
		{
			get { return _Dogovor.Length == 0 ? null : new Dogovor( _Dogovor ); }
		}

		/// <summary>
		/// приложение (либо просто, либо к договору)
		/// </summary>
		public Doc Prilozhenie
		{
			get { return _Prilozhenie.Length == 0 ? null : new Doc( _Prilozhenie ); }
		}

		#region ПозицииЗаявок

		public string _Positions
		{
			get { return GetProp( "positions", new Kesco.Lib.Web.Entities.LoadDelegate( LoadPositions ) ); }
			set { SetProp( "positions", value ); }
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
			Env.Docs.Find( "SELECT * FROM vwПозицииЗаявокНаПокупку WHERE КодДокумента=" + _ID, dt );

			Position pos;
			StringCollection col = new StringCollection();

			for( int i = 0; i < dt.Rows.Count; i++ )
			{
				pos = new Position( dt.Rows[ i ][ "КодПозицииЗаявкиНаПокупку" ].ToString() );
				pos.Populate( dt.Rows[ i ], Position.DefaultMapping );
				col.Add( pos._ID );
			}

			props[ "positions" ] = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str( col );
		}


		protected override void RenderCmdTextSavePositions( StringWriter w )
		{
			StringCollection del = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( props.ContainsKey( "positions" ) ? props[ "positions" ] : "" ); //deleted (по аналогии с тригерами)
			StringCollection ins = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _Positions ); //inserted

			foreach( string _pos in del )
				if( !ins.Contains( _pos ) )
					RenderCmdTextSavePositionDelete( w, _pos );
			foreach( string _pos in ins )
				if( del.Contains( _pos ) ) RenderCmdTextSavePositionUpdate( w, _pos );
				else RenderCmdTextSavePositionInsert( w, _pos );
		}


		private void RenderCmdTextSavePositionInsert( StringWriter w, string _position )
		{
			int n = 0;
			int colpos = -1;
			int pos = w.GetStringBuilder().Length;

			w.Write( "\nINSERT vwПозицииЗаявокНаПокупку(" );
			colpos = w.GetStringBuilder().Length;
			w.Write( "\n)VALUES(" );
			RenderCmdTextSavePositionInsertUpdateParameters( w, ref colpos, ref n, _position );
			w.Write( ")" );
			RenderCmdTextOnError( w );

			if( n > 0 ) modifiedCounter += n;
			else w.GetStringBuilder().Length = pos;
		}


		private void RenderCmdTextSavePositionUpdate( StringWriter w, string _position )
		{
			int n = 0;
			int colpos = -1;
			int pos = w.GetStringBuilder().Length;

			w.Write( "\nUPDATE vwПозицииЗаявокНаПокупку SET" );
			RenderCmdTextSavePositionInsertUpdateParameters( w, ref colpos, ref n, _position );
			w.Write( "\nWHERE КодПозицииЗаявкиНаПокупку=" + _position );
			RenderCmdTextOnError( w );

			if( n == 0 ) w.GetStringBuilder().Length = pos; //отменяем чего записали
			else modifiedCounter += n;
		}


		private void RenderCmdTextSavePositionInsertUpdateParameters( StringWriter w, ref int colpos, ref int n, string _position )
		{
			Position pos = new Position( _position );
			Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();

			RenderCmdTextParameter( w, ref colpos, ref n, "КодДокумента", "@id" );

			if( pos.IsPropModified( "srokispolneniya" ) ) RenderCmdTextParameter( w, ref colpos, ref n, "СрокИсполнения", pos._SrokIspolneniya, "dt" );
			if( pos.IsPropModified( "gpperson" ) ) RenderCmdTextParameter( w, ref colpos, ref n, "КодЛицаГП", pos._GPPerson );
			if( pos.IsPropModified( "gpaddress" ) ) RenderCmdTextParameter( w, ref colpos, ref n, "КодКонтактаГП", pos._GPAddress );
			if( pos.IsPropModified( "gpsklad" ) ) RenderCmdTextParameter( w, ref colpos, ref n, "КодСкладаГП", pos._GPSklad );
			if( pos.IsPropModified( "gptrwesel" ) ) RenderCmdTextParameter( w, ref colpos, ref n, "КодТУГП", pos._GPTRWesel );
			if( pos.IsPropModified( "notes" ) ) RenderCmdTextParameter( w, ref colpos, ref n, "ОсобыеОтметки", pos._Notes, "st" );
			if( pos.IsPropModified( "resource" ) ) RenderCmdTextParameter( w, ref colpos, ref n, "КодРесурса", pos._Resource );
			if( pos.IsPropModified( "kolichestvo" ) ) RenderCmdTextParameter( w, ref colpos, ref n, "Количество", pos._Kolichestvo );
			if( pos.IsPropModified( "unit" ) ) RenderCmdTextParameter( w, ref colpos, ref n, "КодЕдиницыИзмерения", pos._Unit );
			if( pos.IsPropModified( "cost" ) ) RenderCmdTextParameter( w, ref colpos, ref n, "Цена", pos._Cost, "st" );
			if( pos.IsPropModified( "currency" ) ) RenderCmdTextParameter( w, ref colpos, ref n, "КодВалюты", pos._Currency );
			RenderCmdTextParameter( w, ref colpos, ref n, "Изменил", p._CurrentEmployee ); //добавляем всегда
			RenderCmdTextParameter( w, ref colpos, ref n, "Изменено", "GetUTCDate()" ); //добавляем всегда

			n -= 3;
		}


		private void RenderCmdTextSavePositionDelete( StringWriter w, string _position )
		{
			w.Write( "\nDELETE vwПозицииЗаявокНаПокупку WHERE КодПозицииЗаявкиНаПокупку=" + _position );
			RenderCmdTextOnError( w );
			modifiedCounter++;
		}

		#endregion

		public ZVKBuy( string id ) : base( id )
		{
			_Type = Kesco.Lib.Web.DocTypes.DocType._ZVKBuy;
		}
	}
}