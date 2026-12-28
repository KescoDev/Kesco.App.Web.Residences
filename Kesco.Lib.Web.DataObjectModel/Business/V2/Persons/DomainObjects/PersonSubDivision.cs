using System;
using System.Collections.Specialized;
using System.Data;
using Kesco.Lib.Web.Entities;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2
{
	/// <summary>
	/// Подразделения лиц
	/// </summary>
	public class PersonSubDivision : TreeNodeEntity
	{
		private static StringDictionary defaultMapping;

		public static StringDictionary DefaultMapping
		{
			get { return defaultMapping; }
		}


		public string _PersonID		{get{return GetProp("pid");}	set{SetProp("pid",value);}}
		public string _Name			{get{return GetProp("name");}	set{SetProp("name",value);}}

		public string _Editor		{get{return GetProp("editor");} }
		public string _Edited		{get{return GetProp("edited");} }


		public override TreeNodeEntity TreeNodeParent
		{
			get { return Parent; }
		}

		public PersonSubDivision Parent
		{
			get { return _Parent.Length == 0 ? null : new PersonSubDivision( _Parent ); }
		}

		public override TreeNodeEntity[] TreeNodeChildren
		{
			get { return Children; }
		}

		public PersonSubDivision[] Children
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _Children );
				PersonSubDivision[] children = new PersonSubDivision[col.Count];
				for( int i = 0; i < children.Length; i++ ) children[ i ] = new PersonSubDivision( col[ i ] );
				return children;
			}
		}

		public Kesco.Lib.Web.Corporate.Employee Editor
		{
			get { return _Editor.Length == 0 ? null : new Kesco.Lib.Web.Corporate.Employee( _Editor ); }
		}

		public DateTime Edited
		{
			get { return Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime( _Edited, DateTime.Now.ToUniversalTime() ); }
		}


		public override void Load()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find( "SELECT * FROM vwПодразделенияЛиц WHERE КодПодразделенияЛица=" + _ID, dt );
			if( dt.Rows.Count == 1 ) Populate( dt.Rows[ 0 ], defaultMapping );
			else props[ "unavailable" ] = "1";
		}


		public override void LoadChildren()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find( "SELECT * FROM vwПодразделенияЛиц WHERE Parent=" + _ID, dt );

			PersonSubDivision child;
			string s = "";
			for( int i = 0; i < dt.Rows.Count; i++ )
			{
				s += " " + dt.Rows[ i ][ "КодПодразделенияЛица" ].ToString();
				child = new PersonSubDivision( dt.Rows[ i ][ "КодПодразделенияЛица" ].ToString() );
				child.Populate( dt.Rows[ i ], DefaultMapping );
			}

			props[ "children" ] = s;
		}


		public override void LoadParents()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find( "SELECT * FROM vwПодразделенияЛиц WHERE L<" + _L + " AND R>" + _R, dt );

			PersonSubDivision parent;
			string s = "";
			for( int i = 0; i < dt.Rows.Count; i++ )
			{
				s += " " + dt.Rows[ i ][ "КодПодразделенияЛица" ].ToString();
				parent = new PersonSubDivision( dt.Rows[ i ][ "КодПодразделенияЛица" ].ToString() );
				parent.Populate( dt.Rows[ i ], DefaultMapping );
			}

			props[ "parents" ] = s;
		}


		static PersonSubDivision()
		{
			defaultMapping = new StringDictionary();
			defaultMapping.Add( "КодПодразделенияЛица", "id" );
			defaultMapping.Add( "КодЛица", "pid" );
			defaultMapping.Add( "Подразделение", "name" );
			defaultMapping.Add( "Parent", "parent" );
			defaultMapping.Add( "L", "l" );
			defaultMapping.Add( "R", "r" );
			defaultMapping.Add( "Изменил", "editor" );
			defaultMapping.Add( "Изменено", "edited" );
		}


		public PersonSubDivision( string id ) : base( id, "PersonSubDivision", Kesco.Lib.Web.DataObjectModel.Env.Persons )
		{
			ContextLiver = true;
		}
	}
}