using System;
using System.Collections;
using System.Collections.Specialized;
using System.IO;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	public class StyleBuilder
	{
		private ArrayList classes = new ArrayList();
		private ArrayList classesIndex = new ArrayList();
		private StringDictionary props = null;


		public void SetClass( string className )
		{
			className = Regex.Replace( className.ToLower(), "\\s+", " " ).Trim();
			if( !classesIndex.Contains( className ) )
			{
				props = new StringDictionary();
				classes.Add( props );
				classesIndex.Add( className );
			}
			else props = (StringDictionary) classes[ classesIndex.IndexOf( className ) ];
		}


		public void SetProperty( string propertyName, string propertyValue )
		{
			if( props == null ) throw new Exception( "class must be set first" );
			propertyName = Regex.Replace( propertyName.ToLower(), "\\s+", " " ).Trim();
			props[ propertyName ] = propertyValue;
		}


		public void Parse( string css )
		{
			foreach( Match mClass in Regex.Matches( css, "([^{]+)[{]([^}]+)[}]" ) )
			{
				SetClass( mClass.Groups[ 1 ].Value );
				foreach( Match mProp in Regex.Matches( mClass.Groups[ 2 ].Value, "([^:]+):([^;]+)(;|$)" ) )
				{
					SetProperty( mProp.Groups[ 1 ].Value, mProp.Groups[ 2 ].Value );
				}
			}
		}


		public static StyleBuilder LoadFromResource( string resourceName, Type type )
		{
			StreamReader reader = new StreamReader( type.Assembly.GetManifestResourceStream( resourceName ), Encoding.GetEncoding( "windows-1251" ) );
			StyleBuilder b = new StyleBuilder();
			b.Parse( reader.ReadToEnd() );
			return b;
		}


		public static StyleBuilder LoadFromFile( string fileName )
		{
			StyleBuilder b = null;
			WebClient web = new WebClient();
			web.Credentials = CredentialCache.DefaultCredentials;

			try
			{
				Stream source = web.OpenRead( fileName );
				b = new StyleBuilder();
				StreamReader reader = new StreamReader( source );
				b.Parse( reader.ReadToEnd() );
			}
			catch( WebException ex )
			{
				Kesco.Lib.Log.Logger.WriteEx( new Kesco.Lib.Log.DetailedException( ex.Message, ex, string.Format("Ќе удалось загрузить таблицу стилей \"{0}\" ({1})", fileName, ex.Message) ) );
			}

			return b;
		}


		public StyleBuilder Clone()
		{
			StyleBuilder clone = new StyleBuilder();
			for( int i = 0; i < classesIndex.Count; i++ )
			{
				clone.classesIndex.Add( classesIndex[ i ] );
				clone.classes.Add( clone.props = new StringDictionary() );
				foreach( DictionaryEntry de in (StringDictionary) classes[ i ] ) clone.props.Add( (string) de.Key, (string) de.Value );
			}
			return clone;
		}


		public override string ToString()
		{
			StringBuilder b = new StringBuilder();
			for( int i = 0; i < classes.Count; i++ )
			{
				props = (StringDictionary) classes[ i ];
				if( props.Count == 0 ) continue;
				b.Append( classesIndex[ i ] );
				b.Append( "{" );
				foreach( DictionaryEntry de in props )
					b.AppendFormat( "{0}:{1};", de.Key, de.Value );
				b.Append( "}" );
			}

			return b.ToString();
		}
	}
}