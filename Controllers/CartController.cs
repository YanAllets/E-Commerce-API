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

public class CartController : ControllerBase
{
    private readonly AccountService _accountService;
    //ta chamando por instacia pq o safado nao vem se for cru na classe (readonly la de baixo das 
    // classes subsequentes)
    [HttpPost("AddToCart")]
    [Authorize]
    public IActionResult AddToCart(int AdId,int quantity)
    {
        string? id = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!int.TryParse(id, out int UserId))
        {
            return Forbid();
        }
        if (!CommerceService.AddToCart(AdId,quantity,UserId))
        {
            return NotFound();
        }
        return Ok();
    }
    [HttpPost("ViewCart")]
    [Authorize]
    public IActionResult ViewCart()
    {
        string? id = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!int.TryParse(id, out int UserId))
        {
            return Forbid();
        }
        var result = CommerceService.ViewCart(UserId);
        if (result.boolean)
        {
            return Ok(result.list);
        }
        else
        {
            return NotFound("There is no items in this cart account");
        }
    }
    [HttpPost("RemoveFromCart")]
    [Authorize]
    public IActionResult RemoveFromCart(int AdId,int quantity)
    {
        string? id = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!int.TryParse(id, out int UserId))
        {
            return Forbid();
        }
    
        bool result = CommerceService.RemoveFromCart(quantity,AdId,UserId);
        if (result)
        {
            return Ok();
        }
        else
        {
            return NotFound("Invalid Advertisement or delete value");
        }
    }
    [HttpPost("Buy")]
    [Authorize]
    public IActionResult Buy(string paymentMethod,int installments)
    {
        string? id = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!int.TryParse(id, out int UserId))
        {
            return Forbid();
        }

        if (CommerceService.Buy(UserId, paymentMethod, installments))
        {
            return Ok();
        }
        else
        {
            return NotFound();
        }
    }
    [HttpPost("MakeReview")]
    [Authorize]
    public IActionResult MakeReview(ReviewClass review)
    {
        string? id = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!int.TryParse(id, out int UserId))
        {
            return Forbid();
        }
        CommerceService.MakeReview(review,UserId);
        return Ok();
    }
}