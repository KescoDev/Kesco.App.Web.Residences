using System;
using System.Collections;
namespace Kesco.Lib.Web.DataObjectModel.Business.Persons
{
	
	public class PersonCollection:CollectionBase
	{
		static Type t = typeof(Person);
		public Person this[ int index ]  
		{
			get  
			{
				return( (Person) List[index] );
			}
			set  
			{
				List[index] = value;
			}
		}

		public int Add(Person value)  
		{
			return( List.Add(value) );
		}

		public int IndexOf(Person value )  
		{
			return( List.IndexOf( value ) );
		}

		public void Insert(int index, Person value )  
		{
			List.Insert( index, value );
		}

		public void Remove(Person value )  
		{
			List.Remove( value );
		}

		public bool Contains(Person value )  
		{
			// If value is not of type Int16, this will return false.
			return( List.Contains( value ) );
		}

		
		
		protected override void OnInsert( int index, Object value )  
		{
			if ( value.GetType() != t)
				throw new ArgumentException( "value must inherit from type "+t.FullName, "value" );
		}

		protected override void OnRemove( int index, Object value )  
		{
			if ( value.GetType() != t)
				throw new ArgumentException( "value must inherit from type "+t.FullName, "value" );
		}

		protected override void OnSet( int index, Object oldValue, Object newValue )  
		{
			if ( newValue.GetType() != t)
				throw new ArgumentException("newValue must inherit from type "+t.FullName, "newValue");
		}

		protected override void OnValidate( Object value )  
		{
			if ( value.GetType() != t)
				throw new ArgumentException("value must inherit from type "+t.FullName);
		}

	}
}
