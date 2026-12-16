using Microsoft.AspNetCore.Mvc;
using MicroserviceSongControllerV5.Interfaces;
using MicroserviceSongControllerV5.Models;

namespace MicroserviceSongControllerV5.Controllers;

[ApiController]
[Route("api/songs")]
[Produces("application/json")]
public sealed class SongsController(ISongService service) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<Song>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<Song>>> GetAll(CancellationToken cancellationToken)
    {
        var songs = await service.GetAllAsync(cancellationToken);
        return Ok(songs);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Song), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Song>> GetById(int id, CancellationToken cancellationToken)
    {
        var song = await service.GetByIdAsync(id, cancellationToken);
        return song is null ? NotFound() : Ok(song);
    }

    [HttpPost]
    [ProducesResponseType(typeof(Song), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Song>> Create(
        SongRequest request,
        CancellationToken cancellationToken)
    {
        var song = await service.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = song.ID_SONG }, song);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        int id,
        SongRequest request,
        CancellationToken cancellationToken)
    {
        var song = await service.UpdateAsync(id, request, cancellationToken);
        return song is null ? NotFound() : NoContent();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await service.DeleteAsync(id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}
