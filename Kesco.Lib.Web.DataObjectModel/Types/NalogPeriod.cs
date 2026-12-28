using System;
using System.Text.RegularExpressions;
using Kesco.Lib.Web.Corporate;

namespace Kesco.Lib.Web.DataObjectModel.Types
{
	public enum NalogPeriodTypes
	{
		ДК,
		МС,
		КВ,
		ГД
	}
		
	public class NalogPeriod
	{
		bool isUndefined;
		int year;
		int num;
		NalogPeriodTypes type;

			
		public static implicit operator NalogPeriod(string s)
		{
			return Parse(s);
		}
		public static implicit operator NalogPeriod(DBNull val)
		{
			return new NalogPeriod();
		}


		public bool IsUndefined
		{
			get{return isUndefined;}
		}
		public int Year
		{
			get{return year;}
		}
		public NalogPeriodTypes Type 
		{
			get{return type;}
		}
		public  int Num
		{
			get{return num;}
		}

			
		public override string ToString()
		{
			return isUndefined?"":string.Format("{0}.{1}.{2}",type,num.ToString("00"),year);
		}

		public static NalogPeriod Parse(string text)
		{
			int i1=-1; 
			int i2=-1;
			
			Match m = Regex.Match(text,@"(ГД|КВ|МС|ДК|Year|Quarter|Month|Decade).(\d\d).(\d\d\d\d)");
			if(m.Success)
			{
				i1=int.Parse(m.Groups[2].Value);
				i2=int.Parse(m.Groups[3].Value);

				switch(m.Groups[1].Value)
				{
					case "ГД": return new NalogPeriod(NalogPeriodTypes.ГД,0,i2);
					case "Year": return new NalogPeriod(NalogPeriodTypes.ГД,0,i2);
					case "КВ": return new NalogPeriod(NalogPeriodTypes.КВ,Math.Min(4,i1),i2);
					case "Quarter": return new NalogPeriod(NalogPeriodTypes.КВ,Math.Min(4,i1),i2);
					case "МС": return new NalogPeriod(NalogPeriodTypes.МС,Math.Min(12,i1),i2);
					case "Month": return new NalogPeriod(NalogPeriodTypes.МС,Math.Min(12,i1),i2);
					case "ДК": return new NalogPeriod(NalogPeriodTypes.ДК,Math.Min(36,i1),i2);
					case "Decade": return new NalogPeriod(NalogPeriodTypes.ДК,Math.Min(36,i1),i2);	
				}
			
			}

			


			string str = null;
				

			m = Regex.Match(text,"\\d+");
			if (m.Success)
			{
				i1=int.Parse(m.Value);
				text = text.Remove(m.Index,m.Length);
			}
				
			m = Regex.Match(text,"\\d+");
			if (m.Success)
			{
				i2=int.Parse(m.Value);
				text = text.Remove(m.Index,m.Length);
			}
				
			text=Regex.Replace(text,"\\Wза\\W","");
			
			
			
			
			
			
			while(true)
			{
                //m = Regex.Match(text.ToLower(),"([а-я]{1,})||([a-z]{1,})");
				m = Regex.Match(text.ToLower(),"[а-я||a-z]{1,}");
				if (!m.Success) break;
				if(
					Regex.IsMatch(m.Value,"^я")||
					Regex.IsMatch(m.Value,"^j")||
					Regex.IsMatch(m.Value,"^ф")||
					Regex.IsMatch(m.Value,"^f")||
					Regex.IsMatch(m.Value,"^ап")||
					Regex.IsMatch(m.Value,"^ap")||
					Regex.IsMatch(m.Value,"^июн")||
					Regex.IsMatch(m.Value,"^jun")||
					Regex.IsMatch(m.Value,"^июл")||
					Regex.IsMatch(m.Value,"^jul")||
					Regex.IsMatch(m.Value,"^ав")||
					Regex.IsMatch(m.Value,"^au")||
					Regex.IsMatch(m.Value,"^с")||
					Regex.IsMatch(m.Value,"^s")||
					Regex.IsMatch(m.Value,"^о")||
					Regex.IsMatch(m.Value,"^o")||
					Regex.IsMatch(m.Value,"^н")||
					Regex.IsMatch(m.Value,"^n")||
					Regex.IsMatch(m.Value,"^д")||
					Regex.IsMatch(m.Value,"^d")||
					Regex.IsMatch(m.Value,"^м")||
					Regex.IsMatch(m.Value,"^m")||
					Regex.IsMatch(m.Value,"^к")||
					Regex.IsMatch(m.Value,"^q"))
					
				{
					str=m.Value;
					break;
				}
				text=text.Remove(m.Index,m.Value.Length);
			}
			


			if (i1==-1) return new NalogPeriod();
				
			if (i2==-1) //это может быть только мес или год
			{
				if(str!=null) 
				{
					if (str.IndexOf("я")==0) return new NalogPeriod(NalogPeriodTypes.МС,1,i1);
					if (str.IndexOf("ф")==0) return new NalogPeriod(NalogPeriodTypes.МС,2,i1);
					if (str.IndexOf("f")==0) return new NalogPeriod(NalogPeriodTypes.МС,2,i1);
					if (str.IndexOf("ап")==0) return new NalogPeriod(NalogPeriodTypes.МС,4,i1);
					if (str.IndexOf("ap")==0) return new NalogPeriod(NalogPeriodTypes.МС,4,i1);
					if (str.IndexOf("мар")==0) return new NalogPeriod(NalogPeriodTypes.МС,3,i1);
					if (str.IndexOf("mar")==0) return new NalogPeriod(NalogPeriodTypes.МС,3,i1);
					if (str.IndexOf("май")==0) return new NalogPeriod(NalogPeriodTypes.МС,5,i1);
					if (str.IndexOf("may")==0) return new NalogPeriod(NalogPeriodTypes.МС,5,i1);
					if (str.IndexOf("июн")==0) return new NalogPeriod(NalogPeriodTypes.МС,6,i1);
					if (str.IndexOf("jun")==0) return new NalogPeriod(NalogPeriodTypes.МС,6,i1);
					if (str.IndexOf("июл")==0) return new NalogPeriod(NalogPeriodTypes.МС,7,i1);
					if (str.IndexOf("jul")==0) return new NalogPeriod(NalogPeriodTypes.МС,7,i1);
					if (str.IndexOf("ав")==0) return new NalogPeriod(NalogPeriodTypes.МС,8,i1);
					if (str.IndexOf("au")==0) return new NalogPeriod(NalogPeriodTypes.МС,8,i1);
					if (str.IndexOf("с")==0) return new NalogPeriod(NalogPeriodTypes.МС,9,i1);
					if (str.IndexOf("s")==0) return new NalogPeriod(NalogPeriodTypes.МС,9,i1);
					if (str.IndexOf("о")==0) return new NalogPeriod(NalogPeriodTypes.МС,10,i1);
					if (str.IndexOf("o")==0) return new NalogPeriod(NalogPeriodTypes.МС,10,i1);
					if (str.IndexOf("н")==0) return new NalogPeriod(NalogPeriodTypes.МС,11,i1);
					if (str.IndexOf("n")==0) return new NalogPeriod(NalogPeriodTypes.МС,11,i1);
					if (str.IndexOf("д")==0) return new NalogPeriod(NalogPeriodTypes.МС,12,i1);
					if (str.IndexOf("d")==0) return new NalogPeriod(NalogPeriodTypes.МС,12,i1);
					if (str.IndexOf("j")==0) return new NalogPeriod(NalogPeriodTypes.МС,1,i1);
				}
				return new NalogPeriod(NalogPeriodTypes.ГД,0,i1);
			}
				
				
				
				
			if(str!=null) 
			{
				if (str.IndexOf("д")==0) return new NalogPeriod(NalogPeriodTypes.ДК,i1,i2);
				if (str.IndexOf("d")==0) return new NalogPeriod(NalogPeriodTypes.ДК,i1,i2);
				if (str.IndexOf("м")==0) return new NalogPeriod(NalogPeriodTypes.МС,i1,i2);
				if (str.IndexOf("m")==0) return new NalogPeriod(NalogPeriodTypes.МС,i1,i2);
				if (str.IndexOf("к")==0) return new NalogPeriod(NalogPeriodTypes.КВ,i1,i2);
				if (str.IndexOf("q")==0) return new NalogPeriod(NalogPeriodTypes.КВ,i1,i2);
				return new NalogPeriod(NalogPeriodTypes.ГД,i1,i2);
			}
				
			if (i1<5) return new NalogPeriod(NalogPeriodTypes.КВ,i1,i2);
			if (i1<13) return new NalogPeriod(NalogPeriodTypes.МС,i1,i2);
			return new NalogPeriod(NalogPeriodTypes.ДК,i1,i2);

				
		}

