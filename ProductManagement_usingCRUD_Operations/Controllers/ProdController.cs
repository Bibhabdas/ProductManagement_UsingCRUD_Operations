using Microsoft.AspNetCore.Mvc;
using ProductManagement_usingCRUD_Operations.Models;

namespace ProductManagement_usingCRUD_Operations.Controllers
{
    public class ProdController : Controller
    {
        MyAppDbContext _db;
        public ProdController(MyAppDbContext db)
        {
            _db = db;
        }
        [HttpGet]
        public IActionResult DisplayAllProducts()
        {
            List<Product> products = _db.Products.ToList();
            return View(products);
        }
        [HttpGet]

        public IActionResult AddNewProduct()
        {
            return View();
        }


        [HttpPost]
        public IActionResult AddNewProduct(Product p)
        {
            _db.Products.Add(p);
            _db.SaveChanges();
            return RedirectToAction("DisplayAllProducts");
        }
        [HttpGet]
        public IActionResult EditProductDetails(int id)
        {
            Product p = _db.Products.Find(id);
            return View(p);
        }

        [HttpPost]
        public IActionResult EditProductDetails(Product p)
        {
            _db.Products.Update(p);
            _db.SaveChanges();
            return RedirectToAction("DisplayAllProducts");
        }

        [HttpGet]
        public IActionResult displayProductById(int id)
        {
            Product p = _db.Products.Find(id);
            return View(p);
        }

        [HttpGet]
        public IActionResult DeleteProduct(int id)
        {
            Product p = _db.Products.Find(id);
            return View(p);
        }

        [HttpPost]
        [ActionName("DeleteProduct")]

        public IActionResult Delete(int id)
        {
            Product p = _db.Products.Find(id);
            _db.Products.Remove(p);
            _db.SaveChanges();
            return RedirectToAction("DisplayAllProducts");
        }


    }
   

}
