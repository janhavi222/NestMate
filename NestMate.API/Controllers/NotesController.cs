using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NestMate.API.DTOs;
using NestMate.API.Services;

namespace NestMate.API.Controllers;

[Authorize]
public class NotesController : BaseApiController
{
    private readonly INoteService _noteService;

    public NotesController(INoteService noteService)
    {
        _noteService = noteService;
    }

    /// <summary>
    /// Create a personal or shared note.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<NoteResponseDto>> CreateNote([FromBody] CreateNoteDto dto)
    {
        var userId = GetUserId();
        var result = await _noteService.CreateNoteAsync(userId, dto);
        return CreatedAtAction(nameof(GetMyNotes), result);
    }

    /// <summary>
    /// Update an existing note (only the owner can update).
    /// </summary>
    [HttpPut("{noteId}")]
    public async Task<ActionResult<NoteResponseDto>> UpdateNote(int noteId, [FromBody] UpdateNoteDto dto)
    {
        var userId = GetUserId();
        var result = await _noteService.UpdateNoteAsync(userId, noteId, dto);
        return Ok(result);
    }

    /// <summary>
    /// Delete a note (only the owner can delete).
    /// </summary>
    [HttpDelete("{noteId}")]
    public async Task<ActionResult> DeleteNote(int noteId)
    {
        var userId = GetUserId();
        await _noteService.DeleteNoteAsync(userId, noteId);
        return NoContent();
    }

    /// <summary>
    /// Get all personal (non-shared) notes for the current user.
    /// </summary>
    [HttpGet("my-notes")]
    public async Task<ActionResult<List<NoteResponseDto>>> GetMyNotes()
    {
        var userId = GetUserId();
        var result = await _noteService.GetMyNotesAsync(userId);
        return Ok(result);
    }

    /// <summary>
    /// Get all shared notes for a specific flat.
    /// </summary>
    [HttpGet("shared/{flatId}")]
    public async Task<ActionResult<List<NoteResponseDto>>> GetSharedNotes(int flatId)
    {
        var result = await _noteService.GetSharedNotesAsync(flatId);
        return Ok(result);
    }

}
