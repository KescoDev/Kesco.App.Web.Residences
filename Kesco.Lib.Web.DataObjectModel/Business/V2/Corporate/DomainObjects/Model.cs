using System.Data;
using System.Text.RegularExpressions;
using Kesco.Lib.Web.DBManager;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Corporate
{
	public class DsoModel : Kesco.Lib.Web.DBManager.DSO
	{
		#region OptionClasses

		public class IDsOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write( "T0.КодМоделиОборудования" );
			}

            public IDsOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				description = "код модели";

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
				itemFlagsDefault = FOptItemFlags.Equals;
				itemFlagsMask = FOptItemFlags.Equals;
			}
		}
        
		public class SearchTextOption : FOptText
		{           
            public override bool RenderSqlPrepClause()
			{
				if( !base.RenderSqlPrepClause() || Text.Equals( "" )) return false;
                				
					ds.w.Write( @"
		declare @ter nvarchar(100)
		SET @ter=dbo.fn_ReplaceRusLat(dbo.fn_ReplaceKeySymbols(N'{0}'))
		", SqlEscape( Text ) );

				return true;
			}


			public override void RenderSqlWhereClause()
			{
               
               var isDigit = Regex.IsMatch(Text, "^\\d+$");

                var searchStr = "(";

                if (isDigit)
                {                    
                    searchStr += $"T0.КодМоделиОборудования={ SqlEscape(Text) }";
                    searchStr += " OR ";
                }

                searchStr += "(dbo.fn_ReplaceRusLat(T0.МодельОборудования) LIKE '%' + @ter+ '%')";

                searchStr += ")";

                ds.w.Write(searchStr);
               
			}

            private string id2 = "Model";

            public override void SaveToUrl(ref string url)
            {
                if (string.IsNullOrEmpty(SearchText))
                    return;
                
                SaveToUrlLocal(ref url);
            }

            private void SaveToUrlLocal(ref string url)
            {
                Match m = Regex.Match(url, "(\\?|&|^)(_?)" + id2 + "=([^&]{0,})(&|$)", RegexOptions.IgnoreCase);
                if (m.Success)
                    url = url.Remove(m.Groups[2].Index, m.Value.Length - m.Groups[1].Length);

                string s = "";              
                s += "_" + id2;
                s += "=6";
                s += System.Web.HttpUtility.UrlEncode(SearchText);
                url += "&" + s;
            }

            public SearchTextOption(Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				description = "Модель";
               
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.TextContains;
                Enabled = true;
            }
		}


		public class TypeModelOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write( "T0.КодТипаОборудования" );
			}


			private string id2 = "CodeType";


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


			public TypeModelOption( Kesco.Lib.Web.DBManager.DSO ds, string id ) : base( ds, id )
			{
				description = "код типа оборудования"; //(нигде не используется)

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
				itemFlagsDefault = FOptItemFlags.Equals;
				itemFlagsMask = FOptItemFlags.Equals;
			}
		}

		#endregion

		private IDsOption ids;
		private SearchTextOption searchText;
		private TypeModelOption typeModel;

		public TypeModelOption TypeModel
		{
			get { return typeModel; }
		}


		public IDsOption IDs
		{
			get { return ids; }
		}

		public SearchTextOption SearchText
		{
			get { return searchText; }
		}


		protected override void RenderSqlSelectClause()
		{
			w.Write( "SELECT" );
			if( maxRecords > 0 ) w.Write( " TOP {0}", startRecord + maxRecords );
			w.WriteLine( @" T0.* FROM МоделиОборудования T0 " );
		}


		public override string GetID( DataRow row )
		{
			return row[ "КодМоделиОборудования" ].ToString();
		}


		public override string GetName( DataRow row )
		{
			return row.IsNull( "МодельОборудования" ) ? "" : (string) row[ "МодельОборудования" ];
		}


		public DsoModel() : base( Env.Corporate )
		{
			ids = new IDsOption( this, "id" );
			searchText = new SearchTextOption( this, "search");
			typeModel = new TypeModelOption( this, "typeModel" );
		}
	}
}