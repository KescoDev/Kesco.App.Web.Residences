using System;
using System.Collections;


namespace Kesco.Lib.Web.DataObjectModel.Business.Corporate
{
	public class EmployeeCollection : CollectionBase
	{
		private bool ignoreDuplicates = false;
		private bool ignoreNulls = true;
		private int maxCount = -1;

		public bool IgnoreDuplicates
		{
			get { return ignoreDuplicates; }
			set { ignoreDuplicates = value; }
		}

		public bool IgnoreNulls
		{
			get { return ignoreNulls; }
			set { ignoreNulls = value; }
		}

		private static Type t = typeof( Employee );


		public Employee this[ int index ]
		{
			get { return ( (Employee) List[ index ] ); }
			set { List[ index ] = value; }
		}


		public int Add( Employee value )
		{
			if( ignoreNulls && value == null ) return Count;
			if( ignoreDuplicates && Contains( value ) ) return Count;
			if( maxCount != -1 ) if( Count == maxCount ) List.RemoveAt( 0 );

			return ( List.Add( value ) );
		}


		public int IndexOf( Employee value )
		{
			return ( List.IndexOf( value ) );
		}


		public void Insert( int index, Employee value )
		{
			List.Insert( index, value );
		}


		public void Remove( Employee value )
		{
			List.Remove( value );
		}


		public bool Contains( Employee value )
		{
			for( int i = 0; i < Count; i++ )

				if( value != null && this[ i ] != null && value.ID == this[ i ].ID ) return true;

			return false;
		}


		protected override void OnInsert( int index, Object value )
		{
			if( !( value.GetType() == t || value.GetType().IsSubclassOf( t ) ) )
				throw new ArgumentException( "value must inherit from type " + t.FullName, "value" );
		}


		protected override void OnRemove( int index, Object value )
		{
			if( !( value.GetType() == t || value.GetType().IsSubclassOf( t ) ) )
				throw new ArgumentException( "value must inherit from type " + t.FullName, "value" );
		}


		protected override void OnSet( int index, Object oldValue, Object newValue )
		{
			if( !( newValue.GetType() == t || newValue.GetType().IsSubclassOf( t ) ) )
				throw new ArgumentException( "newValue must inherit from type " + t.FullName, "newValue" );
		}


		protected override void OnValidate( Object value )
		{
			if( !( value.GetType() == t || value.GetType().IsSubclassOf( t ) ) )
				throw new ArgumentException( "value must inherit from type " + t.FullName );
		}


		public EmployeeCollection( bool ignoreDuplicates, int maxCount ) : this()
		{
			this.ignoreDuplicates = ignoreDuplicates;
			this.maxCount = maxCount;

		}


		public EmployeeCollection() : base()
		{
		}

	}
}