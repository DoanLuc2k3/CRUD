Console.WriteLine("Chương trình quản lý sản phẩm");
Console.Write("Nhập tên sản phẩm: ");
string tenSanPham = Console.ReadLine();
Console.Write("Nhập giá sản phẩm:");
string giaNhapVao = Console.ReadLine();
double giaTien = Convert.ToDouble(giaNhapVao);
Console.Write("Nhập số lượng sản phẩm: ");
string soLuongNhapVao = Console.ReadLine();
Console.Write("Nhập mô tả: ");
string moTa = Console.ReadLine();
int soLuong = Convert.ToInt32(soLuongNhapVao);
double tongTien = giaTien * soLuong;
Console.WriteLine("-----------------------");
if(giaTien < 0)
{
    Console.WriteLine("Gía sản phẩm không hợp lệ");
}
else if (soLuong < 0)
{
    Console.WriteLine("Số lượng sản phẩm không hợp lệ");
}
else
{
    Console.WriteLine($"Ten san pham: {tenSanPham} | Tong tien: {tongTien}");
    Console.WriteLine($"Mota: {moTa}");
}