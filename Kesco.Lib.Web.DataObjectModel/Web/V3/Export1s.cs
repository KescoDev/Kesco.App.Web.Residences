using System.Collections;
using System.Data;
using System.IO;
using System.Text.RegularExpressions;
using System.Xml;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	public class Export1s : KescoControl
	{
		public int[] BuhsToSync
		{
			get { return (int[]) arr.ToArray( typeof( int ) ); }
		}

		private ArrayList arr = new ArrayList();
		private DataTable dataSource = new DataTable();

		public DataTable DataSource
		{
			get { return dataSource; }
		}


		public override void V3_LoadState()
		{
			Match m;
			arr.Clear();
			foreach( XmlAttribute atr in	El.Attributes )
			{
				m = Regex.Match( atr.Name, "^buh(\\d+)$" );
				if( m.Success )
					if( atr.Value.Equals( "true" ) )
						arr.Add( int.Parse( m.Groups[ 1 ].Value ) );
			}

			base.V3_LoadState();
		}


		public override void RenderClientCodeShared( TextWriter writer, ArrayList keys )
		{
			if( keys.Contains( "Export1s" ) ) return;
			keys.Add( "Export1s" );

			writer.WriteLine( @"
function export1s_set(nm,buh,v)
{
	var el = frmXml.selectSingleNode('Form/Ctrl[@id=""'+nm+'""]');
	el.setAttribute('buh'+buh,v?'true':'false');
}
" );
		}


		public override void RenderContent( TextWriter w )
		{
			w.WriteLine( @"
<table cellspacing=""0"" rules=""all"" kescoType=""grid"" border=""1"" id=""dg"" style=""border-collapse:collapse;"">
<tr class=""header"">
	<td>Бухгалтерии</td><td>Добавить</td><td>Обновить</td>
	</tr><tr>" );

			foreach( DataRow row in dataSource.Rows )
			{
				El.SetAttribute( "buh" + row["КодБухгалтерии"], arr.Contains( row["КодБухгалтерии"] ) ? "true" : "false" );

				w.Write( "<tr>" );
				w.Write( "<td>{0}</td>", row["Бухгалтерия"] );

				if( !row.IsNull("Количество") && int.Parse( row["Количество"].ToString() ) > 0 ) w.Write( "<td align=\"Center\"><INPUT type=\"checkbox\" checked disabled>" );

				w.Write( "<td align=\"Center\"><INPUT type=\"checkbox\" onclick=\"export1s_set('{0}','{1}',this.checked)\">", ID, row["КодБухгалтерии"] );

				if( !row.IsNull("Количество") && int.Parse( row["Количество"].ToString() ) == 0 ) w.Write( "<td align=\"Center\"><INPUT type=\"checkbox\" disabled>" );
			}
			w.WriteLine( "</table>" );
		}
	}
}