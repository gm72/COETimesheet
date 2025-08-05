using System.Web.Mvc;
using System.Web.Routing;

namespace NSCToday
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            routes.MapRoute("CalculateTotals", "Events/{id}", new { controller = "Events", action = "CalculateTotals" }, new { id = @"\d+" });

            //routes.MapRoute("SubmitHours", "Events/SubmitHours/{id}/{from}/{to}", new { controller = "Events", action = "SubmitHours" }, new { id = @"\d+" });

            routes.MapRoute(
                  "ExportToExcel",
                  "Events/ExportToExcel/{id}",
                  new { controller = "Events", action = "ExportToExcel", id = UrlParameter.Optional },
                  new { id = @"\d+" }
                );

            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional },
                namespaces: new[] { "Digest.Controllers" }
            );
        }
    }
}