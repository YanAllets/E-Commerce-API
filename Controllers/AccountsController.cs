using Microsoft.AspNetCore.Mvc;
using ECAPI.Models;
using ECAPI.CommerceService;
using ECAPI.StoreService;
using ECAPI.AccountService;
using ECAPI.HashService;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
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
}