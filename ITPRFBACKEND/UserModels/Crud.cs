using System;
using System.Collections.Generic;

namespace ITPRFBACKEND.UserModels;

public partial class Crud
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string? Profile { get; set; }

    public DateTime Created { get; set; }

    public string Role { get; set; } = null!;

    public bool IsActive { get; set; }
}
