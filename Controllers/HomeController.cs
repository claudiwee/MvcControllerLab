using System.Web.Mvc;

namespace MvcControllerLab.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return Content(
                "<html><body>" +
                "<h2>Добавление записи в базу данных</h2>" +
                "<form method='post' action='/Home/Index'>" +
                "<div><label>ID (число, не равное 0):</label><input type='number' name='id' /></div>" +
                "<div><label>Название:</label><input type='text' name='name' /></div>" +
                "<div><label>Описание:</label><textarea name='description'></textarea></div>" +
                "<div><label>Дата создания:</label><input type='date' name='createdDate' /></div>" +
                "<div><label>Активна:</label><input type='checkbox' name='isActive' /></div>" +
                "<div><label>Категория:</label><select name='category'><option>Таблицы</option><option>Представления</option><option>Процедуры</option></select></div>" +
                "<div><input type='submit' value='Отправить' /></div>" +
                "</form>" +
                "</body></html>",
                "text/html");
        }

        [HttpPost]
        public ActionResult Index(int? id, string name, string description)
        {
            if (id.HasValue && id.Value != 0)
            {
                ViewBag.Id = id;
                ViewBag.Name = Request.Form["name"];
                ViewBag.Description = Request.Form["description"];
                ViewBag.CreatedDate = Request.Form["createdDate"];
                ViewBag.IsActive = Request.Form["isActive"];
                ViewBag.Category = Request.Form["category"];
                return View("Result");
            }
            else
            {
                return RedirectToAction("Index");
            }
        }

        public ActionResult Result()
        {
            return View();
        }
    }
}