using NestMate.API.DTOs;

namespace NestMate.API.Services;

public interface ISettlementService
{
    Task<SettlementResponseDto> SettleUpAsync(int userId, CreateSettlementDto dto);
    Task<List<SettlementResponseDto>> GetFlatSettlementsAsync(int flatId);
    Task<BalanceSummaryDto> GetBalancesAsync(int flatId);
    Task<List<FlatmateProfileDto>> GetFlatmateProfilesAsync(int flatId);
}
