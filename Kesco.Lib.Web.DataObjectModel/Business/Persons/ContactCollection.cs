using System;
using System.Collections;
namespace Kesco.Lib.Web.DataObjectModel.Business.Persons
{
	/// <summary>
	/// Summary description for ContactCollection.
	/// </summary>
	public class ContactCollection:CollectionBase
	{
		static Type t = typeof(Contact);
		public Contact this[ int index ]  
		{
			get  
			{
				return( (Contact) List[index] );
			}
			set  
			{
				List[index] = value;
			}
		}

		public int Add(Contact value)  
		{
			return( List.Add(value) );
		}

		public int IndexOf(Contact value )  
		{
			return( List.IndexOf( value ) );
		}

		public void Insert(int index, Contact value )  
		{
			List.Insert( index, value );
		}

		public void Remove(Contact value )  
		{
			List.Remove( value );
		}

		public bool Contains(Contact value )  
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
