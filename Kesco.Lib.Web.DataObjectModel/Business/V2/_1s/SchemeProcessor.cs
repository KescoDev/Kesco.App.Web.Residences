using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections;
using System.Xml;
using System.Text.RegularExpressions;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2._1s
{
	public class SchemeProcessor
	{
		private DataSet ds = new DataSet();
		private Hashtable h = new Hashtable();

		private int expressionIndex = 0;
		private string[] expressions = new string[1000];


		public void Process( XmlElement el, string scheme, int buhID, string[] args )
		{
			scheme = Regex.Replace( scheme, "<%([^%]+)%>", new MatchEvaluator( ExpressionEvaluator0 ), RegexOptions.Singleline );
			XmlDocument schemeDoc = new XmlDocument();
			schemeDoc.LoadXml( scheme );
			h.Add( "buhID", buhID.ToString() );
			int i = 0;
			string k = "";
			foreach( string key in schemeDoc.DocumentElement.GetAttribute( "params" ).Split( ',' ) )
			{
				k = key.Trim();
				if( k.Length > 0 ) h.Add( k, args[ i++ ] );
			}
			ProcessElement( schemeDoc.DocumentElement, el );
		}


		private void ProcessElement( XmlElement src, XmlElement dst )
		{
			switch( src.Name )
			{
				case "ExportScheme":
					ProcessElements( src, dst );
					break;
				case "DataSource":
					ProcessDataSource( src, dst );
					break;
				default:
					XmlElement el = dst.OwnerDocument.CreateElement( src.Name );
					dst.AppendChild( el );
					ProcesssAttributes( src, el );
					ProcessElements( src, el );
					break;
			}
		}


		private void ProcessElements( XmlElement src, XmlElement dst )
		{
			foreach( XmlNode el in src.ChildNodes )
				if( el.NodeType == XmlNodeType.Element )
					ProcessElement( (XmlElement) el, dst );
		}


		private void ProcesssAttributes( XmlElement src, XmlElement dst )
		{
			string val;
			string par;

			foreach( XmlAttribute a in src.Attributes )
			{
				switch( a.Name )
				{
					case "uri":
						val = ProcessString( src.GetAttribute( "значение" ) );
						par = ProcessString( src.GetAttribute( "по¬ладельцу" ) );
						if( !val.Equals( "неопределено" ) )
							dst.SetAttribute( a.Name, new RSUri( int.Parse( (string) h[ "buhID" ] ), src.GetAttribute( "тип" ), src.GetAttribute( "вид" ), par, int.Parse( val ) ).Uri );
						break;

					case "base":
						val = ProcessString( src.GetAttribute( "значение" ) );
						par = ProcessString( src.GetAttribute( "по¬ладельцу" ) );
						if( !val.Equals( "неопределено" ) )
							dst.SetAttribute( a.Name, new RSUri( int.Parse( (string) h[ "buhID" ] ), src.Name, src.GetAttribute( "им€" ), par, int.Parse( val ) ).Uri );
						break;

					default:
						dst.SetAttribute( a.Name, ProcessString( a.Value ) ); //добавили атрибут 
						break;
				}
			}
		}


		private void ProcessDataSource( XmlElement src, XmlElement dst )
		{
			string query = ProcessString( src.GetAttribute( "query" ) );
			string cn = ProcessString( src.GetAttribute( "connectionString" ) );
			string name = ProcessString( src.GetAttribute( "name" ) );

			if( ds.Tables[ name ] == null ) ds.Tables.Add( name );
			else ds.Tables[ name ].Clear();

			SqlDataAdapter da = new SqlDataAdapter( query, cn );
			try
			{
				da.Fill( ds.Tables[ name ] );
			}
			catch( Exception ex )
			{
				throw new Kesco.Lib.Log.DetailedException( ex.Message, ex, da.SelectCommand );
			}

			foreach( DataRow row in ds.Tables[ name ].Rows )
			{
				if( h.ContainsKey( name ) ) h[ name ] = row;
				else h.Add( name, row );

				ProcessElements( src, dst );
			}
		}


		private string ProcessString( string source )
		{
			return Regex.Replace( source, "EXP:([0-9]{4,4})", new MatchEvaluator( ExpressionEvaluator ), RegexOptions.Singleline );
		}


		private string ExpressionEvaluator( Match m )
		{
			string[] expression = expressions[ int.Parse( m.Groups[ 1 ].Value ) ].Split( '.' );

			object obj = h[ expression[ 0 ] ];
			if( obj == null ) throw new Exception( expression[ 0 ] + " is undefined" );
			if( obj is DataRow ) obj = ( (DataRow) obj )[ expression[ 1 ] ];

			if( obj == DBNull.Value ) return "неопределено";
			if( obj is DateTime ) return ( (DateTime) obj ).ToString( "yyyyMMdd" );
			//return ((DataRow)obj)[expression[1]].ToString();
			return obj.ToString();
		}


		private string ExpressionEvaluator0( Match m )
		{
			expressions[ expressionIndex ] = m.Groups[ 1 ].Value;

			string key = "EXP:" + expressionIndex.ToString().PadLeft( 4, '0' );
			expressionIndex++;

			return key;
		}


		public SchemeProcessor()
		{
		}
	}
}