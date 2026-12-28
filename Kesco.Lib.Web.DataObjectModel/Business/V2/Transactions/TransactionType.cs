using System.Collections.Specialized;
using System.Data;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Transactions
{
	public class TransactionType : Kesco.Lib.Web.Entities.Entity
	{
		private static StringDictionary defaultMapping;

		public static StringDictionary DefaultMapping
		{
			get { return defaultMapping; }
		}

		public const string _MovingBetween = "0";
		public const string _Oplata = "1";
		public const string _KonvertaciyaValyuti = "2";
		public const string _OplataProcent = "3";
		public const string _OplataPerson1Agent = "4";
		public const string _OplataAgentPremiya = "5";

		public const string _Zaim = "6";
		public const string _BankCommision = "7";
		public const string _UstupkaPrav = "8";
		public const string _PeredachaVekseley = "9";

		public const string _Proizvodstvo = "11";
		public const string _Realizatsiya = "12";
		public const string _Peremeschenie = "13";
		public const string _Person1Agent = "14";
		public const string _AgentPremiya = "15";

		public const string _NachislenieProcent = "41";
		public const string _Fines = "42";

		public const string _KassaPrihod = "61";
		public const string _KassaRashod = "62";
		public const string _KassaPeremeschenie = "63";

		public string _Name
		{
			get { return GetProp( "nm" ); }
			set { SetProp( "nm", value ); }
		}

		public string _Group
		{
			get { return GetProp( "gr" ); }
			set { SetProp( "gr", value ); }
		}


		public static void FillItems( NameValueCollection items )
		{
			FillItems(items, 0);
		}

		public static void FillItems( NameValueCollection items, int tranType)
		{
			DataTable dt = new DataTable();
			Env.Docs.Find( string.Format("SELECT * FROM ТипыТранзакций WHERE КодГруппыТиповТранзакций = {0} OR {0} = 0", tranType), dt );
			TransactionType t;
			foreach( DataRow row in dt.Rows )
			{
				t = new TransactionType( row[ 0 ].ToString() );
				t.Populate( row, DefaultMapping );
				items.Add( t._ID, t._Name );
			}
		}


		public static void FillGroupItems( NameValueCollection items )
		{
			DataTable dt = new DataTable();
			Env.Docs.Find( "SELECT * FROM ТипыТранзакций ORDER BY КодГруппыТиповТранзакций", dt );
			TransactionType t;
			string cGroup = "";
			foreach( DataRow row in dt.Rows )
			{
				t = new TransactionType( row[ 0 ].ToString() );
				t.Populate( row, DefaultMapping );

				if( cGroup != t._Group )
				{
					switch( t._Group )
					{
						case "1":
							items.Add( "-1", "<ОПЛАТЫ>" );
							break;
						case "2":
							items.Add( "-2", "<РЕАЛИЗАЦИИ>" );
							break;
						case "3":
							items.Add( "-3", "<ОПЕРАЦИИ ПО КАССЕ>" );
							break;
						default:
							break;
					}
				}

				items.Add( t._ID, "    " + t._Name );
				cGroup = t._Group;
			}

			//string cGroup = "";
			//while(dr.Read())
			//{
			//	if (cGroup != dr[3].ToString())
			//	{
			//		switch(dr[3].ToString())
			//		{
			//			case"1":
			//				_ret += (_ret.Length==0?"":";")+"-1;<ОПЛАТЫ>";
			//				break;
			//			case"2":
			//				_ret += (_ret.Length==0?"":";")+"-2;<РЕАЛИЗАЦИИ>";
			//				break;
			//			case"3":
			//				_ret += (_ret.Length==0?"":";")+"-3;<ОПЕРАЦИИ ПО КАССЕ>";
			//				break;
			//			default:
			//				break;
			//		}
			//	}
			//	_ret += (_ret.Length==0?"":";")+dr[0].ToString()+";    "+dr[1].ToString();
			//	cGroup = dr[3].ToString();
			//}
		}


		public override void Load()
		{
			DataTable dt = new DataTable();
			Env.Docs.Find( "SELECT * FROM ТипыТранзакций WHERE КодТипаТранзакции=" + _ID, dt );
			if( dt.Rows.Count == 1 ) Populate( dt.Rows[ 0 ], DefaultMapping );
			else props[ "unavailable" ] = "1";
		}


		static TransactionType()
		{
			defaultMapping = new StringDictionary();
			defaultMapping.Add( "КодТипаТранзакции", "id" );
			defaultMapping.Add( "ТипТранзакции", "nm" );
			defaultMapping.Add( "ТипТранзакцииEn", "nmEn" );
			defaultMapping.Add( "КодГруппыТиповТранзакций", "gr" );
		}


		public TransactionType( string id ) : base( id, "TrTp", Env.Docs )
		{
			ContextLiver = true;
		}
	}
}