#if !CLEAR
using System;

namespace Kesco.Lib.Web.DataObjectModel.Business.Buh
{
	/// <summary>
	/// Summary description for BuhItem.
	/// </summary>
	[Serializable]
	public class BuhItem
	{
		int id;
		string name;
		string alias;
		string server;
		string database;
	
		public int ID
		{
			get{return id;}
			set{id=value;}		
		}

		public string Name
		{
			get{return name;}
			set{name=value;}		
		}
		public string Alias
		{
			get{return alias;}
			set{alias=value;}		
		}

		public string Server
		{
			get{return server;}
			set{server=value;}		
		}

		public string Database
		{
			get{return database;}
			set{database=value;}		
		}

		
		public bool Is1CBuh
		{
			get {return _1CConnectionString!=null;}
		}
		public string _1CConnectionString
		{
			get
			{	
				if (server.Equals("")||database.Equals("")) return null;
				return string.Format("srvr='{0}';ref='{1}';",server,database);
			}
		}


		public BuhItem()
		{
			//
			// TODO: Add constructor logic here
			//
		}
	}
}
#endif