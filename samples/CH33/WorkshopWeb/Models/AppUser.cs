using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace WorkshopWeb.Models;

// 9.1: az Identity felhasználója, a saját mezőinkkel kiegészítve.
public class AppUser : IdentityUser
{
    [MaxLength(100)]
    public string FullName { get; set; } = "";

    // 32.1: ezen a néven látszik a fórumban. null, amíg nem választott.
    [MaxLength(30)]
    public string? Nickname { get; set; }

    // Mekkora összegig hagyhat jóvá anyagrendelést? null: semekkoráig.
    public int? ApprovalLimit { get; set; }
}
