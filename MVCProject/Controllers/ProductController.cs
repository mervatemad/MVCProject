using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MVCProject.Context;
using MVCProject.Models;

namespace MVCProject.Controllers
{

    public class ProductController : Controller
    {
        MyContext db = new MyContext();


        [HttpGet]
        public IActionResult Index()
        {
            var products = db.Products.Include(p => p.Categories).ToList();
            return View(products);
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            var product = db.Products.Include(p => p.Categories).FirstOrDefault(p => p.ProductId == id);
            if (product == null)
            {
                return RedirectToAction("Index");
            }
            return View(product);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Categories = new SelectList(db.Categories, "CategoryId", "CategoryName");
            return View();
        }

        [HttpPost]
        public IActionResult Create(Product product)
        {
            db.Products.Add(product);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var prodToUpdate = db.Products.Include(p => p.Categories).FirstOrDefault(p => p.ProductId == id);
            if (prodToUpdate == null)
            {
                return RedirectToAction("Index");
            }
            ViewBag.Categories = new SelectList(db.Categories, "CategoryId", "CategoryName");
            return View(prodToUpdate);
        }

        [HttpPost]
        public IActionResult Edit(Product product)
        {
            db.Products.Update(product);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var ProdToDelete = db.Products.Find(id);
            if (ProdToDelete == null)
            {
                return RedirectToAction("Index");
            }

            db.Products.Remove(ProdToDelete);
            db.SaveChanges();
            return RedirectToAction("Index");

        }
    }
}
