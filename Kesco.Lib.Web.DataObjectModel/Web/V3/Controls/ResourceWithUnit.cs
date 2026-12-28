using System;
using System.Web.UI;
using V2=Kesco.Lib.Web.DataObjectModel.Business.V2;

namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	/// <summary>
	/// Summary description for ResourceWithUnit.
	/// </summary>
	public class ResourceWithUnit:System.Web.UI.Control
	{
		V3.Resource resource;
		V3.Unit unit;

		public V3.Resource Resource	{get{return resource;}}
		public V3.Unit	   Unit		{get{return unit;}}
		
		
		protected override void Render(HtmlTextWriter w){}

		public ResourceWithUnit()
		{
			V3.Page pg = (V3.Page)System.Web.HttpContext.Current.Handler;
			
			resource=new V3.Resource();
			resource.ID="Rc";
			resource.Page=pg;
			resource.V3EV_Changed+=new ChangedEventHandler(resource_V3EV_Changed);
			pg.v3Controls.Add(resource.ID,resource);

			unit=new V3.Unit();
			unit.ID="Unit";
			unit.Page=pg;
			unit.V3EV_BeforeSearch+=new EventHandler(unit_V3EV_BeforeSearch);
			pg.v3Controls.Add(unit.ID,unit);
		}

		private void resource_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			if(e.NewValue.Length==0)
			{
				unit.Value="";
			}
			else
			{
				V2.Resources.Resource rc = new V2.Resources.Resource(e.NewValue);
				unit.Value=rc._Unit;
				
			}
		}

		private void unit_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			if(resource.Value.Length>0)
			{
				unit.DataSource.Resource.Set(int.Parse(resource.Value));
				unit.DataSource.Resource.Enabled=true;
				unit.DataSource.Resource.Fixed=true;
			}
		}
	}
}