		private bool IsRus
		{
			get
			{
				ContextParams contex = new ContextParams();
				return ((contex._CurrentEmployee == string.Empty || contex.CurrentEmployee._Language == "ru"));
			}
		}


		public string TextZa
		{
			get
			{
				if (isUndefined) return "";
				switch(type)
				{
					case NalogPeriodTypes.ДК: return (IsRus) ? string.Format("за {0}-ю декаду {1}г.", num, year) : string.Format("for {0} decade {1}y.", num, year);
					case NalogPeriodTypes.КВ:
					switch(num)
					{
						case 1: return (IsRus) ? string.Format("за 1-ый квартал {0}г.", year) : string.Format("for 1-st quarter {0}y.", year);
						case 2: return (IsRus) ? string.Format("за 2-ой квартал {0}г.", year) : string.Format("for 2-nd quarter {0}y.", year);
						case 3: return (IsRus) ? string.Format("за 3-ий квартал {0}г.", year) : string.Format("for 3-rd quarter {0}y.", year);
						case 4: return (IsRus) ? string.Format("за 4-ый квартал {0}г.", year) : string.Format("for 4-th quarter {0}y.", year);
					}
						break;
					case NalogPeriodTypes.МС:
					switch(num)
					{
						case 1: return (IsRus) ? string.Format("за январь {0}г.", year): string.Format("for january {0}y.", year);
						case 2: return (IsRus) ? string.Format("за февраль {0}г.", year): string.Format("for february {0}y.", year);
						case 3: return (IsRus) ? string.Format("за март {0}г.", year): string.Format("for march {0}y.", year);
						case 4: return (IsRus) ? string.Format("за апрель {0}г.", year): string.Format("for april {0}y.", year);
						case 5: return (IsRus) ? string.Format("за май {0}г.", year): string.Format("for may {0}y.", year);
						case 6: return (IsRus) ? string.Format("за июнь {0}г.", year): string.Format("for june {0}y.", year);
						case 7: return (IsRus) ? string.Format("за июль {0}г.", year): string.Format("for july {0}y.", year);
						case 8: return (IsRus) ? string.Format("за август {0}г.", year): string.Format("for august {0}y.", year);
						case 9: return (IsRus) ? string.Format("за сентябрь {0}г.", year): string.Format("for september {0}y.", year);
						case 10: return (IsRus) ? string.Format("за октябрь {0}г.", year): string.Format("for october {0}y.", year);
						case 11: return (IsRus) ? string.Format("за ноябрь {0}г.", year): string.Format("for november {0}y.", year);
						case 12: return (IsRus) ? string.Format("за декабрь {0}г.", year): string.Format("for december {0}y.", year);
					}
						break;
					case NalogPeriodTypes.ГД:
						return (IsRus) ? string.Format("за {0}г.", year) : string.Format("for {0}y.", year);
						
				}
				throw new Exception("Ошибка в налоговом периоде - " + ToString() );
			}
			
		}


		public NalogPeriod()
		{
			isUndefined=true;
		}
		public NalogPeriod(NalogPeriodTypes type,int num, int year):this()
		{
			
			if (type==NalogPeriodTypes.КВ&&(num>4||num<1)) return;
			if (type==NalogPeriodTypes.МС&&(num>12||num<1)) return;
			if (type==NalogPeriodTypes.ДК&&(num>36||num<1)) return;
			if (year>=0&&year<80) year+=2000;
			if (year>=80&&year<100) year+=1900;
			if (year<1980||year>2080) return;
				
				
			this.type=type;
			this.num=(type==NalogPeriodTypes.ГД)?0:num;
			this.year=year;
			this.isUndefined=false;
		}
	}
}

