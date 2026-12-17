using Microsoft.AspNetCore.Mvc;
using ECAPI.Models;
using ECAPI.CommerceService;
using ECAPI.StoreService;
using ECAPI.AccountService;
using ECAPI.HashService;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using ECAPI.AuthenticationService;
namespace E_CommerceApi.Controllers;


[ApiController]
[Route("api/[controller]")]

public class StoresController : ControllerBase
{
    private readonly AccountService _accountService;
    private readonly StoreService _StoreService;

    //ta chamando por instacia pq o safado nao vem se for cru na classe (readonly la de baixo das 
    // classes subsequentes)
    
    [HttpPost("CreateStore")]
    [Authorize]
    public IActionResult CreateStore(StoreClass Store)
    {
        string? id = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!int.TryParse(id, out int UserId))
        {
            return Forbid();
        }

        return Ok(_StoreService.CreateStore(Store,UserId));
    }
}