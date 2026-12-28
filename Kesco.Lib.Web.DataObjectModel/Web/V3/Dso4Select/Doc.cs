using System;
using System.Web;
using System.Data;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3.Dso4Select
{
	public class Doc : V2.Docs.DsoDoc, IDso4Select
	{
		public void GetSettings( out string detailsUrl, out string advSearchUrl )
		{
			detailsUrl = "runatserver";
			advSearchUrl = "runatserver";
		}


		public DataTable GetData( string searchText, int maxRecords )
		{
			this.startRecord = 0;
			this.maxRecords = maxRecords;

			this.SearchText.Text = searchText;
			this.SearchText.Enabled = true;
			if( notUseSearchTextOption ) this.SearchText.Enabled = false;

			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Docs.Find( GetSqlCommand().CommandText, dt );
			if( includeDocumentNull )
			{
				dt.Rows.InsertAt( dt.NewRow(), 0 );
				dt.Rows[ 0 ][ 0 ] = -1;
			}
			return dt;
		}


		public DataTable GetData( string id )
		{
			Doc dso = (Doc) Activator.CreateInstance( GetType() );

			dso.IDs.Add( id );
			dso.IDs.Enabled = true;

			DataTable dt = new DataTable();

			Env.Docs.Find( dso.GetSqlCommand().CommandText, dt );
			if( id.Equals( "-1" ) && includeDocumentNull )
			{
				dt.Rows.Add( dt.NewRow() );
				dt.Rows[ 0 ][ 0 ] = -1;
			}

			return dt;
		}


		public void RenderHeader( System.IO.TextWriter w, ref int h )
		{
			if( showSummInDropDownList )
			{
				w.Write( "<td>Документ" );
				w.Write( "</td>" );
				w.Write( "<td>Сумма" );
				w.Write( "</td>" );
			}
		}


		public void RenderCurrentItem( System.IO.TextWriter w, DataRow row, ref int h )
		{
			w.Write( "<td>" );
			HttpUtility.HtmlEncode( GetName( row ), w );
			w.Write( "</td>" );
			if( showSummInDropDownList )
			{
				w.Write( "<td>" );

				if( !DBNull.Value.Equals( row[ "Money1" ] ) )
					w.Write( ( (decimal) row[ "Money1" ] ).ToString( "N" ) );
				string cur = "";
				if( !DBNull.Value.Equals( row[ "Кодресурса1" ] ) )
					cur = row[ "Кодресурса1" ].ToString();
				else if( !DBNull.Value.Equals( row[ "Кодресурса2" ] ) )
					cur = row[ "Кодресурса2" ].ToString();
				if( cur.Length > 0 )
				{
					V2.Resources.Currency c = new V2.Resources.Currency( cur );
					w.Write( c.CurrencySymbol );
				}
				w.Write( "</td>" );
			}
		}


		protected override void RenderSqlOrderByClause()
		{
			w.WriteLine( " ORDER BY ДатаДокумента DESC" );
		}
	}


	public class DocWithEmptySF : Doc
	{
		protected override void InitOption()
		{
			ids			= new IDsOption			(this,"ids");								//"код документа" Patterns.ValueOption
			searchText	= new SearchTextOption	(this,"search");							//"документ" Patterns.ValueOption 
			person		= new PersonOption		(this,"person","Document.ЛицаКонтрагенты");	//"лица-контрагенты" Patterns.PersonListOption

			type = new TypeOption(this, "type", "Document.ТипДокумента") ;
			//??? странное переопределение типа документа для служебок по
			//??? включению счетов-фактур без эл. форм в документы основания 
			//type		= new TypeWithEmptySFOption		(this,"type","Document.ТипДокумента");		//"тип документа" Patterns.ListOption
			number		= new NumberOption		(this,"number");							//"номер документа" Patterns.TextOption
			date		= new DateOption		(this,"date");								//"дата документа"  Patterns.DateOption
			description	= new DescriptionOption	(this,"description");						//"описание" Patterns.TextListOption
			linkedDoc	= new LinkedDocOption	(this,"linkedDoc");							//"документ связан с другим документом" Patterns.ValueOption | Node
			atWork		= new AtWorkOption		(this,"atWork");							//"документ находится в работе"	 Option
			szNotInZvk	= new SzNotInZvkOption	(this,"SzNotInZvk");						//"служебки не вошедшие в заявки"	 Option
			changedBy	= new ChangedByOption	(this,"changedBy");							//"документ изменен сотрудником" Patterns.EmployeeListOption

			eform		= new EFormOption		(this,"eform");
			image		= new ImageOption		(this,"image");
			sign		= new SignOption		(this,"sign");
			msgIn		= new MsgInOption		(this,"msgIn");
			msgOut		= new MsgOutOption		(this,"msgOut");

			//rsopt		= new ResourceOtgOption (this,"rsopt");
		}
	}


	class TypeWithEmptySFOption : V2.Docs.DsoDoc.TypeOption
	{
		public override void RenderSqlWhereClause()
		{
			ds.w.Write( " EXISTS (SELECT * FROM @Types TI WHERE T0.КодТипаДокумента=TI.КодТипаДокумента AND TI.КодТипаДокумента <> 2070) " );
			ds.w.Write( " OR (T0.КодТипаДокумента=2070 AND NOT EXISTS(SELECT * FROM vwДокументыДанные T2 (nolock) WHERE T0.КодДокумента=T2.КодДокумента))" );
		}


		public TypeWithEmptySFOption( Kesco.Lib.Web.DBManager.DSO filter, string id, string oldElementName ) : base( filter, id, oldElementName )
		{
		}
	}
}