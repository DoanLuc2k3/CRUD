using System.Net.Http.Headers;

Console.WriteLine("----QUAN LY KHO HANG OOP");
List<Product> MyShop = new List<Product>();
Console.Write("Nhập số lượng sản phẩm muốn thêm: ");
int n = Convert.ToInt32(Console.ReadLine());
for (int i = 0; i<n; i++)
{
    Console.WriteLine($"Nhập sản phẩm thứ {i+1}:");
    Product p = new Product();
    Console.WriteLine("Nhập tên danh mục sản phẩm: ");
    p.Category = Console.ReadLine();
    Console.Write("Tên sản phẩm: ");
    p.Name = Console.ReadLine();
    Console.Write("Giá sản phẩm: ");
    p.Price = Convert.ToDouble(Console.ReadLine());
    Console.Write("Số lượng sản phẩm: ");
    p.Quantity = Convert.ToInt32(Console.ReadLine());
    MyShop.Add(p);


}


Console.WriteLine("\n---DANH SACH SAN PHAM---");
foreach (var item in MyShop)
{
    
    Console.WriteLine($"Tên danh mục: {item.Category} | Tên sản phẩm: {item.Name} | Tổng tiền: {item.CalculateTotal()} USD");

}