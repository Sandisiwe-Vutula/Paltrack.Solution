using Moq;
using Paltrack.Application.Services;
using Paltrack.Core.Entities;
using Paltrack.Core.Interfaces;

namespace Paltrack.Tests
{
    public class GridServiceTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IRepository<GridItem>> _gridRepoMock;
        private readonly GridService _gridService;

        public GridServiceTests()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _gridRepoMock = new Mock<IRepository<GridItem>>();

            _unitOfWorkMock.Setup(u => u.Repository<GridItem>()).Returns(_gridRepoMock.Object);

            _gridService = new GridService(_unitOfWorkMock.Object);
        }

        [Fact]
        public async Task GetGridItemByIdAsync_ShouldReturnSuccess_WhenItemExists()
        {
            var item = new GridItem
            {
                Id = 1,
                Name = "Product A",
                Category = "Books",
                Price = 100,
                Quantity = 5,
                CreatedDate = DateTime.UtcNow,
                Description = "Test item",
                IsActive = true,
                Supplier = "Supplier X",
                Status = "Available"
            };

            _gridRepoMock.Setup(r => r.GetByIdAsync(item.Id)).ReturnsAsync(item);

            var result = await _gridService.GetGridItemByIdAsync(item.Id);

            Assert.True(result.Success);
            Assert.Equal(item.Id, result.Data.Id);
            Assert.Equal(item.Name, result.Data.Name);
            Assert.Equal(item.Price, result.Data.Price);
        }

        [Fact]
        public async Task GetGridItemByIdAsync_ShouldReturnError_WhenItemNotFound()
        {
            _gridRepoMock.Setup(r => r.GetByIdAsync(It.IsAny<int>())).ReturnsAsync((GridItem)null);

            var result = await _gridService.GetGridItemByIdAsync(999);

            Assert.False(result.Success);
            Assert.Equal("Grid item not found", result.Message);
        }

        [Fact]
        public async Task GetGridItemByIdAsync_ShouldReturnError_WhenExceptionThrown()
        {
            _gridRepoMock.Setup(r => r.GetByIdAsync(It.IsAny<int>())).ThrowsAsync(new Exception("DB error"));

            var result = await _gridService.GetGridItemByIdAsync(1);

            Assert.False(result.Success);
            Assert.StartsWith("Failed to get grid item:", result.Message);
        }

        [Fact]
        public void GetGridItemsQueryable_ShouldReturnQueryable()
        {
            var items = new[]
            {
            new GridItem { Id = 1, Name = "Item 1" },
            new GridItem { Id = 2, Name = "Item 2" }
        }.AsQueryable();

            _gridRepoMock.Setup(r => r.GetQueryable()).Returns(items);

            var result = _gridService.GetGridItemsQueryable();

            Assert.Equal(2, result.Count());
            Assert.Contains(result, i => i.Name == "Item 1");
        }
    }
}
