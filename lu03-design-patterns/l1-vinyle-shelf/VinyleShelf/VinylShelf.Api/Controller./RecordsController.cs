using Microsoft.AspNetCore.Mvc;
using VinylShelf.Core.Models;
using VinylShelf.Core.Services;

namespace VinylShelf.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RecordsController(RecordService recordService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<RecordDto>>> GetAll()
    {
        var records = await recordService.GetAllRecordsAsync();
        return Ok(records);
    }

    //Only returns Green Album
    [HttpGet("classics")]
    public async Task<ActionResult<IEnumerable<RecordDto>>> GetClassics()
    {
        var classics = await recordService.GetModernClassicsAsync();
        return Ok(classics);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<RecordDto>> GetById(Guid id)
    {
        var records = await recordService.GetAllRecordsAsync();
        var record = records.FirstOrDefault(x => x.Id == id);

        return record is not null ? Ok(record) : NotFound();
    }

    [HttpGet("random")]
    public async Task<ActionResult<RecordDto>> GetRandom()
    {
        var record = await recordService.GetRandomRecordAsync();

        if (record == null)
        {
            return NotFound("Your shelf is empty! Add some wax.");
        }

        return Ok(record);
    }
}