using System;
using System.Collections.Generic;

namespace DAL.Entities;

public partial class user
{
    public Guid id { get; set; }

    public string username { get; set; } = null!;

    public string email { get; set; } = null!;

    public string password_hash { get; set; } = null!;

    public bool? is_active { get; set; }

    public DateTime created_at { get; set; }

    public DateTime? updated_at { get; set; }

    public virtual ICollection<refresh_token> refresh_tokens { get; set; } = new List<refresh_token>();
}
