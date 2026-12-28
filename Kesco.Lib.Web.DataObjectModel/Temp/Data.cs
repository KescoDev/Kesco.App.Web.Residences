using System;
using System.Text.RegularExpressions;


namespace Kesco.Lib.Web.DataObjectModel.Data
{
	/// <summary>
	/// Класс содержит статические переменные и функции для  унификации работы с базами данных.
	/// </summary>
	public class Data
	{
		/// <summary>
		/// Глобальная переменная, в которой должна храниться строка подключения к БД.<br/><br/>
		/// В Web приложениях должна инициализироваться в процедуре SessionOnStart или ApplicationOnStart<br/>
		/// При необходимости 2х и более подключений необходимо создать дополнительные глобальные переменные в разрабатываемом проекте
		/// </summary>
		public static string cnStr;
		//		public static string server1;
		//		public static string server2;
		//		public static string server3;

		private static string[] Сотни = new string[]{"","СТО", "ДВЕСТИ", "ТРИСТА", "ЧЕТЫРЕСТА", "ПЯТЬСОТ",
														"ШЕСТЬСОТ", "СЕМЬСОТ", "ВОСЕМЬСОТ", "ДЕВЯТЬСОТ"};
		private static string[] Десятки = new string[]{"","","ДВАДЦАТЬ", "ТРИДЦАТЬ", "СОРОК", "ПЯТЬДЕСЯТ",
														  "ШЕСТЬДЕСЯТ", "СЕМЬДЕСЯТ", "ВОСЕМЬДЕСЯТ", "ДЕВЯНОСТО"};
		private static string[] Единицы = new string[]{"","ОДИН", "ДВА", "ТРИ", "ЧЕТЫРЕ", "ПЯТЬ", "ШЕСТЬ", "СЕМЬ", "ВОСЕМЬ",
														  "ДЕВЯТЬ", "ДЕСЯТЬ", "ОДИНАДЦАТЬ", "ДВЕНАДЦАТЬ", "ТРИНАДЦАТЬ", "ЧЕТЫРНАДЦАТЬ",
														  "ПЯТНАДЦАТЬ", "ШЕСТНАДЦАТЬ", "СЕМНАДЦАТЬ", "ВОСЕМНАДЦАТЬ", "ДЕВЯТНАДЦАТЬ"};
		private static string[] Единица = new string[]{"","ОДНA", "ДВE"};


		public static object GetControlState(int clid, string key, string cnStr)
		{
			return GetControlState(clid, key, null, cnStr);
		}


		//		public static object GetControlState(int clid, string key)
		//		{
		//			System.Data.SqlClient.SqlConnection cn = new System.Data.SqlClient.SqlConnection(CnStr1);
		//			return GetControlState(clid, key, null, cn);
		//		}
		//


		public static object GetControlValue(string ControlName, string QueryString, string cnStr)
		{
			if (cnStr == "") throw new Exception("Connection = NULL");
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

			val = Data.GetControlState(0, ControlName, cnStr);
			if (val!=null){ret = val;}

			pat1 = pat.Replace("<keyName>","clid");
			r = new Regex(pat1, RegexOptions.IgnoreCase);
			m =  r.Match(QueryString);
			if (m.Success)
			{
					val = Data.GetControlState(int.Parse(m.Groups[2].Captures[0].ToString()), ControlName, cnStr);
				if (val!=null){ret = val;}
			}

			pat1 = pat.Replace("<keyName>",ControlName);
			r = new Regex(pat1, RegexOptions.IgnoreCase);
			m =  r.Match(QueryString);
			if (m.Success) {ret = m.Groups[2].Captures[0].ToString();args[1]=false;}

			args[0]=ret;
			ret=args;
			return ret;
		}


		public static object GetControlState(int clid, string key, object uid, string cnStr)
		{
			string sqlcmd = @"SELECT [Значение] FROM [Инвентаризация].[dbo].[vwНастройки]
								WHERE [КодНастройкиКлиента] = @clid AND [Параметр] = @key ";
			object rez = null;
			System.Data.SqlClient.SqlCommand cm = new System.Data.SqlClient.SqlCommand();
			cm.Connection=new System.Data.SqlClient.SqlConnection(cnStr);
			cm.CommandText = sqlcmd;
			cm.Parameters.Add("@clid", clid);
			cm.Parameters.Add("@key", key);

