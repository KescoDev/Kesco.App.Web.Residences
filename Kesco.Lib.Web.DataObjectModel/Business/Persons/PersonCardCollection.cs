using System;
using System.Collections;
namespace Kesco.Lib.Web.DataObjectModel.Business.Persons
{
	/// <summary>
	/// Summary description for PersonCardCollection.
	/// </summary>
	public class PersonCardCollection:CollectionBase
	{
		Person person;
		public PersonCard this[ int index ]  
		{
			get  
			{
				return( (PersonCard) List[index] );
			}
			set  
			{
				List[index] = value;
			}
		}
		public PersonCard this[DateTime date]
		{
			get  
			{
				for(int i=0;i<Count;i++)
					if (this[i].IsValid(date)) return this[i];
				return null;
			}
		}

		
		public int Add(PersonCard value)  
		{
			return( List.Add(value) );
		}

		public int IndexOf( PersonCard value )  
		{
			return( List.IndexOf( value ) );
		}

		public void Insert( int index, PersonCard value )  
		{
			List.Insert( index, value );
		}

		public void Remove( PersonCard value )  
		{
			List.Remove( value );
		}

		public bool Contains(PersonCard value )  
		{
			// If value is not of type Int16, this will return false.
			return( List.Contains( value ) );
		}

		

		

		

		
		public PersonCardCollection(Person person)
		{
			this.person=person;
			PersonCard card;

			switch(person.Type)
			{
				case PersonTypes.Natural:	card=new PersonCardNatural(person);	break;
				case PersonTypes.Juridical:
				default:					card=new PersonCardJuridical(person);	break;
			}
			card.FillCollection(this);
		}
	}
}
