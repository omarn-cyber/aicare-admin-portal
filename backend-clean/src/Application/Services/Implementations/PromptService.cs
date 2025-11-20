using AICare.Application.DTOs.Prompt;
using AICare.Application.Services.Interfaces;
using AICare.Domain.Entities;
using AICare.Domain.Interfaces;
using AutoMapper;

namespace AICare.Application.Services.Implementations;

public class PromptService : IPromptService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public PromptService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IEnumerable<PromptDto>> GetAllAsync()
    {
        var prompts = await _unitOfWork.Prompts.GetAllAsync();
        var activePrompts = prompts.Where(p => !p.IsDeleted);
        return _mapper.Map<IEnumerable<PromptDto>>(activePrompts);
    }

    public async Task<PromptDto?> GetByIdAsync(int id)
    {
        var prompt = await _unitOfWork.Prompts.GetByIdAsync(id);
        if (prompt == null || prompt.IsDeleted)
            return null;

        return _mapper.Map<PromptDto>(prompt);
    }

    public async Task<PromptDto> CreateAsync(CreatePromptDto dto, string createdBy)
    {
        var prompt = Prompt.Create(
            dto.Name,
            dto.Description,
            dto.PromptText,
            createdBy,
            dto.Variables,
            dto.Metadata
        );

        await _unitOfWork.Prompts.AddAsync(prompt);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<PromptDto>(prompt);
    }

    public async Task<PromptDto> UpdateAsync(int id, UpdatePromptDto dto, string updatedBy)
    {
        var prompt = await _unitOfWork.Prompts.GetByIdAsync(id);
        if (prompt == null || prompt.IsDeleted)
            throw new KeyNotFoundException($"Prompt with ID {id} not found");

        prompt.Update(
            dto.Name,
            dto.Description,
            dto.PromptText,
            dto.Variables,
            dto.Metadata,
            updatedBy
        );

        await _unitOfWork.Prompts.UpdateAsync(prompt);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<PromptDto>(prompt);
    }

    public async Task DeleteAsync(int id)
    {
        var prompt = await _unitOfWork.Prompts.GetByIdAsync(id);
        if (prompt == null || prompt.IsDeleted)
            throw new KeyNotFoundException($"Prompt with ID {id} not found");

        prompt.MarkAsDeleted("System");
        await _unitOfWork.Prompts.UpdateAsync(prompt);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task ActivateAsync(int id, string updatedBy)
    {
        var prompt = await _unitOfWork.Prompts.GetByIdAsync(id);
        if (prompt == null || prompt.IsDeleted)
            throw new KeyNotFoundException($"Prompt with ID {id} not found");

        prompt.Activate(updatedBy);
        await _unitOfWork.Prompts.UpdateAsync(prompt);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeactivateAsync(int id, string updatedBy)
    {
        var prompt = await _unitOfWork.Prompts.GetByIdAsync(id);
        if (prompt == null || prompt.IsDeleted)
            throw new KeyNotFoundException($"Prompt with ID {id} not found");

        prompt.Deactivate(updatedBy);
        await _unitOfWork.Prompts.UpdateAsync(prompt);
        await _unitOfWork.SaveChangesAsync();
    }
}
