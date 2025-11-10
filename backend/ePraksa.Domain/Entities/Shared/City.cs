using ePraksa.Domain.Common;

namespace ePraksa.Domain.Entities.Shared;

public class City : BaseEntity
{
    public string Name { get; set; } = default!;
}
