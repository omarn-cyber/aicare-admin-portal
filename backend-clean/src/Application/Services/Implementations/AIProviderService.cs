using AICare.Application.DTOs.AIProvider;
using AICare.Application.Services.Interfaces;
using AICare.Domain.Entities;
using AICare.Domain.Interfaces;
using AutoMapper;

namespace AICare.Application.Services.Implementations;

public class AIProviderService : IAIProviderService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public AIProviderService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IEnumerable<AIProviderDto>> GetAllAsync()
    {
        var providers = await _unitOfWork.AIProviders.GetAllAsync();
        var activeProviders = providers.Where(p => !p.IsDeleted);
        return _mapper.Map<IEnumerable<AIProviderDto>>(activeProviders);
    }

    public async Task<AIProviderDto?> GetByIdAsync(int id)
    {
        var provider = await _unitOfWork.AIProviders.GetByIdAsync(id);
        if (provider == null || provider.IsDeleted)
            return null;

        return _mapper.Map<AIProviderDto>(provider);
    }

    public async Task<AIProviderDto> CreateAsync(CreateAIProviderDto dto, string createdBy)
    {
        var provider = AIProvider.Create(
            dto.Name,
            dto.ProviderType,
            createdBy,
            dto.ApiEndpoint,
            dto.ApiKey,
            dto.ModelName,
            dto.Temperature,
            dto.MaxTokens,
            dto.AdditionalConfig
        );

        await _unitOfWork.AIProviders.AddAsync(provider);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<AIProviderDto>(provider);
    }

    public async Task<AIProviderDto> UpdateAsync(int id, UpdateAIProviderDto dto, string updatedBy)
    {
        var provider = await _unitOfWork.AIProviders.GetByIdAsync(id);
        if (provider == null || provider.IsDeleted)
            throw new KeyNotFoundException($"AI Provider with ID {id} not found");

        provider.Update(
            dto.Name,
            dto.ApiEndpoint,
            dto.ApiKey,
            dto.ModelName,
            dto.Temperature,
            dto.MaxTokens,
            dto.AdditionalConfig,
            updatedBy
        );

        await _unitOfWork.AIProviders.UpdateAsync(provider);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<AIProviderDto>(provider);
    }

    public async Task DeleteAsync(int id)
    {
        var provider = await _unitOfWork.AIProviders.GetByIdAsync(id);
        if (provider == null || provider.IsDeleted)
            throw new KeyNotFoundException($"AI Provider with ID {id} not found");

        provider.MarkAsDeleted("System");
        await _unitOfWork.AIProviders.UpdateAsync(provider);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task ActivateAsync(int id, string updatedBy)
    {
        var provider = await _unitOfWork.AIProviders.GetByIdAsync(id);
        if (provider == null || provider.IsDeleted)
            throw new KeyNotFoundException($"AI Provider with ID {id} not found");

        provider.Activate(updatedBy);
        await _unitOfWork.AIProviders.UpdateAsync(provider);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeactivateAsync(int id, string updatedBy)
    {
        var provider = await _unitOfWork.AIProviders.GetByIdAsync(id);
        if (provider == null || provider.IsDeleted)
            throw new KeyNotFoundException($"AI Provider with ID {id} not found");

        provider.Deactivate(updatedBy);
        await _unitOfWork.AIProviders.UpdateAsync(provider);
        await _unitOfWork.SaveChangesAsync();
    }
}
