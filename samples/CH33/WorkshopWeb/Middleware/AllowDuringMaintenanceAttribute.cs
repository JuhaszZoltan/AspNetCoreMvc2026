namespace WorkshopWeb.Middleware;

// 15.3: kivétel a karbantartás alól.
// Jelölés: ez az oldal karbantartás közben is nyitva van.
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class AllowDuringMaintenanceAttribute : Attribute;
