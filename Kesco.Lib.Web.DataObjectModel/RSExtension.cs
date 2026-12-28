using System;
using System.Collections;
using System.Data.SqlClient;
using System.Data;
using System.Security.Permissions;
using System.Text;


namespace Kesco.Lib.Web.DataObjectModel
{
	/// <summary>
	/// Сумма прописью
	/// </summary>
	[System.Net.DnsPermission( SecurityAction.Assert, Unrestricted = true )]
	[SqlClientPermission( SecurityAction.Assert, Unrestricted = true )]
	public class NumberInWords
	{
		private static string DS_Person = Kesco.Lib.Web.Config.Settings.DS_person;


		/// <summary>
		/// val - число
		/// _unit - валюта
		/// inx - 0 -сумма в валюте по-русски
		///		- 1 -вес в тоннах и килограммах по-русски
		///		- 2 -челое число прописью по-русски
		/// </summary>
		public static string GetNumberInWords( double val, int inx )
		{
			return GetNumberInWords( val, "", inx );
		}


		public static string GetNumberInWords( double val, string _unit, int inx )
		{
			string ret = "";

			switch( inx )
			{
				case 0:
					if( _unit.Length == 0 ) throw new ArgumentOutOfRangeException( "val", "Валюта не указана." );
					if( _unit.Equals( "0" ) )
						ret = GeSummaInWords_UE( val );
					else
						ret = GeSummaInWords_Valuta( val, ValutaData( _unit ) );
					break;
				case 1:
					ret = GeSummaInWords_WNetto( val );
					break;
				case 2:
					ret = GeSummaInWords_Empty( val );
					break;
			}

			return ret;
		}


		public static string GetSeniorText( double val, string _unit )
		{
			string _one = "условная единица";
			string _two = "условных единиц";
			string _five = "условных единиц";

			if( !_unit.Equals( "0" ) )
			{
				DataTable dt = ValutaData( _unit );
				_one = dt.Rows[ 0 ][ "РесурсРус" ].ToString();
				_two = dt.Rows[ 0 ][ "ВалютаРП" ].ToString();
				_five = dt.Rows[ 0 ][ "ВалютаМЧ" ].ToString();
			}

			return Case( (int) val, _one, _two, _five );
		}


		private static string GeSummaInWords_Valuta( double val, DataTable dt )
		{
			string ret = "";
			if( dt == null || dt.Rows.Count != 1 ) return ret;

			string _senior1 = dt.Rows[ 0 ][ "РесурсРус" ].ToString();
			string _senior2 = dt.Rows[ 0 ][ "ВалютаРП" ].ToString();
			string _senior5 = dt.Rows[ 0 ][ "ВалютаМЧ" ].ToString();
			string _junior1 = dt.Rows[ 0 ][ "Мелочь" ].ToString();
			string _junior2 = dt.Rows[ 0 ][ "МелочьРП" ].ToString();
			string _junior5 = dt.Rows[ 0 ][ "МелочьМЧ" ].ToString();
			string _sex = dt.Rows[ 0 ][ "Род" ].ToString();

			return Double2StrInWordsRus( val, 2, _sex.Equals( "0" ), _senior1, _senior2, _senior5, _junior1, _junior2, _junior5, 0 );
		}


		private static string GeSummaInWords_WNetto( double val )
		{
			string _senior1 = "тонна";
			string _senior2 = "тонны";
			string _senior5 = "тонн";
			string _junior1 = "килограмм";
			string _junior2 = "килограмма";
			string _junior5 = "килограммов";
			string _sex = "1";

			return Double2StrInWordsRus( val, 3, _sex.Equals( "0" ), _senior1, _senior2, _senior5, _junior1, _junior2, _junior5, 1 );
		}


		private static string GeSummaInWords_Empty( double val )
		{
			return Double2StrInWordsRus( val, 2, true, "", "", "", "", "", "", 2 );
		}


