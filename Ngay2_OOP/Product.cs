public class Product
{
    public string Category {get; set;}
    public string Name{get; set;}
    public double Price {get;set;}
    public int Quantity {get;set;}
    public double CalculateTotal()
    {
        return Price * Quantity;
    }
}







// public class Product
// {
//     public string Category {get; set;}
//     public string Name {get ; set;}
//     public double Price {get; set;}
//     public int Quantity {get; set;}
//     public double CalculateTotal()
//     {
//         return Price * Quantity;
//     }
// }