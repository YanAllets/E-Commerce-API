using ECAPI.Models;
using ECAPI.CommerceService;
using ECAPI.DataBase;
using ECAPI.AuthenticationService;
using ECAPI.HashService;
using System.Security.Claims;

namespace ECAPI.AccountService;

public class AccountService
{
    private readonly JwtService _jwtService;

    public AccountService(JwtService jwtService)
    {
        _jwtService = jwtService;
    }
    public (bool success,object? user,string? token) LogIn(UserClass user)
    {
        user.Password = HashService.HashService.GenerateHash(user.Password);
        
        string queryEmail = "select count(id) from users where Email = @Email;";
        string queryPassword = "select count(id) from users where Email = @Email and Password = @Password;";
        string queryDatabaseId = "select id from users where Email = @Email and Password = @Password;";

        int success1 = DBService.SqlScalarClass(queryEmail,user);
        int success2 = DBService.SqlScalarClass(queryPassword,user);
        int success = success1 + success2;

        if(success >= 1 )
        {
            if (success == 2)
            {                
                int DataBaseId = DBService.SqlScalarClass(queryDatabaseId,user);
                string queryHasStore = $"select if(role = 'StoreOwner',1,0) from users where id = {DataBaseId}";

                if (DBService.SqlScalar(queryHasStore) == 1)
                {
                    string token = _jwtService.GenerateToken(DataBaseId,new Claim(ClaimTypes.Role,"StoreOwner"));
                    return (true,user,token);
                }
                else
                {
                    string token = _jwtService.GenerateToken(DataBaseId,null);
                    return (true,user,token);
                }
            }
            else
            {
                return (false,user,null);
            }
        }
        else
        {
            return (false,null,null);
        }
    }
    public (bool success,string token) SingUp(UserClass user)
    {
        user.Password = HashService.HashService.GenerateHash(user.Password);
        string query = $"insert into users (Id, Email, Name, Password, Adress, PhoneNumber, BirthDate,Role) Values (@Id, @Email, @Name, @Password, @Adress, @PhoneNumber, @BirthDate,'Buyer');";
        DBService.NonSqlQueryClass(query,user);

        string queryDatabaseId = "select id from users where Email = @Email and Password = @Password;";
        int DBUserId = DBService.SqlScalarClass(queryDatabaseId,user);

        string queryCreateCart = $"insert into cart (UserId) values ({DBUserId})";
        DBService.NonSqlQuery(queryCreateCart);

        string token = _jwtService.GenerateToken(DBUserId,null);

        return (true,token);
    }
    public static bool ThisUserExist(int id)
    {
        string query = $"select Count(id) from users where id = {id}";
        int i =DBService.SqlScalar(query);
        if(i != 0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    public AccountResponseClass ViewAccount(int id)
    {
        string query = $"SELECT Id, Email, Name, Adress, PhoneNumber, BirthDate, Balance, Role FROM ecommerce.users where id = {id}";
        AccountResponseClass user = DBService.SqlReadAccountResponse(query);
        return user;
    }
    public string EditProfile(int userId,UserClass EditedUser)
    {
        if (ThisUserExist(userId))
        {
            EditedUser.Password = HashService.HashService.GenerateHash(EditedUser.Password);
            
            string queryUpdate = $"update users set Email = @Email, Name = @Name, Password = @Password, Adress = @Adress, PhoneNumber = @PhoneNumber, BirthDate = @BirthDate where id = {userId}";
            DBService.NonSqlQueryClass(queryUpdate,EditedUser);
            return "Success";
        }
        else
        {
            return "This account does NOT exist";
        }
    }
}
