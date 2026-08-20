using Microsoft.AspNetCore.Mvc;
using ShiftLogger.Api.Models;
using ShiftLogger.Api.Services;

namespace ShiftLogger.Api.Controllers;

[ApiController]
[Route("api/[controller]")]


public class ShiftsController : ControllerBase
{
    private readonly IShiftService _service;

    public ShiftsController(IShiftService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_service.GetAll());
    }

    [HttpGet("{Id}")]
    public IActionResult GetById(int Id)
    {
        var shift = _service.GetById(Id);
        if (shift == null) return NotFound();
        return Ok(shift);
    }

    [HttpPost]
    public IActionResult Create(Shift shift)
    {
        var created = _service.Create(shift);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, Shift shift)
    {
        var updated = _service.Update(id, shift);
        if (updated == null) return NotFound();
        return Ok(updated);
    }
}