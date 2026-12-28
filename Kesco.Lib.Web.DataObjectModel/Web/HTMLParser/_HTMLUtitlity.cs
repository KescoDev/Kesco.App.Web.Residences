using System;
using System.Text;
using System.Text.RegularExpressions;
using System.Collections.Specialized;
using Kesco.Lib.Web.DataObjectModel.Web.HTMLParser;

namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	/// <summary>
	/// Summary description for Main2.
	/// </summary>
	public class HtmlUtitlity
	{
		static StringCollection skipTags;
		
		static HtmlUtitlity()
		{
			skipTags = new StringCollection();
			skipTags.Add("style");
			skipTags.Add("xml");
		}

		static bool Check4Skip(HTMLparser oP,HTMLchunk oChunk)
		{
			string tagName=oChunk.sTag.ToLower();
			if(skipTags.Contains(tagName)&&!oChunk.bEndClosure)
			{
				while((oChunk=oP.ParseNext())!=null&&
					!(oChunk.sTag.ToLower()==tagName&&oChunk.oType==HTMLchunkType.CloseTag));
				
				return true;		
			}
			return false;
		}
		public static string GetSafeHtml(string sourceHtml)
		{
			
			byte[] bData=Encoding.Default.GetBytes(sourceHtml);
			

			
			HTMLparser oP=new HTMLparser();
			oP.bDecodeEntities=true;

			StringBuilder oSB=new StringBuilder();
		



			bool bEncodingSet=false;

			oP.Init(bData);

			// ok lets parse HTML and save the HTML that we view back into string
			HTMLchunk oChunk;

			// we don't want to use hashes as they would change order in which params are made
			oP.SetChunkHashMode(false);

			// we parse until returned oChunk is null indicating we reached end of parsing
			while((oChunk=oP.ParseNext())!=null)
			{
				switch(oChunk.oType)
				{
					case HTMLchunkType.OpenTag:

						//пропускаем теги xml и style
						if(Check4Skip(oP,oChunk)) break;
						if(Regex.IsMatch(oChunk.sTag,"^(style|frame|iframe|object|script|link)$",RegexOptions.IgnoreCase)) break;
						
						


						oSB.AppendFormat("<{0}",oChunk.sTag);

						PrintParams:

							if(oChunk.sTag.Length==4 && oChunk.sTag=="meta")
							{
								if(!bEncodingSet)
								{
									if(HTMLparser.HandleMetaEncoding(oP,oChunk,ref bEncodingSet))
									{
										if(bEncodingSet)
										{
											// possible Title re-encoding should happen here
										}
									}
								}
							}

						// commented out call to code that will do the job for you - long code below
						// is left to demonstrate how to access individual param values
						// Console.WriteLine(oChunk.GenerateParamsHTML());
						

						if(oChunk.bHashMode)
						{
							if(oChunk.oParams.Count>0)
							{
								foreach(string sParam in oChunk.oParams.Keys)
								{
									string sValue=oChunk.oParams[sParam].ToString();

									if(sValue.Length>0)
										oSB.AppendFormat(" {0}='{1}'",sParam,oP.ChangeToEntities(sValue));
									else
										oSB.AppendFormat(" {0}",sParam);
								}

							}
						}
						else
						{
							// this is alternative method of getting params -- it may look less convinient
							// but it saves a LOT of CPU ticks while parsing. It makes sense when you only need
							// params for a few
							if(oChunk.iParams>0)
							{
								for(int i=0; i<oChunk.iParams; i++)
								{
									// here we can use exactly the same single/double quotes as they
									// were used on params
									

									

									string sValue=oChunk.sValues[i];

									if(oChunk.bEntities)
										sValue=oP.ChangeToEntities(sValue);

								
									
									//убрали все ссылки
									string sParam=oChunk.sParams[i].ToLower();
									switch(oChunk.sTag.ToLower())
									{
										case "img":
												
											if(sParam.Equals("src"))
											{
												Match m = Regex.Match(sValue,"\\w+(\\.\\w+){0,}(\\?.*)|$",RegexOptions.IgnoreCase);
												if(!m.Success) continue;
												sValue=m.Value;
											}
											if(sParam.Equals("lowsrc")
												||sParam.Equals("dynsrc")) continue;
											break;
										case "a":
												if(sParam.Equals("href")) continue;
											break;
									}
									if(Regex.IsMatch(oChunk.sParams[i],"^id$",RegexOptions.IgnoreCase)) continue; 
									if(Regex.IsMatch(oChunk.sParams[i],"^(on|\")",RegexOptions.IgnoreCase)) continue; // \" - заплатка для <div">
									




									switch(oChunk.cParamChars[i])
									{
										case (byte)' ':
											if(oChunk.sValues[i].Length==0)
												oSB.AppendFormat(" {0}",oChunk.sParams[i]);
											else
												oSB.AppendFormat(" {0}={1}",oChunk.sParams[i],sValue);
											break;

										default:
											oSB.AppendFormat(" {0}={1}{2}{1}",oChunk.sParams[i],(char)oChunk.cParamChars[i],sValue);
											break;
									}

								}

							}

						}

						if(oChunk.bClosure && !oP.bAutoMarkClosedTagsWithParamsAsOpen)
							oSB.Append("/>");
						else
							oSB.Append(">");
						break;

						// matched close tag, ie </a>
					case HTMLchunkType.CloseTag:

						if(Regex.IsMatch(oChunk.sTag,"^(style|frame|iframe|object|script|link)$",RegexOptions.IgnoreCase)) break;
						
						
						
						if(oChunk.iParams>0)
						{
							oSB.AppendFormat("<{0}",oChunk.sTag);
							goto PrintParams;
						}
						else
						{
							if(oChunk.bEndClosure)
								oSB.AppendFormat("<{0}/>",oChunk.sTag);
							else
								oSB.AppendFormat("</{0}>",oChunk.sTag);
						}

						break;

						// NOTE: you have to call finalisation because it is not done for Scripts or comments
						// Matched data between <script></script> tags
					
						
					case HTMLchunkType.Script:
						/*
						if(!oP.bAutoKeepScripts && !oP.bKeepRawHTML)
							oP.SetRawHTML(oChunk);

						oSB.AppendFormat(oChunk.oHTML);

						if(oChunk.iParams>0)
							goto PrintParams;
						*/
						break;

						// NOTE: you have to call finalisation because it is not done for Scripts or comments
						// matched HTML comment, that's stuff between <!-- and -->
					case HTMLchunkType.Comment:
						
						/*
						if(!oP.bAutoExtractBetweenTagsOnly)
							oSB.AppendFormat("{0}",oChunk.oHTML);
						else
							oSB.AppendFormat("<!--{0}-->",oChunk.oHTML);
						break;
						*/

						// matched normal text
					case HTMLchunkType.Text:

						// skip pure whitespace that we are not really interested in
						if(oP.bCompressWhiteSpaceBeforeTag && oChunk.oHTML.Trim().Length==0)
							continue;

						oSB.AppendFormat("{0}",oChunk.bEntities ? oP.ChangeToEntities(oChunk.oHTML) : oChunk.oHTML);
						break;

				};

			}

			return oSB.ToString();
			
		}

		
	}
}
