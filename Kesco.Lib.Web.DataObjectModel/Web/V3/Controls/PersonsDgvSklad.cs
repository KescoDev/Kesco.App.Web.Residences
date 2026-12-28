using System;
using System.Collections.Specialized;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;
using V3 = Kesco.Lib.Web.DataObjectModel.Web.V3;

namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	/// <summary>
	/// Summary description for PersonsDgvSklad.
	/// </summary>
	public class PersonsDgvSklad
	{
		protected List Currency=null;
		protected Doc Dogovor;
		protected Doc Prilozhenie=null;
		protected Person Person1;
		protected Person Person2;
		protected Sklad Sklad1=null;
		protected Sklad Sklad2=null;

		private EventHandler swap;
		public event EventHandler Swap
		{
			add
			{
				swap+=value;
			}
			remove
			{
				swap-=value;
			}
		}

		protected virtual void OnSwap(KescoControl sender,EventArgs e) 
		{
			if (swap != null)
				swap(sender, e);
		}

		
		
		private ChangedEventHandler person1_Changed;
		private ChangedEventHandler person2_Changed;

		public event ChangedEventHandler Person1_Changed
		{
			add
			{
				person1_Changed+=value;
			}
			remove
			{
				person1_Changed-=value;
			}
		
		}
		public event ChangedEventHandler Person2_Changed
		{
			add
			{
				person2_Changed+=value;
			}
			remove
			{
				person2_Changed-=value;
			}
		
		}


		

		protected virtual void OnPerson1_Changed(KescoControl sender,ChangedEventArgs e) 
		{
			if (person1_Changed != null)
				person1_Changed(sender, e);
		}

		protected virtual void OnPerson2_Changed(KescoControl sender,ChangedEventArgs e) 
		{
			if (person2_Changed != null)
				person2_Changed(sender, e);
		}

		public PersonsDgvSklad(V3.Doc dgv,V3.Doc pril,V3.List currency, V3.Person person1,V3.Person person2,V3.Sklad sklad1,V3.Sklad sklad2)
		{
			Dogovor=dgv;
			Prilozhenie=pril;
			Person1=person1;
			Person2=person2;
			Sklad1=sklad1;
			Sklad2=sklad2;
			Currency=currency;

			//Лицо 1
			Person1.PreRender+=new EventHandler(Person1_PreRender);
			Person1.V3EV_Changed+=new ChangedEventHandler(Person_V3EV_Changed);

			//Лицо 2
			Person2.PreRender+=new EventHandler(Person2_PreRender);
			Person2.V3EV_Changed+=new ChangedEventHandler(Person_V3EV_Changed);
			//Договор
			Dogovor.V3EV_BeforeSearch+=new EventHandler(Dogovor_V3EV_BeforeSearch);
			Dogovor.V3EV_Changed+=new ChangedEventHandler(Dogovor_V3EV_Changed);
			
			
			//Приоложение
			if(Prilozhenie!=null)
			{
				Prilozhenie.V3EV_Changed+=new ChangedEventHandler(Prilozhenie_V3EV_Changed);
				Prilozhenie.V3EV_BeforeSearch+=new EventHandler(Prilozhenie_V3EV_BeforeSearch);
			}

			//Валюта
			if(Currency!=null)
			{
				Currency.PreRender+=new EventHandler(Currency_PreRender);
				Currency.V3EV_Changed+=new ChangedEventHandler(Currency_V3EV_Changed);

			}
	
			//Склад1
			if(Sklad1!=null)
			{
				Sklad1.V3EV_Changed+=new ChangedEventHandler(Sklad1_V3EV_Changed);
				Sklad1.V3EV_BeforeSearch+=new EventHandler(Sklad1_V3EV_BeforeSearch);
			}

			//Склад2
			if(Sklad2!=null)
			{
				Sklad2.V3EV_Changed+=new ChangedEventHandler(Sklad2_V3EV_Changed);
				Sklad2.V3EV_BeforeSearch+=new EventHandler(Sklad2_V3EV_BeforeSearch);
			}
			

		}

		private void Dogovor_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			Dogovor.DataSource.Person.Clear();
			if(Person1.Value.Length>0) Dogovor.DataSource.Person.Add(int.Parse(Person1.Value));
			if(Person2.Value.Length>0) Dogovor.DataSource.Person.Add(int.Parse(Person2.Value));
			Dogovor.DataSource.Person.Fixed=Dogovor.DataSource.Person.Enabled=(Dogovor.DataSource.Person.Count>0);
		}
		private void Dogovor_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			Person1.WeakList="";
			Person2.WeakList="";
			Person1.RefreshRequired=true;
			Person2.RefreshRequired=true;
			Currency.RefreshRequired=true;

			if(Sklad1!=null)
				Sklad1.RefreshRequired=true;
			if(Sklad2!=null)
				Sklad2.RefreshRequired=true;

			if(Dogovor.Value.Length==0 && Prilozhenie!=null)
			{
				Prilozhenie.Value="";
				Prilozhenie.RefreshRequired=true;
			}


			if(Dogovor.Value.Length==0)
				return;


			V2.Docs.Dogovora.Dogovor dgv=new V2.Docs.Dogovora.Dogovor(Dogovor.Value);
			if(dgv.Unavailable || dgv.DataUnavailable)
				return;

			Person1.WeakList=dgv._Persons;
			Person2.WeakList=dgv._Persons;

			if(Person1.Value.Length==0)
			{
				if(Person2.Value.Length==0)
					Person1.Value=dgv._Person1;
				else
					Person1.Value=dgv._Person2.Equals(Person2.Value)?dgv._Person1:dgv._Person2;

				OnPerson1_Changed(Person1,new ChangedEventArgs("",Person1.Value));
			}

			if(Person2.Value.Length==0)
			{
				Person2.Value=Person1.Value.Equals(dgv._Person2)?dgv._Person1:dgv._Person2;
				OnPerson2_Changed(Person1,new ChangedEventArgs("",Person2.Value));
			}


			if(Currency!=null)
				Currency.Value = dgv._Valyuta;

			if(Sklad1!=null && Sklad1.Value.Length==0)
				Sklad1.TryFindSingleValue();

			if(Sklad2!=null && Sklad2.Value.Length==0)
				Sklad2.TryFindSingleValue();
			
		}

	
		private void Prilozhenie_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			Prilozhenie.DataSource.Person.Clear();
			if(Person1.Value.Length>0) Prilozhenie.DataSource.Person.Add(int.Parse(Person1.Value));
			if(Person2.Value.Length>0) Prilozhenie.DataSource.Person.Add(int.Parse(Person2.Value));
			Prilozhenie.DataSource.Person.Fixed=Prilozhenie.DataSource.Person.Enabled=(Prilozhenie.DataSource.Person.Count>0);

			Prilozhenie.DataSource.LinkedDoc.Clear();
			if (Dogovor.Value.Length>0)Prilozhenie.DataSource.LinkedDoc.Add(Dogovor.ValueInt);  
			Prilozhenie.DataSource.LinkedDoc.Fixed=Prilozhenie.DataSource.LinkedDoc.Enabled=(Prilozhenie.DataSource.LinkedDoc.Count>0);
	
		}
		private void Prilozhenie_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{

			if(Prilozhenie.Value.Length==0)
				return;

			V2.Docs.Dogovora.Prilozhenie d=new V2.Docs.Dogovora.Prilozhenie(Prilozhenie.Value);
			if(d.Unavailable==true)
				return;

			Dogovor.Value=d._Dogovor;
			Dogovor.RefreshRequired=true;

			if(d.DataUnavailable)
			{
				Dogovor_V3EV_Changed(Dogovor,null);
				return;
			}



			if(Person1.Value.Length==0)
			{
				Person1.Value=d._Person1;
				Person1.RefreshRequired=true;
				OnPerson1_Changed(Person1,new ChangedEventArgs("",Person1.Value));
			}

			if(Person2.Value.Length==0)
			{
				Person2.Value=d._Person2;
				Person2.RefreshRequired=true;
				OnPerson2_Changed(Person2,new ChangedEventArgs("",Person2.Value));
			}
			if(Sklad1!=null)
			{
				Sklad1.Value=d._Sklad1;
				Sklad1.RefreshRequired=true;
			}
			
			if(Currency!=null)
			{
				Currency.Value = d._Valyuta;
				Currency.RefreshRequired=true;
			}

			if(Sklad1!=null && Sklad1.Value.Length==0)
				Sklad1.TryFindSingleValue();

			if(Sklad2!=null && Sklad2.Value.Length==0)
				Sklad2.TryFindSingleValue();

		}

	
		#region PersonPreRender
		void PersonPreRender(V3.Person Person)
		{
			if(Dogovor.Value.Length>0 && Person.Value.Length>0)
			{
				V2.Docs.Dogovora.Dogovor dgv=new V2.Docs.Dogovora.Dogovor(Dogovor.Value);
				if(dgv.Unavailable || dgv.DataUnavailable)
					return;

				StringCollection col =  Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(dgv._Persons);
				if(!col.Contains(Person.Value)) 
					Person.Ntf.Add("не соответствует договору");
			}
		}
		private void Person1_PreRender(object sender, EventArgs e)
		{
			PersonPreRender(Person1);
		}
		private void Person2_PreRender(object sender, EventArgs e)
		{
			PersonPreRender(Person2);
		}
		#endregion



		private void Person_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			if(e.OldValue.Equals(e.NewValue))
				return;

			if(Person1.Value.Equals(Person2.Value) && e.NewValue.Length>0)
			{
				string _s="";

				if(Person1.ID.Equals(sender.ID))
					Person2.Value=e.OldValue;
				else
					Person1.Value=e.OldValue;

				Person1.RefreshRequired=true;
				Person2.RefreshRequired=true;

				if(Sklad1!=null && Sklad2!=null)
				{
					_s=Sklad1.Value;
					Sklad1.Value=Sklad2.Value;
					Sklad2.Value=_s;
					Sklad1.RefreshRequired=true;
					Sklad2.RefreshRequired=true;
				}
				else
				{
					if(Sklad1!=null)
					{
						Sklad1.Value="";
						Sklad1.TryFindSingleValue();
						Sklad1.RefreshRequired=true;
					}

					if(Sklad2!=null)
					{
						Sklad2.Value="";
						Sklad2.TryFindSingleValue();
						Sklad2.RefreshRequired=true;
					}
				}
				
				OnSwap(sender,e);
			}
			else
			{

				V3.Sklad sklad = sender.ID.Equals(Person1.ID)?Sklad1:Sklad2;
				if(sklad!=null)
				{
					sklad.Value="";
					sklad.RefreshRequired=true;
					if(sender.Value.Length>0)
						sklad.TryFindSingleValue();
				}

				//------------------------------------------------------
				if(Person1.ID.Equals(sender.ID))
					OnPerson1_Changed(sender,e);
				else
					OnPerson2_Changed(sender,e);

			}
		}

		private void Currency_PreRender(object sender, EventArgs e)
		{
			if(Dogovor.Value.Length>0 && Currency.Value.Length>0)
			{
				V2.Docs.Dogovora.Dogovor dgv=new V2.Docs.Dogovora.Dogovor(Dogovor.Value);
				if(dgv.Unavailable || dgv.DataUnavailable)
					return;

				if(!Currency.Value.Equals(dgv._Valyuta))
					Currency.Ntf.Add("не соответствует договору");
		
			}

		}

		private void Currency_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{

		}


		#region SkladChanged
		void SkladChanged(V3.Sklad Sklad,V3.Person Person)
		{
			if(Person.Value.Length==0 && Sklad.Value.Length>0)
			{
				V2.Persons.Sklad2 sklad=new V2.Persons.Sklad2(Sklad.Value);
				if(sklad.Unavailable)
					return;
				Person.Value=sklad._Rasporyaditel;
			}
		}
		private void Sklad1_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			SkladChanged(Sklad1,Person1);
		}

		private void Sklad2_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			SkladChanged(Sklad2,Person2);
		}
		#endregion
	
		private void Sklad1_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			if(Sklad1.DataSource.Rasporyaditel.Enabled=Person1.Value.Length>0)
				Sklad1.DataSource.Rasporyaditel.Add(int.Parse(Person1.Value));
		}

		private void Sklad2_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			if(Sklad2.DataSource.Rasporyaditel.Enabled=Person2.Value.Length>0)
				Sklad2.DataSource.Rasporyaditel.Add(int.Parse(Person2.Value));
		}


	}
}
