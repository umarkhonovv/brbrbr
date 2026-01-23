using Darian.Service.Domain.Entities.Users;

namespace Darian.Service.Domain.Common.Entities;

public interface IAuditableEntity : ISoftDeletedEntity
{
    /// <summary>
    /// Gets or sets the date and time when the entity was created.
    /// </summary>
    /// <value>
    /// The date and time when the entity was created.
    /// </value>
    public DateTimeOffset CreatedTime { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the user who created the entity.
    /// </summary>
    /// <value>
    /// The ID of the user who created the entity.
    /// </value>
    public int? CreatedById { get; set; }

    /// <summary>
    /// Gets or sets the user who created the entity.
    /// </summary>
    /// <value>
    /// The user who created the entity.
    /// </value>
    public User? CreatedBy { get; set; }

    /// <summary>
    /// Gets or sets the date and time when the entity was last updated.
    /// </summary>
    /// <value>
    /// The date and time when the entity was last updated.
    /// </value>
    public DateTimeOffset? ModifiedTime { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the user who created the entity.
    /// </summary>
    /// <value>
    /// The ID of the user who created the entity.
    /// </value>
    public int? ModifiedById { get; set; }

    /// <summary>
    /// Gets or sets the user who created the entity.
    /// </summary>
    /// <value>
    /// The user who created the entity.
    /// </value>
    public User? ModifiedBy { get; set; }
}