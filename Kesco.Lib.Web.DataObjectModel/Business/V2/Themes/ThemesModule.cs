using Kesco.Lib.Web.Config;
using Kesco.Lib.Web.DBManager;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Themes
{
    /// <summary>
    /// </summary>
    public class ThemesModule : DBModule
    {
        public ThemesModule()
            : base(Settings.DS_theme)
        {
        }

        public ThemesModule(string connectionString) : base(connectionString)
        {
        }

        protected override void Init()
        {
            base.Init();

            parameters.Add("theme_search", Settings.theme_search);
            parameters.Add("theme_form", Settings.theme_form);
            parameters.Add("catalog_form", Settings.catalog_form);
        }
    }
}