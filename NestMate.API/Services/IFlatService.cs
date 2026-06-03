using NestMate.API.DTOs;

namespace NestMate.API.Services;

public interface IFlatService
{
    Task<FlatResponseDto> CreateFlatAsync(int userId, CreateFlatDto dto);
    Task<FlatResponseDto> JoinFlatAsync(int userId, JoinFlatDto dto);
    Task<FlatResponseDto> GetFlatDetailsAsync(int flatId);
    Task<FlatResponseDto> GetMyFlatAsync(int userId);
    Task<FlatResponseDto> MakeAdminAsync(int requesterId, int targetUserId);
    Task<FlatResponseDto> RemoveMemberAsync(int requesterId, int targetUserId);
    Task<FlatResponseDto> UpdateFlatNameAsync(int requesterId, UpdateFlatDto dto);
}
