using NestMate.API.DTOs;

namespace NestMate.API.Services;

public interface INoteService
{
    Task<NoteResponseDto> CreateNoteAsync(int userId, CreateNoteDto dto);
    Task<NoteResponseDto> UpdateNoteAsync(int userId, int noteId, UpdateNoteDto dto);
    Task DeleteNoteAsync(int userId, int noteId);
    Task<List<NoteResponseDto>> GetMyNotesAsync(int userId);
    Task<List<NoteResponseDto>> GetSharedNotesAsync(int flatId);
}
