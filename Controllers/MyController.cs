using System.Web.Mvc;
using System.Web.Routing;

namespace MvcControllerLab.Controllers
{
    public class MyController : IController
    {
        public void Execute(RequestContext requestContext)
        {
            string action = (string)requestContext.RouteData.Values["action"];
            string id = (string)requestContext.RouteData.Values["id"];

            if (action == "start" && id == "0")
            {
                var controller = new HomeController();
                controller.ControllerContext = new ControllerContext(requestContext, controller);
                controller.Index().ExecuteResult(controller.ControllerContext);
            }
            else
            {
                requestContext.HttpContext.Response.Write(
                    "Ошибка: неверные параметры.<br/>" +
                    "Полный URL: " + requestContext.HttpContext.Request.Url);
            }
        }
    }
}