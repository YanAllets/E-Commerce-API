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
    public static bool CreateStore(StoreClass store)
    {
        string queryStore = "insert into stores (Name, OwnerId, Balance) Values (@Name, @OwnerId, @Balance);";
        DBService.NonSqlQueryClass(queryStore,store);
        return true;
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
        CartClass cart = new CartClass()
        {
            Id = cartId
        };
        string queryTotal = $"SELECT COALESCE(SUM((a.Price - (a.Price * a.Discount / 100)) * ci.Quantity),0) AS Total FROM cart_item ci INNER JOIN advertisements a ON a.Id = ci.AdvertisementId WHERE ci.CartId = @CartId;";
        // faz o total do cart
        // ** OCORRE SEPARADAMENTE **
        string queryGetBalanceStore = $"SELECT COALESCE(SUM((a.Price - (a.Price * a.Discount / 100)) * ci.Quantity),0) AS Total,a.StoreId as StoreId FROM cart_item ci INNER JOIN advertisements a ON a.Id = ci.AdvertisementId WHERE ci.CartId = @CartId group by StoreId;";
        //pega os valores que devem ir pra cada loja respectivamente de acordo com o carrinho
        // ** TRANSACTION **
        string querySetBalanceStore = "update stores set balance = @Balance where id = @OwnerId";
        //aplica os devidos valores
        // ** TRANSACTION **
        string queryClearCart = "delete from cart_item where CartId = @CartId";
        //limpa o cart
        // ** TRANSACTION **
        string queryRead = $"select UserId as Id,PhoneNumber from users u join cart c on c.UserId = u.Id where c.Id = {cartId}";
        //bah sei la pra que eh isso,acho que e pra dar o telefone e o usuario certo pra registrar a order
        //System.Console.WriteLine("!");
        List<StoreClass> list = DBService.sqlReadCart(queryGetBalanceStore,cartId);
        //System.Console.WriteLine("!");

        foreach (StoreClass store in list)
        {
            DBService.NonSqlQueryClass(querySetBalanceStore,store);
        }
        //System.Console.WriteLine("!");

        decimal Total = DBService.SqlScalarClass(queryTotal,cart);
        //System.Console.WriteLine("!");
        UserClass user = DBService.SqlReadUser2(queryRead);
        //System.Console.WriteLine("!");

        OrderClass Order = new OrderClass()
        {
            UserId = user.Id,
            Type = paymentMethod,
            Value = Total,
            Installments = installments,
            PhoneNumber = user.PhoneNumber,
            Date = DateTime.Now
        };
        //System.Console.WriteLine("!");
        StoreService.StoreService.CreateOrder(Order);
        // System.Console.WriteLine("!");

        DBService.NonSqlQueryClass(queryClearCart,cart);
        // System.Console.WriteLine("!");
        return true;
    }
    public static void MakeReview(ReviewClass review,int UserId)
    {
        review.UserId = UserId;
        string queryInsert = "insert into reviews (UserId, AdvertisementId, Rating, Comment, Date) values (@UserId, @AdvertisementId, @Rating, @Comment, @Date)";
        DBService.NonSqlQueryClass(queryInsert,review);
    }
}