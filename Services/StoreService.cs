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
        string queryAddProduct = "insert into products (Name, Brand, Model, Barcode, Description,Category) values (@Name,@Brand,@Model,@Barcode,@Description,@Category)";
        DataBase.DBService.NonSqlQueryClass(queryAddProduct,product);

        return true;
    }
    public static (bool success,string message) CreateAd(AdvertisementClass ad,int UserId)
    {
        string errorNoProduct = "Product not found. Register the product before creating the listing.";
        string errorNotOwned = "You are not the owner of the store.";

        string queryProductExist = "select count(id) from products where id = @ProductId";
        string queryAddAd = "insert into advertisements (ProductId, StoreId, Price, Discount, StockQuantity, Description) Values (@ProductId, @StoreId, @Price, @Discount, @StockQuantity, @Description);";
        string queryFindStoreOwner = $"select OwnerId from stores where id = {UserId}";
        string queryReadProduct = $"select Category from products where id = {ad.ProductId}";
        int i = DBService.SqlScalarClass(queryProductExist,ad);
        int OwnerId = DBService.SqlScalar(queryFindStoreOwner);


        if (OwnerId != UserId)
        {
            return (false,errorNotOwned);
        }        

        if(i == 1)
        {

            DBService.NonSqlQueryClass(queryAddAd,ad);  
            string category = DBService.sqlScalarString(queryReadProduct);
            string queryUpdateCategory = $"update advertisements set Category = {category} where ";
            DBService.NonSqlQuery(queryUpdateCategory);

            return (true,null);
        }
        else
        {
            return (false,errorNoProduct);
        }
    }
    public static void CreateOrder(OrderClass expense)
    {
        string query = "insert into orders (UserId, Type, Value, Installments, PhoneNumber, Date) values (@UserId, @Type, @Value, @Installments, @PhoneNumber, @Date);";
        DataBase.DBService.NonSqlQueryClass(query, expense);
    }
}