namespace ECAPI.Models;

public class OrderItemsClass
{
    public int Id { get; set;}
    public int OrderId { get; set;}
    public int ProductId { get; set;}
    public int AdvertisementId { get; set;}
    public int Quantity { get; set;}
    public decimal UnitPrice { get; set;}
}