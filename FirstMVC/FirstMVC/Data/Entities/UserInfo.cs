using System;
using System.Collections.Generic;

namespace FirstMVC.Data.Entities;

public partial class UserInfo
{
    public int Id { get; set; }

    public string Email { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string Role { get; set; } = null!;
}
