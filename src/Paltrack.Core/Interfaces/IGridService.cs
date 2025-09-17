using Paltrack.Core.DTOs;
using Paltrack.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Paltrack.Core.Interfaces
{
    public interface IGridService
    {
        IQueryable<GridItem> GetGridItemsQueryable();
        Task<ApiResponse<GridItemDto>> GetGridItemByIdAsync(int id);
    }

}
