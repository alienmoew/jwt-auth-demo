using System;
using System.Collections.Generic;

namespace DAL.Entities;

public partial class refresh_token
{
    public Guid id { get; set; }

    public Guid user_id { get; set; }

    public string token_hash { get; set; } = null!;

    public DateTime expiry_date { get; set; }

    public DateTime absolute_expiry_date { get; set; }

    public bool is_revoked { get; set; }

    public Guid? replaced_by_token_id { get; set; }

    public DateTime created_at { get; set; }

    public DateTime? revoked_at { get; set; }

    public virtual ICollection<refresh_token> Inversereplaced_by_token { get; set; } = new List<refresh_token>();

    public virtual refresh_token? replaced_by_token { get; set; }

    public virtual user user { get; set; } = null!;
}
