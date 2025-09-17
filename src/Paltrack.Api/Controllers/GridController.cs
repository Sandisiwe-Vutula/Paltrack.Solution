using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Paltrack.Application.Services;
using Paltrack.Core.DTOs;
using Paltrack.Core.Interfaces;

namespace Paltrack.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class GridController : ControllerBase
{
    private readonly IGridService _gridService;

    public GridController(IGridService gridService)
    {
        _gridService = gridService;
    }

    /// <summary>
    /// Get all grid items with basic filtering and paging
    /// </summary>
    /// <param name="skip">Number of items to skip</param>
    /// <param name="take">Number of items to take</param>
    /// <param name="search">Search term</param>
    /// <param name="sortField">Field to sort by</param>
    /// <param name="sortOrder">Sort order (asc/desc)</param>
    /// <returns>Grid data</returns>
    [HttpGet("items")]
    public ActionResult<ApiResponse<object>> GetGridItems(
        int skip = 0, 
        int take = 20, 
        string? search = null,
        string? sortField = null,
        string? sortOrder = "asc")
    {
        try
        {
            var queryable = _gridService.GetGridItemsQueryable();
            
            // Apply search filter
            if (!string.IsNullOrEmpty(search))
            {
                queryable = queryable.Where(x => 
                    x.Name.Contains(search) || 
                    x.Category.Contains(search) || 
                    x.Description.Contains(search) ||
                    x.Supplier.Contains(search));
            }
            
            // Apply sorting
            if (!string.IsNullOrEmpty(sortField))
            {
                switch (sortField.ToLower())
                {
                    case "name":
                        queryable = sortOrder?.ToLower() == "desc" 
                            ? queryable.OrderByDescending(x => x.Name)
                            : queryable.OrderBy(x => x.Name);
                        break;
                    case "category":
                        queryable = sortOrder?.ToLower() == "desc" 
                            ? queryable.OrderByDescending(x => x.Category)
                            : queryable.OrderBy(x => x.Category);
                        break;
                    case "price":
                        queryable = sortOrder?.ToLower() == "desc" 
                            ? queryable.OrderByDescending(x => x.Price)
                            : queryable.OrderBy(x => x.Price);
                        break;
                    case "quantity":
                        queryable = sortOrder?.ToLower() == "desc" 
                            ? queryable.OrderByDescending(x => x.Quantity)
                            : queryable.OrderBy(x => x.Quantity);
                        break;
                    case "createddate":
                        queryable = sortOrder?.ToLower() == "desc" 
                            ? queryable.OrderByDescending(x => x.CreatedDate)
                            : queryable.OrderBy(x => x.CreatedDate);
                        break;
                    default:
                        queryable = queryable.OrderBy(x => x.Id);
                        break;
                }
            }
            else
            {
                queryable = queryable.OrderBy(x => x.Id);
            }
            
            var totalCount = queryable.Count();
            var items = queryable.Skip(skip).Take(take).ToList();
            
            var result = new
            {
                data = items,
                totalCount = totalCount,
                skip = skip,
                take = take
            };
            
            return Ok(ApiResponse<object>.SuccessResult(result, "Grid data loaded successfully"));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<object>.ErrorResult($"Failed to load grid data: {ex.Message}"));
        }
    }

}