			try
			{
				cm.Connection.Open();
				rez = cm.ExecuteScalar();
			}
			catch( Exception ex )
			{
				throw new Kesco.Lib.Log.DetailedException( ex.Message, ex, cm );
			}
			finally
			{
				cm.Connection.Close();
			}
			return rez;
		}


		public static string[] CheckSQLParametrs(string sql)
		{
			string txt = "";
			int start = 0;
			int end = 0;
			System.Collections.ArrayList al = new System.Collections.ArrayList();
			while (sql.IndexOf("@",start) > 0)
			{
				start = sql.IndexOf("@", start)+1;
				end = sql.IndexOfAny(new char[]{' ', ')', '(', ',', ';', '\n'},start);
				if (end == -1) end = sql.Length;
				txt = sql.Substring(start, end - start);
				if (!al.Contains(txt))
					al.Add(txt);
				start = end;
			}

			return (string[])al.ToArray(typeof(string));
		}


		/// <summary>
		/// Возвращает строку подключения к SQL с Windows авторизацией и БД по умолчанию
		/// </summary>
		/// <param name="server"></param>
		/// <returns></returns>
		public static string ConnectionString(string server)
		{
			return "integrated security=SSPI;Current Language=Russian;data source=" + server + ";";
		}
		/// <summary>
		/// Возвращает строку подключения к SQL с Windows авторизацией и БД по умолчанию
		/// </summary>
		/// <param name="server"></param>
		/// <returns></returns>
		public static string ConnectionString(string server,string catalog)
		{
			return ConnectionString(server) + "initial catalog=" + catalog+  ";";
		}


		//В этом модуле находятся функции для формирования SQL запросов

		/// <summary>
		/// Составляет WHERE условие для запроса по всем словам из введёной фразы<br/><br/>
		///  фраза: "Ива Петр"<br/>
		///  условие: поле like '%Ива%' and  поле like '%Петр%'<br/>
		/// </summary>
		/// <param name="Field"></param>
		/// <param name="Text"></param>
		/// <returns></returns>
		public static string LikeOf(string Field, string Text)
		{
			return LikeOf(Field,Text,false);
		}
		/// <summary>
		/// Составляет WHERE условие для запроса по всем словам или одному из слов из введёной фразы
		///
		/// </summary>
		/// <param name="Field">название столбца таблицы, по которому надо производить поиск</param>
		/// <param name="Text">искомый текст</param>
		/// <param name="UseOr">по умолчанию ищется вхождение всех слов (AND)в текст если передать <i>false</i>, то
		/// будут выбраны все записи где есть хотя-бы одно из слов (OR)
		/// </param>
		/// <returns></returns>
		public static string LikeOf(string Field, string Text, bool UseOr)
		{

			string ret="";
			string[] words = Text.Trim().Split(' ');
			for(int i = 0;i<words.Length;i++)
				ret+=Field+" like '%"+words[i]+"%'" + (((i+1)<words.Length)?" " + (UseOr?"Or": "And") + " ":"");

			return  ret;
		}

