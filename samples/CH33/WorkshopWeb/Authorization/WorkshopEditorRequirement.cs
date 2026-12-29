using Microsoft.AspNetCore.Authorization;

namespace WorkshopWeb.Authorization;

// 19.1: a követelmény, amelyről a handler dönt.
// Munkatárs bármelyiket, oktató csak a sajátját.
public class WorkshopEditorRequirement : IAuthorizationRequirement;
