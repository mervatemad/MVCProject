using Microsoft.AspNetCore.Mvc;
using MVCProject.Context;
using MVCProject.Models;

namespace MVCProject.Controllers
{
    public class UserController : Controller
    {
        MyContext db = new MyContext();

        [HttpGet]
        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(User user)
        {
            if (ModelState.IsValid)
            {
                db.Users.Add(user);
                db.SaveChanges();
                return RedirectToAction("Login");
            }
            return View(user);
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(User user)
        {
            var ExistUser = db.Users.FirstOrDefault(u => u.Email == user.Email && u.Password == user.Password);
            if (ExistUser != null)
            {
                return RedirectToAction("Index", "Product");
            }
            ViewBag.error = "Wrong Email Or Password";
            return View(user);
        }
    }
}
