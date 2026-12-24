using ECAPI.Models;
using ECAPI.StoreService;
using ECAPI.DataBase;

namespace ECAPI.CommerceService;
public class CommerceService
{
    public static bool AddToCart(int AdId,int quantity,int UserId)
    {
        if (ThisExist(AdId))
        {
            string queryFindCart = $"SELECT id FROM ecommerce.cart where UserId = {UserId};";
            int cartId = DBService.SqlScalar(queryFindCart);
            if (cartId == 0)
            {
                return false;
            }
            string queryAd = $"select * from advertisements where id = {AdId}";
            //le o anuncio e dps e jogado na variavel
            string queryRead = $"select * from cart_item where CartId = {cartId} and AdvertisementId = {AdId};";
            //le o conteudo do cart na database e dps joga pra variavel
            string query = $"insert into cart_item (CartId, AdvertisementId, Quantity) values (@CartId, @AdvertisementId, @Quantity);";
            //coloca os produtos no cart scriando um item novo no cart
            string queryEqual = $"select count(id) from cart_item where CartId = {cartId} and AdvertisementId = {AdId};";
            //conta quantos ids tem item especifico pra provavelmente ver se n tem 2 items pro msm carrinho e pro msm produto oq e desnecessario
            string queryUpdate = $"update cart_item set CartId = @CartId, AdvertisementId = @AdvertisementId, Quantity = @Quantity where CartId = @CartId and AdvertisementId = @AdvertisementId";
            //apenas atualiza o item caso ja exista o mesmo no carrinho pra n ter 2 items com o msm produto

            CartItemClass cartItemDB = DBService.SqlReadCartItem(queryRead);
            AdvertisementClass ad = DBService.SqlReadAd(queryAd);

            CartItemClass cartItemOutput = new CartItemClass()
            {
                CartId = cartId,
                AdvertisementId = ad.Id,
                Quantity = cartItemDB.Quantity + quantity
            };

            int i = DBService.SqlScalar(queryEqual);
            if(cartItemOutput.Quantity > ad.StockQuantity||quantity <= 0)
            {
                return false;
            }
            if (i == 0)
            {    
                DBService.NonSqlQueryClass(query,cartItemOutput);
                return true;
            }
            else if(i == 1)
            {
                DBService.NonSqlQueryClass(queryUpdate,cartItemOutput);
                return true;
            }
        }
        return false;
    }
    public static bool RemoveFromCart(int quantity,int AdId,int UserId)
    {
        string queryFindCart = $"SELECT id FROM ecommerce.cart where UserId = {UserId};";
        int cartId = DBService.SqlScalar(queryFindCart);
        if (cartId == 0)
        {
            return false;
        }

        string queryRead = $"select * from cart_item where CartId = {cartId} and AdvertisementId = {AdId};";
        string query = $"update cart_item set quantity = quantity - {quantity} where CartId = {cartId} and AdvertisementId = {AdId};";
        string queryDelete = $"DELETE FROM cart_item WHERE CartId = {cartId} and AdvertisementId = {AdId};";

        CartItemClass cartItem = DBService.SqlReadCartItem(queryRead);
        if(quantity > cartItem.Quantity)
        {
            return false;
        }
        if(cartItem.Quantity <= 0)
        {
            DBService.NonSqlQuery(queryDelete);
        }
        else
        {
            DBService.NonSqlQuery(query);
        }
        return true;
    }
    public static (bool boolean,List<CartItemClass> list) ViewCart(int UserId)
    {
        string queryFindCart = $"SELECT id FROM ecommerce.cart where UserId = {UserId};";
        int cartId = DBService.SqlScalar(queryFindCart);
        if (cartId == 0)
        {
            return (false,null);
        }
        string queryReadCart = $"SELECT * FROM ecommerce.cart_item where cartId = {cartId};";
        List<CartItemClass> cartItem = DBService.SqlReadCartItemList(queryReadCart);
        return (true,cartItem);
    }
    public static bool ThisExist(int adId)
    {
        string queryAd = $"select count(id) from advertisements where Id = {adId}";
        int i = DBService.SqlScalar(queryAd);
        if (i == 1)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    public static bool Buy(int UserId,string paymentMethod,int installments)
    {
        string queryFindCart = $"SELECT id FROM ecommerce.cart where UserId = {UserId};";
        int cartId = DBService.SqlScalar(queryFindCart);
        if (cartId == 0)
        {
            return false;
        }

        bool result = DBService.SqlTransaction(cartId,paymentMethod,installments);
        if (result)
        {
            return true;
        }
        return false;
    }
    public static void MakeReview(ReviewClass review,int UserId)
    {
        review.UserId = UserId;
        string queryInsert = "insert into reviews (UserId, AdvertisementId, Rating, Comment, Date) values (@UserId, @AdvertisementId, @Rating, @Comment, @Date)";
        DBService.NonSqlQueryClass(queryInsert,review);
    }
    public static List<AdvertisementClass> ShowCatalog()
    {
        /*
        categorias:
        Electronics and Computing
        House and Kitchen
        Fashion and Accessories
        Beauty and Personal Care
        Sports and Leisure
        */
        List<string> categories = new List<string>();
        foreach(string coisa in categories)
        {
            System.Console.WriteLine(coisa);
        }
        string queryGetCategories = "select Category from advertisements group by Category;";
        string query = "select * from advertisements where category = @Category order by rand() limit 5";
        
        categories = DBService.SqlGetAllCategories(queryGetCategories);
        return DBService.SqlGetAllAds(query,categories);


    }
}