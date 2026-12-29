using System.ComponentModel.DataAnnotations;

namespace HousesWeb.Models;

// 35.5: munkatárs; ugyanaz az e-mail-cím két háznál is szerepelhet.
public class StaffMember : ITenantOwned
{
    public int Id { get; set; }

    public int TenantId { get; set; }

    [StringLength(256)]
    public required string Email { get; set; }

    [StringLength(200)]
    public string PasswordHash { get; set; } = "";
}
