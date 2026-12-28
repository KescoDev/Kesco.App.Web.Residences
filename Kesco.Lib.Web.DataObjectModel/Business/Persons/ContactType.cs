using System;

namespace Kesco.Lib.Web.DataObjectModel.Business.Persons
{
	/// <summary>
	/// Summary description for ContactType.
	/// </summary>
	public class ContactType:Base
	{
		string name; 
		
		#region Accessors
/// <summary>
/// имя типа контакта
/// </summary>
		public string Name
		{
			get
			{
				LoadIfDelayed();
				return name;
			}
		}

		public bool IsPhone
		{
			get
			{
				return ID>=20&&ID<30;
			}
		
		}
		#endregion
		
		#region Fields
		
		const string name_field = "ТипКонтакта";
		protected override string FillFrom_Table
		{
			get
			{
				return "Справочники.dbo.ТипыКонтактов";
			}
		}
		protected override string ID_Field
		{
			get
			{
				return "КодТипаКонтакта";
			}
		}
		#endregion

        	
		
		
		#region Constructors
		public ContactType(int id):base (id){}
		#endregion

		#region DB
		protected override void Fill(System.Data.DataRow row)
		{
			base.Fill (row);
			this.name = row.IsNull(name_field)?"":(string)row[name_field];
		}


		#endregion

		#region xml

		public override void LoadFromXmlElement(System.Xml.XmlElement el)
		{
			base.LoadFromXmlElement (el);
		}
		public override void SaveToXmlElement(System.Xml.XmlElement el)
		{
			base.SaveToXmlElement (el);
		}


		#endregion
	}
}
