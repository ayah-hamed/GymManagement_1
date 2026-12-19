using Microsoft.AspNetCore.Mvc;

namespace GymManagement.Controllers;

// controller - handles requests for the home page
public class HomeController : Controller
{
    // action - IActionResult lets the method return different mvc responses
    public IActionResult Index()
    {
        // view() => finds the razor page with the current action name
        return View();
    }

    public IActionResult Error()
    {
        return View();
    }
}
