using System;
using Microsoft.AspNetCore.Identity;

namespace Gocebe.Domain.Identity;

// Identity user is infrastructure-ish, but you requested it in Domain.
// Use this to extend user profile later (Name, Surname, etc.)
public class AppUser : IdentityUser
{
    // Audit fields (table has non-null CreatedDate)
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    // Navigation
    public ICollection<Gocebe.Domain.Entities.Reservation> Reservations { get; set; } = [];

    public ICollection<Gocebe.Domain.Identity.Tokens.RefreshToken> RefreshTokens { get; set; } = [];
}
