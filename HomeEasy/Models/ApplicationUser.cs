
namespace HomeEasy.Models {
    // Modified ApplicationUser to fit role-based service system
    public class ApplicationUser : IdentityUser
    {
        [Required]
        public string Name { get; set; }

        public string? StreetAddress { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? PostalCode { get; set; }

        [Display(Name = "User Role")]
        public string Role { get; set; } // "Customer", "ServiceProvider", "Admin"

        public virtual ICollection<Booking> Bookings { get; set; } // Bookings requested by this user
        public virtual ICollection<Service> ProvidedServices { get; set; } // Services provided if a service provider
        public virtual ICollection<Review> Reviews { get; set; } // Reviews made by this user
    }
}
