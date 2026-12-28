using System;
using System.Text;
using System.Web;
using System.Data;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3.Dso4Select
{
	public class Sklad : V2.Persons.DsoSklad, IDso4Select
	{
		public void GetSettings( out string detailsUrl, out string advSearchUrl )
		{
			detailsUrl = Kesco.Lib.Web.DataObjectModel.Env.PersonsParameters[ "store_form" ];
			advSearchUrl = Kesco.Lib.Web.DataObjectModel.Env.PersonsParameters[ "store_search" ];
		}


		public DataTable GetData( string searchText, int maxRecords )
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
			Sklad dso = (Sklad) Activator.CreateInstance( GetType() );

			dso.IDs.Add( id );
			dso.IDs.Enabled = true;

			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find( dso.GetSqlCommand().CommandText, dt );

			return dt;
		}


		public void RenderHeader( System.IO.TextWriter w, ref int h )
		{
			h += 18;

			w.Write( "<td nowrap>Cклад</td>" );
			w.Write( "<td>Тип</td>" );
			w.Write( "<td>Ресурс</td>" );
			if( !Hranitel.Enabled ) w.Write( "<td>Хранитель</td>" );
			if( !Rasporyaditel.Enabled ) w.Write( "<td>Распорядитель</td>" );
		}


		public void RenderCurrentItem( System.IO.TextWriter w, DataRow row, ref int h )
		{

			w.Write( "<td nowrap>" );
			HttpUtility.HtmlEncode( row[ "СкладFull" ].ToString(), w );
			w.Write( "</td>" );

			w.Write( "<td nowrap>" );
			HttpUtility.HtmlEncode( row[ "Псевдоним" ].ToString(), w );
			w.Write( "</td>" );

			w.Write( "<td nowrap>" );
			HttpUtility.HtmlEncode( row[ "Ресурс" ].ToString(), w );
			w.Write( "</td>" );

			if( !Hranitel.Enabled )
			{
				w.Write( "<td nowrap>" );
				HttpUtility.HtmlEncode( row[ "Хранитель" ].ToString(), w );
				w.Write( "</td>" );
			}
			if( !Rasporyaditel.Enabled )
			{
				w.Write( "<td nowrap>" );
				HttpUtility.HtmlEncode( row[ "Распорядитель" ].ToString(), w );
				w.Write( "</td>" );
			}
		}

	    public DateTime? Date;

		protected override void RenderSqlSelectClause()
		{
			w.Write( "SELECT" );
			if( maxRecords > 0 ) w.Write( " TOP {0} ", startRecord + maxRecords );
			var sql=new StringBuilder();

            sql.Append(" * FROM (");

            if (SkladNP.Enabled)
            {
                sql.Append(@"
SELECT 0 [КодСклада], NULL [От], NULL [До], 'Оплата без создания расчетного счета' [Склад], ''[IBAN], 1 [КодТипаСклада], NULL [КодМестаХранения]
    ,183 [КодРесурса], NULL [КодХранителя], NULL [КодРаспорядителя], NULL [КодПодразделенияРаспорядителя]
    ,NULL [КодДоговора], '' [Филиал], ''[Примечание], 0 [Изменил], GETUTCDATE() [Изменено]
    ,'' Псевдоним, '' Ресурс, 'Оплата без создания расчетного счета' СкладFull, '' Sort
");
                if (!Hranitel.Enabled) sql.Append(", '' Хранитель");
                if (!Rasporyaditel.Enabled) sql.Append(", '' Распорядитель ");
                sql.Append(" UNION ");
            }

            sql.Append("SELECT [T10].[КодСклада], [T10].[От], [T10].[До], [T10].[Склад], [T10].[IBAN], [T10].[КодТипаСклада], [T10].[КодМестаХранения], [T10].[КодРесурса],  [T10].[КодХранителя],  [T10].[КодРаспорядителя],  [T10].[КодПодразделенияРаспорядителя], [T10].[КодДоговора], [T10].[Филиал], [T10].[Примечание], [T10].[Изменил], [T10].[Изменено], ТС.Псевдоним, Ресурсы.РесурсРус Ресурс, Склад + CASE WHEN Склад <> '' AND IBAN <> '' THEN '/' ELSE '' END + IBAN  СкладFull, Склад Sort");
			if (!Hranitel.Enabled) sql.Append(", Хранители.Кличка Хранитель");
			if (!Rasporyaditel.Enabled) sql.Append(", Распорядители.Кличка Распорядитель ");
            string dt = Date != null ? System.String.Format("JOIN [Справочники].[dbo].vwКарточкиЮрЛиц T2 on T2.[КодЛица]= T10.КодХранителя AND T2.От <= '{0}' AND T2.До > '{0}'", Date.Value.ToString("yyyyMMdd")) : "";
            sql.Append(@" FROM vwСклады T10 (nolock)
INNER JOIN ТипыСкладов ТС ON ТС.КодТипаСклада = T10.КодТипаСклада
INNER JOIN Ресурсы (nolock) ON Ресурсы.КодРесурса = T10.КодРесурса
" + dt);
            
            if (!Hranitel.Enabled) sql.Append(" LEFT JOIN vwЛица Хранители (nolock) ON Хранители.КодЛица = T10.КодХранителя");

            if (!Rasporyaditel.Enabled) sql.Append(" LEFT JOIN vwЛица Распорядители (nolock) ON Распорядители.КодЛица = T10.КодРаспорядителя");
            sql.Append(") T0 ");

			w.Write(sql.ToString());
		}


		protected override void RenderSqlOrderByClause()
		{
            w.WriteLine(" ORDER BY T0.Sort");
		}
	}
}