using System;
using System.Collections;
using System.Collections.Specialized;
using System.Data;
using System.IO;
using System.Text.RegularExpressions;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Transactions;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Processing
{
	/// <summary>
	/// Процессинг
	/// </summary>
	public class Prc : Base
	{
		/// <summary>
		/// Матрица для процессинга "одно сырье - ко многим продуктам"
		/// </summary>
		public class Matrix
		{
			public static decimal Round( decimal d, int decimals )
			{
				return Kesco.Lib.Web.ConvertExtention.Convert.Round( d, decimals );
			}


			public bool loading = false;
			private Prc prc;
			private const int maxProducts = 100;
			private const int maxSklads = 20;
			/// <summary>
			/// Производимые продукты
			/// </summary>
			private ArrayList products = new ArrayList();
			/// <summary>
			/// Склады по договору
			/// </summary>
			private ArrayList sklads = new ArrayList();


			/// <summary>
			/// массив с количеством получившемся из полуфабриката
			/// </summary>
			private decimal[] ih = new decimal[maxProducts];
			/// <summary>
			/// массив с процентом выхода продукта
			/// </summary>
			private decimal[] pp = new decimal[maxProducts];
			/// <summary>
			/// массив с фактическим выходом продукта по складам
			/// </summary>
			private decimal[,] fa = new decimal[maxProducts,maxSklads];

			/// <summary>
			/// outgoing half-stuff fact percent	процент выхода полуфабриката фактический выход полуфабриката
			/// </summary>
			public decimal ohFP
			{
				get { return 100 -  Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal( prc._OHLossFP, 0 ); }
				set { prc._OHLossFP =  Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str( 100 - value, 0 ); }
			}

			/// <summary>
			/// loss incoming half-stuff потери при переработке входящего полуфабриката (вычисляется из процессингов прошлых периодов)
			/// </summary>
			public decimal lossIH
			{
				get { return  Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal( prc._IHLossFA, 0 ); }
				set { prc._IHLossFA =  Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str( value, 0 ); }
			}

			public decimal lossPP
			{
				get { return  Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal( prc._LossPP, 0 ); }
				set { prc._LossPP =  Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str( value, 0 ); }
			}

			//prc.FactHalfStuff=d;

			//SetLSIH(proc);
			//prc.LossIncomingHalfStuff=d;

			//SetLSPP(proc);
			//prc.LossPlanPercent=d;

			//SetLSSS(proc);
			//prc.LossFact

			/// <summary>
			/// Производимые продукты
			/// </summary>
			public ArrayList Products
			{
				get { return products; }
			}

			/// <summary>
			/// Склады по договору
			/// </summary>
			public ArrayList Sklads
			{
				get { return sklads; }
			}


			/// <summary>
			/// Количество сырья
			/// </summary>
			public decimal Stuff
			{
				get { return prc.StuffAmount; }
			}


			/// <summary>
			/// Получение индекса продукта
			/// </summary>
			private int GetIndexOfProduct( int product )
			{
				int i = products.IndexOf( product );
				if( i < 0 ) i = products.Add( product );
				if( i >= maxProducts ) throw new Exception( "Превышено максимально допустимое число (" + maxProducts + ") продуктов выхода в процессинге." );
				return i;
			}


			/// <summary>
			/// Получение индекса склада
			/// </summary>
			private int GetIndexOfSklad( int sklad )
			{
				int i = sklads.IndexOf( sklad );
				if( i < 0 ) i = sklads.Add( sklad );
				if( i >= maxSklads ) throw new Exception( "Превышено максимально допустимое число (" + maxSklads + ") складов выхода в переработке." );
				return i;
			}


			public void SetIH( int product, decimal amount )
			{
				int s = -1;
				foreach( int si in sklads )
					if( GetFA( product, si ) == GetIH( product ) + GetPA( product ) )
					{
						s = si;
						break;
					}

				ih[ GetIndexOfProduct( product ) ] = amount;

				if( s > 0 ) SetFA( product, s, GetIH( product ) + GetPA( product ) );
			}


			public decimal GetIH( int product )
			{
				return ih[ GetIndexOfProduct( product ) ];
			}


			public void SetPP( int product, decimal percent )
			{
				int s = -1;

				bool f1 = false;
				if( !loading )
				{
					foreach( int si in sklads )
						if( GetFA( product, (int) sklads[ 0 ] ) == GetIH( product ) + GetPA( product ) )
						{
							s = si;
							break;
						}
					f1 = lossPP == 100 - GetSummPP();
				}
				pp[ GetIndexOfProduct( product ) ] = percent;
				if( !loading )
				{
					if( s > 0 ) SetFA( product, s, GetIH( product ) + GetPA( product ) );
					if( f1 || lossPP == 0 )
						if( GetSummPP() < 100 ) lossPP = 100 - GetSummPP();
				}
			}


			public decimal GetPP( int product )
			{
				return pp[ GetIndexOfProduct( product ) ];
			}


			/// <summary>
			/// планируемый процент
			/// </summary>
			public decimal GetPA( int product )
			{
				return Round( GetPP( product ) * Stuff / 100, 3 );
			}


			public void SetFA( int product, int sklad, decimal fact )
			{
				fa[ GetIndexOfProduct( product ), GetIndexOfSklad( sklad ) ] = fact;
			}


			public decimal GetFA( int product, int sklad )
			{
				return fa[ GetIndexOfProduct( product ), GetIndexOfSklad( sklad ) ];
			}


			public decimal GetFA( int product )
			{
				decimal d = 0;
				foreach( int sklad in sklads )
					d += GetFA( product, sklad );
				return d;
			}


			/// <summary>
			/// фактический процент
			/// </summary>
			public decimal GetFP( int product )
			{
				if( GetPA( product ) == 0 ) return 0;
				return Round( GetPP( product ) * GetFA( product ) / GetPA( product ), 7 );
			}


			public decimal GetOH( int product )
			{
				return GetIH( product ) + GetPA( product ) - GetFA( product );
			}


			public decimal GetSummIH()
			{
				decimal d = 0;
				foreach( int product in products ) d += GetIH( product );
				return d;
			}


			public decimal GetSummPP()
			{
				decimal d = 0;
				foreach( int product in products ) d += GetPP( product );
				return d;
			}


			public decimal GetSummPA()
			{
				decimal d = 0;
				foreach( int product in products ) d += GetPA( product );
				return d;
			}


			public decimal GetSummFA( int sklad )
			{
				decimal d = 0;
				foreach( int product in products ) d += GetFA( product, sklad );
				return d;
			}


			public decimal GetSummFA()
			{
				decimal d = 0;
				foreach( int product in products ) d += GetFA( product );
				return d;
			}


			public decimal GetSummFP()
			{
				decimal d = 0;
				foreach( int product in products ) d += GetFP( product );
				return d;
			}


			public decimal GetSummOH()
			{
				decimal d = 0;
				foreach( int product in products ) d += GetOH( product );
				return d;
			}


			public decimal GetOHFA()
			{
				if( ohFP == 100 ) return GetSummOH();
				return Round( GetSummOH() * 100 / ( 100 - ohFP ), 3 );
			}


			public void SetOHFA( decimal d )
			{
				decimal s = GetSummOH();
				// d = 100%
				// s = (100%- X%)
				// X = 
				ohFP = Round( ( d - s ) * 100 / d, 7 );
			}


			public decimal GetOHFA( int sklad )
			{
				return 0;
			}


			public decimal GetLossIH()
			{
				return lossIH;
				//здесь хитро, надо сходить в предыдущие процессинги и узнать откуда полуфабрикат
			}


			public void SetLossIH( decimal d )
			{
				d = Round( d, 3 );

				lossIH = d;
			}


			public decimal GetLossPP()
			{
				return lossPP;
			}


			public void SetLossPP( decimal d )
			{
				d = Round( d, 7 );
				lossPP = d;
			}


			public decimal GetLossPA()
			{
				return Round( GetLossPP() * Stuff / 100, 3 );
			}


			public decimal GetLossFA()
			{
				return GetLossIH() + GetLossPA() - ( GetOHFA() - GetSummOH() );
			}


			public void SetLossFA( decimal d )
			{
				SetOHFA( GetTotalIH() + GetTotalPA() - d - GetSummFA() );
			}


			public decimal GetLossFP()
			{
				return 0;
			}


			public decimal GetTotalIH()
			{
				return GetSummIH() + GetLossIH();
			}


			public decimal GetTotalPP()
			{
				return GetSummPP() + GetLossPP();
			}


			public decimal GetTotalPA()
			{
				return GetSummPA() + GetLossPA();
			}


			public decimal GetTotalFA()
			{
				return GetSummFA() + GetLossFA() + GetOHFA();
			}


			public void MoveProduct( int where, int what )
			{
				decimal ih0 = 0;
				decimal pp0 = 0;
				decimal[] fa0 = new decimal[maxSklads];

				int whereIndex = products.IndexOf( where );

				RemoveProduct( what, ref ih0, ref pp0, ref fa0 );
				InsertProduct( whereIndex, what, ih0, pp0, fa0 );
			}


			private void RemoveProduct( int p, ref decimal ih0, ref decimal pp0, ref decimal[] fa0 )
			{
				int np = products.Count;			//количество продуктов
				int ns = sklads.Count;				//количество складов
				int index = products.IndexOf( p );
				int next;
				bool isLast;

				//сохраняем параметры удаляемого продукта
				ih0 = ih[ index ];
				pp0 = pp[ index ];
				for( int s = 0; s < ns; s++ )
					fa0[ s ] = fa[ index, s ];

				//сдвигаем вверх
				for( int i = index; i < np; i++ )
				{
					next = i + 1;
					isLast = ( next == np );		//последняя запись

					ih[ i ] = isLast ? 0 : ih[ next ];
					pp[ i ] = isLast ? 0 : pp[ next ];
					for( int s = 0; s < maxSklads; s++ )
						fa[ i, s ] = isLast ? 0 : fa[ next, s ];
				}

				products.RemoveAt( index );
			}


			private void InsertProduct( int index, int p, decimal ih0, decimal pp0, decimal[] fa0 )
			{
				products.Insert( index, p );

				int np = products.Count;	//количество продуктов
				int ns = sklads.Count;		//количество складов
				int prev;					//предыдущая запись

				// сдвигаем вниз
				for( int i = np; i > index; i-- )
				{
					prev = i - 1;

					ih[ i ] = ih[ prev ];
					pp[ i ] = pp[ prev ];
					for( int s = 0; s < maxSklads; s++ )
						fa[ i, s ] = fa[ prev, s ];
				}

				// заполняем
				ih[ index ] = ih0;
				pp[ index ] = pp0;
				for( int s = 0; s < ns; s++ )
					fa[ index, s ] = fa0[ s ];
			}


			public void RemoveProduct( int p )
			{
				decimal ih0 = 0;
				decimal pp0 = 0;
				decimal[] fa0 = new decimal[ maxSklads ];

				RemoveProduct( p, ref ih0, ref pp0, ref fa0 );
			}

			#region Сохранение

			public string SaveCmdText
			{
				get
				{
					StringWriter w = new StringWriter();
					RenderSaveCmdText( w );
					return w.ToString();
				}
			}

			public void RenderSaveCmdText( TextWriter w )
			{
			}

			#endregion

			public string SaveToString()
			{
				System.Text.StringBuilder sb = new System.Text.StringBuilder();
				StringWriter w = new StringWriter( sb );

				foreach( int p in products ) w.Write( p + "," );
				if( sb.Length > 0 ) sb.Length--;
				w.WriteLine();
				foreach( int s in sklads ) w.Write( s + "," );
				if( sb.Length > 0 ) sb.Length--;
				w.WriteLine();

				for( int i = 0; i < ih.Length; i++ ) if( ih[ i ] != 0 ) w.Write( "{0}:{1},", i, ih[ i ].ToString().Replace( ',', '.' ) );
				if( sb.Length > 0 ) sb.Length--;
				w.WriteLine();
				for( int i = 0; i < pp.Length; i++ ) if( pp[ i ] != 0 ) w.Write( "{0}:{1},", i, pp[ i ].ToString().Replace( ',', '.' ) );
				if( sb.Length > 0 ) sb.Length--;
				w.WriteLine();

				for( int pi = 0; pi < fa.GetLength( 0 ); pi++ )
					for( int si = 0; si < fa.GetLength( 1 ); si++ )
						if( fa[ pi, si ] != 0 ) w.Write( "{0}:{1}:{2},", pi, si, fa[ pi, si ].ToString().Replace( ',', '.' ) );
				if( sb.Length > 0 ) sb.Length--;
				w.WriteLine();

				w.Write( ohFP.ToString().Replace( ',', '.' ) );
				w.WriteLine();
				w.Write( lossIH.ToString().Replace( ',', '.' ) );
				w.WriteLine();
				w.Write( lossPP.ToString().Replace( ',', '.' ) );

				return w.ToString();
			}


			public void LoadFromString( string s )
			{
				if( s.Length == 0 )
				{
					prc.LoadMatrix();
					s = prc._Matrix;
				}
				string l;
				string[] arr;
				StringReader r = new StringReader( s );

				l = r.ReadLine();
				products.Clear();
				foreach( string k in l.Split( ',' ) ) if( k.Length > 0 ) products.Add( int.Parse( k ) );

				l = r.ReadLine();
				sklads.Clear();
				foreach( string k in l.Split( ',' ) ) if( k.Length > 0 ) sklads.Add( int.Parse( k ) );

				l = r.ReadLine();
				foreach( string k in l.Split( ',' ) ) if( k.Length > 0 )
				{
					arr = k.Split( ':' );
					ih[ int.Parse( arr[ 0 ] ) ] = decimal.Parse( arr[ 1 ].Replace( '.', ',' ) );
				}

				l = r.ReadLine();
				foreach( string k in l.Split( ',' ) ) if( k.Length > 0 )
				{
					arr = k.Split( ':' );
					pp[ int.Parse( arr[ 0 ] ) ] = decimal.Parse( arr[ 1 ].Replace( '.', ',' ) );
				}

				l = r.ReadLine();
				foreach( string k in l.Split( ',' ) ) if( k.Length > 0 )
				{
					arr = k.Split( ':' );
					fa[ int.Parse( arr[ 0 ] ), int.Parse( arr[ 1 ] ) ] = decimal.Parse( arr[ 2 ].Replace( '.', ',' ) );
				}

				l = r.ReadLine();
				ohFP = decimal.Parse( l.Replace( '.', ',' ) );

				l = r.ReadLine();
				lossIH = decimal.Parse( l.Replace( '.', ',' ) );

				l = r.ReadLine();
				lossPP = decimal.Parse( l.Replace( '.', ',' ) );
			}


			public Matrix( Prc prc )
			{
				this.prc = prc;
			}
		}


		#region Описание полей документа и соответствующих свойств объекта

		/// <summary>
		/// Поле документа "Признак нового процессинга 'много-ко-многим'"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   FlagNewField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "1620" ); }
		}
		/// <summary>
		/// Признак нового процессинга 'много-ко-многим'
		/// </summary>
		public string _FlagNew
		{
			get { return GetPropData( FlagNewField ); }
			set { SetProp( FlagNewField, value ); }
		}
		/// <summary>
		/// Признак нового процессинга 'много-ко-многим'
		/// </summary>
		public bool FlagNew
		{
			get { return _FlagNew == "1"; }
		}

		/// <summary>
		/// Договор переработки
		/// </summary>
		public override Kesco.Lib.Web.DocTypes.Field DogovorField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "835" ); }
		}

		/// <summary>
		/// Заказчик
		/// </summary>
		public override Kesco.Lib.Web.DocTypes.Field ZakazchikField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "832" ); }
		}

		/// <summary>
		/// Завод
		/// </summary>
		public override Kesco.Lib.Web.DocTypes.Field ZavodField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "833" ); }
		}

		/// <summary>
		/// Месяц
		/// </summary>
		public override Kesco.Lib.Web.DocTypes.Field MonthField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "834" ); }
		}

		/// <summary>
		/// Поле "Акт сдачи в переработку"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   Act1Field
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "838" ); }
		}

		/// <summary>
		/// Id Акта сдачи в переработку
		/// </summary>
		public string _Act1
		{
			get { return _GetBaseDoc( Act1Field._ID ); }
			set { _SetBaseDocs( Act1Field._ID, value ); }
		}

		/// <summary>
		/// Акт сдачи в переработку
		/// </summary>
		public Akt1 Act1
		{
			get { return _Act1.Length > 0 ? new Akt1( _Act1 ) : null; }
		}


		/// <summary>
		/// Поле "Акт выработки"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   Act2Field
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "839" ); }
		}

		/// <summary>
		/// Id Акта выработки
		/// </summary>
		public string _Act2
		{
			get { return _GetBaseDoc( Act2Field._ID ); }
			set { _SetBaseDocs( Act2Field._ID, value ); }
		}

		/// <summary>
		/// Акт выработки
		/// </summary>
		public Akt2 Act2
		{
			get { return _Act2.Length > 0 ? new Akt2( _Act2 ) : null; }
		}


		/// <summary>
		/// Движения на складах
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   PositionsField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "836" ); }
		}


		/// <summary>
		/// Поле "Количество потерь при переработке использованных полуфабрикатов"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   IHLossFAField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "937" ); }
		}

		/// <summary>
		/// Количество потерь при переработке использованных полуфабрикатов
		/// </summary>
		public string _IHLossFA
		{
			get { return GetPropData( IHLossFAField ); }
			set { SetProp( IHLossFAField, value ); }
		}


		/// <summary>
		/// Поле "Планируемый процент потерь"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   LossPPField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "935" ); }
		}

		/// <summary>
		/// Планируемый процент потерь
		/// </summary>
		public string _LossPP
		{
			get
			{
				string s = GetPropData( LossPPField );

				if( Regex.IsMatch( s, "\\.\\d{8,}" ) )
				{
					double dbls = Kesco.Lib.Web.ConvertExtention.Convert.Str2Double( s );
					dbls = Kesco.Lib.Web.ConvertExtention.Convert.Round( dbls, 7 );
					s = Kesco.Lib.Web.ConvertExtention.Convert.Double2Str( dbls, 0 );
				}
				return s;
			}
			set { SetProp( LossPPField, value ); }
		}


		/// <summary>
		/// Поле "Фактический процент потерь при переработке получившихся полуфабрикатов"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   OHLossFPField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "936" ); }
		}

		/// <summary>
		/// Фактический процент потерь при переработке получившихся полуфабрикатов
		/// </summary>
		public string _OHLossFP
		{
			get { return GetPropData( OHLossFPField ); }
			set { SetProp( OHLossFPField, value ); }
		}


		/// <summary>
		/// Поле "Сумма НДС"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   SummaNDSField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "934" ); }
		}

		/// <summary>
		/// Сумма НДС
		/// </summary>
		public string _SummaNDS
		{
			get { return GetPropData( SummaNDSField ); }
			set { SetProp( SummaNDSField, value ); }
		}


		/// <summary>
		/// Поле "Всего"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   VsegoField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "933" ); }
		}

		/// <summary>
		/// Всего
		/// </summary>
		public string _Vsego
		{
			get { return GetPropData( VsegoField ); }
			set { SetProp( VsegoField, value ); }
		}


		public string _Matrix
		{
			get { return GetProp( "matrix", new Kesco.Lib.Web.Entities.LoadDelegate( LoadMatrix ) ); }
			set { SetProp( "matrix", value ); }
		}

		public string _Positions
		{
			get { return GetProp( "mris", new Kesco.Lib.Web.Entities.LoadDelegate( LoadPositions ) ); }
			set { SetProp( "mris", value ); }
		}

		public string _SkladHalfStuff
		{
			get { return V2.Persons.Sklad2._HalfStuff; }
		}

		public string _SkladProizvodstvo
		{
			get { return V2.Persons.Sklad2._Proizvodstvo; }
		}

		public string _StuffSklad
		{
			get { return GetProp( "ss", new Kesco.Lib.Web.Entities.LoadDelegate( LoadMatrix ) ); }
			set { SetProp( "ss", value ); }
		}

		public V2.Persons.Sklad2 StuffSklad
		{
			get { return _StuffSklad.Length > 0 ? new V2.Persons.Sklad2( _StuffSklad ) : null; }
		}


		public string _Stuff
		{
			get { return GetProp( "s", new Kesco.Lib.Web.Entities.LoadDelegate( LoadMatrix ) ); }
			set { SetProp( "s", value ); }
		}

		public V2.Resources.Resource Stuff
		{
			get { return _Stuff.Length > 0 ? new V2.Resources.Resource( _Stuff ) : null; }
		}


		public string _StuffAmount
		{
			get { return GetProp( "sa", new Kesco.Lib.Web.Entities.LoadDelegate( LoadMatrix ) ); }
			set { SetProp( "sa", value ); }
		}

		public decimal StuffAmount
		{
			get { return Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal( _StuffAmount, 0 ); }
		}

		#endregion

		//используемые полуфабрикаты и полученный выход
		/*
		эти позиции должны редактироваться виртуально?
		*/

		//планируемый выход

		//фактический выход


		public Matrix GetMatrix()
		{
			Matrix mtx = new Matrix( this );
			mtx.LoadFromString( _Matrix );
			return mtx;
		}


		public MRIS.MRIS[] Positions
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _Positions );
				MRIS.MRIS[] arr = new MRIS.MRIS[col.Count];
				for( int i = 0; i < col.Count; i++ ) arr[ i ] = new MRIS.MRIS( col[ i ] );
				return arr;
			}
		}


		public void LoadPositions()
		{
			DataTable dt = new DataTable();
			module.Find( "SELECT * FROM vwДвиженияНаСкладах (nolock) WHERE КодДокумента=" + _ID + " ORDER BY Порядок", dt );

			MRIS.MRIS sl;
			StringCollection col = new StringCollection();

			for( int i = 0; i < dt.Rows.Count; i++ )
			{
				sl = new MRIS.MRIS( dt.Rows[ i ][ "КодДвиженияНаСкладе" ].ToString() );
				sl.Populate( dt.Rows[ i ], MRIS.MRIS.DefaultMapping );
				col.Add( sl._ID );
			}
			props[ "mris" ] = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str( col );
		}


		public override bool Signed
		{
			get
			{
				if( base.Signed ) return true;
				if( _Act2.Length > 0 ) return this.Act2.Signed;
				return false;
			}
		}


		public void LoadMatrix()
		{
			string sql;
			DataTable dt = new DataTable();

			Matrix mtx = new Matrix( this );
			mtx.loading = true;

			//склады по договору
			StringCollection col;
			if( _Dogovor.Length > 0 )
			{
				col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( Dogovor._Stores );
				foreach( string s in col ) if( !mtx.Sklads.Contains( int.Parse( s ) ) ) mtx.Sklads.Add( int.Parse( s ) );
			}

			//продукты выхода (порядок и проценты)
			dt = new DataTable();
			sql = string.Format( @"
SELECT КодРесурса, (КоэфПродукт/КоэфСырье)*100 FROM vwПродуктыВыходаПроцессингов
WHERE КодПроцессинга={0} ORDER BY Порядок", _ID );
			module.Find( sql, dt );
			foreach( DataRow row in dt.Rows )
				mtx.SetPP( (int) row[ 0 ], System.Convert.ToDecimal( row[ 1 ] ) );

			//вход сырья
			dt = new DataTable();
			sql = string.Format( @"
SELECT КодРесурса,Количество,КодСкладаОтправителя FROM vwДвиженияНаСкладах (nolock)
WHERE КодДокумента={0} AND КодСкладаОтправителя<>{1} AND КодСкладаПолучателя={2}", _ID, _SkladHalfStuff, _SkladProizvodstvo );
			module.Find( sql, dt );
			if( dt.Rows.Count == 1 )
			{
				props[ "s" ] = dt.Rows[ 0 ][ 0 ].ToString();
				props[ "sa" ] = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str( System.Convert.ToDecimal( dt.Rows[ 0 ][ 1 ] ), 0 );
				props[ "ss" ] = dt.Rows[ 0 ][ 2 ].ToString();
			}

			//вход полуфабрикатов
			dt = new DataTable();
			sql = string.Format( @"
SELECT КодРесурса,Количество FROM vwДвиженияНаСкладах (nolock)
WHERE КодДокумента={0} AND КодСкладаОтправителя={1} AND КодСкладаПолучателя={2}", _ID, _SkladHalfStuff, _SkladProizvodstvo );
			module.Find( sql, dt );
			foreach( DataRow row in dt.Rows )
				mtx.SetIH( (int) row[ 0 ], System.Convert.ToDecimal( row[ 1 ] ) );

			//выход на склады
			dt = new DataTable();
			sql = string.Format( @"
SELECT КодРесурса,КодСкладаПолучателя,Количество FROM vwДвиженияНаСкладах (nolock)
WHERE КодДокумента={0} AND КодСкладаОтправителя={1} AND КодСкладаПолучателя<>{2}", _ID, _SkladProizvodstvo, _SkladHalfStuff );
			module.Find( sql, dt );
			foreach( DataRow row in dt.Rows )
				mtx.SetFA( (int) row[ 0 ], (int) row[ 1 ], System.Convert.ToDecimal( row[ 2 ] ) );

			mtx.loading = false;

			props[ "matrix" ] = mtx.SaveToString();
			if( props.ContainsKey( "@matrix" ) && props[ "@matrix" ].Equals( "" ) ) props.Remove( "@matrix" );
		}


		protected override void RenderCmdTextSavePositions( StringWriter w )
		{
			int i;
			Match m;
			MatchCollection col;
			StringCollection sc = new StringCollection();
			string pattern;
			V2.Resources.Resource rc;
			string data = GetPositionsData();

			//w.Write("\n/*"+data.Replace("$","\n$")+"\n*/");

			#region IDs

			// находим ID для A
			foreach( Match m0 in Regex.Matches( data, "\\$A\\d+,(\\d+)" ) )
			{
				m = Regex.Match( data, "\\$a(\\d+)," + m0.Groups[ 1 ].Value );
				if( m.Success ) data = Regex.Replace( data, "\\" + m0.Value, m.Value.ToUpper() );
			}
			// находим ID для B
			foreach( Match m0 in Regex.Matches( data, "\\$B\\d+,(-?\\d+),(-?\\d+),(\\d+)" ) )
			{
				pattern = string.Format( "\\$b(\\d+),{0},{1},{2}", m0.Groups[ 1 ].Value, m0.Groups[ 2 ].Value, m0.Groups[ 3 ].Value );
				m = Regex.Match( data, pattern );
				if( m.Success ) data = Regex.Replace( data, "\\" + m0.Value, m.Value.ToUpper() );
			}

			#endregion

			#region vwПродуктыВыходаПроцессингов

			w.Write( "\n" );

			col = Regex.Matches( data, "\\$A0,(\\d+,-?\\d+\\.\\d+,-?\\d+\\.\\d+,\\d+)" );
			if( col.Count > 0 )
			{
				i = 0;
				w.Write( "\nINSERT vwПродуктыВыходаПроцессингов(КодПроцессинга, КодСырья, КодРесурса, КоэфПродукт, КоэфСырье, Порядок)" );
				foreach( Match m0 in col )
				{
					if( i++ > 0 ) w.Write( " UNION" );
					w.Write( "\nSELECT @id, {0}, {1}", _Stuff, m0.Groups[ 1 ].Value );
				}

				RenderCmdTextOnError( w );
				modifiedCounter++;
			}

			col = Regex.Matches( data, "\\$A(\\d+),(\\d+),(-?\\d+\\.\\d+),(-?\\d+\\.\\d+),(\\d+)" );
			foreach( Match m0 in col )
			{
				if( m0.Groups[ 1 ].Value.Equals( "0" ) || Regex.IsMatch( data, "\\" + m0.Value.ToLower() ) ) continue;
				w.Write( "\nUPDATE vwПродуктыВыходаПроцессингов SET" );

				w.Write( " КодПроцессинга=@id," );
				w.Write( " КодСырья={0},", _Stuff );
				w.Write( " КодРесурса={0},", m0.Groups[ 2 ].Value );
				w.Write( " КоэфПродукт={0},", m0.Groups[ 3 ].Value );
				w.Write( " КоэфСырье={0},", m0.Groups[ 4 ].Value );
				w.Write( " Порядок={0}", m0.Groups[ 5 ].Value );

				w.Write( "\nWHERE КодПродуктаВыходаПроцессинга={0}", m0.Groups[ 1 ].Value );

				RenderCmdTextOnError( w );
				modifiedCounter++;
			}

			sc.Clear();
			foreach( Match m0 in Regex.Matches( data, "\\$a(\\d+)," ) )
				if( !Regex.IsMatch( data, "\\$A" + m0.Groups[ 1 ].Value + "," ) ) sc.Add( m0.Groups[ 1 ].Value );
			if( sc.Count > 0 )
			{
				w.Write( "\nDELETE vwПродуктыВыходаПроцессингов WHERE КодПродуктаВыходаПроцессинга IN ({0})", Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str( sc ) );
				RenderCmdTextOnError( w );
				modifiedCounter++;
			}

			#endregion

			#region vwДвиженияНаСкладах

			w.Write( "\n" );

			col = Regex.Matches( data, "\\$B0,(-?\\d+,-?\\d+,(\\d+),-?\\d+\\.\\d+)" );
			if( col.Count > 0 )
			{
				i = 0;
				w.Write( "\nINSERT vwДвиженияНаСкладах(ТипТранзакции, КодДокумента, КодСкладаОтправителя, КодСкладаПолучателя, КодРесурса, Количество, РесурсРус, КодЕдиницыИзмерения, ДатаДвижения)" );
				foreach( Match m0 in col )
				{
					if( i++ > 0 ) w.Write( " UNION" );
					rc = new V2.Resources.Resource( m0.Groups[ 2 ].Value );
					w.Write( "\nSELECT {0},@id,{1}", V2.Transactions.TransactionType._Proizvodstvo, m0.Groups[ 1 ].Value );
					w.Write( ",'{0}',{1}, {2}", rc._Name.Replace( "'", "''" ), V2.Resources.Unit._Tonna, Kesco.Lib.Web.Entities.Entity.GetSqlLiteral( this.Date ) );
				}
				RenderCmdTextOnError( w );
				modifiedCounter++;
			}

			col = Regex.Matches( data, "\\$B(\\d+),(-?\\d+),(-?\\d+),(\\d+),(-?\\d+\\.\\d+)" );
			foreach( Match m0 in col )
			{
				if( m0.Groups[ 1 ].Value.Equals( "0" ) || Regex.IsMatch( data, "\\" + m0.Value.ToLower() ) ) continue;

				rc = new V2.Resources.Resource( m0.Groups[ 4 ].Value );

				w.Write( "\nUPDATE vwДвиженияНаСкладах SET" );

				w.Write( " ТипТранзакции={0},", V2.Transactions.TransactionType._Proizvodstvo );
				w.Write( " КодДокумента=@id," );
				w.Write( " КодСкладаОтправителя={0},", m0.Groups[ 2 ].Value );
				w.Write( " КодСкладаПолучателя={0},", m0.Groups[ 3 ].Value );
				w.Write( " КодРесурса={0},", rc._ID );
				w.Write( " Количество={0},", m0.Groups[ 5 ].Value );
				w.Write( " РесурсРус='{0}',", rc._Name.Replace( "'", "''" ) );
				w.Write( " КодЕдиницыИзмерения={0},", V2.Resources.Unit._Tonna );
				w.Write( " ДатаДвижения={0}", Kesco.Lib.Web.Entities.Entity.GetSqlLiteral( this.Date ) );

				w.Write( "\nWHERE КодДвиженияНаСкладе={0}", m0.Groups[ 1 ].Value );

				RenderCmdTextOnError( w );
				modifiedCounter++;
			}

			sc.Clear();
			foreach( Match m0 in Regex.Matches( data, "\\$b(\\d+)," ) )
				if( !Regex.IsMatch( data, "\\$B" + m0.Groups[ 1 ].Value + "," ) ) sc.Add( m0.Groups[ 1 ].Value );
			if( sc.Count > 0 )
			{
				w.Write( "\nDELETE vwДвиженияНаСкладах WHERE КодДвиженияНаСкладе IN ({0})", Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str( sc ) );
				RenderCmdTextOnError( w );
				modifiedCounter++;
			}

			#endregion
		}


		private string GetPositionsData()
		{
			decimal d;
			int i;
			DataTable dt;
			StringWriter _w = new StringWriter();
			Matrix mtx = new Matrix( this );
			mtx.LoadFromString( _Matrix );

			//original data
			dt = new DataTable();
			module.Find( "SELECT КодПродуктаВыходаПроцессинга, КодРесурса, КоэфПродукт, КоэфСырье, Порядок FROM vwПродуктыВыходаПроцессингов WHERE КодПроцессинга=" + _ID, dt );
			foreach( DataRow row in dt.Rows )
			{
				decimal k = System.Convert.ToDecimal( row[ 2 ] );
				_w.Write( "$a{0},{1},{2}", row[ 0 ], row[ 1 ], k.ToString( "F6" ).Replace( ",", "." ) );
				_w.Write( ",{0},{1}", System.Convert.ToDecimal( row[ 3 ] ).ToString( "F6" ).Replace( ",", "." ), row[ 4 ] );
			}

			dt = new DataTable();
			module.Find( @"SELECT КодДвиженияНаСкладе, КодСкладаОтправителя, КодСкладаПолучателя, КодРесурса, Количество
							FROM vwДвиженияНаСкладах (nolock) WHERE КодДокумента=" + _ID, dt );
			foreach( DataRow row in dt.Rows )
			{
				_w.Write( "$b{0},{1},{2}", row[ 0 ], row[ 1 ], row[ 2 ] );
				_w.Write( ",{0},{1}", row[ 3 ], System.Convert.ToDecimal( row[ 4 ] ).ToString( "F3" ).Replace( ",", "." ) );
			}

			//current data
			//сырье
			_w.Write( "$B{0},{1},{2}", 0, _StuffSklad, _SkladProizvodstvo );
			_w.Write( ",{0},{1}", _Stuff, StuffAmount.ToString( "F3" ).Replace( ",", "." ) );

			i = 0;
			foreach( int p in mtx.Products )
			{
				/* Порядок и плановый процент выхода
				   Выбирается вариант хранения с большей точностью - расчитанный коэффициент * 10.
				   Т.к. кол-во продукта + кол-во сырья дадут максимальную точность - 6 дробных знаков.
				   А на форме точность расчетного коэффициента - 7 знаков. */
				string kProduct = (mtx.GetPP( p ) * 10).ToString( "F6" ).Replace( ",", "." );
				string kMaterial = 1000.ToString( "F6" ).Replace( ",", "." );
				_w.Write( "$A{0},{1},{2},{3},{4}", "0", p, kProduct, kMaterial, i++ );

				//входящие полуфабрикаты
				d = mtx.GetIH( p );
				if( d != 0 )
				{
					_w.Write( "$B{0},{1},{2}", 0, _SkladHalfStuff, _SkladProizvodstvo );
					_w.Write( ",{0},{1}", p, d.ToString( "F3" ).Replace( ",", "." ) );
				}

				//исходящие полуфабрикаты
				d = mtx.GetOH( p );
				if( d != 0 )
				{
					_w.Write( "$B{0},{1},{2}", 0, _SkladProizvodstvo, _SkladHalfStuff );
					_w.Write( ",{0},{1}", p, d.ToString( "F3" ).Replace( ",", "." ) );
				}

				//выход на склады
				foreach( int s in mtx.Sklads )
					if( ( d = mtx.GetFA( p, s ) ) != 0 )
					{
						_w.Write( "$B{0},{1},{2}", 0, _SkladProizvodstvo, s );
						_w.Write( ",{0},{1}", p, d.ToString( "F3" ).Replace( ",", "." ) );
					}
			}

			return _w.ToString();
		}


		public override void FillTransaction( Transaction tran )
		{
			base.FillTransaction ( tran );

			StringCollection col = null;
			
			Transaction trn = new Transaction("-1");

			if (DataUnavailable) return;

			V2.Docs.MRIS.MRIS mrisTran=null;

			col =  Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Positions);

			if (col.Count==0) return;
			if (col.Count==1) trn=tran;

			for(int i=0;i<col.Count;i++) 
			{
				mrisTran=new MRIS.MRIS(col[i]);
				if (mrisTran.Unavailable) continue;

				trn._Type=Transactions.TransactionType._Proizvodstvo;
				trn._Date=_Date; 

				trn._DocPodtverzhdenie=_ID;

				trn._PersonBefore=_Zakazchik;
				trn._PersonAfter=_Zakazchik;
				
				if (!Zakazchik.Unavailable) trn._BusinessProjectBefore=trn._BusinessProjectAfter=Zakazchik._BProject;
				trn._DocDogovor=_Dogovor;

				trn._Description=_Description;

				trn._Summ = "0";
				trn._SummRUB = "0";
				trn._Currency = "183";

				trn._StoreBefore=mrisTran._SkladFrom;
				trn._StoreAfter=mrisTran._SkladTo;
				trn._Resource=mrisTran._Resource;

				trn._Quantity= Kesco.Lib.Web.ConvertExtention.Convert.Double2Str(mrisTran.Kolichestvo / mrisTran.Resource.ConvertionCoefficient(mrisTran.Unit, mrisTran.Resource.Unit), 0);
				
				if( i != col.Count - 1 )
				{
					trn.Save();
					trn=new Transaction("-1");
					if( i == col.Count - 2 ) trn = tran;
				}
			}
		}


		public Prc( string id ) : base( id )
		{
			_Type = Kesco.Lib.Web.DocTypes.DocType._Processing;
		}
	}
}