using ApiNet10.Domain.Common;
using ApiNet10.Application.DTOs;
using ApiNet10.Application.Features.Acquisitions.Commands;
using ApiNet10.Application.Features.Acquisitions.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ApiNet10.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AcquisitionsController : ControllerBase
{
    private readonly IMediator _mediator;

    public AcquisitionsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Get all acquisitions with pagination and filtering
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<PagedResult<AcquisitionResponseDto>>> GetAll([FromQuery] GetAllAcquisitionsQuery query)
    {
        Serilog.Log.Information(JsonSerializer.Serialize(query));
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    /// <summary>
    /// Get all acquisitions without pagination
    /// </summary>
    [HttpGet("all")]
    public async Task<ActionResult<IEnumerable<AcquisitionResponseDto>>> GetAllNoPagination()
    {
        var result = await _mediator.Send(new GetAllAcquisitionsNoPaginationQuery());
        return Ok(result);
    }

    /// <summary>
    /// Get a specific acquisition by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<AcquisitionResponseDto>> GetById(int id)
    {
        var result = await _mediator.Send(new GetAcquisitionByIdQuery(id));
        
        if (result == null)
            return NotFound(new { message = "Adquisición no encontrada" });

        return Ok(result);
    }

    /// <summary>
    /// Get the history of changes for a specific acquisition
    /// </summary>
    [HttpGet("{id}/history")]
    public async Task<ActionResult<IEnumerable<AcquisitionHistoryDto>>> GetHistory(int id)
    {
        // First check if acquisition exists
        var acquisition = await _mediator.Send(new GetAcquisitionByIdQuery(id));
        if (acquisition == null)
            return NotFound(new { message = "Adquisición no encontrada" });

        var history = await _mediator.Send(new GetAcquisitionHistoryQuery(id));
        return Ok(history);
    }

    /// <summary>
    /// Create a new acquisition
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<AcquisitionResponseDto>> Create([FromBody] CreateAcquisitionDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var created = await _mediator.Send(new CreateAcquisitionCommand(dto));
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>
    /// Update an existing acquisition
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<AcquisitionResponseDto>> Update(int id, [FromBody] UpdateAcquisitionDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var updated = await _mediator.Send(new UpdateAcquisitionCommand(id, dto));
        
        if (updated == null)
            return NotFound(new { message = "Adquisición no encontrada" });

        return Ok(updated);
    }

    /// <summary>
    /// Deactivate an acquisition (soft delete)
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult> Deactivate(int id)
    {
        var result = await _mediator.Send(new DeactivateAcquisitionCommand(id));
        
        if (!result)
            return NotFound(new { message = "Adquisición no encontrada" });

        return Ok(new { message = "Adquisición desactivada exitosamente" });
    }
}
