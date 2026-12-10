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

public class PAController : ControllerBase
{
    private readonly AccountService _accountService;
    //ta chamando por instacia pq o safado nao vem se for cru na classe (readonly la de baixo das 
    // classes subsequentes)
    // PA significa Products and Advertisements eu tinha colocado P&A mas nao deu certo, & é um operador
    [HttpPost("CreateProduct")]
    [Authorize]
    public IActionResult CreateProduct(ProductClass Product)
    {
        StoreService.CreateProduct(Product);
        return Ok("ok");
    }
    [HttpPost("CreateAd")]
    [Authorize]
    public IActionResult CreateAd(AdvertisementClass Ad)
    {
        var result = StoreService.CreateAd(Ad);
        if(result.success)
        {
            return Ok("ok");
        }
        else
        {
            return NotFound(result.message);
        }
    }    
}