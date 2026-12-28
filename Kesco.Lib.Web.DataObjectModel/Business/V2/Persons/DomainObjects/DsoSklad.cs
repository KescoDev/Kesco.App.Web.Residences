using System.Collections.Specialized;
using System.Data;
using System.Text;
using Kesco.Lib.Web.DBManager;
using System;
using System.Text.RegularExpressions;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Resources;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Persons
{
	public class DsoSklad : Kesco.Lib.Web.DBManager.DSO
	{
		#region классы опций

		public class IDsOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write( "T0.КодСклада" );
			}


			public IDsOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				description = "код склада";

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
				itemFlagsDefault = FOptItemFlags.Equals;
				itemFlagsMask = FOptItemFlags.Equals | FOptItemFlags.Less | FOptItemFlags.More;
			}
		}


		public class SearchTextOption : FOptText
		{
			protected override void RenderSqlLValue()
			{
				
				ds.w.Write( "T0.Склад + ' ' + T0.IBAN" );
			}


			public SearchTextOption( Kesco.Lib.Web.DBManager.DSO ds, string id ) : base( ds, id )
			{
				description = "Склад";

				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
			}
		}


		public class ResourceOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write( "T0.КодРесурса" );
			}


			private string id2 = "storeResource";


			public override void GetIDs( string[] ids, ref int i )
			{
				base.GetIDs( ids, ref i );
				ids[ i++ ] = id2;
			}


			public override void SaveToUrl( ref string url )
			{
				base.SaveToUrl( ref url );
				SaveToUrl2( ref url, id2 );
			}


			public override void LoadFromUrl( string url )
			{
				base.LoadFromUrl( url );
				if( !Enabled ) LoadFromUrl2( url, id2 );
			}


			public override void RenderSqlWhereClause()
			{
				FOptItem item = (FOptItem) items[ 0 ];

				bool ch = ( ( item.flags & FOptItemFlags.ParentOf ) == FOptItemFlags.ParentOf );

				Resource rc = new Resource( item.value );

				StringCollection col = new StringCollection();
				if( ch )
					col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( rc._Parents );

				col.Insert( 0, rc._ID );

				ds.w.Write( " T0.КодРесурса IN ({0})", Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str( col ) );
			}


			public ResourceOption( Kesco.Lib.Web.DBManager.DSO ds, string id ) : base( ds, id )
			{
				description = "Ресурс склада";

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
				itemFlagsDefault = FOptItemFlags.Equals;
				itemFlagsMask = FOptItemFlags.ParentOf | FOptItemFlags.None;
			}
		}


        public class SkladNPOption : Kesco.Lib.Web.DBManager.FOpt
        {
            public override bool RenderSqlPrepClause()
            {
                if (!base.RenderSqlPrepClause()) return false;
                ds.w.Write(@"
DECLARE @skladNP int
SET @skladNP = 0
");
                return true;
            }


            public override void RenderSqlWhereClause()
            {
                ds.w.Write(" @skladNP=0 OR T0.КодСклада = 0");
            }

            public SkladNPOption(Kesco.Lib.Web.DBManager.DSO filter, String id)
                : base(filter, id)
            {
                flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
            }
        }

		public class HranitelOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			public override void RenderSqlWhereClause()
			{
				base.RenderSqlWhereClause();
				ds.w.Write( " OR T0.КодХранителя IS NULL" );
			}


			protected override void RenderSqlLValue()
			{
				ds.w.Write( "T0.КодХранителя" );
			}


			private string id2 = "storeKeeper";


			public override void GetIDs( string[] ids, ref int i )
			{
				base.GetIDs( ids, ref i );
				ids[ i++ ] = id2;
			}


			public override void SaveToUrl( ref string url )
			{
				base.SaveToUrl( ref url );
				SaveToUrl2( ref url, id2 );
			}


			public override void LoadFromUrl( string url )
			{
				base.LoadFromUrl( url );
				if( !Enabled ) LoadFromUrl2( url, id2 );
			}


			public HranitelOption( Kesco.Lib.Web.DBManager.DSO ds, string id ) : base( ds, id )
			{
				description = "Хранитель склада";

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
				itemFlagsDefault = FOptItemFlags.Equals;
				itemFlagsMask = FOptItemFlags.None;
			}
		}


		public class RasporyaditelOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			public override void RenderSqlWhereClause()
			{
				base.RenderSqlWhereClause();
				ds.w.Write( " OR T0.КодРаспорядителя IS NULL" );
			}


			protected override void RenderSqlLValue()
			{
				ds.w.Write( "T0.КодРаспорядителя" );
			}


			private string id2 = "storeManager";


			public override void GetIDs( string[] ids, ref int i )
			{
				base.GetIDs( ids, ref i );
				ids[ i++ ] = id2;
			}


			public override void SaveToUrl( ref string url )
			{
				base.SaveToUrl( ref url );
				SaveToUrl2( ref url, id2 );
			}


			public override void LoadFromUrl( string url )
			{
				base.LoadFromUrl( url );
				if( !Enabled ) LoadFromUrl2( url, id2 );
			}


			public RasporyaditelOption( Kesco.Lib.Web.DBManager.DSO ds, string id ) : base( ds, id )
			{
				description = "Распорядитель склада";

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
				itemFlagsDefault = FOptItemFlags.Equals;
				itemFlagsMask = FOptItemFlags.None;
			}
		}


		public class ResidenceOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write( "T0.КодМестаХранения" );
			}


			private string id2 = "storeResidence";


			public override void GetIDs( string[] ids, ref int i )
			{
				base.GetIDs( ids, ref i );
				ids[ i++ ] = id2;
			}


			public override void SaveToUrl( ref string url )
			{
				base.SaveToUrl( ref url );
				SaveToUrl2( ref url, id2 );
			}


			public override void LoadFromUrl( string url )
			{
				base.LoadFromUrl( url );
				if( !Enabled ) LoadFromUrl2( url, id2 );
			}


			public ResidenceOption( Kesco.Lib.Web.DBManager.DSO ds, string id ) : base( ds, id )
			{
				description = "Место хранения";

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
				itemFlagsDefault = FOptItemFlags.Equals;
				itemFlagsMask = FOptItemFlags.None;
			}
		}


		public class TypeOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write( "T0.КодТипаСклада" );
			}


			private string id2 = "storeType";


			public override void GetIDs( string[] ids, ref int i )
			{
				base.GetIDs( ids, ref i );
				ids[ i++ ] = id2;
			}


			public override void SaveToUrl( ref string url )
			{
				base.SaveToUrl( ref url );
				SaveToUrl2( ref url, id2 );
			}


			public override void LoadFromUrl( string url )
			{
				base.LoadFromUrl( url );
				if( !Enabled ) LoadFromUrl2( url, id2 );
			}


			public TypeOption( Kesco.Lib.Web.DBManager.DSO ds, string id ) : base( ds, id )
			{
				description = "Тип склада";

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
				itemFlagsDefault = FOptItemFlags.Equals;
				itemFlagsMask = FOptItemFlags.Equals | FOptItemFlags.Less | FOptItemFlags.More;
			}
		}

        public class KindTypeOption : Kesco.Lib.Web.DBManager.FOptInt
        {
            public override void RenderSqlWhereClause()
            {
                FOptItem item = (FOptItem)items[0];

                if (item.value == "1")
                {
                    ds.w.Write(" (T0.КодТипаСклада >=1 AND T0.КодТипаСклада < 10)");
                }
                else if (item.value == "2")
                {
                    ds.w.Write(" (T0.КодТипаСклада >=20)");
                }

            }


            private string id2 = "storeKindType";


            public override void GetIDs(string[] ids, ref int i)
            {
                base.GetIDs(ids, ref i);
                ids[i++] = id2;
            }


            public override void SaveToUrl(ref string url)
            {
                base.SaveToUrl(ref url);
                SaveToUrl2(ref url, id2);
            }


            public KindTypeOption(DSO ds, string id) : base(ds, id)
            {
                description = "Вид склада";

                flags = FOptFlags.MatchAnyItem;
                flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
                itemFlagsDefault = FOptItemFlags.Equals;
                itemFlagsMask = FOptItemFlags.Equals | FOptItemFlags.Less | FOptItemFlags.More;
            }
        }
        public class ExclusionOption : FOptInt
		{
			public override void RenderSqlWhereClause()
			{
				ds.w.Write( "T0.КодСклада" );
				if( !Inverse ) ds.w.Write( " NOT" );
				ds.w.Write( " IN (" );
				RenderCSVList();
				ds.w.Write( ")" );
			}


			public ExclusionOption( Kesco.Lib.Web.DBManager.DSO ds, string id ) : base( ds, id )
			{
				description = "Исключая склады";

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
				itemFlagsDefault = FOptItemFlags.Equals;
				itemFlagsMask = FOptItemFlags.None;
			}
		}


        public class StoreActualOption : FOpt
        {
            private string _value = DateTime.Today.ToString("yyyyMMdd");

            public string _Value
            {
                get { return _value; }
                set { _value = value; }
            }

            public DateTime Value
            {
                get { return Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_value); }
                set { _value = Kesco.Lib.Web.ConvertExtention.Convert.DateTime2Str(value); }
            }

            public override void SaveToUrl(ref string url)
            {
                if (Enabled) SaveParameterToUrl(ref url, "StoreActual", _Value, Fixed);
            }

            public override void RenderSqlWhereClause()
			{
			    if (Inverse) ds.w.Write(" NOT ");
                ds.w.Write("(T0.От IS NULL OR T0.От <= '{0}') AND (T0.До IS NULL OR T0.До > '{0}')", _Value);
			}

			public StoreActualOption(DSO ds, string id ) : base( ds, id )
			{
                description = "Дата действия склада";

                flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
			}
        }

		public class NoNameOption : FOpt
		{
			private string id2 = "StoreNoName";


			public override void GetIDs( string[] ids, ref int i )
			{
				base.GetIDs( ids, ref i );
				ids[ i++ ] = id2;
			}


			public override void SaveToUrl( ref string url )
			{
				base.SaveToUrl( ref url );
				SaveToUrl2( ref url, id2 );
			}


			public override void RenderSqlWhereClause()
			{
				if( Inverse ) ds.w.Write( " NOT" );
				ds.w.Write( string.Format(" (T0.Склад = '{0}' AND IBAN = '{0}')", V2.Persons.Sklad2._NoNameValue) );
			}


			public NoNameOption( Kesco.Lib.Web.DBManager.DSO dso, string id ) : base( dso, id )
			{
				description = "Склад не известен";

				flags = FOptFlags.None;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed |  FOptFlags.Inverse;
				itemFlagsDefault = FOptItemFlags.None;
				itemFlagsMask = FOptItemFlags.None;
			}
		}


		public class DogovorOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write( "T0.КодДоговора" );
			}


			private string id2 = "storeContract";


			public override void GetIDs( string[] ids, ref int i )
			{
				base.GetIDs( ids, ref i );
				ids[ i++ ] = id2;
			}


			public override void SaveToUrl( ref string url )
			{
				base.SaveToUrl( ref url );
				SaveToUrl2( ref url, id2 );
			}


			public override void LoadFromUrl( string url )
			{
				base.LoadFromUrl( url );
				if( !Enabled ) LoadFromUrl2( url, id2 );
			}


			public DogovorOption( Kesco.Lib.Web.DBManager.DSO ds, string id ) : base( ds, id )
			{
				description = "Договор склада";

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
				itemFlagsDefault = FOptItemFlags.Equals;
				itemFlagsMask = FOptItemFlags.None;
			}
		}


            #endregion

		private IDsOption ids;
		private SearchTextOption searchText;
		private ResourceOption resource;
		private HranitelOption hranitel;
        private SkladNPOption skladNP;
		private RasporyaditelOption rasporyaditel;
		private ResidenceOption residence;
        private TypeOption type;
        private KindTypeOption kindtype;
		private ExclusionOption exclusion;
        private StoreActualOption storeActual;
        private NoNameOption noName;
		private DogovorOption dogovor;


		public IDsOption IDs
		{
			get { return ids; }
		}

		public SearchTextOption SearchText
		{
			get { return searchText; }
		}

		public HranitelOption Hranitel
		{
			get { return hranitel; }
		}

        public SkladNPOption SkladNP
        {
            get { return skladNP; }
        }

		public RasporyaditelOption Rasporyaditel
		{
			get { return rasporyaditel; }
		}

		public ResidenceOption Residence
		{
			get { return residence; }
		}

		public ResourceOption Resource
		{
			get { return resource; }
		}

		public TypeOption Type
		{
			get { return type; }
		}

        public KindTypeOption KindType
        {
            get { return kindtype; }
        }

        public ExclusionOption Exclusion
		{
			get { return exclusion; }
		}

	
        public StoreActualOption StoreActual
        {
            get { return storeActual; }
        }

		public NoNameOption NoName
		{
			get { return noName; }
		}

		public DogovorOption Dogovor
		{
			get { return dogovor; }
		}


		protected override void RenderSqlSelectClause()
		{
			w.Write( "SELECT" );
			if( maxRecords > 0 ) w.Write( " TOP {0}", startRecord + maxRecords );
			w.WriteLine( @" * FROM vwСклады T0 (nolock)
	LEFT JOIN vwЛица Хранители (nolock) ON Хранители.КодЛица = T0.КодХранителя" );
		}


		public override string GetID( DataRow row )
		{
			return row[ "КодСклада" ].ToString();
		}


		public override string GetName( DataRow row )
		{
			bool s0 = !( row.IsNull( "Склад" ) || row[ "Склад" ].Equals( string.Empty ) );
			bool s1 = !( row.IsNull( "IBAN" ) || row[ "IBAN" ].Equals( string.Empty ) );

			StringBuilder b = new StringBuilder();
			if( s0 ) b.Append( (string) row[ "Склад" ] );
			if( s0 && s1 ) b.Append( "/" );
			if( s1 ) b.Append( (string) row[ "IBAN" ] );

			return b.ToString();
		}


		public string GetRasporyaditel( DataRow row )
		{
			return row.IsNull( "КодРаспорядителя" ) ? "" : row[ "КодРаспорядителя" ].ToString();
		}


		public string GetHranitel( DataRow row )
		{
			return row.IsNull( "КодХранителя" ) ? "" : row[ "КодХранителя" ].ToString();
		}


		public string GetResource( DataRow row )
		{
			return row.IsNull( "КодРесурса" ) ? "" : row[ "КодРесурса" ].ToString();
		}


		public string GetDogovor( DataRow row )
		{
			return row.IsNull( "КодДоговора" ) ? "" : row[ "КодДоговора" ].ToString();
		}


		public bool IsAlive( DataRow row )
		{
            DateTime dNow = DateTime.Today;
		    var from = row["От"].Equals(DBNull.Value)
		        ? ""
		        : ConvertExtention.Convert.DateTime2Str((DateTime) row["От"]);
            var to = row["До"].Equals(DBNull.Value)
                ? ""
                : ConvertExtention.Convert.DateTime2Str((DateTime)row["До"]);


            if (from.Length > 0 && dNow < ConvertExtention.Convert.Str2DateTime(from)) return false;
            return to.Length == 0 || !(dNow >= ConvertExtention.Convert.Str2DateTime(to));

		}

		public bool IsNoName( DataRow row )
		{
			return V2.Persons.Sklad2._NoNameValue.Equals( row[ "Склад" ] ) 
					&& V2.Persons.Sklad2._NoNameValue.Equals( row[ "IBAN" ] );
		}


		public DataTable GetData()
		{
			DataTable dt = new DataTable();
			Env.Persons.Find( GetSqlCommand().CommandText, dt );
			return dt;
		}


		public DsoSklad() : base( Env.Persons )
		{
			ids = new IDsOption( this, "id" );
			searchText = new SearchTextOption( this, "Search" );

			resource = new ResourceOption( this, "Resource" ); //,"КодРесурса"
			hranitel = new HranitelOption( this, "Hranitel" ); //,"КодХранителя"
			rasporyaditel = new RasporyaditelOption( this, "Rasporyaditel" ); //,"КодРаспорядителя"
			residence = new ResidenceOption( this, "Residence" ); //,"КодМестаХранения"
            type = new TypeOption(this, "Type"); //,"КодТипаСклада"
            kindtype = new KindTypeOption(this, "KindType"); //,"ВидСклада"
			exclusion = new ExclusionOption( this, "Exclusion" ); //,"КодСклада"

            storeActual = new StoreActualOption(this, "StoreActual");
            noName = new NoNameOption(this, "noName");
			dogovor = new DogovorOption( this, "dogovor" ); //КодДоговора

            skladNP = new SkladNPOption(this, "skladNP");

			//	exclusion = new FilterOptions.ItemN(this,"storeexcept","КодСклада");
		}
	}
}