using System;
using System.Text;
using System.Data;

namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	/// <summary>
	/// Summary description for EmployeeSelectHelper.
	/// </summary>
	public class EmployeeSelectHelper:SelectHelper
	{
		
		public override void OnChanged(System.Xml.XmlElement el)
		{
			string searchText = el.GetAttribute("arg1");
			if (searchText.Trim().Equals("")) 
			{
				el.SetAttribute("arg1","");
				OnSetValue(el);
				return;
			}

			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Corporate.FindСотрудники(dt,el.GetAttribute("arg1"));
			
			StringBuilder b = new StringBuilder();

			if (dt.Rows.Count==1)
			{
				el.SetAttribute("arg1",dt.Rows[0]["КодСотрудника"].ToString());
				OnSetValue(el);
				return;
			}
			
			if (dt.Rows.Count==0)
				b.Append("ничего не найдено");
			else 
			{
				b.Append("<Div style='width:100%;height:100%;overflow:auto;'><Table width='100%' cellspacing='2' cellpadding='0' style='font-family:Arial;font-size:9pt'>");
				for(int i=0;i<Math.Min(20,dt.Rows.Count);i++)
				{
					b.Append("<tr><td popup_cmd='"+dt.Rows[i]["КодСотрудника"]+"'>");
					b.Append(dt.Rows[i]["ФИО"]);
					b.Append("</td></tr>");
				}
			
				b.Append("</Table></Div>");

			}
			el.SetAttribute("popupContent",b.ToString());
			ShowPopup(el);
		}

		
		public EmployeeSelectHelper(string name):base(name)
		{
			//
			// TODO: Add constructor logic here
			//
		}
	}
}
