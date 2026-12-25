using System.Reflection.Metadata;
using System.Runtime.InteropServices.Marshalling;
using ECAPI.DataBase;
using ECAPI.Models;
using MySqlConnector;


namespace ECAPI.DataBase;

public class DBService
{
    public static void NonSqlQuery(string query)
    {
        using MySqlConnection conn = Config.NewConnection();
        MySqlCommand command = new MySqlCommand(query,conn);

        conn.Open();
        command.ExecuteNonQuery();
        conn.Close();
    }
    public static void NonSqlQueryClass(string query, object obj)
    {
        using MySqlConnection conn = Config.NewConnection();
        MySqlCommand command = new MySqlCommand(query,conn);

        if (obj is UserClass user)
        {
            command.Parameters.AddWithValue("@Id",user.Id);
            command.Parameters.AddWithValue("@Email",user.Email);
            command.Parameters.AddWithValue("@Name",user.Name);
            command.Parameters.AddWithValue("@Password",user.Password);
            command.Parameters.AddWithValue("@Adress",user.Adress);
            command.Parameters.AddWithValue("@PhoneNumber",user.PhoneNumber);
            command.Parameters.AddWithValue("@BirthDate",user.BirthDate);
            command.Parameters.AddWithValue("@Balance",user.Balance);
            command.Parameters.AddWithValue("@Role",user.Role);

        }else if (obj is ProductClass product)
        {
            command.Parameters.AddWithValue("@Name",product.Name);
            command.Parameters.AddWithValue("@Brand",product.Brand);
            command.Parameters.AddWithValue("@Model",product.Model);
            command.Parameters.AddWithValue("@Barcode",product.Barcode);
            command.Parameters.AddWithValue("@Description",product.Description);
            command.Parameters.AddWithValue("@Category",product.Category);
        }else if (obj is StoreClass store)
        {
            command.Parameters.AddWithValue("@Name",store.Name);
            command.Parameters.AddWithValue("@OwnerId",store.OwnerId);
            command.Parameters.AddWithValue("@Balance",store.Balance);
        }else if (obj is AdvertisementClass Ad)
        {
            command.Parameters.AddWithValue("@Id",Ad.Id);
            command.Parameters.AddWithValue("@ProductId",Ad.ProductId);
            command.Parameters.AddWithValue("@StoreId",Ad.StoreId);
            command.Parameters.AddWithValue("@Price",Ad.Price);
            command.Parameters.AddWithValue("@Discount",Ad.Discount);
            command.Parameters.AddWithValue("@StockQuantity",Ad.StockQuantity);
            command.Parameters.AddWithValue("@Description",Ad.Description);
            command.Parameters.AddWithValue("@Category",Ad.Category);
        }else if (obj is CartItemClass cartItem)
        {
            command.Parameters.AddWithValue("@Id",cartItem.Id);
            command.Parameters.AddWithValue("@CartId",cartItem.CartId);
            command.Parameters.AddWithValue("@AdvertisementId",cartItem.AdvertisementId);
            command.Parameters.AddWithValue("@Quantity",cartItem.Quantity);
        }else if (obj is CartClass cart)
        {
            command.Parameters.AddWithValue("@CartId",cart.Id);
        }else if(obj is OrderClass order)
        {
            command.Parameters.AddWithValue("@UserId",order.UserId);
            command.Parameters.AddWithValue("@Type",order.Type);
            command.Parameters.AddWithValue("@Value",order.Value);
            command.Parameters.AddWithValue("@Installments",order.Installments);
            command.Parameters.AddWithValue("@PhoneNumber",order.PhoneNumber);
            command.Parameters.AddWithValue("@Date",order.Date);
        }else if (obj is ReviewClass review)
        {
            command.Parameters.AddWithValue("@Id",review.Id);
            command.Parameters.AddWithValue("@UserId",review.UserId);
            command.Parameters.AddWithValue("@AdvertisementId",review.AdvertisementId);
            command.Parameters.AddWithValue("@Rating",review.Rating);
            command.Parameters.AddWithValue("@Comment",review.Comment);
            command.Parameters.AddWithValue("@Date",review.Date);
        }

        conn.Open();
        command.ExecuteNonQuery();
        conn.Close();
    }
    public static int SqlScalar(string query)
    {
        using MySqlConnection conn = Config.NewConnection();
        MySqlCommand command = new MySqlCommand(query,conn);
        
        conn.Open();
        object ScalarObj = command.ExecuteScalar();
        int i = Convert.ToInt32(ScalarObj);
        conn.Close();
        return i;
    }
    public static int SqlScalarClass(string query,object obj)
    {
        using MySqlConnection conn = Config.NewConnection();
        MySqlCommand command = new MySqlCommand(query,conn);
        if(obj is UserClass User)
        {
            command.Parameters.AddWithValue("@id",User.Id);
            command.Parameters.AddWithValue("@Email",User.Email);
            command.Parameters.AddWithValue("@Name",User.Name);
            command.Parameters.AddWithValue("@Password",User.Password);
            command.Parameters.AddWithValue("@Adress",User.Adress);
            command.Parameters.AddWithValue("@PhoneNumber",User.PhoneNumber);
            command.Parameters.AddWithValue("@BirthDate",User.BirthDate);
        }else if (obj is AdvertisementClass Ad)
        {
            command.Parameters.AddWithValue("@Id",Ad.Id);
            command.Parameters.AddWithValue("@ProductId",Ad.ProductId);
            command.Parameters.AddWithValue("@StoreId",Ad.StoreId);
            command.Parameters.AddWithValue("@Price",Ad.Price);
            command.Parameters.AddWithValue("@Discount",Ad.Discount);
            command.Parameters.AddWithValue("@StockQuantity",Ad.StockQuantity);
            command.Parameters.AddWithValue("@Description",Ad.Description);
        }else if (obj is CartClass cart)
        {
            command.Parameters.AddWithValue("@CartId",cart.Id);
        }

        conn.Open();
        object ScalarObj = command.ExecuteScalar();
        int i = Convert.ToInt32(ScalarObj);
        conn.Close();
        return i;
    }
    public static UserClass SqlReadUser(string query)
    {
        using MySqlConnection conn = Config.NewConnection();
        MySqlCommand command = new MySqlCommand(query,conn);

        conn.Open();
        UserClass user = new UserClass();
        MySqlDataReader reader = command.ExecuteReader();
        // nao ta lendo a senha NAO ESQUECE
        while (reader.Read())
        {
            user.Id = Convert.ToInt32(reader["Id"]);
            user.Email = Convert.ToString(reader["Email"]);
            user.Name = Convert.ToString(reader["Name"]);
            user.Adress = Convert.ToString(reader["Adress"]);
            user.PhoneNumber = Convert.ToString(reader["PhoneNumber"]);
            user.BirthDate = Convert.ToDateTime(reader["BirthDate"]);
            user.Role = Convert.ToString(reader["Role"]);
        }
        conn.Close();
        return user;
    }
    public static AccountResponseClass SqlReadAccountResponse(string query)
    {
        using MySqlConnection conn = Config.NewConnection();
        MySqlCommand command = new MySqlCommand(query,conn);

        conn.Open();
        AccountResponseClass user = new AccountResponseClass();
        MySqlDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            user.Id = Convert.ToInt32(reader["Id"]);
            user.Email = Convert.ToString(reader["Email"]);
            user.Name = Convert.ToString(reader["Name"]);
            user.Adress = Convert.ToString(reader["Adress"]);
            user.PhoneNumber = Convert.ToString(reader["PhoneNumber"]);
            user.BirthDate = Convert.ToDateTime(reader["BirthDate"]);
            user.Role = Convert.ToString(reader["Role"]);
            user.Balance = Convert.ToDecimal(reader["Balance"]);
        }
        conn.Close();
        return user;
    }
    public static UserClass SqlReadUser2(string query)
    {
        using MySqlConnection conn = Config.NewConnection();
        MySqlCommand command = new MySqlCommand(query,conn);

        conn.Open();
        UserClass user = new UserClass();
        MySqlDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            user.Id = Convert.ToInt32(reader["Id"]);
            user.PhoneNumber = Convert.ToString(reader["PhoneNumber"]);
        }
        conn.Close();
        return user;
    }
    public static AdvertisementClass SqlReadAd(string query)
    {
        using MySqlConnection conn = Config.NewConnection();
        MySqlCommand command = new MySqlCommand(query,conn);

        conn.Open();

        AdvertisementClass ad = new AdvertisementClass();
        MySqlDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            ad.Id = Convert.ToInt32(reader["Id"]);
            ad.ProductId = Convert.ToInt32(reader["ProductId"]);
            ad.StoreId = Convert.ToInt32(reader["StoreId"]);
            ad.Price = Convert.ToDecimal(reader["Price"]);
            ad.Discount = Convert.ToDecimal(reader["Discount"]);
            ad.StockQuantity = Convert.ToInt32(reader["StockQuantity"]);
            ad.Description = Convert.ToString(reader["Description"]);
        }

        conn.Close();
        return ad;
    }
    public static CartItemClass SqlReadCartItem(string query)
    {
        using MySqlConnection conn = Config.NewConnection();
        MySqlCommand command = new MySqlCommand(query,conn);

        conn.Open();
        CartItemClass cartitem = new CartItemClass();
        MySqlDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            cartitem.Id = Convert.ToInt32(reader["Id"]);
            cartitem.CartId = Convert.ToInt32(reader["CartId"]);
            cartitem.AdvertisementId = Convert.ToInt32(reader["AdvertisementId"]);
            cartitem.Quantity = Convert.ToInt32(reader["Quantity"]);
        }
        conn.Close();
        return cartitem;
    }
    public static List<CartItemClass> SqlReadCartItemList(string query)
    {
        using MySqlConnection conn = Config.NewConnection();
        MySqlCommand command = new MySqlCommand(query,conn);
        
        conn.Open();
        
        List<CartItemClass> list = new List<CartItemClass>();
        MySqlDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            CartItemClass cartitem = new CartItemClass()
            {
                Id = Convert.ToInt32(reader["Id"]),
                CartId = Convert.ToInt32(reader["CartId"]),
                AdvertisementId = Convert.ToInt32(reader["AdvertisementId"]),
                Quantity = Convert.ToInt32(reader["Quantity"])
            };
            list.Add(cartitem);
        }
        
        conn.Close();

        return list;
    }
    public static List<StoreClass> sqlReadCart(string query,int cartId)
    {
        using MySqlConnection conn = Config.NewConnection();

        MySqlCommand command = new MySqlCommand(query,conn);
        command.Parameters.AddWithValue("@CartId",cartId);

        conn.Open();

        MySqlDataReader reader = command.ExecuteReader();
        List<StoreClass> list = new List<StoreClass>();
        while (reader.Read())
        {
            StoreClass store = new StoreClass()
            {
                Balance = Convert.ToDecimal(reader["Total"]),
                OwnerId = Convert.ToInt32(reader["StoreId"])
            };
            list.Add(store);
        }

        conn.Close();

        return list;
    }
    public static string sqlScalarString(string query)
    {
        using MySqlConnection conn = Config.NewConnection();
        MySqlCommand command = new MySqlCommand(query,conn);
        
        conn.Open();
        object ScalarObj = command.ExecuteScalar();
        string i = Convert.ToString(ScalarObj);
        conn.Close();
        return i;
    }
    public static List<OrderClass> sqlReadOrdersList(string query)
    {
        using MySqlConnection conn = Config.NewConnection();
        MySqlCommand command = new MySqlCommand(query,conn);

        MySqlDataReader reader = command.ExecuteReader();

        List<OrderClass> List = new List<OrderClass>();

        while (reader.Read())
        {
            OrderClass order = new OrderClass()
            {
                Id = Convert.ToInt32(reader["Id"]),
                UserId = Convert.ToInt32(reader["UserId"]),
                Type = Convert.ToString(reader["Type"]),
                Value = Convert.ToDecimal(reader["Value"]),
                Installments = Convert.ToInt32(reader["Installments"]),
                PhoneNumber = Convert.ToString(reader["PhoneNumber"]),
                Date = Convert.ToDateTime(reader["Date"])
            };
            List.Add(order);
        }

        return List;

    }
    public static List<OrderItemsClass> sqlReadOrderItemsList(string query,OrderItemsClass IdObj)
    {
        using MySqlConnection conn = Config.NewConnection();
        MySqlCommand command = new MySqlCommand(query,conn);

        MySqlDataReader reader = command.ExecuteReader();

        List<OrderItemsClass> List = new List<OrderItemsClass>();

        command.Parameters.AddWithValue("@Id",IdObj.Id);
        
        while (reader.Read())
        {
            OrderItemsClass order = new OrderItemsClass()
            {
                Id = Convert.ToInt32(reader["Id"]),
                OrderId = Convert.ToInt32(reader["OrderId"]),
                ProductId = Convert.ToInt32(reader["ProductId"]),
                AdvertisementId = Convert.ToInt32(reader["AdvertisementId"]),
                Quantity = Convert.ToInt32(reader["Quantity"]),
                UnitPrice = Convert.ToDecimal(reader["UnitPrice"])
            };
            List.Add(order);
        }

        return List;

    }
    public static bool SqlTransaction(int cartId,string paymentMethod,int installments)
    {
        using MySqlConnection conn = Config.NewConnection();
        try
        {
            conn.Open();
            CartClass cart = new CartClass()
            {
                Id = cartId
            };

            System.Console.WriteLine("!antes");
            System.Console.WriteLine("!depois");
            //metodos que essa merda precisa:ScalarClass,ReadCart,nonsqlclass,ReadUser2

            string queryGetBalanceStore = $"SELECT COALESCE(SUM((a.Price - (a.Price * a.Discount / 100)) * ci.Quantity),0) AS Total,a.StoreId as StoreId FROM cart_item ci INNER JOIN advertisements a ON a.Id = ci.AdvertisementId WHERE ci.CartId = @CartId group by StoreId;";
            string querySetBalanceStore = "update stores set balance = Balance  + @Balance where id = @OwnerId";
            string queryClearCart = "delete from cart_item where CartId = @CartId";
            string queryRead = $"select UserId as Id,PhoneNumber from users u join cart c on c.UserId = u.Id where c.Id = {cartId}";
            string queryTotal = $"SELECT COALESCE(SUM((a.Price - (a.Price * a.Discount / 100)) * ci.Quantity),0) AS Total FROM cart_item ci INNER JOIN advertisements a ON a.Id = ci.AdvertisementId WHERE ci.CartId = @CartId;";
            string queryCreateOrder = "insert into orders (UserId, Type, Value, Installments, PhoneNumber, Date) values (@UserId, @Type, @Value, @Installments, @PhoneNumber, @Date);";
            string queryReadCartItems = $"SELECT * FROM ecommerce.cart_item where CartId = {cartId};";

            using MySqlTransaction transaction = conn.BeginTransaction();
            MySqlCommand command = new MySqlCommand(null,conn);
            command.Transaction =  transaction;

            //List<CartItemClass> ListCartItem = SqlReadCartItemList(queryReadCartItems);

            List<CartItemClass> ListCartItem = new List<CartItemClass>();
            command.CommandText = queryReadCartItems; 
            MySqlDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                CartItemClass cartitem = new CartItemClass()
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    CartId = Convert.ToInt32(reader["CartId"]),
                    AdvertisementId = Convert.ToInt32(reader["AdvertisementId"]),
                    Quantity = Convert.ToInt32(reader["Quantity"])
                };
                ListCartItem.Add(cartitem);
            }

            reader.Close();

            if (ListCartItem.Count == 0)
            {
                return false;
            }
            


            List<AdvertisementClass> ListAd = new List<AdvertisementClass>();

            foreach (CartItemClass cartItem in ListCartItem)
            {
                command.Parameters.AddWithValue("Id",cartItem.AdvertisementId);
                string queryReadAd = $"SELECT * FROM ecommerce.advertisements where id = @Id";
                command.CommandText = queryReadAd;
                using MySqlDataReader ReaderAd = command.ExecuteReader();
                while (ReaderAd.Read())
                {
                    AdvertisementClass ad = new AdvertisementClass()
                    {
                        Id = Convert.ToInt32(ReaderAd["Id"]),
                        ProductId = Convert.ToInt32(ReaderAd["ProductId"]),
                        StoreId = Convert.ToInt32(ReaderAd["StoreId"]),
                        Price = Convert.ToDecimal(ReaderAd["Price"]),
                        Discount = Convert.ToDecimal(ReaderAd["Discount"]),
                        StockQuantity = Convert.ToInt32(ReaderAd["StockQuantity"]),
                        Description = Convert.ToString(ReaderAd["Description"]),
                        Category = Convert.ToString(ReaderAd["Category"]),
                    };
                    ListAd.Add(ad);
                }
                command.Parameters.Clear();
                ReaderAd.Close();
            }


            foreach (AdvertisementClass ad in ListAd)
            {
                foreach (CartItemClass cartItem in ListCartItem)
                {
                    if (ad.Id == cartItem.AdvertisementId)
                    {
                        if (ad.StockQuantity < cartItem.Quantity)
                        {
                            return false;
                        }
                    }
                }
            };
            
            
            foreach(CartItemClass cartitem in ListCartItem)
            {
                command.Parameters.AddWithValue("@Quantity",cartitem.Quantity);
                command.Parameters.AddWithValue("@AdvertisementId",cartitem.AdvertisementId);

                string queryRemoveStock = $"update advertisements set StockQuantity = StockQuantity - @Quantity where id = @AdvertisementId and StockQuantity >= @Quantity";
                command.CommandText = queryRemoveStock;

                int rowsChanged = command.ExecuteNonQuery();

                if (rowsChanged == 0)
                {
                    return false;
                }

                command.Parameters.Clear();
            }

            command.CommandText = queryGetBalanceStore;
            command.Parameters.AddWithValue("@CartId",cartId);

            

            // List<StoreClass> list = DBService.sqlReadCart(queryGetBalanceStore,cartId);

            List<StoreClass> list = new List<StoreClass>();

            MySqlDataReader readerStore = command.ExecuteReader();

            while (readerStore.Read())
            {
                StoreClass store = new StoreClass()
                {
                    Balance = Convert.ToDecimal(readerStore["Total"]),
                    OwnerId = Convert.ToInt32(readerStore["StoreId"])
                };
                list.Add(store);
            }
            readerStore.Close();

            System.Console.WriteLine("!eita");

            foreach (StoreClass storeClass in list)
            {
                command.CommandText = querySetBalanceStore;
                command.Parameters.AddWithValue("@Name",storeClass.Name);
                command.Parameters.AddWithValue("@OwnerId",storeClass.OwnerId);
                command.Parameters.AddWithValue("@Balance",storeClass.Balance);
                command.ExecuteNonQuery();
                command.Parameters.Clear();
                //DBService.NonSqlQueryClass(querySetBalanceStore,storeClass);
            }
            
            command.CommandText = queryTotal;
            command.Parameters.Clear();
            command.Parameters.AddWithValue("@CartId",cart.Id);
            object ScalarObj = command.ExecuteScalar();
            decimal Total = Convert.ToDecimal(ScalarObj);
            //decimal Total = DBService.SqlScalarClass(queryTotal,cart);

            //UserClass user = DBService.SqlReadUser2(queryRead);

            UserClass user = new UserClass();
            command.CommandText = queryRead;
            MySqlDataReader reader1 = command.ExecuteReader();
            while (reader1.Read())
            {
                user.Id = Convert.ToInt32(reader1["Id"]);
                user.PhoneNumber = Convert.ToString(reader1["PhoneNumber"]);
            }
            reader1.Close();

            OrderClass Order = new OrderClass()
            {
                UserId = user.Id,
                Type = paymentMethod,
                Value = Total,
                Installments = installments,
                PhoneNumber = user.PhoneNumber,
                Date = DateTime.Now
            };

            command.Parameters.Clear();
            command.CommandText = queryCreateOrder;

            command.Parameters.AddWithValue("@UserId",Order.UserId);
            command.Parameters.AddWithValue("@Type",Order.Type);
            command.Parameters.AddWithValue("@Value",Order.Value);
            command.Parameters.AddWithValue("@Installments",Order.Installments);
            command.Parameters.AddWithValue("@PhoneNumber",Order.PhoneNumber);
            command.Parameters.AddWithValue("@Date",Order.Date);

            command.ExecuteNonQuery();
            
            command.CommandText = queryClearCart;
            command.Parameters.Clear();
            
            command.Parameters.AddWithValue("@CartId",cart.Id);
            command.ExecuteNonQuery();
            transaction.Commit();
            return true;
        }
        finally
        {
            conn.Close();
        }
    }
    public static List<AdvertisementClass> SqlGetAllAds(string query,List<string> Catlist)
    {
        using MySqlConnection conn = Config.NewConnection();

        MySqlCommand command = new MySqlCommand(query,conn);
        List<AdvertisementClass> list = new List<AdvertisementClass>();

        conn.Open();


        foreach(string category in Catlist)
        {    
            command.Parameters.Clear();
            command.Parameters.AddWithValue("@Category",category);
            using MySqlDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                AdvertisementClass ad = new AdvertisementClass()
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    ProductId = Convert.ToInt32(reader["ProductId"]),
                    StoreId = Convert.ToInt32(reader["StoreId"]),
                    Price = Convert.ToDecimal(reader["Price"]),
                    Discount = Convert.ToDecimal(reader["Discount"]),
                    StockQuantity = Convert.ToInt32(reader["StockQuantity"]),
                    Description = Convert.ToString(reader["Description"]),
                    Category = Convert.ToString(reader["Category"])
                };

                list.Add(ad);
            }
        }
        conn.Close();
        return list;
    }
    public static List<string> SqlGetAllCategories(string query)
    {
        using MySqlConnection conn = Config.NewConnection();
        MySqlCommand command = new MySqlCommand(query,conn);
        conn.Open();
        MySqlDataReader reader = command.ExecuteReader();

        List<string> list = new List<string>();
        while (reader.Read())
        {
            string Category = Convert.ToString(reader["Category"]);
            list.Add(Category);
        }
        conn.Close();
        return list;
    }
}