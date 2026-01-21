using GoodCrocobot.Models;
using GoodCrocobot.Services.Helpers;
using GoodCrocobot.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GoodCrocobot.Controllers;

[ApiController]
[Route("api")]
public class CsLogParsingController(ICsLogParsingService parser) : ControllerBase
{
    [HttpGet("sampleStats")]
    [ProducesResponseType(typeof(MatchStats), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MatchStats>> SampleStats()
    {
        var filePath = "NAVIvsVitaGF-Nuke.txt";
        if (!System.IO.File.Exists(filePath))
            return NotFound("Default log file not found.");

        await using var stream = System.IO.File.OpenRead(filePath);
        if (!LogHelper.IsValidLogFile(stream))
            return BadRequest("Invalid log file format.");

        using var reader = new StreamReader(stream);
        var stats = await parser.ParseAsync(reader);
        return Ok(stats);
    }

    [HttpPost("upload")]
    [ProducesResponseType(typeof(MatchStats), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<MatchStats>> UploadStats(IFormFile? file)
    {
        if (file == null || file.Length == 0)
            return BadRequest("No file uploaded.");

        await using var stream = file.OpenReadStream();
        if (!LogHelper.IsValidLogFile(stream))
            return BadRequest("Invalid log file format.");

        using var reader = new StreamReader(stream);
        try
        {
            var stats = await parser.ParseAsync(reader);
            return Ok(stats);
        }
        catch (Exception e)
        {
            return BadRequest(e);
        }
    }
}
