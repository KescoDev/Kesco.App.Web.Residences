using System.Data;
using System.Collections.Specialized;
using Kesco.Lib.Web.Entities;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Persons
{
	/// <summary>
	/// Темы лиц
	/// </summary>
	public class Theme : TreeNodeEntity
	{
		public const string _ProizvoditeliNefteproduktov = "112";
		public const string _ProizvoditeliAkrilatovtov = "310";

		private static StringDictionary defaultMapping;

		public static StringDictionary DefaultMapping
		{
			get { return defaultMapping; }
		}

		public Theme Parent
		{
			get { return _Parent.Length > 0 ? new Theme( _Parent ) : null; }
		}

		public string _Name
		{
			get { return GetProp( "name" ); }
		}

		public override TreeNodeEntity TreeNodeParent
		{
			get { return Parent; }
		}

		public override TreeNodeEntity[] TreeNodeChildren
		{
			get { return Children; }
		}

		public Theme[] Children
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _Children );
				Theme[] children = new Theme[col.Count];
				for( int i = 0; i < children.Length; i++ ) children[ i ] = new Theme( col[ i ] );
				return children;
			}
		}


		public override void Load()
		{
			DataTable dt = new DataTable();
			module.Find( "SELECT * FROM vwТемыЛиц WHERE КодТемыЛица=" + _ID, dt );
			if( dt.Rows.Count == 1 ) Populate( dt.Rows[ 0 ], DefaultMapping );
			else props[ "unavailable" ] = "1";
		}


		public override void LoadChildren()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Docs.Find( "SELECT * FROM vwТемыЛиц WHERE Parent=" + _ID, dt );

			Theme th;
			StringCollection col = new StringCollection();
			foreach( DataRow row in dt.Rows )
			{
				th = new Theme( row[ "КодТемыЛица" ].ToString() );
				th.Populate( row, DefaultMapping );
				col.Add( th._ID );
			}
			props[ "children" ] = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str( col );
		}


		public override void LoadParents()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find( "SELECT * FROM vwТемыЛиц WHERE L<" + _L + " AND R>" + _R, dt );

			Theme parent;
			string s = "";
			for( int i = 0; i < dt.Rows.Count; i++ )
			{
				s += " " + dt.Rows[ i ][ "КодТемыЛица" ].ToString();
				parent = new Theme( dt.Rows[ i ][ "КодТемыЛица" ].ToString() );
				parent.Populate( dt.Rows[ i ], DefaultMapping );
			}

			props[ "parents" ] = s;
		}


		static Theme()
		{
			defaultMapping = new StringDictionary();
			defaultMapping.Add( "КодТемыЛица", "id" );
			defaultMapping.Add( "ТемаЛица", "name" );
			defaultMapping.Add( "Группа", "g" );

			defaultMapping.Add( "Parent", "parent" );
			defaultMapping.Add( "L", "l" );
			defaultMapping.Add( "R", "r" );

			defaultMapping.Add( "Изменил", "editor" );
			defaultMapping.Add( "Изменено", "edited" );
		}


		public Theme( string id ) : base( id, "PTh", Kesco.Lib.Web.DataObjectModel.Env.Persons )
		{
			ContextLiver = true;
		}
	}
}