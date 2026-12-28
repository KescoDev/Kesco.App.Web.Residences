using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Services.Protocols;
namespace Kesco.Lib.Web.DataObjectModel.Web
{
	/// <summary>
	/// Класс необходим для веб-сервисов, производит коррекцию сообщения об ошибке
	/// при работе стандартных web сервисов
	/// </summary>
	public class MySoapExtension:SoapExtension
	{
		private Stream oldStream = null;
		private Stream newStream = null;
	
		public override object GetInitializer(Type serviceType)
		{
			// TODO:  Add MySoapExtension.GetInitializer implementation
			return null;
		}
	
		public override object GetInitializer(System.Web.Services.Protocols.LogicalMethodInfo methodInfo, System.Web.Services.Protocols.SoapExtensionAttribute attribute)
		{
			// TODO:  Add MySoapExtension.GetInitializer implementation
			return null;
		}
	
		public override void Initialize(object initializer)
		{
			//mstrName = ((MySoapExtentionAttribute)initializer).Name;
			// TODO:  Add MySoapExtension.Initialize implementation
		}
	
		public override System.IO.Stream ChainStream(System.IO.Stream stream)
		{
			oldStream = stream;
			newStream = new MemoryStream();
			return newStream;
		}
		byte[] B = new byte[1000000];
		public override void ProcessMessage(System.Web.Services.Protocols.SoapMessage message)
		{
			int n;
			switch(message.Stage)
			{
				case SoapMessageStage.BeforeDeserialize:
					n=oldStream.Read(B,0,B.Length);
					newStream.Write(B,0,n);
					newStream.Seek(0,SeekOrigin.Begin);
					break;
			
				case SoapMessageStage.AfterSerialize:
			
					newStream.Seek(0,SeekOrigin.Begin);
					n=newStream.Read(B,0,B.Length);

					if (message.Exception!=null) 
					{
						string s = Encoding.Default.GetString(B,0,n);
						s=Regex.Replace(s,"<faultstring>[^<]+</faultstring>","<faultstring>"+message.Exception.InnerException.Message+"</faultstring>");
						n=Encoding.UTF8.GetBytes(s,0,s.Length,B,0);
					}
					oldStream.Write(B,0,n);
					break;
			}
		}
	}
}