using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace OAuthTwo.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ItemsController : ControllerBase
{
    private static readonly List<Item> _items = new()
    {
        new Item { Id = 1, Name = "Laptop", Price = 1200.50m },
        new Item { Id = 2, Name = "Teclado Mecánico", Price = 80.00m },
        new Item { Id = 3, Name = "Ratón Inalámbrico", Price = 45.99m }
    };

    [HttpGet]
    public ActionResult Get()
    {
        return Ok(_items);
    }
}

public class Item
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
}
