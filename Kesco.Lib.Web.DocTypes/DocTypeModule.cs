using System.Data;
using System.Reflection;
using Kesco.Lib.Web.Config;
using Kesco.Lib.Web.DBManager;

namespace Kesco.Lib.Web.DocTypes
{
    public class DocTypeModule : DBModule
    {
        public static FillDocument DSFill;

        public DocTypeModule()
            : base(Settings.DS_document)
        {
            DatasetActivator();
        }

        public DocTypeModule(string connectionString) : base(connectionString)
        {
            DatasetActivator();
        }

        private void DatasetActivator()
        {
            DSFill = new FillDocument();
            var fileName = "Kesco.Lib.Web.DocTypes.FillDocumentConfig.xml";
            var assembly = Assembly.GetExecutingAssembly();
            var stream = assembly.GetManifestResourceStream(fileName);
            DSFill.ReadXml(stream, XmlReadMode.InferSchema);
        }
    }
}