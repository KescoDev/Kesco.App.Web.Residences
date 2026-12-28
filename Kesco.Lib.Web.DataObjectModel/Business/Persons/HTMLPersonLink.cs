using System;
using System.Text;
namespace Kesco.Lib.Web.DataObjectModel.Business.Persons
{
	/// <summary>
	/// Summary description for HTMLPersonLink.
	/// </summary>
	public class HTMLLinkPerson:Lib.Web.DataObjectModel.Web.HTMLLink
	{
		
		Person P
		{
			get
			{
				return (Person)obj;
			}
		}

		public override string Url
		{
			get
			{
				return Kesco.Lib.Web.Config.Settings.person_form;
			}
		}
		public override string Text
		{
			get
			{
				return P.ShortName;
			}
		}
		public string GetHTML(Person obj)
		{
			this.Obj = obj;
			StringBuilder b = new StringBuilder();
			RenderHTML(b);
			return b.ToString();
		}
		
		
		public HTMLLinkPerson()
		{
			//
			// TODO: Add constructor logic here
			//
		}
	}
}
