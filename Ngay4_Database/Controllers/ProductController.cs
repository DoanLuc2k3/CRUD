using Microsoft.AspNetCore.Mvc;
using Ngay4_Database.Data;   // Để dùng AppDbContext
using Ngay4_Database.Models; // Để dùng Product
using System.Linq;           // Để dùng các hàm xử lý danh sách

namespace Ngay4_Database.Controllers
{
    public class ProductController : Controller
    {
        // Khai báo biến để giữ kết nối Database
        private readonly AppDbContext _context;

        // Hàm khởi tạo (Constructor)
        // Khi Controller này được tạo ra, hệ thống sẽ tự động "tiêm" AppDbContext vào đây
        public ProductController(AppDbContext context)
        {
            _context = context;
        }

        // 1. Chức năng HIỂN THỊ DANH SÁCH (Read)
        public IActionResult Index()
        {
            // Lấy toàn bộ sản phẩm từ Database chuyển thành List
            var danhSachSanPham = _context.Products.ToList();

            // Gửi danh sách này sang View (lần này gửi trực tiếp, không dùng ViewBag nữa)
            return View(danhSachSanPham);
        }
        // 2. Chức năng HIỂN THỊ FORM THÊM MỚI (GET)
// Chạy khi người dùng bấm nút "Thêm mới" hoặc gõ URL /Product/Create
public IActionResult Create()
{
    return View();
}
// 3. Chức năng XỬ LÝ THÊM MỚI (POST)
// Chạy khi người dùng bấm nút Submit trong Form
[HttpPost]
public IActionResult Create(Product obj)
{
    // Kiểm tra dữ liệu có hợp lệ không (cơ bản)
    if (ModelState.IsValid)
    {
        // 1. Thêm vào danh sách chờ
        _context.Products.Add(obj);
        
        // 2. Lưu thay đổi vào Database (Lệnh này mới thực sự ghi vào file .db)
        _context.SaveChanges();

        // 3. Lưu xong thì quay về trang danh sách để xem kết quả
        return RedirectToAction("Index");
    }
    
    // Nếu dữ liệu lỗi thì trả lại form cũ để nhập lại
    return View(obj);
}
public IActionResult Edit(int? id)
        {
            if (id==null || id==0)
            {
                return NotFound();
            }
            var productFromDb = _context.Products.Find(id);
            if(productFromDb == null)
            {
                return NotFound();
            }
            return View(productFromDb);
        }
        [HttpPost]
    public IActionResult Edit(Product obj)
        {
            if (ModelState.IsValid)
            {
                _context.Products.Update(obj);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(obj);
        }
    public IActionResult Delete(int? id)
        {
            if (id==null || id==0)
            {
                return NotFound();
            }
            var productFromDb = _context.Products.Find(id);
            if (productFromDb == null)
            {
                return NotFound();
            }
            return View(productFromDb);
        }
        [HttpPost]
        public IActionResult DeletePOST(int? id)
        {
            var obj = _context.Products.Find(id);
            if (obj == null)
            {
                return NotFound();
            }
            _context.Products.Remove(obj);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
            
    }
}