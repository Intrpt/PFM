namespace PFM.Backend.Data.Models.Base;

public abstract class BaseModel
{
    public Guid Id { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
}