		/// <summary>
		///
		/// Функция реализованна в классе <seealso cref="Data"/>, там же реализована функция <seealso cref="СуммаПрописью"/>
		/// </summary>
		/// <param name="c"></param>
		/// <returns>строка в формате бух. документов (например, платежного поручения)<br/>
		/// 1234.0 -> 1234=<br/>
		/// 1234.2 -> 1234-20<br/></returns>
		public static  string СуммаЧислом(decimal c)
		{
			string s =  c.ToString("0.00");

			if (s.Substring(s.Length - 2) == "00")
				s = s.Substring(0,s.Length-3) + "=";
			else
				s = s.Substring(0,s.Length-3) + "-" +s.Substring(s.Length - 2);
			return s;

		}
		/// <summary>
		/// По переданному числу, возвращает число прописью..<br/><br/><seealso cref="СуммаЧислом"/><seealso cref="Data"/>
		/// </summary>
		/// <param name="c"></param>
		/// <returns></returns><example>Пример....</example>
		public static  string СуммаПрописью(decimal c)
		{

			Decimal s =  c;
			String rez = "";
			Int32 i;

			if (Math.Abs(s)< System.Convert.ToDecimal( 0.5))
				return "Ноль рублей";

			if (s < 0)
			{
				rez = " Минус";
				s= -s;
			}

			if (s >= 1000000000000)
			{
				rez +=  Number3((Int32)(s / 1000000000000), false, "ТРИЛЛИАРД", "ТРИЛЛИАРДА", "ТРИЛЛИАРДОВ");
				s -= ((Int32)(s / 1000000000000)) * (Decimal)1000000000000.0;
			}

			if (s >= 1000000000)
			{
				rez += Number3((Int32)(s / (Decimal)1000000000.0), false, "МИЛЛИАРД", "МИЛЛИАРДА", "МИЛЛИАРДОВ");
				s -= ((Int32)(s / (Decimal)1000000000.0)) * (Decimal)1000000000.0;
			}
			if (s >= 1000000)
			{
				rez += Number3((Int32)(s / (Decimal)1000000.0), false, "МИЛЛИОН", "МИЛЛИОНА", "МИЛЛИОНОВ");
				s -= ((Int32)(s / (Decimal)1000000.0)) * (Decimal)1000000.0;
			}
			if (s >= 1000)
			{
				rez += Number3((Int32)(s / (Decimal)1000.0), true, "ТЫСЯЧА", "ТЫСЯЧИ", "ТЫСЯЧ");
				s -= ((Int32)(s / (Decimal)1000.0)) * (Decimal)1000.0;
			}

			rez += Number3((Int32)s, false, "РУБЛЬ", "РУБЛЯ", "РУБЛЕЙ");

			i = (Int32)(s * 100) % 100;
			if ((s * 100) % 100 > 0)
			{
				rez += " " + ((Int32)((s * 100) % 100)).ToString("00") + " ";
				if (i >= 20)
					i = i % 10;
				else
				{
					if (i >= 5)
					{
						rez += "КОПЕЕК";
						rez = rez.Substring(1,1) +  rez.Substring(2).ToLower();
						return rez;
					}
				}

				if (i == 1)
					rez += "КОПЕЙКА";
				else
				{
					if (i >= 2 && i <= 4)
						rez += "КОПЕЙКИ";
					else
						rez += "КОПЕЕК";
				}
			}


			rez = rez.Substring(1,1) +  rez.Substring(2).ToLower();

			return rez;
		}

		private static string Number3(Int32 i,Boolean Rod, String Form1, String Form2, String Form5)
		{
			String str = "";

			if (i >= 100)
			{
				str = str + " " + Сотни[(i / 100)];
				i = i % 100;
			}
			if (i >= 20)
			{
				str = str + " " + Десятки[(i / 10)];
				i = i % 10;
			}
			if (i > 0)
				if (Rod && i <= 2)
					str = str + " " + Единица[i];
				else
					str = str + " " + Единицы[i];


			if (i == 1)
				str += " " + Form1;
			else
			{
				if (i < 5)
					str += " " + Form2;
				else
					str += " " + Form5;
			}
		
			return str;
		}


