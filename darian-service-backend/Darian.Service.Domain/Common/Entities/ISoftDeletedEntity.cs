using Darian.Service.Domain.Entities.Users;

namespace Darian.Service.Domain.Common.Entities;

public interface ISoftDeletedEntity : IEntity 
{
    /// <summary>
    /// Gets or sets a value indicating whether the entity is deleted.
    /// </summary>
    /// <value>
    ///   <c>true</c> if the entity is deleted; otherwise, <c>false</c>.
    /// </value>
    public bool IsCanceled { get; set; }
    
    /// <summary>
    /// Gets or sets the date and time when the entity was deleted.
    /// </summary>
    /// <value>
    /// The date and time when the entity was deleted.
    /// </value>
    public DateTimeOffset? CanceledTime { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the user who canceled the entity.
    /// </summary>
    /// <value>
    /// The ID of the user who canceled the entity.
    /// </value>
    public int? CanceledById { get; set; }

    /// <summary>
    /// Gets or sets the user who canceled the entity.
    /// </summary>
    /// <value>
    /// The user who performed the cancelation.
    /// </value>
    public User? CanceledBy { get; set; }
}