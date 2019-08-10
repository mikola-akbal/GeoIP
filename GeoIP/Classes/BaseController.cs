using Microsoft.AspNetCore.Mvc;

namespace GeoIP.Classes
{
	/* Базовый контроллер
	 * Добавлены представление ошибок, пустое представление
	*/
	public class BaseController : Controller
	{
		[NonAction]
		protected ViewResult Error(string Error)
		{
			return View("/Views/Base/Error.cshtml", Error);
		}

		[NonAction]
		protected PartialViewResult ErrorPartial(string Error)
		{
			return PartialView("/Views/Base/ErrorPartial.cshtml", Error);
		}

		[NonAction]
		protected ViewResult Empty()
		{
			return View("/Views/Base/Empty.cshtml");
		}

		[NonAction]
		protected PartialViewResult EmptyPartial()
		{
			return PartialView("/Views/Base/EmptyPartial.cshtml");
		}

		[NonAction]
		protected ViewResult Notification(string Notification)
		{
			return View("/Views/Base/Notification.cshtml", Notification);
		}

		[NonAction]
		protected PartialViewResult NotificationPartial(string Notification)
		{
			return PartialView("/Views/Base/NotificationPartial.cshtml", Notification);
		}
	}
}
