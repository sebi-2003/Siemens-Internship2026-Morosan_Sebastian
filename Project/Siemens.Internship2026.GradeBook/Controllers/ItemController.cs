using Microsoft.AspNetCore.Mvc;
using Siemens.Internship2026.GradeBook.Interfaces;

namespace Siemens.Internship2026.GradeBook.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ItemController : ControllerBase
{
    private readonly IItemService _itemService;
    private readonly ILogger<ItemController> _logger;

    public ItemController(IItemService itemService, ILogger<ItemController> logger)
    {
        _itemService = itemService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        _logger.LogInformation("GET api/item called");

        var items = await _itemService.GetAllAsync();

        return Ok(items);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        _logger.LogInformation("GET api/item/{Id} called", id);

        var item = await _itemService.GetByIdAsync(id);

        if (item == null)
        {
            return NotFound($"Item with Id {id} was not found.");
        }

        return Ok(item);
    }

    [HttpGet("passing-active")]
    public async Task<IActionResult> GetFirstPassingActive([FromQuery] int n)
    {
        if (n <= 0)
        {
            return BadRequest("N must be a positive integer.");
        }

        var items = await _itemService.GetFirstPassingActiveAsync(n);

        return Ok(items);
    }
}