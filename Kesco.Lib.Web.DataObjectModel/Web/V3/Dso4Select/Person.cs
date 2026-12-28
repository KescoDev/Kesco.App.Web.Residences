using System.Data;
using System.Web;
using System.Text;
using System.Collections.Specialized;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3.Dso4Select
{
	public class Person : V2.Persons.DsoPersonSP, IDso4Select
	{
		public virtual void GetSettings( out string detailsUrl, out string advSearchUrl )
		{
			detailsUrl = Kesco.Lib.Web.DataObjectModel.Env.PersonsParameters[ "person_form" ];
			advSearchUrl = Kesco.Lib.Web.DataObjectModel.Env.PersonsParameters[ "person_search" ];
		}


		public virtual DataTable GetData( string searchText, int maxRecords )
		{
			this.startRecord = 0;
			this.maxRecords = maxRecords;

			this.SearchText.Text = searchText;
			this.SearchText.Enabled = true;

			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find( this, dt );
			return dt;
		}


		public DataTable GetData( string id )
		{
			DataTable dt = new DataTable();
            Kesco.Lib.Web.DataObjectModel.Env.Persons.Find("SELECT КодЛица, Кличка, ИНН FROM vwЛица (nolock) Where КодЛица=" + id, dt);

			return dt;
		}


		public virtual void RenderHeader( System.IO.TextWriter w, ref int h )
		{
		}


		public virtual void RenderCurrentItem( System.IO.TextWriter w, DataRow row, ref int h )
		{
			w.Write( "<td>" );
			HttpUtility.HtmlEncode( GetName( row ), w );
			w.Write( "</td>" );
		}


		protected override void RenderSqlOrderByClause()
		{
			w.WriteLine( " ORDER BY Кличка" );
		}
	}


	public class PersonRes : Person
	{
		public StringCollection ids;

		public StringCollection IDs
		{
			get { return ids; }
			set
			{
				ids = value;
				this.GetData( this.SearchText.Text, this.maxRecords );
			}
		}


		public override void GetSettings( out string detailsUrl, out string advSearchUrl )
		{
			detailsUrl = Kesco.Lib.Web.DataObjectModel.Env.PersonsParameters[ "person_form" ];
			advSearchUrl = Kesco.Lib.Web.DataObjectModel.Env.PersonsParameters[ "person_resource_form" ];
		}


		public string resID;

		public string ResID
		{
			get { return resID; }
			set { resID = value; }
		}


		public override DataTable GetData( string searchText, int maxRecords )
		{
			this.startRecord = 0;
			this.maxRecords = maxRecords;

			this.SearchText.Text = searchText;
			this.SearchText.Enabled = true;
			DataTable dt = new DataTable();
			if( resID != string.Empty )
			{
				StringBuilder sQuery = new StringBuilder();
				sQuery.Append( " DECLARE @Search nvarchar(100) " );
				sQuery.Append( string.Format( " SET @Search = N'{0}' ", searchText ) );
				sQuery.Append(" SET @Search = Инвентаризация.dbo.fn_ReplaceKeySymbols(Инвентаризация.dbo.fn_SplitWords(@Search)) ");
				sQuery.Append( " SET @Search = RTRIM(LTRIM(@Search)) " );
				sQuery.Append( " WHILE CHARINDEX('  ',@Search) > 0 SET @Search = REPLACE(@Search,'  ',' ') " );
				sQuery.Append( string.Format( " SELECT DISTINCT TOP {0} T0.КодЛица, T0.Кличка, T0.Инн ", maxRecords ) );
				sQuery.Append( " FROM dbo.vwЛица T0 (nolock)" );
				sQuery.Append( " INNER JOIN [Справочники]..[РесурсыЛица] T12 (nolock) ON T0.[КодЛица] = T12.[КодЛица] " );
				sQuery.Append( string.Format( " WHERE T12.КодРесурса = {0} ", resID ) );
				if( searchText.Length > 0 )
				{
					searchText = searchText.Replace( '_', ' ' ).Replace( '-', ' ' ).Replace( '%', ' ' ).Replace( '[', ' ' ).Replace( ']', ' ' ).Replace( '.', ' ' );
					foreach( string substring in searchText.Split( new char[] {' '} ) )
						sQuery.Append( string.Format( " AND T0.Кличка LIKE N'%{0}%' ", substring ) );
				}
				sQuery.Append( " ORDER BY T0.Кличка " );

				Kesco.Lib.Web.DataObjectModel.Env.Resources.Find( sQuery.ToString(), dt );
			}
			else
			{
				Kesco.Lib.Web.DataObjectModel.Env.Persons.Find( this, dt );
			}
			return dt;
		}


		public PersonRes() : base()
		{
			ids = new StringCollection();
			resID = string.Empty;
		}
	}


	public class OrgList : V2.Persons.DsoOrgList, IDso4Select
	{
		public void GetSettings( out string detailsUrl, out string advSearchUrl )
		{
			detailsUrl = Kesco.Lib.Web.DataObjectModel.Env.PersonsParameters[ "person_form" ];
			advSearchUrl = Kesco.Lib.Web.DataObjectModel.Env.PersonsParameters[ "person_search" ];
		}


		public virtual DataTable GetData( string searchText, int maxRecords )
		{
			this.startRecord = 0;
			this.maxRecords = maxRecords;

			this.SearchText.Text = searchText;
			this.SearchText.Enabled = true;

			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find( this, dt );
			return dt;
		}


		public DataTable GetData( string id )
		{
			DataTable dt = new DataTable();
            Kesco.Lib.Web.DataObjectModel.Env.Persons.Find("SELECT КодЛица, Кличка, ИНН FROM vwЛица (nolock) Where КодЛица=" + id, dt);

			return dt;
		}


		public virtual void RenderHeader( System.IO.TextWriter w, ref int h )
		{
		}


		public virtual void RenderCurrentItem( System.IO.TextWriter w, DataRow row, ref int h )
		{
			w.Write( "<td>" );
			HttpUtility.HtmlEncode( GetName( row ), w );
			w.Write( "</td>" );
		}


		protected override void RenderSqlOrderByClause()
		{
			w.WriteLine( " ORDER BY Кличка" );
		}
	}
}