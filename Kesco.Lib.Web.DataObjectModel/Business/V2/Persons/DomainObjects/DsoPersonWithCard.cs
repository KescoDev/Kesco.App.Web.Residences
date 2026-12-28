using System;
using System.Data;
using System.Text.RegularExpressions;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Persons
{
	public class DsoPersonWithCard:DsoPerson
	{
		DateTime date = DateTime.Today; //дата карточки
		
		public DateTime Date
		{
			get{return date;}
			set{date=value;}
		}
		

		




		public bool HasCard(DataRow row)
		{
			if(GetPersonType(row)==PersonTypes.JP)	return !row.IsNull("КодКарточкиЮрЛица");
			else return !row.IsNull("КодКарточкиФизЛица");

		}
		public bool HasShortNameLat(DataRow row)
		{
			return GetShortNameLat(row).Length>0;
		}
		public bool HasShortNameRus(DataRow row)
		{
			return GetShortNameRus(row).Length>0;
		}
		public bool HasKPP(DataRow row)
		{
			return GetKPP(row).Length>0;
		}
		public bool HasAddressRus(DataRow row)
		{
			return GetAddressRus(row).Length>0;
		}
		public bool HasAddressLat(DataRow row)
		{
			return GetAddressLat(row).Length>0;
		}



		public string GetShortNameLat(DataRow row)
		{
			if(GetPersonType(row)==PersonTypes.JP)
				return 	row.IsNull("КраткоеНазваниеЛат")?"":(string)row["КраткоеНазваниеЛат"];
			else
				return 
					Regex.Replace(
					Regex.Replace(
					(row.IsNull("ФамилияЛат")?"":(string)row["ФамилияЛат"])+" "+
					(row.IsNull("ИмяЛат")?"":(string)row["ИмяЛат"])+" "+
					(row.IsNull("ОтчествоЛат")?"":(string)row["ОтчествоЛат"])
					,"[ ]+"," ")
					,"^ | $","");
		}
		public string GetShortNameRus(DataRow row)
		{
			if(GetPersonType(row)==PersonTypes.JP)
				return 	row.IsNull("КраткоеНазваниеРус")?"":(string)row["КраткоеНазваниеРус"];
			else
				return 
					Regex.Replace(
					Regex.Replace(
					(row.IsNull("ФамилияРус")?"":(string)row["ФамилияРус"])+" "+
					(row.IsNull("ИмяРус")?"":(string)row["ИмяРус"])+" "+
					(row.IsNull("ОтчествоРус")?"":(string)row["ОтчествоРус"])
					,"[ ]+"," ")
					,"$ | ^","");
		}

		
		public string GetAddressRus(DataRow row)
		{
			if(GetPersonType(row)==PersonTypes.JP)
				return row.IsNull("АдресЮридический1")?"":(string)row["АдресЮридический1"];
			else
				return row.IsNull("АдресЮридический")?"":(string)row["АдресЮридический"];
		}
		public string GetAddressLat(DataRow row)
		{
			if(GetPersonType(row)==PersonTypes.JP)
				return row.IsNull("АдресЮридическийЛат1")?"":(string)row["АдресЮридическийЛат1"];
			else
				return row.IsNull("АдресЮридическийЛат")?"":(string)row["АдресЮридическийЛат"];
		}
		public string GetKPP(DataRow row)
		{
			if(GetPersonType(row)==PersonTypes.JP)
				return row.IsNull("КПП1")?"":(string)row["КПП1"];
			else 
				return row.IsNull("КПП")?"":(string)row["КПП"];
		}
		
		
		
		
		protected override void RenderSqlSelectClause()
		{
			w.Write("SELECT");
			if(maxRecords>0) w.Write(" TOP {0}",startRecord+maxRecords);
			
			w.Write(@"			
T0.*, vwКарточкиФизЛиц.*, vwКарточкиЮрЛиц.*
FROM vwЛица T0 (nolock)
LEFT OUTER JOIN vwКарточкиФизЛиц (nolock)
	ON T0.КодЛица = vwКарточкиФизЛиц.КодЛица AND vwКарточкиФизЛиц.От<='{0}' AND vwКарточкиФизЛиц.До>'{0}'
LEFT OUTER JOIN vwКарточкиЮрЛиц (nolock)
	ON T0.КодЛица = vwКарточкиЮрЛиц.КодЛица AND vwКарточкиЮрЛиц.От<='{0}' AND vwКарточкиЮрЛиц.До>'{0}'
			",date.ToString("yyyyMMdd"));
		}






		public DsoPersonWithCard()
		{
			
		}
	}

	public class DsoOrgList:DsoPerson
	{
		protected string userID;
		public string UserID
		{
			get
			{
				return userID;
			}
			set
			{
				userID = value;
			}
		}

		protected override void RenderSqlSelectClause()
		{
			System.Text.StringBuilder builder = new System.Text.StringBuilder();

			builder.Append("SELECT");
			if(maxRecords>0) 
				builder.Append(string.Format(" TOP {0} ",startRecord+maxRecords));
			
			builder.Append("[Справочники]..[vwЛица].* ");
			builder.Append("FROM [Справочники]..[vwЛица] (nolock) INNER JOIN [Справочники]..[Лица_Сотрудники] (nolock) ");
			builder.Append("ON [Справочники]..[vwЛица].[КодЛица] = [Справочники]..[Лица_Сотрудники].[КодЛица] ");
			builder.Append(string.Format("WHERE [Справочники]..[Лица_Сотрудники].[КодСотрудника] = {0}", userID));

			w.Write(builder.ToString());
		}

		public DsoOrgList()
		{
		}
	}
}
