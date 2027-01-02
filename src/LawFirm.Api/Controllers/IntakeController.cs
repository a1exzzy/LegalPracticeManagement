using LawFirm.Application.Features.Intakes;
using LawFirm.Application.Features.Intakes.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace LawFirm.Api.Controllers;

[ApiController]
[Route("api/intakes")]
public class IntakeController : ControllerBase
{
    private readonly IIntakeService _intakeService;

    public IntakeController(IIntakeService intakes)
    {
        _intakeService = intakes;
    }

    //List
    [HttpGet("List")]
    public async Task<IActionResult> List([FromQuery] IntakeListRequest request)
    {
        var result = await _intakeService.ListAsync(request);
        return Ok(result);
    }

    [HttpGet("{id:int}", Name = nameof(GetIntakeById))]
    public async Task<IActionResult> GetIntakeById (int id)
    {
        var result = await _intakeService.GetByIdAsync(id);
        return result.IsSuccess ? Ok(result.Value) : NotFound(result.Error);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateIntakeRequest request)
    {
        var result = await _intakeService.CreateAsync(request);
        return result.IsSuccess
            ? CreatedAtAction(nameof(GetIntakeById),new {id = result.Value!.Id}, result.Value)
            : BadRequest(result.Error);
    }
    
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateIntakeRequest request)
    {
        var result = await _intakeService.UpdateAsync(id, request);
        if (result.IsSuccess)
            return Ok(result.Value);

        if (result.Error!.Code == "not_found")
            return NotFound(result.Error);
        if (result.Error.Code == "conflict")
            return Conflict(result.Error);
        return BadRequest(result.Error);
    }

    //等写了matter 再写ConvertAsync



}
