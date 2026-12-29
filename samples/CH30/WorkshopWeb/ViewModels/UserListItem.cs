namespace WorkshopWeb.ViewModels;

// 9.4: egy sor a felhasználók admin listájában.
public class UserListItem
{
    public string Id { get; set; } = "";
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public bool IsStaff { get; set; }
    public int? ApprovalLimit { get; set; }
}
