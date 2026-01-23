using Darian.Service.Domain.Entities.Users;
using System.ComponentModel.DataAnnotations.Schema;

namespace Darian.Service.Domain.Common.Entities;

/// <summary>
/// Represents an abstract class for entities that include audit information.
/// </summary>
/// 
public abstract class AuditableEntity : SoftDeletedEntity, IAuditableEntity
{
    /// <summary>
    /// Gets or sets the date and time when the entity was created.
    /// </summary>
    public DateTimeOffset CreatedTime { get; set; } 

    public int? CreatedById { get; set; }
    public User? CreatedBy { get; set; } = default!;
    
    /// <summary>
    /// Gets or sets the date and time when the entity was last updated.
    /// </summary>
    public DateTimeOffset? ModifiedTime { get; set; }

    public int? ModifiedById { get; set; }
    public User? ModifiedBy { get; set; }
}