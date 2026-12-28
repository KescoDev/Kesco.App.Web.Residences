using System;
using System.Collections.Specialized;
using System.Data;
using System.Resources;
using System.Text;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Resources
{
	public class Currency : Resource
	{
		
		public static ResourceManager resources = new ResourceManager(typeof(Currency));

		public static decimal MoneyConverter(string srcID, string dstID, string val, DateTime date, int scale)
		{
			DataTable dt = new DataTable();
			string sql=string.Format("SELECT dbo.fn_MoneyConverter ({0},{1},{2},'{3}',{4})",srcID,dstID, val, date.ToString("yyyyMMdd"),scale);
			Env.Resources.Find(sql,dt);
			if (dt.Rows.Count==1) return Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(dt.Rows[0][0].ToString());
			else return -1;
		}

		//static StringDictionary defaultMapping;
		//public static StringDictionary DefaultMapping {get{return Resource.DefaultMapping;}}


		public string _Okdg		{get{return GetPropCurrency("okdg");}}
		public string _Oklt		{get{return GetPropCurrency("oklt");}}
		public string _Abacus	{get{return GetPropCurrency("abacus");}}
		public string _Cbrf		{get{return GetPropCurrency("cbrf");}}
		public string _Senior1	{get{return GetProp("name");}}
		public string _Senior2	{get{return GetPropCurrency("senior2");}}
		public string _Senior5	{get{return GetPropCurrency("senior5");}}
		public string _SeniorPM {get{return GetPropCurrency("seniorPM");}}
		public string _Junior1	{get{return GetPropCurrency("junior1");}}
		public string _Junior2	{get{return GetPropCurrency("junior2");}}
		public string _Junior5	{get{return GetPropCurrency("junior5");}}
		public string _Sex		{get{return GetPropCurrency("sex");}}

		public bool Male	{get{return "0".Equals(_Sex);}}
		protected string GetPropCurrency(string name)
		{
			if(props.ContainsKey("@"+name)) return props["@"+name];
			if(!props.ContainsKey(name)) LoadCurrency(); return props[name];
		}

		public bool CurrencyUnavailable
		{
			get
			{
				if (!props.ContainsKey("currencyUnavailable")) LoadCurrency();
				return props["currencyUnavailable"].Equals("1");
			}
		}


		/// <summary>
		/// “очность отображени€ валюты (если не задана, то 2)
		/// </summary>
		public int CurrencyScale
		{
			get{ return _UnitScale.Length == 0 ? 2 : int.Parse( _UnitScale ); }
		}

		public void LoadCurrency()
		{
			DataTable dt = new DataTable();
			Env.Resources.Find("SELECT * FROM ¬алюты WHERE  од¬алюты="+_ID,dt);
			if (dt.Rows.Count==1) 
			{
				props["currencyUnavailable"]="0";
				Populate(dt.Rows[0],DefaultMapping);
			}
			else
				props["currencyUnavailable"]="1";
		}


		public string GetSummaInWords(double val)
		{
			if(resources.GetString(_Oklt.ToUpper()+"_S1")!=null&&
				resources.GetString(_Oklt.ToUpper()+"_S1") .Length>0)
			
				return Double2StrInWordsRus(val,_Sex.Equals("0"),
					resources.GetString(_Oklt+"_S1"),
					resources.GetString(_Oklt+"_S2"),
					resources.GetString(_Oklt+"_S5"),
					resources.GetString(_Oklt+"_J1"),
					resources.GetString(_Oklt+"_J2"),
					resources.GetString(_Oklt+"_J5"));
			else
				return Double2StrInWordsRus(val,_Sex.Equals("0"),_Senior1,_Senior2,_Senior5,_Junior1,_Junior2,_Junior5);
		}


		#region NumberInWords

		private static string Number2StrInWordsRus( int val, bool male, string one, string two, string five )
		{
			string[] frac20 =
				{
					"",
					resources.GetString( "1" ) + " ",
					resources.GetString( "2" ) + " ",
					resources.GetString( "3" ) + " ",
					resources.GetString( "4" ) + " ",
					resources.GetString( "5" ) + " ",
					resources.GetString( "6" ) + " ",
					resources.GetString( "7" ) + " ",
					resources.GetString( "8" ) + " ",
					resources.GetString( "9" ) + " ",
					resources.GetString( "10" ) + " ",
					resources.GetString( "11" ) + " ",
					resources.GetString( "12" ) + " ",
					resources.GetString( "13" ) + " ",
					resources.GetString( "14" ) + " ",
					resources.GetString( "15" ) + " ",
					resources.GetString( "16" ) + " ",
					resources.GetString( "17" ) + " ",
					resources.GetString( "18" ) + " ",
					resources.GetString( "19" ) + " "
				};
			string[] tens =
				{
					"",
					resources.GetString( "10" ) + " ",
					resources.GetString( "20" ) + " ",
					resources.GetString( "30" ) + " ",
					resources.GetString( "40" ) + " ",
					resources.GetString( "50" ) + " ",
					resources.GetString( "60" ) + " ",
					resources.GetString( "70" ) + " ",
					resources.GetString( "80" ) + " ",
					resources.GetString( "90" ) + " "
				};

			string[] hunds =
				{
					"",
					resources.GetString( "100" ) + " ",
					resources.GetString( "200" ) + " ",
					resources.GetString( "300" ) + " ",
					resources.GetString( "400" ) + " ",
					resources.GetString( "500" ) + " ",
					resources.GetString( "600" ) + " ",
					resources.GetString( "700" ) + " ",
					resources.GetString( "800" ) + " ",
					resources.GetString( "900" ) + " "
				};

			int num = val % 1000;
			if( 0 == num ) return "";
			if( num < 0 ) throw new ArgumentOutOfRangeException( "val", "ѕараметр не может быть отрицательным" );
			if( !male )
			{
				frac20[ 1 ] = resources.GetString( "1_she" ) + " ";
				frac20[ 2 ] = resources.GetString( "2_she" ) + " ";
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


		public static string Double2StrInWordsRus( double val, bool male, string senior1, string senior2, string senior5, string junior1, string junior2, string junior5 )
		{
			bool minus = false;
			if( val < 0 )
			{
				val = - val;
				minus = true;
			}

			int n = (int) val;
			int remainder = (int) ( ( val - n + 0.005 ) * 100 );

			StringBuilder r = new StringBuilder();

			if( 0 == n ) r.Append( "0 " );
			if( n % 1000 != 0 )
				r.Append( Number2StrInWordsRus( n, male, senior1, senior2, senior5 ) );
			else
				r.Append( senior5 );

			n /= 1000;

			r.Insert( 0, Number2StrInWordsRus( n, false, resources.GetString( "1000" ), resources.GetString( "1000_2" ), resources.GetString( "1000_5" ) ) );
			n /= 1000;

			r.Insert( 0, Number2StrInWordsRus( n, true, resources.GetString( "1000000" ), resources.GetString( "1000000_2" ), resources.GetString( "1000000_5" ) ) );
			n /= 1000;

			r.Insert( 0, Number2StrInWordsRus( n, true, resources.GetString( "1000000000" ), resources.GetString( "1000000000_2" ), resources.GetString( "1000000000_5" ) ) );
			n /= 1000;

			r.Insert( 0, Number2StrInWordsRus( n, true, "триллион", "триллиона", "триллионов" ) );
			n /= 1000;

			r.Insert( 0, Number2StrInWordsRus( n, true, "триллиард", "триллиарда", "триллиардов" ) );
			if( minus ) r.Insert( 0, resources.GetString( "minus" ) + " " );

			r.Append( remainder.ToString( " 00 " ) );
			r.Append( Case( remainder, junior1, junior2, junior5 ) );

			r[ 0 ] = char.ToUpper( r[ 0 ] );

			return r.ToString();
		}

		#endregion
		public string CurrencySymbol
		{
			get { return _Unit.Length == 0 ? "?" : Unit._SymbolRus; }
		}


		public string CurrencySymbolLat
		{
			get { return _Unit.Length == 0 ? "?" : Unit._SymbolLat; }
		}


		public static void FillItems(NameValueCollection items)
		{
			
			DataTable dt=new DataTable();
			//Kesco.Lib.Web.DataObjectModel.Env.Resources.Find("SELECT * FROM –есурсы INNER JOIN ¬алюты ON –есурсы. од–есурса=¬алюты. од¬алюты ORDER BY –есурс–ус",dt);
			Env.Resources.Find("SELECT * FROM –есурсы (nolock) INNER JOIN ¬алюты ON –есурсы. од–есурса=¬алюты. од¬алюты ORDER BY  од–есурса",dt);//—вета хочет, чтобы первым сто€л рубль
			Currency cur;
			foreach(DataRow row in dt.Rows)
			{
				cur=new Currency(row[0].ToString());
				cur.Populate(row,Resource.DefaultMapping);
				cur.Populate(row,Currency.DefaultMapping);

				items.Add(cur._ID, cur.Name);
			}
		}


		public static void FillItemsBySigns(NameValueCollection items, bool isRusLocal)
		{
			DataTable dt=new DataTable();
			Env.Resources.Find( @"
SELECT –есурсы. од–есурса, ≈диницы»змерени€.≈диница–ус, ≈диницы»змерени€.≈диницаЋат
FROM –есурсы
	INNER JOIN ¬алюты ON –есурсы. од–есурса = ¬алюты. од¬алюты
	INNER JOIN ≈диницы»змерени€ ON –есурсы. од≈диницы»змерени€ = ≈диницы»змерени€. од≈диницы»змерени€
ORDER BY –есурсы. од–есурса", dt );

			foreach(DataRow row in dt.Rows)
				items.Add(row[0].ToString(), isRusLocal ? row[1].ToString() : row[2].ToString());
		}


		public static String GetCurrencySign(int source, bool isRusLocal)
		{
			String result = String.Empty;
			DataTable dt=new DataTable();
			Env.Resources.Find(String.Format(@"
SELECT –есурсы. од–есурса, ≈диницы»змерени€.≈диница–ус, ≈диницы»змерени€.≈диницаЋат
FROM –есурсы
	INNER JOIN ¬алюты ON –есурсы. од–есурса = ¬алюты. од¬алюты
	INNER JOIN ≈диницы»змерени€ ON –есурсы. од≈диницы»змерени€ = ≈диницы»змерени€. од≈диницы»змерени€
WHERE –есурсы. од–есурса = {0};", source),dt);

			if (dt.Rows.Count > 0)
				result = isRusLocal ? dt.Rows[0][1].ToString() : dt.Rows[0][2].ToString();
			return result;
		}


		public decimal GetKursCbrf(DateTime d)
		{
			decimal kurs;
			decimal scale;

			return GetKursCbrf(d,out kurs,out scale);
		}


		public decimal GetKursCbrf(DateTime d, out decimal kurs, out decimal scale)
		{
//			scale=1;
//			kurs=MoneyConverter(this._ID,"183","1",d, 4);
//			return kurs;

			string key = "kurscbrf"+d.ToString("yyyyMMdd");
			if (!props.ContainsKey(key)) LoadKursCbrf(d);
			
			string[] arr = props[key].Split(',');
			kurs= Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(arr[0]);
			scale=Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(arr[1]);

		    if (kurs == 0m)
		    {

		        throw new Kesco.Lib.Log.DetailedException("Ќет курса "+this._Senior2+" на дату "+d.ToLongDateString(), null, false);
		    }

			return kurs/scale;
		}


		public void LoadKursCbrf(DateTime d)
		{
			string key = "kurscbrf"+d.ToString("yyyyMMdd");
			DataTable dt = new DataTable();
			//string sql="SELECT TOP 1 * FROM  урсы¬алют WHERE  од¬алюты="+_ID+" AND ƒата урса<='"+d.ToString("yyyyMMdd")+"' ORDER BY ƒата урса DESC";

			string sql = @"
SELECT TOP 1  урс, ≈диниц
FROM  урсы¬алют
	INNER JOIN ¬алюты ON  урсы¬алют. од¬алюты = ¬алюты. од¬алюты
WHERE  урсы¬алют. од¬алюты = {0} AND ƒата урса <= '{1}'
	AND ((“ип÷Ѕ–‘ = 0 AND »нвентаризаци€.dbo.fn_–абочиеƒни(ƒата урса, '{1}',188) = 0) OR (“ип÷Ѕ–‘ = 1 AND '{1}' < DATEADD(month, 1, ƒата урса+1)-1))
ORDER BY ƒата урса DESC";
			sql=string.Format(sql,_ID,d.ToString("yyyyMMdd"));
			Env.Resources.Find(sql,dt);
			if (dt.Rows.Count==1) props[key]=Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str((decimal)dt.Rows[0][" урс"], 0)+","+dt.Rows[0]["≈диниц"].ToString();
			else props[key]="0,1";
		}


		public static Currency GetCurrencyByName(string ShortName)
		{
			DataTable dt = new DataTable();
			string sql="SELECT TOP 1  од¬алюты FROM ¬алюты WHERE  од лассификатораЅукв='"+ShortName+"'";
			Env.Resources.Find(sql,dt);
			if (dt.Rows.Count==1) 
				return new Currency(dt.Rows[0][" од¬алюты"].ToString());
			else
				return null;
		}


		static Currency()
		{
			defaultMapping.Add(" од лассификатора÷ифр","okdg");
			defaultMapping.Add(" од лассификатораЅукв","oklt");
			defaultMapping.Add(" одјбакус","abacus");
			defaultMapping.Add(" од÷Ѕ–‘","cbrf");
			defaultMapping.Add("¬алюта–ѕ","senior2");
			defaultMapping.Add("¬алютаћ„","senior5");
			defaultMapping.Add("¬алютаѕћ„","seniorPM");
			defaultMapping.Add("ћелочь","junior1");
			defaultMapping.Add("ћелочь–ѕ","junior2");
			defaultMapping.Add("ћелочьћ„","junior5");
			defaultMapping.Add("–од","sex");
		}

		public Currency( string id ) : base( id )
		{
		}
	}
}
