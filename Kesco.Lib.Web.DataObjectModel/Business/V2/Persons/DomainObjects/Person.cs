using System;
using System.Data;

using V2=Kesco.Lib.Web.DataObjectModel.Business.V2;




#if !CLEAR

namespace Kesco.Business.V2.Persons
{
	/// <summary>
	/// Summary description for Person.
	/// </summary>
	public class Person:V2.BaseEE
	{
		
		
		protected override void AttachRowInContext(ref DataRow row)
		{
			row=context.Persons.Лица.FindByКодЛица(ID);
			if (row==null) Kesco.Lib.Web.DataObjectModel.Env.Persons.FillЛицаByID(context.Persons.Лица,ID);
			row=context.Persons.Лица.FindByКодЛица(ID);
			if (row==null) throw new Exception("Лицо с кодом "+ID+" не найдено");
		}
		
		public string Name
		{
			get
			{
				return Row.IsNull("Кличка")?"":(string)Row["Кличка"];
			}
		}

		
		public bool IsChecked
		{
			get{ return ((byte)1).Equals(Row["Проверено"]);}
		}
		

		public object TypeV3Value
		{
			get{return Row["ТипЛица"];}
		}

		public int Type
		{
			get
			{
				if (Row.IsNull("ТипЛица")) throw new Exception("Не указан тип лица");
				return int.Parse(Row["ТипЛица"].ToString());
			}
		}


		public object INNV3Value
		{
			get{return Row["ИНН"];}
		}

		public string INN
		{
			get
			{
				return Row.IsNull("ИНН")?"":(string)Row["ИНН"];
			}
		}

		public object OKPOV3Value
		{
			get{return Row["ОКПО"];}
		}

		public string OKPO
		{
			get
			{
				return Row.IsNull("ОКПО")?"":(string)Row["ОКПО"];
			}
		}

		public object AreaV3Value
		{
			get{return Row["КодТерритории"];}
		}

		public object BIKV3Value
		{
			get{return Row["БИК"];}
		}
		public string BIK
		{
			get
			{
				return Row.IsNull("БИК")?"":(string)Row["БИК"];
			}
		}

		public object SWIFTV3Value
		{
			get{return Row["SWIFT"];}
		}
		
		public string SWIFT
		{
			get
			{
				return Row.IsNull("SWIFT")?"":(string)Row["SWIFT"];
			}
		}
		public object KSV3Value
		{
			get{return Row["КорСчет"];}
		}

		public string KS
		{
			get
			{
				return Row.IsNull("КорСчет")?"":(string)Row["КорСчет"];
			}
		}
		
		bool IsEmptyString(string columnName)
		{
			return Row.IsNull(columnName)||Row[columnName].Equals(string.Empty);
		}
		public bool HasINN
		{
			get
			{
				return !IsEmptyString("ИНН");
			}
		}
		
		
		public bool HasBIK
		{
			get
			{
				return !IsEmptyString("БИК");
			}
		}
		public bool HasKS
		{
			get
			{
				return !IsEmptyString("КорСчет");
			}
		}
		public bool HasSWIFT
		{
			get
			{
				return !IsEmptyString("SWIFT");
			}
		}

		
		public Kesco.Lib.Web.Corporate.Employee GetEmployee()
		{
			DataView dv = new DataView(context.Corporate.Сотрудники);
			dv.RowFilter="КодЛица="+ID;
			if (dv.Count==0) Kesco.Lib.Web.DataObjectModel.Env.Corporate.FillСотрудникиByКодЛица(context.Corporate.Сотрудники,ID);
			
			if (dv.Count==0) return null;
			if (dv.Count>1) throw new Exception(string.Format("КодЛица ({0}) в таблице сотрудники не уникален.",ID));
			return new Kesco.Lib.Web.Corporate.Employee(dv[0].Row["КодСотрудника"].ToString());
		}
		
		public V2.Persons.Card GetCard(DateTime dt)
		{
			DataView dvJ = new DataView(context.Persons.КарточкиЮрЛиц);
			DataView dvN = new DataView(context.Persons.КарточкиФизЛиц);
			dvJ.RowFilter = "КодЛица="+ID;
			dvN.RowFilter = "КодЛица="+ID;
			if (dvJ.Count==0&&dvN.Count==0)
			{
				Kesco.Lib.Web.DataObjectModel.Env.Persons.FillКарточкиЮрЛицByPersonID(context.Persons.КарточкиЮрЛиц,ID);
				Kesco.Lib.Web.DataObjectModel.Env.Persons.FillКарточкиФизЛицByPersonID(context.Persons.КарточкиФизЛиц,ID);
			}
			dvJ.RowFilter+=string.Format(" AND От<='{0}' AND До>'{0}'",dt.ToString("dd.MM.yyyy"));
			dvN.RowFilter+=string.Format(" AND От<='{0}' AND До>'{0}'",dt.ToString("dd.MM.yyyy"));
			
			if (dvJ.Count==0&&dvN.Count==0)
				return null;
			if (dvJ.Count==1&&dvN.Count==0)
				return new V2.Persons.CardJ(context,(int)dvJ[0].Row["КодКарточкиЮрЛица"]);
			if (dvJ.Count==0&&dvN.Count==1)
				return new V2.Persons.CardN(context,(int)dvN[0].Row["КодКарточкиФизЛица"]);
			
			throw new Exception(
				string.Format("У одного лица обнаружено более одной карточки (физ:{0}, юр:{1}) на {2}",dvN.Count,dvJ.Count,dt));
		}
		

		public Person(V2.Context context, int id):base(context,id)
		{
		
		}
	}
}


#endif