using System;
using System.Collections.Specialized;
using System.IO;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Services.Description;
using System.Xml;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.ZVK;
using Kesco.Lib.Web.DataObjectModel.Web.Handlers;


namespace Kesco.Lib.Web.DataObjectModel.Temp
{
	public class Settings
	{
        /// <summary>
        ///     Вызвать обработчик для получения/сохранения настроек
        /// </summary>
        /// <param name="clid">Идентификатор клиентского приложения</param>
        /// <param name="command">Тип операции</param>
        /// <param name="fv">Коллекция пар названий/значений настроек</param>
        /// <returns></returns>
        protected static string InvokeHandler(int clid, SettingsCommand command, NameValueCollection fv)
        {
            var ub = new UriBuilder(HttpContext.Current.Request.Url);
            ub.Path = HttpContext.Current.Request.ApplicationPath + "/SettingsHandler.ashx";
            ub.Query = $"clid={clid}&command={command.GetHashCode()}";

            var sb = new StringBuilder();
            foreach (string key in fv)
                sb.AppendFormat("&{0}={1}", key, HttpUtility.UrlEncode(fv[key]));

            try
            {
                byte[] postData = Encoding.UTF8.GetBytes(sb.ToString().TrimStart('&'));

                var request = (HttpWebRequest)WebRequest.Create(ub.Uri);

                var authHeader = HttpContext.Current.Request.Headers["Authorization"];
                if (authHeader != null && authHeader.StartsWith("Basic"))
                    request.Headers.Add("Authorization", authHeader);
                else
                    request.Credentials = CredentialCache.DefaultCredentials;

                request.Method = "POST";
                request.ContentType = "application/x-www-form-urlencoded;charset=UTF-8";
                request.ContentLength = postData.Length;

                using (var stream = request.GetRequestStream())
                    stream.Write(postData, 0, postData.Length);

                if (command == SettingsCommand.SaveParameter || command == SettingsCommand.SaveParameters)
                    return string.Empty;

                using (var response = (HttpWebResponse)request.GetResponse())
                using (var stream = response.GetResponseStream())
                using (var reader = new StreamReader(stream))
                    return reader.ReadToEnd();
            }
            catch (Exception ex)
            {
                throw new Log.DetailedException(ex.Message, ex);
            }
        }

		public static object GetControlStateWS(int clid, string key, string WSPath)
		{
			return GetControlStateWS(clid, key, 0, WSPath);
		}

		public static object GetControlStateWS(int clid, string key, int uid, string WSPath)
        {
            var fv = new NameValueCollection {{"key", key}};
            return InvokeHandler(clid, SettingsCommand.GetParameter, fv);
		}

		public static void SaveControlStateWS(int clid, string key, int uid, string WSPath, string val)
		{
            var fv = new NameValueCollection {{"key", key}, {"value", val}};
            InvokeHandler(clid, SettingsCommand.SaveParameter, fv);
        }

		public static void SaveControlStateWS(int clid, string key, string WSPath, string val)
		{
			SaveControlStateWS(clid, key,0, WSPath, val);
		}

		public static void SaveControlStateWS(int clid, string key, string val)
		{
			SaveControlStateWS(clid,key,0,string.Empty, val);
		}

		public static string GetControlsStateWS(int clid, string keys, string WSPath)
		{
			return GetControlsStateWS(clid, keys, 0, WSPath);
		}

		public static string GetControlsStateWS(int clid, string keys, int uid, string WSPath)
		{
            var fv = new NameValueCollection {{ "keys", keys }};
            return InvokeHandler(clid, SettingsCommand.GetParameters, fv);
		}

		public static object GetControlValueWS(string ControlName, string QueryString, string WSPath)
		{
			QueryString =QueryString.Replace("%2c",",").Replace("%2d",";");
			object ret  = null;
			object val=null;
			object[] args = new object[2];
			args[1]=true;//состояние контрола - "доступен"

			args.SetValue("aaa",0);
			string pat1 = "";
			string pat = "(?:^|&)(<keyName>=([^&]{1,}))";

			pat1 = pat.Replace("<keyName>","_"+ControlName);
			Regex r = new Regex(pat1, RegexOptions.IgnoreCase);
			Match m =  r.Match(QueryString);
			if (m.Success) ret = m.Groups[2].Captures[0].ToString();

			val = GetControlStateWS(0, ControlName, WSPath);
			if (val!=null){ret = val;}

			pat1 = pat.Replace("<keyName>","clid");
			r = new Regex(pat1, RegexOptions.IgnoreCase);
			m =  r.Match(QueryString);
			if (m.Success)
			{
				val = GetControlStateWS(int.Parse(m.Groups[2].Value), ControlName, WSPath);
				if (val!=null){ret = val;}
			}

			pat1 = pat.Replace("<keyName>",ControlName);
			r = new Regex(pat1, RegexOptions.IgnoreCase);
			m =  r.Match(QueryString);
			if (m.Success) {ret = m.Groups[2].Value;args[1]=false;}

			args[0]=ret;
			ret=args;
			return ret;
		}

