namespace WorkshopWeb.Models;

// 9.1: a szerepkör neve egy helyen van, így az attribútumokban sem lehet elírni.
public static class RoleNames
{
    public const string Staff = "Staff";

    // A szerepkör azonosítója; a migráció írja be.
    public const string StaffId = "staff";
}
