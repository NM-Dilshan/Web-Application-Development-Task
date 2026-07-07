using Microsoft.AspNetCore.Mvc;
using SalesOrderAPI.Application.Interfaces;
using SalesOrderAPI.Application.DTOs;

namespace SalesOrderAPI.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ItemsController : ControllerBase
{
    private readonly IItemService _itemService;

    public ItemsController(IItemService itemService)
    {
        _itemService = itemService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var items = await _itemService.GetAllAsync(cancellationToken);
        return Ok(items);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var item = await _itemService.GetByIdAsync(id, cancellationToken);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpGet("code/{itemCode}")]
    public async Task<IActionResult> GetByCode(string itemCode, CancellationToken cancellationToken)
    {
        var item = await _itemService.GetByCodeAsync(itemCode, cancellationToken);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpGet("description/{description}")]
    public async Task<IActionResult> GetByDescription(string description, CancellationToken cancellationToken)
    {
        var item = await _itemService.GetByDescriptionAsync(description, cancellationToken);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateItemDto request, CancellationToken cancellationToken)
    {
        var created = await _itemService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.ItemId }, created);
    }
}