		public static void SaveControlValueWS(string ControlName, string QueryString, string val)
		{
			QueryString =QueryString.Replace("%2c",",").Replace("%2d",";");
			object[] args = new object[2];
			args[1]=true;//состояние контрола - "доступен"

			args.SetValue("aaa",0);
			string pat1 = "";
			string pat = "(?:^|&)(<keyName>=([^&]{1,}))";

			pat1 = pat.Replace("<keyName>","clid");
			Regex r = new Regex(pat1, RegexOptions.IgnoreCase);
			Match m =  r.Match(QueryString);
			if (m.Success)
			{
				SaveControlStateWS(int.Parse(m.Groups[2].Value), ControlName,val);
				return;
			}
			pat1 = pat.Replace("<keyName>","_"+ControlName);
			r = new Regex(pat1, RegexOptions.IgnoreCase);
			m =  r.Match(QueryString);

			SaveControlStateWS(0, ControlName, val);
		}

		public static object GetControlValue(string ControlName, string QueryString, string xmlControlsState, string xmlControlsState0)
		{
			QueryString =QueryString.Replace("%2c",",").Replace("%2d",";");
			object ret  = null;
			object val=null;
			object[] args = new object[2];
			args[1]=true;//состояние контрола - "доступен"

			args.SetValue("aaa",0);
			string pat1 = "";
			string pat = "(?:^|&)(<keyName>=([^&]{1,}))";

			pat1 = pat.Replace("<keyName>","_"+ControlName);
			Regex r = new Regex(pat1, RegexOptions.IgnoreCase);
			Match m =  r.Match(QueryString);
			if (m.Success) ret = m.Groups[2].Captures[0].ToString();

			string searchStr = "PARAMETERS/PARAMETER[@key=\""+ ControlName +"\"]";
			if  (xmlControlsState0.Length !=0)
			{
				XmlDocument xmlDoc0 = new XmlDocument();
				xmlDoc0.LoadXml(xmlControlsState0);

				XmlNode n = xmlDoc0.SelectSingleNode(searchStr);
				val = n.Attributes["value"].Value;
				if (val!=null){ret = val;}
			}

			if (xmlControlsState.Length !=0)
			{
				XmlDocument xmlDoc = new XmlDocument();
				xmlDoc.LoadXml(xmlControlsState);
				XmlNode n = xmlDoc.SelectSingleNode(searchStr);
				val = n.Attributes["value"].Value;
				//val = GetControlStateWS(int.Parse(m.Groups[2].Value), ControlName, WSPath);
				if (val!=null){ret = val;}
			}

			pat1 = pat.Replace("<keyName>",ControlName);
			r = new Regex(pat1, RegexOptions.IgnoreCase);
			m =  r.Match(QueryString);
			if (m.Success) {ret = m.Groups[2].Value;args[1]=false;}

			args[0]=ret;
			ret=args;
			return ret;
		}

	}


	[System.Web.Services.WebServiceBindingAttribute(Name="srvSoap", Namespace="http://tempuri.org/")]
	class SettingWebService : System.Web.Services.Protocols.SoapHttpClientProtocol
	{

		public SettingWebService()
		{

		}
		public SettingWebService(string WSPath)
		{
			this.Url = WSPath;
			this.Credentials = System.Net.CredentialCache.DefaultCredentials;
		}

		[System.Web.Services.Protocols.SoapDocumentMethodAttribute("http://tempuri.org/SaveParameter", RequestNamespace="http://tempuri.org/", ResponseNamespace="http://tempuri.org/", Use=System.Web.Services.Description.SoapBindingUse.Literal, ParameterStyle=System.Web.Services.Protocols.SoapParameterStyle.Wrapped)]
		public void SaveParameter(int clid, int uid, string key, string Value)
		{
			this.Invoke("SaveParameter", new object[] {
														  clid,
														  uid,
														  key,
														  Value});
		}

		[System.Web.Services.Protocols.SoapDocumentMethodAttribute("http://tempuri.org/GetParameter", RequestNamespace="http://tempuri.org/", ResponseNamespace="http://tempuri.org/", Use=System.Web.Services.Description.SoapBindingUse.Literal, ParameterStyle=System.Web.Services.Protocols.SoapParameterStyle.Wrapped)]
		public string GetParameter(int clid, int uid, string key)
		{
			object[] results = this.Invoke("GetParameter", new object[] {
																			clid,
																			uid,
																			key});
			if (results[0] == null || results[0].ToString().Length == 0)
				return null;
			else
				return ((string)(results[0]));
		}

		[System.Web.Services.Protocols.SoapDocumentMethodAttribute("http://tempuri.org/GetParameters", RequestNamespace="http://tempuri.org/", ResponseNamespace="http://tempuri.org/", Use=System.Web.Services.Description.SoapBindingUse.Literal, ParameterStyle=System.Web.Services.Protocols.SoapParameterStyle.Wrapped)]
		public string GetParameters(int clid, int uid, string keys)
		{
			object[] results = this.Invoke("GetParameters", new object[] {
																			clid,
																			uid,
																			keys});
			if (results[0] == null || results[0].ToString().Length == 0)
				return null;
			else
				return ((string)(results[0]));
		}

		[System.Web.Services.Protocols.SoapDocumentMethodAttribute("http://tempuri.org/SaveParameters", RequestNamespace="http://tempuri.org/", ResponseNamespace="http://tempuri.org/", Use=System.Web.Services.Description.SoapBindingUse.Literal, ParameterStyle=System.Web.Services.Protocols.SoapParameterStyle.Wrapped)]
		public void SaveParameters(int clid, int uid, string values)
		{
			this.Invoke("SaveParameters", new object[] {
														   clid,
														   uid,
														   values});
		}


	}
}


