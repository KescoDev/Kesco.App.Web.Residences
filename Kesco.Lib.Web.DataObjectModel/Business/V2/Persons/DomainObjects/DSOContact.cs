using System;
using System.Data.SqlClient;
using Kesco.Lib.Web.DataObjectModel.Business.V2;
using System.Data;
using System.Text;
using Kesco.Lib.Web.DBManager;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Persons
{		
	public class DSOContact: Kesco.Lib.Web.DBManager.DSO 
	{
#region классы опций
		public class IDsOption:FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write("T0.КодКонтакта");
			}


			public IDsOption(Kesco.Lib.Web.DBManager.DSO  filter, string id):base(filter,id)
			{
				description="код контакта";

				flags=FOptFlags.MatchAnyItem;
				flagsMask=FOptFlags.Enabled|FOptFlags.Fixed|FOptFlags.Inverse;
				itemFlagsDefault=FOptItemFlags.Equals;
				itemFlagsMask=FOptItemFlags.Equals|FOptItemFlags.Less|FOptItemFlags.More;
			}
		}
		
		public class SearchTextOption:FOptText
		{
				

			protected override void RenderSqlLValue()
			{
				ds.w.Write(" T0.КонтактRL ");
			}

			
			public SearchTextOption(Kesco.Lib.Web.DBManager.DSO  ds,string id):base(ds,id)
			{
				rl=true;
				description="Контакт";				
				flagsMask = FOptFlags.Enabled|FOptFlags.Fixed|FOptFlags.WordsBeginWith|FOptFlags.WordsContain;
			}
		}
		public class TypeOption:FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write("T0.КодТипаКонтакта");
			}
		
			string id2 = "personContactType";
			public override void GetIDs(string[] ids, ref int i)
			{
				base.GetIDs (ids, ref i);
				ids[i++]=id2;
			}
			public override void SaveToUrl(ref string url)
			{
				base.SaveToUrl (ref url);
				SaveToUrl2(ref url, id2);
			}
			public override void LoadFromUrl(string url)
			{
				base.LoadFromUrl (url);
				if(!Enabled) LoadFromUrl2(url,id2);
			}


			
			
			public TypeOption(Kesco.Lib.Web.DBManager.DSO  ds,string id):base(ds,id)
			{
				description="Тип контакта";

				flags=FOptFlags.MatchAnyItem;
				flagsMask=FOptFlags.Enabled|FOptFlags.Fixed;
				itemFlagsDefault=FOptItemFlags.Equals;
				itemFlagsMask=FOptItemFlags.None;
			}
		}	

		public class PersonOption:FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write("T0.КодЛица");
			}
		
			string id2 = "contactPerson";
			public override void GetIDs(string[] ids, ref int i)
			{
				base.GetIDs (ids, ref i);
				ids[i++]=id2;
			}
			public override void SaveToUrl(ref string url)
			{
				base.SaveToUrl (ref url);
				SaveToUrl2(ref url, id2);
			}
			public override void LoadFromUrl(string url)
			{
				base.LoadFromUrl (url);
				if(!Enabled) LoadFromUrl2(url,id2);
			}


			
			
			public PersonOption(Kesco.Lib.Web.DBManager.DSO  ds,string id):base(ds,id)
			{
				description="лицо";

				flags=FOptFlags.MatchAnyItem;
				flagsMask=FOptFlags.Enabled|FOptFlags.Fixed;
				itemFlagsDefault=FOptItemFlags.Equals;
				itemFlagsMask=FOptItemFlags.None;
			}
		}	

#endregion
		IDsOption ids;
		SearchTextOption searchText;
		TypeOption type;
		PersonOption person;
	
		public IDsOption IDs
		{
			get{return ids;}
		}
		public SearchTextOption SearchText
		{
			get{return searchText;}
		}
	
		public TypeOption Type
		{
			get{return type;}
		}

		public PersonOption Person
		{
			get{return person;}
		}
	
	
		protected override void RenderSqlSelectClause()
		{
			w.Write("SELECT");
			if(maxRecords>0) w.Write(" TOP {0}",startRecord+maxRecords);
			w.WriteLine(" * FROM vwКонтакты T0");
		}
		public override string GetID(System.Data.DataRow row)
		{
			return row["КодКонтакта"].ToString();
		}

		public override string GetName(System.Data.DataRow row)
		{			
			StringBuilder b = new StringBuilder();
			b.Append((string)row["Контакт"]);
			
			return b.ToString();
		}

		public string GetType(DataRow row)
		{
			return row.IsNull("КодТипаКонтакта")?"":row["КодТипаКонтакта"].ToString();
		}

		public string GetPerson(DataRow row)
		{
			return row.IsNull("КодЛица")?"":row["КодЛица"].ToString();
		}

		public DataTable GetData()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find(GetSqlCommand().CommandText,dt);
			return dt;
		}


		public DSOContact():base(Kesco.Lib.Web.DataObjectModel.Env.Persons)
		{
			ids=new IDsOption(this,"id");
			searchText = new SearchTextOption(this,"Search");
			type = new TypeOption(this,"Type");
			person = new PersonOption(this,"Person");
		}
	}
}
