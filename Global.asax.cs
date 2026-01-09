using System.Web;
using System.Web.Mvc;
@@using System.Web.Routing;
using InscriptionApp.App_Start;

namespace InscriptionApp
{
    public class MvcApplication : HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
        }
    }
}
