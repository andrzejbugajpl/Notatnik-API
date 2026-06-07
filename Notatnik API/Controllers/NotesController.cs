using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Notatnik_API.Data;
using Notatnik_API.Dtos;
using Notatnik_API.Models;

namespace Notatnik_API.Controllers;

[ApiController]
[Authorize]
[Route("notes")]
public class NotesController : ControllerBase
{
    private readonly AppDbContext _context;

    public NotesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<NoteResponse>>> GetNotes()
    {
        var userId = GetCurrentUserId();

        var notes = await _context.Notes
            .Where(n => n.UserId == userId)
            .Select(n => new NoteResponse
            {
                Id = n.Id,
                Content = n.Content
            })
            .ToListAsync();

        return Ok(notes);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<NoteResponse>> GetNote(int id)
    {
        var userId = GetCurrentUserId();

        var note = await _context.Notes
            .Where(n => n.Id == id && n.UserId == userId)
            .Select(n => new NoteResponse
            {
                Id = n.Id,
                Content = n.Content
            })
            .FirstOrDefaultAsync();

        if (note is null)
        {
            return NotFound();
        }

        return Ok(note);
    }

    [HttpPost]
    public async Task<ActionResult<NoteResponse>> CreateNote(NoteCreateRequest request)
    {
        var userId = GetCurrentUserId();

        if (string.IsNullOrWhiteSpace(request.Content))
        {
            return BadRequest();
        }

        var note = new Note
        {
            Content = request.Content,
            UserId = userId
        };

        _context.Notes.Add(note);
        await _context.SaveChangesAsync();

        var response = new NoteResponse
        {
            Id = note.Id,
            Content = note.Content
        };

        return CreatedAtAction(nameof(GetNote), new { id = note.Id }, response);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateNote(int id, NoteUpdateRequest request)
    {
        var userId = GetCurrentUserId();

        if (string.IsNullOrWhiteSpace(request.Content))
        {
            return BadRequest();
        }

        var note = await _context.Notes
            .FirstOrDefaultAsync(n => n.Id == id);

        if (note is null)
        {
            return NotFound();
        }

        if (note.UserId != userId)
        {
            return Forbid();
        }

        note.Content = request.Content;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteNote(int id)
    {
        var userId = GetCurrentUserId();

        var note = await _context.Notes
            .FirstOrDefaultAsync(n => n.Id == id);

        if (note is null)
        {
            return NotFound();
        }

        if (note.UserId != userId)
        {
            return Forbid();
        }

        _context.Notes.Remove(note);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private int GetCurrentUserId()
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (userIdClaim is null)
        {
            throw new UnauthorizedAccessException();
        }

        return int.Parse(userIdClaim);
    }
}