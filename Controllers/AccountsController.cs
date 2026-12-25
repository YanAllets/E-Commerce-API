using Microsoft.AspNetCore.Mvc;
using ECAPI.Models;
using ECAPI.CommerceService;
using ECAPI.StoreService;
using ECAPI.AccountService;
using ECAPI.HashService;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using ECAPI.DataBase;
namespace E_CommerceApi.Controllers;


[ApiController]
[Route("api/[controller]")]

public class AccountsController : ControllerBase
{
    private readonly AccountService _accountService;
    //ta chamando por instacia pq o safado nao vem se for cru na classe (readonly la de baixo das 
    // classes subsequentes)
    public AccountsController(AccountService accountService)
    {
        _accountService = accountService;
    }
    [HttpPost("ViewAccount")]
    [Authorize]
    public IActionResult ViewAccount()
    {
        string? idValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!int.TryParse(idValue, out int userId))
        {
            return Forbid();
        }
        return Ok(_accountService.ViewAccount(userId));
    }
    [HttpPost("EditProfile")]
    [Authorize]
    public IActionResult EditProfile(UserClass EditedUser)
    {
        string? id = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!int.TryParse(id, out int UserId))
        {
            return Forbid();
        }
        return Ok(_accountService.EditProfile(UserId,EditedUser));
    }
    [HttpPost("ViewOrders")]
    [Authorize]
    public IActionResult ShowExpenses()
    {
        string? id = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!int.TryParse(id, out int UserId))
        {
            return Forbid();
        }

        return Ok(DBService.sqlReadOrdersList($"SELECT * FROM ecommerce.orders where Userid = {UserId}"));
    }
    [HttpPost("SelectOrder")]
    [Authorize]
    public IActionResult ViewOrderItems(int OrderId)
    {
        string? id = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!int.TryParse(id, out int UserId))
        {
            return Forbid();
        }

        OrderItemsClass order = new OrderItemsClass()
        {
            Id = OrderId
        };
        return Ok(DBService.sqlReadOrdersList("select count(Id) from orders where Id = @Id and UserId = @UserId"));
        // o cliente pode selecionar a order mas eu ainda preciso ver como evito de ele ver algo que nao é de sua posse
    }
}