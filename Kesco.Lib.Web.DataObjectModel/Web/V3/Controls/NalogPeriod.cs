using System;
using System.Text.RegularExpressions;
using System.IO;

using T=Kesco.Lib.Web.DataObjectModel.Types;
namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	/// <summary>
	/// Summary description for NalogPeriod.
	/// </summary>
	public class NalogPeriod:KescoControl
	{
		
		
		public override void RenderClientCodeShared(System.IO.TextWriter writer, System.Collections.ArrayList keys)
		{
			base.RenderClientCodeShared(writer, keys);

            if (keys.Contains("Kesco.Lib.Web.DataObjectModel.Web.V3.NalogPeriod")) return;
            keys.Add("Kesco.Lib.Web.DataObjectModel.Web.V3.NalogPeriod");

			writer.WriteLine(@"
function NalogPeriod_onBeforeDeactivate(nm)
{
	var ctrl = document.all(nm+'Inp');
	var el = getControlElement(nm);
	if (ctrl.value==el.getAttribute('za')) return;

	frmXml.documentElement.setAttribute('aep',event.toElement?event.toElement.id:'');
	doSrvCmd('V3EV_Control',nm,'TextChanged',ctrl.value);
}
");


		}
	
		

		
		
		public override void V3_SaveState()
		{
			
			El.SetAttribute("za",T.NalogPeriod.Parse(value).TextZa);
			base.V3_SaveState ();
		}
		public override void V3_LoadState()
		{
			base.V3_LoadState ();
			
		}


		

		public override void V3_ProcessClientCommand(string name)
		{
			switch(name)
			{
				case "TextChanged": 
					string oldValue=value;
					value = T.NalogPeriod.Parse(Page.ElCmd.GetAttribute("arg2")).ToString();
					OnChanged(new V3.ChangedEventArgs(oldValue,value));
					
					
					break;
				default: base.V3_ProcessClientCommand (name); break;
			}
		}
		
		
		#region ContentRendering
		
		protected override void RenderInputHandlers(TextWriter w)
		{
			w.Write(" onbeforedeactivate=\"NalogPeriod_onBeforeDeactivate('{0}');\"",ID);
			w.Write(" onkeydown=\"if(event.keyCode==13)doSrvCmd('V3EV_Control','{0}','TextChanged',this.value);\"",ID);
		}

		protected override void RenderValueText(TextWriter w)
		{
			if (value.Length==0) return;
			w.Write(T.NalogPeriod.Parse(value).TextZa);
		}

		
	

		#endregion
		




		public NalogPeriod()
		{
			
		}
	}
}
