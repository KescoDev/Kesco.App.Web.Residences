using System;
using System.IO;

namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	/// <summary>
	/// Summary description for KescoTime.
	/// </summary>
	public class Time:KescoControl
	{

		public DateTime ValueDateTime
		{
			get
			{
				if (this.ValueIsUndefined) throw new Exception("Control "+ID+" has undefined value");
				return DateTime.Parse(value);
			}
			set
			{
				this.value=value.ToString("HH:mm:ss");
			}
		}

		public object ValueDateTime_
		{
			get
			{
				return ValueIsUndefined?DBNull.Value:(object)ValueDateTime;
			}
			set
			{
				if(value.Equals(DBNull.Value)) value="00:00:00";
				else ValueDateTime=(DateTime)value;
			}
		}

		public override object V3Value
		{
			get
			{
				return ValueDateTime_;
			}
			set
			{
				ValueDateTime_ = value;
			}
		}



		

		public override void V3_ProcessClientCommand(string name)
		{
			switch(name)
			{
				//case "Changed": if(V3EV_Changed!=null) V3EV_Changed(this,new System.EventArgs()); break;
				default: base.V3_ProcessClientCommand(name); break;
			}
		}

		

		public override void V3_SaveState()
		{
			base.V3_SaveState();

			//if(RefreshRequired) Page.JS0.Write("time_refresh('{0}');",ID);
		}

		public override void V3_LoadState()
		{
			base.V3_LoadState();
		}
		
		


		
		
		


		#region ContentRendering
		
		protected override void RenderValueText(TextWriter w)
		{
			if (value.Length==0) 
				w.Write("00:00:00");
			else
				w.Write(value);
		}
		protected override void RenderInputHandlers(TextWriter w)
		{
			w.Write(" oncontextmenu=\"event.returnValue=false;\"");
			w.Write(" ondrag=\"event.returnValue=false;\"");
			w.Write(" oncut=\"event.returnValue=false;\"");
			w.Write(" onbeforedeactivate=\"time_onBeforeDeactivate('{0}');\"",ID);
			w.Write(" onpaste=\"time_onPaste('{0}');\"",ID);
			w.Write(" onkeydown=\"time_onKeyDown('{0}');\"",ID);	
		}

		protected override void RenderValueHTML(TextWriter w)
		{
			if (value.Length==0) return;
			w.Write("<nobr>");			
				base.RenderValueHTML(w);			
			w.Write("</nobr>");
		}

		#endregion
	}
}
