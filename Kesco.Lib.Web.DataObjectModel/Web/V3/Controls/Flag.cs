using System;
using System.IO;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	public class Flag:KescoControl
	{
		public override void RenderContent(TextWriter w)
		{
			if( !preRendered ) OnPreRender( new EventArgs() );

			if(Page.IsPrintVersion||ReadOnly)
				RenderValueHTML(w);
			else
				RenderInput(w);
		}

		protected override void RenderValueHTML(System.IO.TextWriter w)
		{
			w.Write("<img");

			if(this.value.Equals("1")) w.Write(" src=\"?_rc=icon&src=CheckBoxDisabledChecked.gif\"");
			else w.Write(" src=\"?_rc=icon&src=CheckBoxDisabledUnchecked.gif\"");

			w.Write("/>");
		}


		protected override void RenderInput(System.IO.TextWriter w)
		{
			w.Write("<img");
			w.Write(" id=\"{0}Inp\"",ID);
			w.Write(" tabIndex=" + this.TabIndex);

			if( this.value.Equals("1") ) w.Write(" src=\"?_rc=icon&src=CheckBoxEnabledChecked.gif\"");
			else if( this.validator != null && this.value == "" ) w.Write(" src=\"?_rc=icon&src=CheckBoxRequiredUnchecked.gif\"");
			else w.Write(" src=\"?_rc=icon&src=CheckBoxEnabledUnchecked.gif\"");

			RenderInputHandlers(w);
			w.Write("/>");
		}


		protected override void RenderInputHandlers(System.IO.TextWriter w)
		{
			w.Write(" onclick=\"if(document.activeElement==this)flag_onclick('{0}');\"",ID);
			w.Write(" onkeydown=\"if(document.activeElement==this&&event.keyCode==32)flag_onclick('{0}');\"",ID);
			w.Write(" onkeypress=\"if(document.activeElement==this) flag_onkeypress('{0}');\"",ID);
		}

	}
}
