using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace WorkshopWeb.Models;

// 9.1: az Identity felhasználója, a saját mezőinkkel kiegészítve.
public class AppUser : IdentityUser
{
    [MaxLength(100)]
    public string FullName { get; set; } = "";
}
