using Microsoft.AspNetCore.Identity;
using System;
namespace BeFitApp.Models
{
    public class AppUser : IdentityUser
    {
        public DateTime DateOfBirth { get; set; }
    }
}