using ECAPI.Models;
using ECAPI.DataBase;

namespace ECAPI.StoreService;

public class StoreService
{
    public static bool CreateStore(StoreClass store,int UserId)
    {
        string queryStore = $"insert into stores (Name, OwnerId, Balance) Values (@Name, {UserId},0);";
        string queryUpdateUser = $"update users set Role = 'StoreOwner' where id = {UserId}";

        DBService.NonSqlQueryClass(queryStore,store);
        DBService.NonSqlQuery(queryUpdateUser);

        return true;
    }
    public static bool CreateProduct(ProductClass product)
    {
        string queryAddProduct = "insert into products (Name, Brand, Model, Barcode, Description) values (@Name,@Brand,@Model,@Barcode,@Description)";
        DataBase.DBService.NonSqlQueryClass(queryAddProduct,product);

        return true;
    }
    public static (bool success,string message) CreateAd(AdvertisementClass ad)
    {
        string errorMessage = "Product not found. Register the product before creating the listing.";
        string queryProductExist = "select count(id) from products where id = @ProductId";
        string queryAddAd = "insert into advertisements (ProductId, StoreId, Price, Discount, StockQuantity, Description) Values (@ProductId, @StoreId, @Price, @Discount, @StockQuantity, @Description);";

        DataBase.DBService.NonSqlQueryClass(queryAddAd,ad);
        int i = DataBase.DBService.SqlScalarClass(queryProductExist,ad);

        if(i == 1)
        {
            return (true,null);
        }
        else
        {
            return (false,errorMessage);
        }
    }
    public static void CreateOrder(OrderClass expense)
    {
        string query = "insert into orders (UserId, Type, Value, Installments, PhoneNumber, Date) values (@UserId, @Type, @Value, @Installments, @PhoneNumber, @Date);";
        DataBase.DBService.NonSqlQueryClass(query, expense);
    }
}