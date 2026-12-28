using System;
using System.Collections;
namespace Kesco.Lib.Web.DataObjectModel.Business
{
	/// <summary>
	/// Summary description for FieldNotifications.
	/// </summary>
	public class FieldNotifications: CollectionBase
	{
		#region Collection
		static Type t = typeof(string);
		public string this[ int index ]  
		{
			get  
			{
				return( (string) List[index] );
			}
			set  
			{
				List[index] = value;
			}
		}

		public int Add(string value)  
		{
			if (List.Contains(value)) return List.IndexOf(value);
			return( List.Add(value) );
		}

		public int IndexOf(string value)  
		{
			return( List.IndexOf( value ) );
		}

		public void Insert( int index, string value )  
		{
			List.Insert( index, value );
		}

		public void Remove( string value )  
		{
			List.Remove( value );
		}

		public bool Contains( string value )  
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
		#endregion

		public string HTML
		{
			get
			{
				string s="";
				for(int i=0;i<Count;i++) s+="- "+this[i]+"<br>";
				return s;
			}
		}
		public string HTMLDiv
		{
			get
			{
				string s=HTML;
				return s.Length>0?"<div style='FONT-SIZE: 7pt;FONT-WEIGHT: normal;COLOR: red; FONT-STYLE: normal'>"+s+"</div>":"";
			}
		}

		public FieldNotifications()
		{
			//
			// TODO: Add constructor logic here
			//
		}
	}
}
