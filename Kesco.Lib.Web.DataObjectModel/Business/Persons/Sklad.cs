#if !CLEAR
using System;
using System.Data;
using System.Data.SqlClient;
using Kesco.Business.V2.Resources;

namespace Kesco.Business.Persons
{
	/// <summary>
	/// Summary description for Sklad.
	/// </summary>
	
	
	public class Sklad:Base
	{
		
		
		string name;
		Person hranitel;
		Person rasporyaditel;
		Resource resurs;
		Documents.Document doc;
		int _type;
		
	

	

		
		
		/// <summary>
		/// Хранитель склада (банк)
		/// </summary>
		public Person Hranitel
		{
			get
			{
				LoadIfDelayed();
				return hranitel;
			}
		}
				
		/// <summary>
		/// Распорядитель склада (организация)
		/// </summary>
		public Person Rasporyaditel
		{
			get
			{
				LoadIfDelayed();
				return rasporyaditel;
			}
		}
		
		/// <summary>
		/// имя склада (номер счета)
		/// </summary>
		public string Name
		{
			get
			{
				LoadIfDelayed();
				return name;
			}
		}
		
		public Resource Resurs
		{
			get
			{
				LoadIfDelayed();
				return resurs;
			}
		
		}

		public Documents.Document Doc
		{
			get
			{
				LoadIfDelayed();
				return doc;
			}
		
		}


		public int _Type
			  {
				  get
				  {
					  LoadIfDelayed();
					  return _type;
				  }
			  }
		

		public Sklad(int id):base(id)
		{
			connectionString=Settings.DS_person;
		}

		public Sklad(string number)
		{
			string query = "Склад = '"+number+"'";
			
			query="SELECT * FROM Справочники.dbo.vwСклады"+
				(query.Length>0?" WHERE ":"")+query;
			
			DataTable dt = new DataTable();
			SqlDataAdapter da = new SqlDataAdapter(query,Settings.DS_person);
			da.Fill(dt);
			
			if (dt.Rows.Count == 1) 
				this.Fill(dt.Rows[0]);

		}

		public string GetLink(string text)
		{
			if (ID==0) return text;
			return "<A href=\""+Settings.store_form+"?id="+ID+"\" target=_blank>"+text+"</A>";
		}
		
		/// <summary>
		/// 
		/// </summary>
		/// <param name="hranitel">лицо, например, банк</param>
		/// <param name="rasporyaditel">лицо, например, клиент</param>
		/// <param name="resource">ресурс, например валюта</param>
		///  <param name="dogovor">договор</param>
		/// <returns></returns>
		/// 

		public static Sklad[] Find(Person hranitel, Person rasporyaditel, Resource resource)
		{
			return Find(hranitel,rasporyaditel,resource,null);
		}
		

		public static Sklad[] Find(Person hranitel, Person rasporyaditel, Resource resource,Documents.Dogovora.Dogovor dogovor)
		{
			string query = "";
			
			query+=hranitel!=null?(query.Length>0?" AND ":"") +"КодХранителя=" + hranitel.ID:"";
			query+=rasporyaditel!=null?(query.Length>0?" AND ":"")+"КодРаспорядителя=" + rasporyaditel.ID:"";
			query+=resource!=null?(query.Length>0?" AND ":"")+"КодРесурса=" + resource.ID:"";
			query+=dogovor!=null?(query.Length>0?" AND ":"")+"КодДоговора=" + dogovor.ID:"";

			query="SELECT * FROM Справочники.dbo.vwСклады"+
				(query.Length>0?" WHERE ":"")+query;
			
			DataTable dt = new DataTable();
			SqlDataAdapter da = new SqlDataAdapter(query,Settings.DS_person);
			da.Fill(dt);
			
			Sklad[] arr = new Sklad[dt.Rows.Count];
			for(int i=0;i<dt.Rows.Count;i++) 
			{
				arr[i]=new Sklad(0);
				arr[i].Fill(dt.Rows[i]);
			}

			return arr;
		}

		
		public string GetName()
		{
			return GetName(null);
		}
		public string GetName(FieldNotifications ntf)
		{
			if (this.IsUnavailable) 
			{
				if(ntf!=null) ntf.Add("склад(р/c) недоступен");
				return "";
			}
			if (Name.Length==0)
			{
				if(ntf!=null) ntf.Add("не указано наименование");
				return "";
			}
			return Name;
		
		}
		
#if !CLEAR
		public static void CheckAccess(int id, int buhId)
		{			
			SqlCommand cm=new SqlCommand("sp_ПроверкаВозможностиЭкспортаСкладаВ1S");
			cm.CommandType=CommandType.StoredProcedure; 
			try
			{
				cm.Parameters.Add("@КодСклада",id);
				cm.Parameters.Add("@КодБухгалтерии",buhId);
				cm.Connection=new SqlConnection(Settings.DS_person);
				cm.Connection.Open(); 
				cm.ExecuteNonQuery();				
				
			}
			catch(Exception ex)
			{				
				throw ex;
			}
			finally
			{
				if (cm.Connection.State==ConnectionState.Open) cm.Connection.Close();
			}
		}
#endif
		#region DataBase
		protected override string FillFrom_Table
		{
			get
			{
				return "Справочники.dbo.vwСклады";
			}
		}
		protected override string ID_Field
		{
			get
			{
				return "КодСклада";
			}
		}
		protected override void Fill(DataRow row)
		{
			base.Fill (row);
			
			name			= row.IsNull("КодХранителя")?"":(string)row["Склад"];
			hranitel		= row.IsNull("КодХранителя")?null:new Person((int)row["КодХранителя"]);
			rasporyaditel	= row.IsNull("КодРаспорядителя")?null:new Person((int)row["КодРаспорядителя"]);
			resurs			= row.IsNull("КодРесурса")?null:new Resource(row["КодРесурса"].ToString());
			doc				= row.IsNull("КодДоговора")?null:new Documents.Document((int)row["КодДоговора"]);
			_type			= row.IsNull("КодТипаСклада")?int.MinValue:(int)row["КодТипаСклада"];
		}




		#endregion

	}
}
#endif