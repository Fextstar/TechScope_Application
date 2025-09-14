using System;
using System.Collections.Generic;

using System.Linq;
using System.Web;
using System.Web.Mvc;
using TechScope_Application.Models;


namespace TechScope_Application.Controllers
{
    public class ProductsController : Controller
    {
        // GET: Products
        
       

        public ActionResult Index()
        {
            ProductDBContext dBContext = new ProductDBContext();
            List<Product_Category> Listproducts = dBContext.Product_Category.ToList();
            return View(Listproducts);
        }



        
        public ActionResult ProductDetails(int id)
        {
            ProductDBContext dBContext = new ProductDBContext();
            Product_Category product = dBContext.Product_Category.FirstOrDefault(x => x.ProId == id);
            return View(product);
        }




    }

}