using AICare.Application.DTOs.Tool;
using AICare.Application.Services.Interfaces;
using AICare.Domain.Entities;
using AICare.Domain.Interfaces;
using AutoMapper;

namespace AICare.Application.Services.Implementations;

public class ToolService : IToolService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ToolService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IEnumerable<ToolDto>> GetAllAsync()
    {
        var tools = await _unitOfWork.Tools.GetAllAsync();
        var activeTools = tools.Where(t => !t.IsDeleted);
        return _mapper.Map<IEnumerable<ToolDto>>(activeTools);
    }

    public async Task<ToolDto?> GetByIdAsync(int id)
    {
        var tool = await _unitOfWork.Tools.GetByIdAsync(id);
        if (tool == null || tool.IsDeleted)
            return null;

        return _mapper.Map<ToolDto>(tool);
    }

    public async Task<ToolDto> CreateAsync(CreateToolDto dto, string createdBy)
    {
        var tool = Tool.Create(
            dto.Name,
            dto.Description,
            dto.ToolType,
            createdBy,
            dto.InputSchema,
            dto.OutputSchema,
            dto.Configuration
        );

        await _unitOfWork.Tools.AddAsync(tool);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<ToolDto>(tool);
    }

    public async Task<ToolDto> UpdateAsync(int id, UpdateToolDto dto, string updatedBy)
    {
        var tool = await _unitOfWork.Tools.GetByIdAsync(id);
        if (tool == null || tool.IsDeleted)
            throw new KeyNotFoundException($"Tool with ID {id} not found");

        tool.Update(
            dto.Name,
            dto.Description,
            dto.InputSchema,
            dto.OutputSchema,
            dto.Configuration,
            updatedBy
        );

        await _unitOfWork.Tools.UpdateAsync(tool);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<ToolDto>(tool);
    }

    public async Task DeleteAsync(int id)
    {
        var tool = await _unitOfWork.Tools.GetByIdAsync(id);
        if (tool == null || tool.IsDeleted)
            throw new KeyNotFoundException($"Tool with ID {id} not found");

        tool.MarkAsDeleted("System");
        await _unitOfWork.Tools.UpdateAsync(tool);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task ActivateAsync(int id, string updatedBy)
    {
        var tool = await _unitOfWork.Tools.GetByIdAsync(id);
        if (tool == null || tool.IsDeleted)
            throw new KeyNotFoundException($"Tool with ID {id} not found");

        tool.Activate(updatedBy);
        await _unitOfWork.Tools.UpdateAsync(tool);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeactivateAsync(int id, string updatedBy)
    {
        var tool = await _unitOfWork.Tools.GetByIdAsync(id);
        if (tool == null || tool.IsDeleted)
            throw new KeyNotFoundException($"Tool with ID {id} not found");

        tool.Deactivate(updatedBy);
        await _unitOfWork.Tools.UpdateAsync(tool);
        await _unitOfWork.SaveChangesAsync();
    }
}
