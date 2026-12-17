using Microsoft.AspNetCore.Mvc;
using ECAPI.Models;
using ECAPI.CommerceService;
using ECAPI.StoreService;
using ECAPI.AccountService;
using ECAPI.HashService;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using System.Net;
namespace E_CommerceApi.Controllers;


[ApiController]
[Route("api/[controller]")]

public class AuthController : ControllerBase
{
    private readonly AccountService _accountService;
    //ta chamando por instacia pq o safado nao vem se for cru na classe (readonly la de baixo das 
    // classes subsequentes)
    public AuthController(AccountService accountService)
    {
        _accountService = accountService;
    }    
     [HttpPost("Login")]
    [AllowAnonymous]
    public IActionResult LogIn(UserClass User)
    {
        var result = _accountService.LogIn(User);
        if (result.success == true && result.user != null)
        {
            return Ok(result.token);
        }
        else if (result.success == false && result.user != null)
        {
            return NotFound("Wrong Password");
        }
        else if(result.success == false && result.user == null)
        {
            return NotFound("This email in non registered");
        }
        return NotFound();
    }
    
    [HttpPost("SingUp")]
    [AllowAnonymous]
    public IActionResult CreateUser(UserClass User)
    {
        var result = _accountService.SingUp(User);
        return Ok(result.token);
    }
    [HttpPost("teste")]
    [AllowAnonymous]
    public IActionResult ShowCatalog()
    {
        return Ok(CommerceService.ShowCatalog());
    }
}