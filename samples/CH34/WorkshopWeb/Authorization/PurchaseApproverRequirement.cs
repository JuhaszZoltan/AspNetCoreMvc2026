using Microsoft.AspNetCore.Authorization;

namespace WorkshopWeb.Authorization;

// 30.1: ki hagyhatja jóvá?
// Akinek a keretébe belefér, de a saját beküldését senki.
public class PurchaseApproverRequirement : IAuthorizationRequirement;
