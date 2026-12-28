using System;
using System.Text.RegularExpressions;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	public class String : KescoControl
	{
		private int maxlength = -1;
		private bool multiLine = false;
        public bool IsCheckCount;

		public bool MultiLine
		{
			get { return multiLine; }
			set { multiLine = value; }
		}

		public event System.EventHandler V3EV_KeyPressed_Enter;

		public object Value_
		{
			get { return this.value; }
			set
			{
				if( value.Equals( DBNull.Value ) ) ValueSetUndefined();
				else this.value = (string) value;
			}
		}

		public override object V3Value
		{
			get { return Value_; }
			set { Value_ = value; }
		}


		public int MaxLength
		{
			get { return maxlength; }
			set { maxlength = value; }
		}


		public override void V3_ProcessClientCommand( string name )
		{
			switch( name )
			{
				case "V3EV_KeyPressed_Enter":
					if( V3EV_KeyPressed_Enter != null ) V3EV_KeyPressed_Enter( this, new System.EventArgs() );
					SetFocusToProposedElementIfNecessary();
					break;

				default:
					base.V3_ProcessClientCommand( name );
					break;
			}
		}


		public override void V3_SaveState()
		{
			if( V3EV_KeyPressed_Enter != null ) flags |= ControlFlags.SSH_KeyPressed_Enter;

			base.V3_SaveState();
		}

		#region ContentRendering

		protected override void RenderInput( System.IO.TextWriter w )
		{
			if( multiLine ) w.Write( "<TEXTAREA  wrap=\"hard\" ");
			else w.Write( "<INPUT" );

			w.Write( " tabIndex=" + this.TabIndex );

            w.WriteLine(" id=\"{0}Inp\" class=\"v3inp\"", ID);

			RenderInputStyle( w );

			RenderInputDisabledOrHandlers( w );

			if( multiLine )
			{
                w.Write(" style='height:{0}; white-space: pre-wrap; word-wrap: break-word;' >", Height);
				System.Web.HttpUtility.HtmlEncode( value, w );
				w.Write( "</TEXTAREA>" );
			}
			else
			{
				if( maxlength > 0 ) w.Write( " maxlength=\"{0}\"", maxlength );
				w.Write( " value=\"" );
				RenderValueText( w );
				w.Write( "\"" );

				w.Write( " type=\"text\" />" );
			}
		}


		protected override void RenderInputHandlers( System.IO.TextWriter w )
		{
			w.WriteLine( " onkeydown=\"string_onKeyDown('{0}');\"", ID );
			w.WriteLine( " onbeforedeactivate=\"string_onBeforeDeactivate('{0}');\"", ID );
            if (IsCheckCount) w.WriteLine(" onkeyup=\"getLenNaznachenie(this);\"");
		}


		protected override void RenderValueText( System.IO.TextWriter w )
		{
			if( Page.IsPrintVersion || ReadOnly )
			{
				string s = System.Web.HttpUtility.HtmlEncode( Value );
				w.Write( Regex.Replace( s, "(-{0,1}(\\d{4,}|\\d{1,3}( \\d\\d\\d){0,10})(,\\d+){0,1})( {0,1}[^0-9 -]*)", new MatchEvaluator( SummaMatchEvaluator ) ) );
			}
			else
				System.Web.HttpUtility.HtmlEncode( value, w );
		}


		private static string SummaMatchEvaluator( Match m )
		{
			if( m.Groups[ 5 ].Length > 5 ) // " руб."
			{
				if( m.Groups[ 1 ].Value.IndexOf( " " ) > 0 ) return "<nobr>" + m.Groups[ 1 ].Value + "</nobr>" + m.Groups[ 5 ].Value + m.Groups[ 6 ].Value;
			}
			else
			{
				if( ( m.Groups[ 1 ].Value + m.Groups[ 5 ].Value ).IndexOf( " " ) > 0 ) return "<nobr>" + m.Groups[ 1 ].Value + m.Groups[ 5 ].Value + "</nobr>" + m.Groups[ 6 ].Value;
			}
			return m.Value;
		}

		#endregion
	}
}