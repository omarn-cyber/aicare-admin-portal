using AICare.Application.DTOs.Common;
using AICare.Application.DTOs.AuditLogs;

namespace AICare.Application.Services.Interfaces;

public interface IAuditLogService
{
    Task<AuditLogDto?> GetByIdAsync(Guid auditlogid, CancellationToken cancellationToken = default);
    Task<PaginatedResponse<AuditLogDto>> GetAllAsync(int page, int pageSize, string? search = null, CancellationToken cancellationToken = default);
    Task<AuditLogDto> CreateAsync(CreateAuditLogDto createDto, CancellationToken cancellationToken = default);
    Task<AuditLogDto?> UpdateAsync(Guid auditlogid, UpdateAuditLogDto updateDto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid auditlogid, CancellationToken cancellationToken = default);
}
