using System.Security.Cryptography;
using System.Text;
using ECAPI.Models;
using ECAPI.StoreService;
using ECAPI.DataBase;

namespace ECAPI.HashService;

public class HashService
{
    public static string GenerateHash(string Password)
    {
        byte[] bytes = Encoding.UTF8.GetBytes(Password);
        SHA256 sha = SHA256.Create();
        byte[] hash = sha.ComputeHash(bytes);
        string HashString = Convert.ToHexString(hash);
        return HashString;
    }
}