		/*
		
		Private Sub Number3(ByRef Rez As String, ByVal i As Integer, ByVal Rod As Boolean, ByVal Form1 As String, ByVal Form2 As String, ByVal Form5 As String)

		If i >= 100 Then
			Rez = Rez & " " & Choose(Int(i / 100), "СТО", "ДВЕСТИ", "ТРИСТА", "ЧЕТЫРЕСТА", "ПЯТЬСОТ", _
													"ШЕСТЬСОТ", "СЕМЬСОТ", "ВОСЕМЬСОТ", "ДЕВЯТЬСОТ")
			i = i Mod 100
		End If
		If i >= 20 Then
			Rez = Rez & " " & Choose(Int(i / 10) - 1, "ДВАДЦАТЬ", "ТРИДЦАТЬ", "СОРОК", "ПЯТЬДЕСЯТ", _
												"ШЕСТЬДЕСЯТ", "СЕМЬДЕСЯТ", "ВОСЕМЬДЕСЯТ", "ДЕВЯНОСТО")
			i = i Mod 10
		End If
		If i > 0 Then
			If Rod And i <= 2 Then
				Rez = Rez & " " & Choose(i, "ОДНA", "ДВE")
			Else
				Rez = Rez & " " & Choose(i, "ОДИН", "ДВА", "ТРИ", "ЧЕТЫРЕ", "ПЯТЬ", "ШЕСТЬ", "СЕМЬ", "ВОСЕМЬ", _
						"ДЕВЯТЬ", "ДЕСЯТЬ", "ОДИНАДЦАТЬ", "ДВЕНАДЦАТЬ", "ТРИНАДЦАТЬ", "ЧЕТЫРНАДЦАТЬ", _
						"ПЯТНАДЦАТЬ", "ШЕСТНАДЦАТЬ", "СЕМНАДЦАТЬ", "ВОСЕМНАДЦАТЬ", "ДЕВЯТНАДЦАТЬ")
			End If


			If i = 1 Then
				Rez = Rez & " " & Form1
			ElseIf i < 5 Then
				Rez = Rez & " " & Form2
			Else
				Rez = Rez & " " & Form5
			End If
		Else
			Rez = Rez & " " & Form5
		End If

	End Sub
		

		Function СуммаПрописью(ByVal Сумма As Decimal) As String
		Dim s As Decimal
		Dim Rez As String
		Dim i As Integer

		s = Сумма
		If Math.Abs(s) < 0.5 Then СуммаПрописью = "Ноль рублей" : Exit Function

		If s < 0 Then Rez = " МИНУС" : s = -s

		If s >= 1000000000000.0# Then
			Number3(Rez, Int(s / 1000000000000.0#), False, "ТРИЛЛИАРД", "ТРИЛЛИАРДА", "ТРИЛЛИАРДОВ")
			s = s - Int(s / 1000000000000.0#) * 1000000000000.0#
		End If
		If s >= 1000000000.0# Then
			Number3(Rez, Int(s / 1000000000.0#), False, "МИЛЛИАРД", "МИЛЛИАРДА", "МИЛЛИАРДОВ")
			s = s - Int(s / 1000000000.0#) * 1000000000.0#
		End If
		If s >= 1000000.0# Then
			Number3(Rez, Int(s / 1000000.0#), False, "МИЛЛИОН", "МИЛЛИОНА", "МИЛЛИОНОВ")
			s = s - Int(s / 1000000.0#) * 1000000.0#
		End If
		If s >= 1000.0# Then
			Number3(Rez, Int(s / 1000.0#), True, "ТЫСЯЧА", "ТЫСЯЧИ", "ТЫСЯЧ")
			s = s - Int(s / 1000.0#) * 1000.0#
		End If

		Number3(Rez, Fix(s), False, "РУБЛЬ", "РУБЛЯ", "РУБЛЕЙ")

		i = (s * 100) Mod 100
		If (s * 100) Mod 100 > 0 Then
			Rez = Rez & " " & CType((s * 100) Mod 100, Integer).ToString("00") & " "
			If i >= 20 Then
				i = i Mod 10
			Else
				If i >= 5 Then
					Rez = Rez & "КОПЕЕК"
					GoTo ll6
				End If
			End If
			If i = 1 Then
				Rez = Rez & "КОПЕЙКА"
			Else
				If i >= 2 And i <= 4 Then
					Rez = Rez & "КОПЕЙКИ"
				Else
					Rez = Rez & "КОПЕЕК"
				End If
			End If
		End If
ll6:
		СуммаПрописью = Mid$(Rez, 2, 1) & LCase$(Mid$(Rez, 3))
	End Function

	Function СуммаЧислом(ByVal c As Double) As String
		СуммаЧислом = Format(c, "0.00")
		If Right$(СуммаЧислом, 2) = "00" Then
			СуммаЧислом = Left$(СуммаЧислом, Len(СуммаЧислом) - 3) & "="
		Else
			СуммаЧислом = Left$(СуммаЧислом, Len(СуммаЧислом) - 3) & "-" & Right$(СуммаЧислом, 2)
		End If
	End Function

	

		
		 */


