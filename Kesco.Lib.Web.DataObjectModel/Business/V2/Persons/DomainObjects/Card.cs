using System;

#if !CLEAR
namespace Kesco.Business.V2.Persons
{
	/// <summary>
	/// Summary description for Card.
	/// </summary>
	public abstract class Card:V2.BaseEE
	{

		
		
		

		public abstract string ShortNameRus
		{
			get;
		}
		public abstract string ShortNameLat
		{
			get;
		}
		
		public string AddressRus
		{
			get{return Row["АдресЮридический"].ToString();}
		}
		public string AddressLat
		{
			get{return Row["АдресЮридическийЛат"].ToString();}
		}
		public string KPP
		{
			get{return Row["КПП"].ToString();}
		}
		public string OKONH
		{
			get{return Row["ОКОНХ"].ToString();}
		}
		public string OKVED
		{
			get{return Row["ОКВЭД"].ToString();}
		}
			
		public DateTime DateFrom
		{
			get{return (DateTime)Row["От"];}
		}



		public Card(V2.Context context, int id):base(context,id)
		{
		}
	}
}

#endif