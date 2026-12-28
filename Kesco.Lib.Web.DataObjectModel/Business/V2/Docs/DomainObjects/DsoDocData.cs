

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs
{
	public class DsoDocData : DsoDoc
	{
		protected override void RenderSqlSelectClause()
		{
			w.Write( "SELECT" );
			if( maxRecords > 0 ) w.Write( " TOP {0}", startRecord + maxRecords );
			w.Write( " T0.*,T1.* FROM vwДокументы T0 LEFT JOIN vwДокументыДанные T1 ON T0.КодДокумента=T0.КодДокумента" );
		}


		public DsoDocData()
		{
		}
	}


	public class ResourceOption : Kesco.Lib.Web.DBManager.FOptInt
	{
		private string id_xml = "КодРесурса";


		protected override void RenderSqlLValue()
		{
			ds.w.Write( "T1.КодРесурса1" );
		}


		protected override void RenderSqlWhereClauseItem()
		{
			ds.w.Write( "T1.КодРесурса1={0} OR T1.КодРесурса2={0}", curItem.value );
		}


		public override void RenderShortText()
		{
			ds.w.Write( "ресурс документа " );

			RenderShortTextItems();
		}


		public override void RenderText()
		{
			ds.w.Write( "ресурс документа " );

			base.RenderText();
		}


		public override void RenderHtml()
		{
			ds.w.Write( "ресурс документа: " );

			base.RenderHtml();
		}


		protected override void RenderHtmlLinkHref()
		{
			ds.w.Write( id_xml );
		}


		public override void GetIDs( string[] ids, ref int i )
		{
			base.GetIDs( ids, ref i );
			ids[ i++ ] = id_xml;
		}


		public ResourceOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
		{
			description = "ресурс документа";
		}
	}
}