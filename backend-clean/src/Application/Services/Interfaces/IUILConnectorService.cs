using AICare.Application.DTOs.UILConnector;

namespace AICare.Application.Services.Interfaces;

public interface IUILConnectorService
{
    Task<IEnumerable<UILConnectorDto>> GetAllAsync();
    Task<UILConnectorDto?> GetByIdAsync(int id);
    Task<UILConnectorDto?> GetByExternalIdAsync(string externalId);
    Task<UILConnectorDto> CreateAsync(CreateUILConnectorDto dto, string createdBy);
    Task<UILConnectorDto> UpdateAsync(int id, UpdateUILConnectorDto dto, string updatedBy);
    Task DeleteAsync(int id, string deletedBy);
    Task<UILConnectorDto> ActivateAsync(int id, string updatedBy);
    Task<UILConnectorDto> DeactivateAsync(int id, string updatedBy);
    Task<TestConnectionResultDto> TestConnectionAsync(int id, TestConnectionDto? testDto = null);
    Task<UILConnectorDto> UpdateCompletenessAsync(int id, int percentage, List<string> missingFields, List<string> suggestions, string updatedBy);
}
