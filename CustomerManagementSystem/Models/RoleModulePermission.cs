using System;
using System.Collections.Generic;

namespace CustomerManagementSystemAPI.Models;

public partial class RoleModulePermission
{
    public int PermissionId { get; set; }

    public int FkRoleId { get; set; }

    public int FkModuleId { get; set; }

    public int FkSubModuleId { get; set; }

    public bool IsAssigned { get; set; }

    public DateTime? AssignedAt { get; set; }

    public virtual Module FkModule { get; set; } = null!;

    public virtual Role FkRole { get; set; } = null!;

    public virtual SubModule FkSubModule { get; set; } = null!;
}
