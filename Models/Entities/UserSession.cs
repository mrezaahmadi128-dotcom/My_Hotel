using System;
using System.Collections.Generic;
using System.Text;

namespace Models.Entities;

public class UserSession
{
    
    public int Id { get; set; }
    public int UserId { get; set; }
    public UserAccount UserAccount { get; set; }
    public string TokenHash { get; set; } = string.Empty;
    public DateTime CreatedAtUtc  { get; set; }
    public DateTime ExpiresAtUtc  { get; set; }
    public DateTime? RevokedAtUtc  { get; set; }
}
