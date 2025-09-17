using Paltrack.Core.DTOs;
using Paltrack.Core.Entities;
using Paltrack.Core.Interfaces;

namespace Paltrack.Application.Services;

public class GridService : IGridService
{
    private readonly IUnitOfWork _unitOfWork;

    public GridService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public IQueryable<GridItem> GetGridItemsQueryable()
    {
        return _unitOfWork.Repository<GridItem>().GetQueryable();
    }

    public async Task<ApiResponse<GridItemDto>> GetGridItemByIdAsync(int id)
    {
        try
        {
            var gridItem = await _unitOfWork.Repository<GridItem>().GetByIdAsync(id);
            if (gridItem == null)
            {
                return ApiResponse<GridItemDto>.ErrorResult("Grid item not found");
            }

            var gridItemDto = MapToDto(gridItem);
            return ApiResponse<GridItemDto>.SuccessResult(gridItemDto);
        }
        catch (Exception ex)
        {
            return ApiResponse<GridItemDto>.ErrorResult($"Failed to get grid item: {ex.Message}");
        }
    }

    private static GridItemDto MapToDto(GridItem gridItem)
    {
        return new GridItemDto
        {
            Id = gridItem.Id,
            Name = gridItem.Name,
            Category = gridItem.Category,
            Price = gridItem.Price,
            Quantity = gridItem.Quantity,
            CreatedDate = gridItem.CreatedDate,
            Description = gridItem.Description,
            IsActive = gridItem.IsActive,
            Supplier = gridItem.Supplier,
            Status = gridItem.Status
        };
    }
}

