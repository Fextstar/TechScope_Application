using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TechScope_Application.Models;

namespace TechScope_Application.Controllers
{
    public class ProductDetailsController : Controller
    {
        // GET: ProductDetail
        public ActionResult Index()
        {
            //Tạo đối tượng
            var product = new Products
            {
                ProId = 1,
                ProName = "Macbook Pro 14 M2 Pro 10CPU 16GPU 16GB 512GB Silver - MPHH3SA/A",
                ProImage = "~/images/Products/Laptop/1.png",
                ProPrice = 48_590_000,
                CatId = 1,
                ProCategory = "Apple"
            };
            //Truyền đối tượng cho view
            return View(product);
        }
    }
}