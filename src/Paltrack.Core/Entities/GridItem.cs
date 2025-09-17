namespace Paltrack.Core.Entities;

public class GridItem
{
    public int Id { get; set; }
    
    public string Name { get; set; } = string.Empty;
    
    public string Category { get; set; } = string.Empty;
    
    public decimal Price { get; set; }
    
    public int Quantity { get; set; }
    
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    
    public string Description { get; set; } = string.Empty;
    
    public bool IsActive { get; set; } = true;
    
    public string Supplier { get; set; } = string.Empty;
    
    public string Status { get; set; } = "Active";
}

