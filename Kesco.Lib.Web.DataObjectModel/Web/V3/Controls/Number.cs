using System;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using Kesco.Lib.Web.DataObjectModel.Business.V2;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	public class Number : KescoControl
	{
		private int minScale = 0;
		private int maxScale = 4;
		private string groupSeparator = " ";
		private string minValue = "";
		private string maxValue = "";
		private string onClickEvent = "";

		public string MinValue
		{
			get { return minValue; }
			set { minValue = value; }
		}

		public string MaxValue
		{
			get { return maxValue; }
			set { maxValue = value; }
		}

		public int MinScale
		{
			get { return minScale; }
			set
			{
				if( value < 0 || value > 8 ) throw new Exception( "Предполагается, что число знаков после запятой варьируется от 0 до 8" );
				minScale = value;
				if( maxScale < minScale ) maxScale = minScale;
			}
		}

		public int MaxScale
		{
			get { return maxScale; }
			set
			{
				if( value == -1 ) value = 8;
				if( value < 0 || value > 8 ) throw new Exception( "Предполагается, что число знаков после запятой варьируется от 0 до 8" );
				maxScale = value;
				if( maxScale < minScale ) minScale = maxScale;
			}
		}

		public int V3MinScale
		{
			get { return MinScale; }
			set { MinScale = value; }
		}

		public int V3MaxScale
		{
			get { return MaxScale; }
			set { MaxScale = value; }
		}

		public string GroupSeparator
		{
			get { return groupSeparator; }
			set { groupSeparator = value; }
		}


		public string OnClickEvent
		{
			get { return onClickEvent; }
			set { onClickEvent = value; }
		}


		public int ValueInt
		{
			get { return value.Length > 0 ? int.Parse( value ) : 0; }
			set { this.value = value.ToString(); }
		}

		public object ValueInt_
		{
			get { return Value.Length > 0 ? (object) int.Parse( Value ) : DBNull.Value; }
			set { this.value = value.Equals( DBNull.Value ) ? "" : value.ToString(); }
		}

		public double ValueDouble
		{
			get { return Kesco.Lib.Web.ConvertExtention.Convert.Str2Double( this.value, 0 ); }
			set { this.value = Kesco.Lib.Web.ConvertExtention.Convert.Double2Str( value, 0 ); }
		}

		public object ValueDouble_
		{
			get { return Value.Length > 0 ? (object) Kesco.Lib.Web.ConvertExtention.Convert.Str2Double( Value ) : DBNull.Value; }
			set { this.value = value.Equals( DBNull.Value ) ? "" : Kesco.Lib.Web.ConvertExtention.Convert.Double2Str( (double) value, 0 ); }
		}

		public decimal ValueDecimal
		{
			get { return Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal( this.value, 0 ); }
			set { this.value = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str( value, 0 ); }
		}

		public object ValueDecimal_
		{
			get { return Value.Length > 0 ? (object) Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal( Value ) : DBNull.Value; }
			set { this.value = value.Equals( DBNull.Value ) ? "" : Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str( (decimal) value, 0 ); }
		}

		public override object V3Value
		{
			get { return ValueDecimal_; }
			set { ValueDecimal_ = value; }
		}


		//		protected override string NormalizeValue(string v)
		//		{
		//			return v;
		//			//if (groupSeparator.Length>0) v=v.Replace(groupSeparator,"");
		//			//v=v.Replace(".",",");
		//			//if (v.Length==0) return "";
		//			//decimal d=decimal.Parse(v);
		//			
		//			return Number2String(d,minScale,maxScale,groupSeparator);
		//		}


		public static string FormatNumber( string n, int minScale, int maxScale, string groupSeparator )
		{
			if( n.Length == 0 ) return "";
			decimal d = Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal( n );
			NumberFormatInfo nfi = (NumberFormatInfo) NumberFormatInfo.CurrentInfo.Clone();
			nfi.CurrencySymbol = "";
			nfi.CurrencyDecimalDigits = maxScale;
			nfi.CurrencyGroupSeparator = groupSeparator;
			string s = d.ToString( "C", nfi );

			s = Regex.Replace( s, "[0]{0," + ( maxScale - minScale ) + "}$", "" );
			s = Regex.Replace( s, ",$", "" );
			//	s=System.Threading.Thread.CurrentThread.CurrentUICulture.Name;
			return s;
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


		public override void V3_SaveState()
		{
			base.V3_SaveState();

			SetAttribute( "minScale", minScale.ToString() );
			SetAttribute( "maxScale", maxScale.ToString() );
			SetAttribute( "minValue", minValue );
			SetAttribute( "maxValue", maxValue );

			SetAttribute( "groupSeparator", groupSeparator );
		}


		public override void V3_LoadState()
		{
			base.V3_LoadState();
			minScale = int.Parse( El.GetAttribute( "minScale" ) );
			maxScale = int.Parse( El.GetAttribute( "maxScale" ) );
		}

		#region ContentRendering

		protected override void RenderInputHandlers( TextWriter w )
		{
			w.Write( " tabIndex={0}", TabIndex );
			w.Write( " onbeforedeactivate=\"number_onBeforeDeactivate('{0}');\"", ID );
			w.Write( " onkeypress=\"number_onkeypress('{0}');\"", ID );
			w.Write( " onkeydown=\"number_onkeydown('{0}'); \"", ID );

			if( onClickEvent.Length > 0 ) w.Write( " onclick=\"{0}\"", onClickEvent );
		}


		protected override void RenderInputStyleContent( TextWriter w )
		{
			base.RenderInputStyleContent( w );
			w.Write( "text-align:right;" );
		}


		protected override void RenderValueText( TextWriter w )
		{
			if( value.Length == 0 ) return;
			w.Write( FormatNumber( value, minScale, maxScale, groupSeparator ) );
		}


		protected override void RenderValueHTML( TextWriter w )
		{
			if( value.Length == 0 ) return;
			w.Write( "<nobr>" );
			//w.Write("<b>");
			base.RenderValueHTML( w );
			//w.Write("</b>");
			w.Write( "</nobr>" );
		}

		#endregion
	}
}