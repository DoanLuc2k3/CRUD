using Microsoft.AspNetCore.Mvc;

namespace Ngay3_WebMVC.Controllers
{
    public class ProductController: Controller
    {
        public IActionResult Index()
        {
            List<string> myProducts = new List<string>();
            myProducts.Add("Iphone 14 Pro Max");
            myProducts.Add("Samsung Galaxy S23 Ultra");
            myProducts.Add("Xiaomi Mi 13 Pro");
            myProducts.Add("Oppo Find X5 Pro");
            ViewBag.DanhsachSanPham = myProducts;
            return View();  
        }
        public IActionResult Detail()
        {
            ViewBag.TenSanPham = "Iphone 14 Pro Max";
            ViewBag.GiaSanPham = 30990000;
            ViewBag.MoTa = "Iphone 14 Pro Max xach tay chinh";
            return View();

        }
    }

}