		private static string GeSummaInWords_UE( double val )
		{
			string _senior1 = "целая";
			string _senior2 = "целых";
			string _senior5 = "целых";
			string _junior1 = "сотая условных единиц";
			string _junior2 = "сотых условных единиц";
			string _junior5 = "сотых условных единиц";
			string _sex = "1";

			return Double2StrInWordsRus( val, 2, _sex.Equals( "0" ), _senior1, _senior2, _senior5, _junior1, _junior2, _junior5, 0 );
		}


		private static DataTable ValutaData( string _unit )
		{
			DataTable dt = new DataTable();
			SqlDataAdapter da = null;

			try
			{
				da = new SqlDataAdapter( @"
SELECT R.РесурсРус, R.РесурсЛат, V.*
FROM  Справочники.dbo.Ресурсы R INNER JOIN	Справочники.dbo.Валюты V ON R.КодРесурса=V.КодВалюты
WHERE КодРесурса=" + _unit, DS_Person );
				da.Fill( dt );
			}
			catch( Exception )
			{
				throw new ArgumentOutOfRangeException( "val", "Валюта с кодом #" + _unit + " не найдена" );
			}
			return dt;
		}

		#region Сумма прописью по-русски

		private static string[] hunds =
			{
				"", "сто ", "двести ", "триста ", "четыреста ",
				"пятьсот ", "шестьсот ", "семьсот ", "восемьсот ", "девятьсот "
			};

		private static string[] hunds1 =
			{
				"", "ста ", "двухсот ", "трёхсот ", "четырёхсот ",
				"пятисот ", "шестисот ", "семисот ", "восемисот ", "девятисот "
			};

		private static string[] tens =
			{
				"", "десять ", "двадцать ", "тридцать ", "сорок ", "пятьдесят ",
				"шестьдесят ", "семьдесят ", "восемьдесят ", "девяносто "
			};

		private static string[] tens1 =
			{
				"", "десяти ", "двадцати ", "тридцати ", "сорока ", "пятидесяти ",
				"шестидесяти ", "семидесяти ", "восемидесяти ", "девяноста "
			};


		private static string Case( int val, string one, string two, string five )
		{
			int t = ( val % 100 > 20 ) ? val % 10 : val % 20;

			switch( t )
			{
				case 1:
					return one;
				case 2:
				case 3:
				case 4:
					return two;
				default:
					return five;
			}
		}


		private static string Number2StrInWordsRus( int val, bool male, string one, string two, string five )
		{
			string[] frac20 =
				{
					"", "один ", "два ", "три ", "четыре ", "пять ", "шесть ",
					"семь ", "восемь ", "девять ", "десять ", "одиннадцать ",
					"двенадцать ", "тринадцать ", "четырнадцать ", "пятнадцать ",
					"шестнадцать ", "семнадцать ", "восемнадцать ", "девятнадцать "
				};

			int num = val % 1000;
			if( 0 == num ) return "";
			if( num < 0 ) throw new ArgumentOutOfRangeException( "val", "Параметр не может быть отрицательным" );
			if( !male )
			{
				frac20[ 1 ] = "одна ";
				frac20[ 2 ] = "две ";
			}

			StringBuilder r = new StringBuilder( hunds[ num / 100 ] );

			if( num % 100 < 20 )
			{
				r.Append( frac20[ num % 100 ] );
			}
			else
			{
				r.Append( tens[ num % 100 / 10 ] );
				r.Append( frac20[ num % 10 ] );
			}

			r.Append( Case( num, one, two, five ) );

			if( r.Length != 0 ) r.Append( " " );
			return r.ToString();
		}


		private static string Double2StrInWordsRus( double val, int scale, bool male, string senior1, string senior2, string senior5, string junior1, string junior2, string junior5, int inx )
		{
			bool minus = false;
			if( val < 0 )
			{
				val = - val;
				minus = true;
			}

			int n = (int) val;
			int remainder = 0;
			if( scale == 3 )
				remainder = (int) ( ( val - n + 0.0005 ) * 1000 );
			else
				remainder = (int) ( ( val - n + 0.005 ) * 100 );

			StringBuilder r = new StringBuilder();

			if( 0 == n ) r.Append( "0 " );
			if( n % 1000 != 0 )
				r.Append( Number2StrInWordsRus( n, male, senior1, senior2, senior5 ) );
			else
				r.Append( senior5 );

			n /= 1000;

			r.Insert( 0, Number2StrInWordsRus( n, false, "тысяча", "тысячи", "тысяч" ) );
			n /= 1000;

			r.Insert( 0, Number2StrInWordsRus( n, true, "миллион", "миллиона", "миллионов" ) );
			n /= 1000;

			r.Insert( 0, Number2StrInWordsRus( n, true, "миллиард", "миллиарда", "миллиардов" ) );
			n /= 1000;

			r.Insert( 0, Number2StrInWordsRus( n, true, "триллион", "триллиона", "триллионов" ) );
			n /= 1000;

			r.Insert( 0, Number2StrInWordsRus( n, true, "триллиард", "триллиарда", "триллиардов" ) );
			if( minus ) r.Insert( 0, "минус " );

			if( inx == 0 )
			{
				r.Append( remainder.ToString( " 00 " ) );
				r.Append( Case( remainder, junior1, junior2, junior5 ) );
			}
			else if( inx == 1 )
			{
				if( remainder != 0 )
				{
					r.Append( remainder.ToString( " 000 " ) );
					r.Append( Case( remainder, junior1, junior2, junior5 ) );
				}
			}

			r[ 0 ] = char.ToUpper( r[ 0 ] );

			return r.ToString();
		}


		public static string Days2StrInWordsRus( int val )
		{
			return " (" + Int2StrInWordsRus( val, ") дня", ") дней", ") дней" );
		}


		private static string Int2StrInWordsRus( int val, string one, string two, string five )
		{
			string[] frac20 =
				{
					"", "одного", "двух", "трёх", "четырёх", "пяти", "шести",
					"семи", "восеми", "девяти", "десяти", "одиннадцати",
					"двенадцати", "тринадцати", "четырнадцати", "пятнадцати",
					"шестнадцати", "семнадцати", "восемнадцати", "девятнадцати"
				};

			int num = val % 1000;
			if( 0 == num ) return "";
			if( num < 0 ) throw new ArgumentOutOfRangeException( "val", "Параметр не может быть отрицательным" );

			StringBuilder r = new StringBuilder( hunds1[ num / 100 ] );

			if( num % 100 < 20 )
			{
				r.Append( frac20[ num % 100 ] );
			}
			else
			{
				r.Append( tens1[ num % 100 / 10 ] );
				r.Append( frac20[ num % 10 ] );
			}

			r.Append( Case( num, one, two, five ) );

			if( r.Length != 0 ) r.Append( " " );
			return r.ToString();
		}

		#endregion
	}


	public class Extention
	{
		public static DataTable CreateTable( DataView obDataView )
		{
			if( null == obDataView )
			{
				throw new ArgumentNullException
					( "DataView", "Invalid DataView object specified" );
			}

			DataTable obNewDt = obDataView.Table.Clone();
			int idx = 0;
			string[] strColNames = new string[obNewDt.Columns.Count];
			foreach( DataColumn col in obNewDt.Columns )
			{
				strColNames[ idx++ ] = col.ColumnName;
			}

			IEnumerator viewEnumerator = obDataView.GetEnumerator();
			while( viewEnumerator.MoveNext() )
			{
				DataRowView drv = (DataRowView) viewEnumerator.Current;
				DataRow dr = obNewDt.NewRow();
				try
				{
					foreach( string strName in strColNames )
					{
						dr[ strName ] = drv[ strName ];
					}
				}
				catch( Exception ex )
				{
					throw new Kesco.Lib.Log.DetailedException( ex.Message, ex );
				}

				obNewDt.Rows.Add( dr );
			}

			return obNewDt;
		}

	}
}