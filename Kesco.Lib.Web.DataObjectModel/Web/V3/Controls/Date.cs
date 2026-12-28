using System;
using System.IO;
using Kesco.Lib.Web.DataObjectModel.Business.V2;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	public class Date : KescoControl
	{
		public bool ShowButtons = false;

		public DateTime ValueDateTime
		{
			get { return Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime( value, DateTime.Today ); }
			set { this.value = Kesco.Lib.Web.ConvertExtention.Convert.DateTime2Str( value ); }
		}

		public object ValueDateTime_
		{
			get { return ValueIsUndefined ? DBNull.Value : (object) ValueDateTime; }
			set
			{
				if( value.Equals( DBNull.Value ) ) ValueSetUndefined();
				else ValueDateTime = (DateTime) value;
			}
		}

		public override object V3Value
		{
			get { return ValueDateTime_; }
			set { ValueDateTime_ = value; }
		}


		public override void V3_ProcessClientCommand( string name )
		{
			switch( name )
			{
				//case "Changed": if(V3EV_Changed!=null) V3EV_Changed(this,new System.EventArgs()); break;
				default:
					base.V3_ProcessClientCommand( name );
					break;
			}
		}


		public override void V3_LoadState()
		{
			base.V3_LoadState();

			//string atr = El.GetAttribute("value");
			//V3Value =  atr.Length>0?(object)DateTime.Parse(atr):DBNull.Value;
		}

		#region ContentRendering

		protected override void RenderInputHandlers( TextWriter w )
		{
			w.Write( " onbeforedeactivate=\"date_onBeforeDeactivate('{0}');\"", ID );
			w.Write( " onkeydown=\"date_onkeydown('{0}');\"", ID );
		}


		protected override void RenderValueText( TextWriter w )
		{
			if( value.Length == 0 ) return;

			DateTime d = Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime( value );
			w.Write( d.ToString( "dd.MM.yyyy" ) );
		}

		#endregion

		protected override void RenderInputBlock( TextWriter w )
		{
			//if (!ShowButtons)
			//{
			//	RenderInput(w);
			//	return;
			//}

			w.Write( "<Table width=\"90\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\">" );
			w.Write( "<TR>" );

			if( ShowButtons )
			{
				w.Write( "<TD width=\"1%\">" );
				renderButtonPREV( w );
				w.Write( "</TD>" );
			}

			w.Write( "<TD width=\"100%\">" );
			RenderInput( w );
			w.Write( "</TD><TD>" );
			RenderButtonCalendar( w );
			w.Write( "</TD>" );

			if( ShowButtons )
			{
				w.Write( "<TD width=\"1%\">" );
				renderButtonNEXT( w );
				w.Write( "</TD>" );
			}
			w.Write( "</TR></TABLE>" );
		}


		protected void RenderButtonCalendar( TextWriter w )
		{
			w.Write( "<INPUT id=\"{0}Btn\"  type=\"button\"", ID );
			w.Write( " tabIndex={0}", TabIndex );

			w.Write( " style=\"font-family:Verdana;font-size:8pt;width:20px;height:17px;" );

			w.Write( "\" value=\"...\"" );

			if( Disabled || ( CheckBox && !Checked ) ) w.Write( " disabled" );
			else
			{
				w.Write( " onbeforedeactivate=\"date_onBeforeDeactivate('{0}');\"", ID );
				w.Write( " onclick=\"v3_date_showCalendar0('{0}');\"", ID );
			}

			w.Write( ">" );
		}


		protected void renderButtonNEXT( TextWriter w )
		{
			renderButton( w, false );
		}


		protected void renderButtonPREV( TextWriter w )
		{
			renderButton( w, true );
		}


		private void renderButton( TextWriter w, bool type )
		{
			//type= true prev else next
			w.Write( "<INPUT id=\"{0}" + ( type ? "P" : "N" ) + "Btn\" type=\"button\" value=\"" + ( type ? "<<" : ">>" ) + "\"", ID );
			renderButtonHandlers( w, type );
			w.Write( ">" );
		}


		private void renderButtonHandlers( TextWriter w, bool type )
		{
			w.Write( " onclick=\"dateNext('{0}',{1});\"", ID, ( type ? "true" : "false" ) );
		}
	}


	public class ShortDate : Date
	{
		protected override void RenderInputBlock( TextWriter w )
		{
			w.Write( "<Table width=\"90\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\">" );
			w.Write( "<TR>" );
			w.Write( "<TD>" );
			RenderButtonCalendar( w );
			w.Write( "</TD><TD width=\"100%\" align=\"left\">" );
			RenderInput( w );
			w.Write( "</TD>" );
			w.Write( "</TR></TABLE>" );
		}


		protected override void RenderInput( TextWriter w )
		{
			w.Write( "<INPUT id=\"{0}Inp\" type=\"text\" class='v3inp' tabIndex={1}", ID, TabIndex );

			RenderInputStyle( w );
			w.Write( "style=\"width:0px;\"" );
			w.Write( " value=\"" );
			RenderValueText( w );
			w.Write( "\"" );

			RenderInputDisabledOrHandlers( w );
			w.Write( ">" );
		}
	}
}