using System.Text.RegularExpressions;
using Kesco.Lib.Web.DBManager;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Corporate
{
	public class DsoArea : Kesco.Lib.Web.DBManager.DSO
	{
		#region OptionClasses

		public class IDsOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write( "T0.КодТерритории" );
			}


			public IDsOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				description = "код территории";

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
				itemFlagsDefault = FOptItemFlags.Equals;
				itemFlagsMask = FOptItemFlags.Equals | FOptItemFlags.Less | FOptItemFlags.More;
			}
		}


		public class SearchTextOption : FOptText
		{
			public override bool RenderSqlPrepClause()
			{
				if( !base.RenderSqlPrepClause() ||
					Text.Equals( "" )
					) return false;

				if( !Regex.IsMatch( Text, "^\\d+$" ) )
					ds.w.Write( @"
		declare @ter nvarchar(100)
		SET @ter=dbo.fn_ReplaceRusLat(dbo.fn_ReplaceKeySymbols(N'{0}'))
		", SqlEscape( Text ) );

				return true;
			}


			public override void RenderSqlWhereClause()
			{
				if( Regex.IsMatch( Text, "^\\d+$" ) )
					ds.w.Write( @"
						(
							T0.ТелКодСтраны={0}
						)", SqlEscape( Text ) );
				else
					ds.w.Write( @"
						(
							(dbo.fn_ReplaceRusLat(T0.Территория) LIKE @ter+'%') 
							OR (dbo.fn_ReplaceRusLat(T0.Территория1) LIKE @ter+'%')
							OR (dbo.fn_ReplaceRusLat(T0.Caption) LIKE @ter+'%')
							OR (T0.Caption1 LIKE @ter+'%')
							OR (T0.Аббревиатура = @ter)
						)" );
			}


			public SearchTextOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				description = "Территория";

				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
			}
		}


		public class CountriesOnlyOption : FOpt
		{
			public override bool RenderSqlPrepClause()
			{
				if( !base.RenderSqlPrepClause() ) return false;
				return true;
			}


			public override void RenderSqlWhereClause()
			{
				ds.w.Write( "КодТТерритории=2" );
			}


			public override void SaveToUrl( ref string url )
			{
				Match m = Regex.Match( url, "(\\?|&|^)(_?)AREATYPE=([^&]{0,})(&|$)", RegexOptions.IgnoreCase );
				if( m.Success ) url = url.Remove( m.Groups[ 2 ].Index, m.Value.Length - m.Groups[ 1 ].Length );

				string s = "";
				s += Fixed ? "" : "_";
				s += "AREATYPE";
				s += "=";
				s += "2";
				url += "&" + s;
			}


			public CountriesOnlyOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				description = "искать только среди стран";

				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
			}
		}


		public class TypeOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write( "T0.КодТТерритории" );
			}


			public TypeOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				description = "код типа территории";

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
				itemFlagsDefault = FOptItemFlags.Equals;
				itemFlagsMask = FOptItemFlags.Equals | FOptItemFlags.Less | FOptItemFlags.More;
			}

			private string id2 = "areatype";


			public override void SaveToUrl( ref string url )
			{
				base.SaveToUrl( ref url );
				SaveToUrl2( ref url, id2 );
			}
		}


		public class DestinationOption : FOptText
		{

			protected override void RenderSqlWhereClauseItem()
			{
				if( curItem.IsNull ) ds.w.Write( " КодРаспорядителя IS NULL" );
				else ds.w.Write( " ТелефонныйКод=N'{0}'", curItem.value );
			}


			public override void RenderSqlWhereClause()
			{
				ds.w.Write( " EXISTS (SELECT * FROM ТелефонныеКоды (nolock) WHERE КодТерритории=T0.КодТерритории AND" );
				this.RenderSqlWhereClauseItems();
				ds.w.Write( ")" );
			}

			public DestinationOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				description = "телефонный код";

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
				itemFlagsDefault = FOptItemFlags.Equals;
				itemFlagsMask = FOptItemFlags.Equals;
			}
		}



		public class PhoneCodeCountryOption : FOptText
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write( "T0.ТелКодСтраны" );
			}


			public PhoneCodeCountryOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				description = "телефонный код страны";

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
				itemFlagsDefault = FOptItemFlags.Equals;
				itemFlagsMask = FOptItemFlags.Equals;
			}
		}

		#endregion

		private IDsOption ids;
		private SearchTextOption searchText;
		private CountriesOnlyOption countriesOnly;
		private TypeOption type;
		private DestinationOption destination;
		
		private PhoneCodeCountryOption phoneCodeCountry;


		public IDsOption IDs
		{
			get { return ids; }
		}

		public SearchTextOption SearchText
		{
			get { return searchText; }
		}

		public CountriesOnlyOption CountriesOnly
		{
			get { return countriesOnly; }
		}


		public TypeOption Type
		{
			get { return type; }
		}

		public DestinationOption Destination
		{
			get { return destination; }
		}

		
		public PhoneCodeCountryOption PhoneCodeCountry
		{
			get { return phoneCodeCountry; }
		}


		protected override void RenderSqlSelectClause()
		{
			w.Write( "SELECT" );
			if( maxRecords > 0 ) w.Write( " TOP {0}", startRecord + maxRecords );
			w.WriteLine( " * FROM Территории T0" );
		}


		public override string GetID( System.Data.DataRow row )
		{
			return row[ "КодТерритории" ].ToString();
		}


		public override string GetName( System.Data.DataRow row )
		{
			return row.IsNull( "Территория" ) ? "" : (string) row[ "Территория" ];
		}


		public DsoArea() : base( Kesco.Lib.Web.DataObjectModel.Env.Corporate )
		{
			ids = new IDsOption( this, "id" );
			searchText = new SearchTextOption( this, "search" );
			countriesOnly = new CountriesOnlyOption( this, "CountriesOnly" );

			type = new TypeOption( this, "TypeOption" );
			destination = new DestinationOption( this, "Destination" );
			
			phoneCodeCountry = new PhoneCodeCountryOption( this, "PhoneCodeCountry" );
		}
	}
}