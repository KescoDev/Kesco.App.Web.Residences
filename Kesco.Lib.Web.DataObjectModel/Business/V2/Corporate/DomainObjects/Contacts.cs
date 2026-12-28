using System;
using System.Data;
using System.Data.SqlClient;
using Kesco.Lib.Log;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Corporate
{
	public class Contacts
	{
		public static DataSet getContactsData(string id)
		{
			DataSet ds = new DataSet();
			SqlCommand cm = new SqlCommand( "sp_КонтактыСотрудника", new SqlConnection(Kesco.Lib.Web.Config.Settings.DS_user) );
			cm.CommandType = CommandType.StoredProcedure;
			cm.Parameters.Add("@КодСотрудника", id);
			SqlDataAdapter da = new SqlDataAdapter(cm);
			try
			{
				da.Fill(ds);
			}
			catch(Exception ex)
			{
				throw new DetailedException( ex.Message, ex, cm );
			}

			return ds;
		}


		public static string renderContent(string id, bool wnd)
		{
			DataSet ds = new DataSet();
			string _ret = "";
			
			ds = getContactsData(id);

			if (ds==null || ds.Tables[1].Rows.Count + ds.Tables[0].Rows.Count==0) return "";

			string tmp = "<TR title='{1}' onmouseover=\"javascript:this.style.cursor='hand'\" name='cnt' onclick=\"document.all('popup').innerHTML=''; Kesco.windowOpen('{2}','_blank', null, 'contacts');\"><TD align=center><img align=center src='{0}' name='cnt'></TD><TD><a style='vertical-align:middle' title='{1}' href=\"#\" name='cnt'  >{3}</a></TD></TR>";
			foreach(DataRow r in ds.Tables[1].Rows)
			{
				switch((int)r["type"])
				{
					case 20:case 21:case 22:case 0: // Телефоны
						string query = "";
						if (DBNull.Value.Equals(r[0]))
							query = "dialnumber="+r[2].ToString();
						else
							query = "cid="+r[0].ToString();
						_ret += string.Format(tmp,Kesco.Lib.Web.Config.Settings.styles+"call.gif", "Позвонить ("+ r["ТипТелефонныхНомеров"].ToString()+")", Kesco.Lib.Web.Config.Settings.dialer_form + "?"+ query, r[1].ToString());
						break;
					case 40: //e-mail
						_ret += string.Format("<TR onmouseover=\"javascript:this.style.cursor='hand'\"><TD align=center><img name='cnt'  src='{1}mail.gif'></TD><TD><a name='cnt' style='vertical-align:middle' title='Написать e-mail' href=\"#\" onclick=\"document.all('popup').innerHTML=''; Kesco.windowOpen('http://mail/exchange/?cmd=new&mailtoaddr={0}', '_blank');\">{0}</a></TD></TR>", r[1].ToString(),Kesco.Lib.Web.Config.Settings.styles);
						break;
					default:
						break;
				}
			}

			if (ds.Tables[0].Rows.Count>0)
				if (!(DBNull.Value.Equals(ds.Tables[0].Rows[0]["login"])|| ds.Tables[0].Rows[0]["login"].ToString().Equals("")||ds.Tables[0].Rows[0]["email"].ToString().Equals("")))
				{
					_ret += "<TR onmouseover=\"javascript:this.style.cursor='hand'\"><TD align=center><img name='cnt'  src='{1}mail.gif'></TD><TD><a name='cnt' style='vertical-align:middle' title='Написать e-mail' href=\"#\" onclick=\"document.all('popup').innerHTML=''; Kesco.windowOpen('http://mail/exchange/?cmd=new&mailtoaddr={0}', '_blank');\">{0}</a></TD></TR>";
					_ret += "<TR onmouseover=\"javascript:this.style.cursor='hand'\" name='cnt' onclick=\"sendMessage('{0}');\"><TD align=center><img name='cnt' src='{1}messenger.gif' ></TD><TD><a name='cnt' style='vertical-align:middle' title='Написать сообщение' href=\"javascript:sendMessage('{0}');\">Написать сообщение</a></TD></TR>";
					_ret = string.Format(_ret,ds.Tables[0].Rows[0]["email"].ToString(),Kesco.Lib.Web.Config.Settings.styles, ds.Tables[0].Rows[0]["Фамилия"]+"[SMTP:"+ds.Tables[0].Rows[0]["login"]+"@"+Kesco.Lib.Web.Config.Settings.domain+"]");
				}

			string closeHandler = "document.all('popup').innerHTML='';";
			if (wnd) closeHandler = "window.opener=this;window.close();";
			if (_ret.Length>0) _ret = string.Format("<TABLE id=contacts style='margin-top:-15px;width:250px'> <TR><TD width=20px></TD><TD align=right></TD></TR>",closeHandler) +_ret;
			if (_ret.Length>0) _ret += "</TABLE>";

			return _ret;
		}


		public static string scripts = @"<script language=javascript>
<!--
		function sendMessage(eMail)
		{
			var obj=new ActiveXObject('Messenger.MessengerApp');
			if(obj) obj.LaunchIMUI(eMail);
		}
		//-->
		</script>";

	}
}
