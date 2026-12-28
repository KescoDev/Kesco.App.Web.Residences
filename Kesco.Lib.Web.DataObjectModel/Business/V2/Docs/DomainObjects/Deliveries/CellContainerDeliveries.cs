using System;
using System.Web.UI.WebControls;
using System.Drawing;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Deliveries
{
	public class CellContainerDeliveries : CellContainer
	{
		#region Fields
		string _cssHeader;
		string _cssGroup;
		#endregion

		#region Properties
		public string CssHeader
		{
			get
			{
				return _cssHeader;
			}
			set
			{
				_cssHeader = value;
			}
		}
		public string CssGroup
		{
			get
			{
				return _cssGroup;
			}
			set
			{
				_cssGroup = value;
			}
		}
		#endregion

		#region Constructor
		public CellContainerDeliveries(string cssHeader,string cssGroup)
		{
			CssHeader = cssHeader;
			CssGroup = cssGroup;
		}
		#endregion

		#region Add cell to container
		public Panel AddHeader(string textHeader,string imageUrl)
		{
			Panel p;
			System.Web.UI.WebControls.Table tbl = new Table();

			TableRow row = new TableRow();
			TableCell cell1 = new TableCell();

			Label l = new Label();
			l.Text = textHeader;
			cell1.Controls.Add(l);
			row.Cells.Add(cell1);		

			if(imageUrl!=null && imageUrl.Length>0)
			{
				System.Web.UI.WebControls.Image img = new System.Web.UI.WebControls.Image();
				img.ImageUrl = imageUrl;
				img.Attributes["onclick"]="CloseFilterInfo();";
				img.ImageAlign = ImageAlign.Right;
				
				TableCell cell2 = new TableCell();
				cell2.HorizontalAlign = HorizontalAlign.Right;
				cell2.Controls.Add(img);
				row.Cells.Add(cell2);
			}
			
			tbl.Rows.Add(row);
			tbl.CellSpacing = 0;
			tbl.CellPadding = 0;
			tbl.CssClass = CssHeader;
			p = AddCell(tbl);
			
			return p;
		}

		public void AddGroup(string header,string text)
		{
			Label lbl = NewCaption(header);
			
			this.AddCell(lbl,NewLabel(text+" "));			
		}

		public void AddFilterDetailsDateInterval(string header, DateTime dfr, DateTime dto, string pt)
		{
			Label lblHeader = NewCaption(header);
			string _noDate=" не указаны даты; ";

			if(dfr != DateTime.MinValue || dto != DateTime.MinValue)
			{
				Label lblDate = new Label();

				switch(pt)
				{
					case "1": lblDate.Text = dfr.Equals(DateTime.MinValue)||dto.Equals(DateTime.MinValue)? _noDate:" за " + dfr.ToString("dd.MM.yyyy г. "); break;
					case "2": lblDate.Text = (dfr.Equals(DateTime.MinValue)?"":" с "  + dfr.ToString("dd.MM.yyyy г."))+ (dto.Equals(DateTime.MinValue)?"":" по "+dto.ToString("dd.MM.yyyy г. ")); break;
					case "3": lblDate.Text = (dfr.Equals(DateTime.MinValue)||dto.Equals(DateTime.MinValue)? _noDate:" за " + dfr.ToString("MMMM yyyy г. ")); break;
					case "4":	if (dfr.Equals(DateTime.MinValue)) {lblDate.Text= _noDate; break;}
								lblDate.Text = " за ";
								int q=(int)Math.Ceiling((double)dfr.Month/3d)+1;
								switch(q)
								{
									case 1: lblDate.Text+="I "; break;
									case 2: lblDate.Text+="II "; break;
									case 3: lblDate.Text+="III "; break;
									case 4: lblDate.Text+="IV "; break;
								}
									
									lblDate.Text+=" квартал " + dfr.ToString("yyyy г. "); 
									break;

					case "5": lblDate.Text = dfr.Equals(DateTime.MinValue)||dto.Equals(DateTime.MinValue)? _noDate:" за "+ dfr.ToString("yyyy г. "); break;
					default: lblDate.Text = (dfr.Equals(DateTime.MinValue)?"":" с "+ dfr.ToString("dd.MM.yyyy г.")) + (dto.Equals(DateTime.MinValue)?"":" по "+dto.ToString("dd.MM.yyyy г. ")); break;
				}
				if (lblDate.Text.Equals(_noDate)) lblDate.ForeColor=Color.Red;
				AddCell(lblHeader,lblDate);
			}
			else
			{
				AddCell(lblHeader,NewWithoutFilt(_noDate.Trim()));
			}
		}
		public void AddFilterDetailsWesel(string caption, string _wes, string _wesIn)
		{
			System.Collections.Specialized.StringCollection col=null; 
			V2.TRWesel ws = null;			
			
			Label lblCaption = NewCaption(caption);

			if(_wes!=null && _wes.Length>0)
			{
				col= Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_wes);
				int itemCount = col.Count;
						
				Label lblText = GetEqualOrNot(_wesIn);

				Panel p = AddCell(lblCaption,lblText);
				for(int i=0; i<col.Count;i++)
				{
					ws=new V2.TRWesel(col[i]);
					if (ws.Unavailable) continue;
					
					p.Controls.Add(NewLabel(String.Format(" [{0}] {1} {2} ",ws._ID.PadLeft(6,'0'),ws._Name,(ws._RW.Length > 0 && !ws.RW.Unavailable) ? "["+ws.RW._Name+"]" : ";")));
				}
			}
			else
			{
				AddCell(lblCaption,NewWithoutFilt(_wesIn));
			}
		}
		public void AddFilterDetailsAmount(string caption, string _kfr, string _kto)
		{			
			Label lblCaption = NewCaption(caption+" ");
			
			Panel p;

			if((_kfr != null && _kfr.Length > 0)|| (_kto != null && _kto.Length > 0))
			{
				Label lblText = new Label();
				
				if (_kfr != null && _kfr.Length > 0) lblText.Text += String.Format("Больше или равно:  {0} ", Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_kfr,0).ToString("N3"));
				if (_kto != null && _kto.Length > 0) lblText.Text += String.Format("Меньше или равно:  {0} ", Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_kto,0).ToString("N3"));
				
				p = AddCell(lblCaption,lblText);
			}
			else
			{
				AddCell(lblCaption,NewWithoutFilt("диапазон не указан;"));
			}
		}
		
		public void AddFilterDetailsResource(string caption, string _res, string _resIn)
		{
			System.Collections.Specialized.StringCollection col=null; 
			V2.Resources.Resource rs=null;
			
			Panel p;			
			Label lblCaption = NewCaption(caption);

			if(_res!=null)
			{
				col= Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_res);
				int itemCount = col.Count;
						
				Label lblText = GetEqualOrNot(_resIn);

				p = AddCell(lblCaption,lblText);

				for(int i=0; i<col.Count;i++)
				{
					rs=new V2.Resources.Resource(col[i]);
					if (rs.Unavailable) continue;
					p.Controls.Add(NewLabel(rs._Name+"; "));
				}			
			}
			else
			{				
				AddCell(lblCaption,NewWithoutFilt(_resIn));
			}						
		}
		public void AddFilterDetailsDocs(string caption, string _docs, string _docsIn)
		{
			System.Collections.Specialized.StringCollection col=null; 
			V2.Docs.Doc d = null;
			Panel p;

			Label lblCaption = NewCaption(caption);			

			if(_docs!=null)
			{				
				col= Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_docs);
				int itemCount = col.Count;

				Label lblText = GetEqualOrNot(_docsIn);
					

				p = AddCell(lblCaption,lblText);

				for(int i=0; i<col.Count;i++)
				{
					d=new V2.Docs.Doc(col[i]);
					if (d.Unavailable) continue;					
					
					Label lbl = new Label();
					lbl.Text = String.Format("<A href='javascript:docView_show({0})'> № {1} от {2}</A> ",
						d._ID,d._Number.Length==0 ? "-" : d._Number, Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(d._Date).ToString("dd.MM.yyyy г.;"));
					p.Controls.Add(lbl);
				}				
			}
			else
			{
				AddCell(lblCaption,NewWithoutFilt(_docsIn));
			}						
		}
		public void AddFilterDetailsPerson(string caption, string _person, string _personIn)
		{
			System.Collections.Specialized.StringCollection col=null; 			

			Label lblCaption = NewCaption(caption);			

			if(_person!=null)
			{				
				col= Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_person);
				int itemCount = col.Count;

				Label lblText = GetEqualOrNot(_personIn);

				Panel p = AddCell(lblCaption,lblText);

				for(int i=0; i<col.Count;i++)
				{
					V2.Person pers = new V2.Person(col[i]);
					if (pers.Unavailable) continue;					
					
					p.Controls.Add(NewLabel(pers._Name+"; "));
				}				
			}
			else
			{
				AddCell(lblCaption,NewWithoutFilt(_personIn));
			}					
		}
		public void AddFilterDetailsEmployee(string _empl, string _emplIn)
		{
			System.Collections.Specialized.StringCollection col=null; 
			Kesco.Lib.Web.Corporate.Employee empl = null;
			
			Label lblCaption = NewCaption(" Изменил:");
			
			if(_empl!=null)
			{				
				col= Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_empl);
				int itemCount = col.Count;

				Label lblText = GetEqualOrNot(_emplIn);

				Panel p = AddCell(lblCaption,lblText);

				for(int i=0; i<col.Count;i++)
				{
					empl=new Kesco.Lib.Web.Corporate.Employee(col[i]);
					if (empl.Unavailable) continue;
					p.Controls.Add(NewLabel(empl.UserName(true) + "; "));
				}			
			}
			else
			{
				AddCell(lblCaption,NewWithoutFilt(_emplIn));
			}			
		}
		
		public void AddFilterDetailsSklad(string caption, string _sklad, string _skladIn)
		{
			System.Collections.Specialized.StringCollection col=null;

			Label lblCaption = NewCaption(caption);			

			if(_sklad!=null)
			{				
				col= Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_sklad);
				int itemCount = col.Count;

				Label lblText = GetEqualOrNot(_skladIn);

				Panel p = AddCell(lblCaption,lblText);

				for(int i=0; i<col.Count;i++)
				{
					V2.Persons.Sklad2 s = new V2.Persons.Sklad2(col[i]);
					if (s.Unavailable) continue;					
					
					p.Controls.Add(NewLabel(s._Name+"; "));
				}				
			}
			else
			{
				AddCell(lblCaption,NewWithoutFilt(_skladIn));
			}
		}

		public void AddSeparator()
		{
			RootPanel.Controls.Add(NewLabel("<br><hr size=1 width='100%'>"));
		}
		#endregion

		#region Private
		private Label NewLabel(string text)
		{
			Label l = new Label();
			l.Text=text;
			
			return l;
		}
		private Label NewCaption(string text)
		{
			Label l = new Label();
			l.Text=text;
			l.CssClass = CssGroup;
			
			return l;
		}
		private Label NewWithoutFilt(string condition)
		{
			Label l = new Label();

			if(condition == "1" || condition == "2")
			{
				l = new Label();			
				l.Text = condition=="1" ? " не указан; " : " указан; ";
				l.ForeColor = Color.Red;
			}
			else
			{
				l = new Label();			
				l.Text = String.Format(" {0} ",condition);
				l.ForeColor = Color.Red;				
			}
			return l;
		}
		private Label GetEqualOrNot(string cond)
		{
			Label l = new Label();

			switch (cond)
			{
				case "1": l.Text = " равно: "; break;
				case "2": l.Text = " не равно: "; l.ForeColor = Color.Red; break;
			};

			return l;
		}
		#endregion
	}
}