		/*
		While p
			LikeOf = IIf(LikeOf = "", "", LikeOf & " " & w & " ") & It & " Like '%" & Left$(t, p - 1) & "%'"
		t = Trim$(Mid$(t, p)) : p = InStr(t, " ")
		End While


		End Function


			Function СуммаЧислом(ByVal c As Double) As String
														СуммаЧислом = Format(c, "0.00")
		If Right$(СуммаЧислом, 2) = "00" Then
											 СуммаЧислом = Left$(СуммаЧислом, Len(СуммаЧислом) - 3) & "="
		Else
			СуммаЧислом = Left$(СуммаЧислом, Len(СуммаЧислом) - 3) & "-" & Right$(СуммаЧислом, 2)
		End If
			End Function

				Private Sub Number3(ByRef Rez As String, ByVal i As Integer, ByVal Rod As Boolean, ByVal Form1 As String, ByVal Form2 As String, ByVal Form5 As String)

		If i >= 100 Then
						Rez = Rez & " " & Choose(Int(i / 100), "СТО", "ДВЕСТИ", "ТРИСТА", "ЧЕТЫРЕСТА", "ПЯТЬСОТ", _
						"ШЕСТЬСОТ", "СЕМЬСОТ", "ВОСЕМЬСОТ", "ДЕВЯТЬСОТ")
		i = i Mod 100
		End If
			If i >= 20 Then
						   Rez = Rez & " " & Choose(Int(i / 10) - 1, "ДВАДЦАТЬ", "ТРИДЦАТЬ", "СОРОК", "ПЯТЬДЕСЯТ", _
						   "ШЕСТЬДЕСЯТ", "СЕМЬДЕСЯТ", "ВОСЕМЬДЕСЯТ", "ДЕВЯНОСТО")
		i = i Mod 10
		End If
			If i > 0 Then
						 If Rod And i <= 2 Then
											   Rez = Rez & " " & Choose(i, "ОДНA", "ДВE")
											   Else
												   Rez = Rez & " " & Choose(i, "ОДИН", "ДВА", "ТРИ", "ЧЕТЫРЕ", "ПЯТЬ", "ШЕСТЬ", "СЕМЬ", "ВОСЕМЬ", _
												   "ДЕВЯТЬ", "ДЕСЯТЬ", "ОДИНАДЦАТЬ", "ДВЕНАДЦАТЬ", "ТРИНАДЦАТЬ", "ЧЕТЫРНАДЦАТЬ", _
																																	 "ПЯТНАДЦАТЬ", "ШЕСТНАДЦАТЬ", "СЕМНАДЦАТЬ", "ВОСЕМНАДЦАТЬ", "ДЕВЯТНАДЦАТЬ")
		End If


			If i = 1 Then
						 Rez = Rez & " " & Form1
						 ElseIf i < 5 Then
										  Rez = Rez & " " & Form2
										  Else
											  Rez = Rez & " " & Form5
											  End If
												  Else
													  Rez = Rez & " " & Form5
													  End If

														  End Sub
															  Function СуммаПрописью(ByVal Сумма As Decimal) As String
																												 Dim s As Decimal
																														   Dim Rez As String
																																	   Dim i As Integer

																																				 s = Сумма
																																						 If Math.Abs(s) < 0.5 Then СуммаПрописью = "Ноль рублей" : Exit Function

																																																					   If s < 0 Then Rez = " МИНУС" : s = -s

																																																															   If s >= 1000000000000.0# Then
		Number3(Rez, Int(s / 1000000000000.0#), False, "ТРИЛЛИАРД", "ТРИЛЛИАРДА", "ТРИЛЛИАРДОВ")
		s = s - Int(s / 1000000000000.0#) * 1000000000000.0#
		End If
			If s >= 1000000000.0# Then
		Number3(Rez, Int(s / 1000000000.0#), False, "МИЛЛИАРД", "МИЛЛИАРДА", "МИЛЛИАРДОВ")
		s = s - Int(s / 1000000000.0#) * 1000000000.0#
		End If
			If s >= 1000000.0# Then
		Number3(Rez, Int(s / 1000000.0#), False, "МИЛЛИОН", "МИЛЛИОНА", "МИЛЛИОНОВ")
		s = s - Int(s / 1000000.0#) * 1000000.0#
		End If
			If s >= 1000.0# Then
		Number3(Rez, Int(s / 1000.0#), True, "ТЫСЯЧА", "ТЫСЯЧИ", "ТЫСЯЧ")
		s = s - Int(s / 1000.0#) * 1000.0#
		End If

			Number3(Rez, Fix(s), False, "РУБЛЬ", "РУБЛЯ", "РУБЛЕЙ")

		i = (s * 100) Mod 100
		If (s * 100) Mod 100 > 0 Then
									 Rez = Rez & " " & CType((s * 100) Mod 100, Integer).ToString("00") & " "
		If i >= 20 Then
					   i = i Mod 10
		Else
			If i >= 5 Then
						  Rez = Rez & "КОПЕЕК"
						  GoTo ll6
							  End If
								  End If
									  If i = 1 Then
												   Rez = Rez & "КОПЕЙКА"
												   Else
													   If i >= 2 And i <= 4 Then
																				Rez = Rez & "КОПЕЙКИ"
																				Else
																					Rez = Rez & "КОПЕЕК"
																					End If
																						End If
																							End If
																								ll6:
		СуммаПрописью = Mid$(Rez, 2, 1) & LCase$(Mid$(Rez, 3))
		End Function


			public Data()
			{
				//
				// TODO: Add constructor logic here
				//
			}*/
	}

}


