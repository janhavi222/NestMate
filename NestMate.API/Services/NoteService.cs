using Microsoft.EntityFrameworkCore;
using NestMate.API.Data;
using NestMate.API.DTOs;
using NestMate.API.Models;

namespace NestMate.API.Services;

public class NoteService : INoteService
{
    private readonly NestMateDbContext _context;

    public NoteService(NestMateDbContext context)
    {
        _context = context;
    }

    public async Task<NoteResponseDto> CreateNoteAsync(int userId, CreateNoteDto dto)
    {
        var user = await _context.Users.FindAsync(userId)
            ?? throw new KeyNotFoundException("User not found.");

        var note = new Note
        {
            Title = dto.Title,
            Content = dto.Content,
            IsShared = dto.IsShared,
            ReminderDate = dto.ReminderDate,
            Category = dto.Category,
            UserId = userId,
            FlatId = dto.IsShared ? user.FlatId : null,
            CreatedDate = DateTime.UtcNow
        };

        if (dto.IsShared && user.FlatId == null)
            throw new InvalidOperationException("You must belong to a flat to create shared notes.");

        _context.Notes.Add(note);
        await _context.SaveChangesAsync();

        return MapToDto(note, user.Name);
    }

    public async Task<NoteResponseDto> UpdateNoteAsync(int userId, int noteId, UpdateNoteDto dto)
    {
        var note = await _context.Notes.Include(n => n.User)
            .FirstOrDefaultAsync(n => n.Id == noteId && n.UserId == userId)
            ?? throw new KeyNotFoundException("Note not found or you don't have permission.");

        if (dto.Title != null) note.Title = dto.Title;
        if (dto.Content != null) note.Content = dto.Content;
        if (dto.ReminderDate != null) note.ReminderDate = dto.ReminderDate;
        if (dto.Category != null) note.Category = dto.Category;

        await _context.SaveChangesAsync();

        return MapToDto(note, note.User.Name);
    }

    public async Task DeleteNoteAsync(int userId, int noteId)
    {
        var note = await _context.Notes
            .FirstOrDefaultAsync(n => n.Id == noteId && n.UserId == userId)
            ?? throw new KeyNotFoundException("Note not found or you don't have permission.");

        _context.Notes.Remove(note);
        await _context.SaveChangesAsync();
    }

    public async Task<List<NoteResponseDto>> GetMyNotesAsync(int userId)
    {
        var notes = await _context.Notes
            .Include(n => n.User)
            .Where(n => n.UserId == userId && !n.IsShared)
            .OrderByDescending(n => n.CreatedDate)
            .ToListAsync();

        return notes.Select(n => MapToDto(n, n.User.Name)).ToList();
    }

    public async Task<List<NoteResponseDto>> GetSharedNotesAsync(int flatId)
    {
        var notes = await _context.Notes
            .Include(n => n.User)
            .Where(n => n.FlatId == flatId && n.IsShared)
            .OrderByDescending(n => n.CreatedDate)
            .ToListAsync();

        return notes.Select(n => MapToDto(n, n.User.Name)).ToList();
    }

    private static NoteResponseDto MapToDto(Note note, string userName)
    {
        return new NoteResponseDto
        {
            Id = note.Id,
            Title = note.Title,
            Content = note.Content,
            IsShared = note.IsShared,
            ReminderDate = note.ReminderDate,
            Category = note.Category,
            CreatedDate = note.CreatedDate,
            CreatedByUserName = userName
        };
    }
}
