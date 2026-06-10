using Microsoft.EntityFrameworkCore;
using System;
using woman_safety_projet.Models;

namespace woman_safety_projet.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; } = null!;
        public DbSet<SOSAlert> SOSAlerts { get; set; } = null!;
        public DbSet<EmergencyContact> EmergencyContacts { get; set; } = null!;
        public DbSet<Journey> Journeys { get; set; } = null!;
        public DbSet<PoliceStation> PoliceStations { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed Police Stations
            modelBuilder.Entity<PoliceStation>().HasData(
                new PoliceStation { Id = 1, Name = "Central Police Station - Div 1", Phone = "011-23019082", Latitude = 28.6139, Longitude = 77.2090, District = "Central" },
                new PoliceStation { Id = 2, Name = "South District Police Station", Phone = "011-26493838", Latitude = 28.5726, Longitude = 77.2173, District = "South" },
                new PoliceStation { Id = 3, Name = "West Division Safety Post", Phone = "011-25191081", Latitude = 28.6219, Longitude = 77.1210, District = "West" },
                new PoliceStation { Id = 4, Name = "Metro Security Wing", Phone = "011-23378901", Latitude = 28.6304, Longitude = 77.2177, District = "Central" }
            );

            // Password hash helper (plain-text simulation for demo, but we'll use a mocked hash structure)
            // Seed Users (Admin, Police Officer, Citizen User)
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    FullName = "Admin Controller",
                    Phone = "+91 9999999999",
                    Email = "admin@safeguard.gov.in",
                    PasswordHash = "AdminPass123", // simulation
                    Role = "Admin",
                    Address = "Ministry of Public Safety, Control Room",
                    SafetyStatus = "Safe"
                },
                new User
                {
                    Id = 2,
                    FullName = "Officer Rajesh Kumar",
                    Phone = "+91 8888888888",
                    Email = "police@safeguard.gov.in",
                    PasswordHash = "PolicePass123", // simulation
                    Role = "Police",
                    Address = "Central Division HQ, Desk 4",
                    SafetyStatus = "Safe"
                },
                new User
                {
                    Id = 3,
                    FullName = "Priya Sharma",
                    Phone = "+91 7777777777",
                    Email = "priya@gmail.com",
                    PasswordHash = "UserPass123", // simulation
                    Role = "User",
                    EmergencyContact = "+91 9876543210",
                    Address = "Sector 15, Dwarka, New Delhi",
                    Latitude = 28.5921,
                    Longitude = 77.0460,
                    LastUpdated = DateTime.Now,
                    SafetyStatus = "Safe"
                }
            );

            // Seed Private Emergency Contacts for Citizen Priya
            modelBuilder.Entity<EmergencyContact>().HasData(
                new EmergencyContact { Id = 1, UserId = 3, Name = "Ramesh Sharma (Father)", Phone = "+91 9876543210", Relationship = "Father" },
                new EmergencyContact { Id = 2, UserId = 3, Name = "Anjali Sharma (Mother)", Phone = "+91 9876543211", Relationship = "Mother" },
                new EmergencyContact { Id = 3, UserId = 3, Name = "Suresh Gupta (Brother)", Phone = "+91 9876543212", Relationship = "Brother" }
            );

            // Seed historical SOSAlerts for Admin Charts
            var now = DateTime.Now;
            modelBuilder.Entity<SOSAlert>().HasData(
                new SOSAlert { Id = 1, UserId = 3, FullName = "Priya Sharma", Phone = "+91 7777777777", Latitude = 28.5921, Longitude = 77.0460, AlertTime = now.AddDays(-15), Status = "Resolved", ResolvedBy = "Officer Rajesh Kumar", ResolvedTime = now.AddDays(-15).AddMinutes(12) },
                new SOSAlert { Id = 2, UserId = 3, FullName = "Priya Sharma", Phone = "+91 7777777777", Latitude = 28.6139, Longitude = 77.2090, AlertTime = now.AddDays(-10), Status = "Resolved", ResolvedBy = "Officer Rajesh Kumar", ResolvedTime = now.AddDays(-10).AddMinutes(18) },
                new SOSAlert { Id = 3, UserId = 3, FullName = "Neha Verma", Phone = "+91 7654321098", Latitude = 28.5726, Longitude = 77.2173, AlertTime = now.AddDays(-5), Status = "Resolved", ResolvedBy = "Officer Rajesh Kumar", ResolvedTime = now.AddDays(-5).AddMinutes(8) },
                new SOSAlert { Id = 4, UserId = 3, FullName = "Aaradhya Sen", Phone = "+91 7543210987", Latitude = 28.6219, Longitude = 77.1210, AlertTime = now.AddDays(-1), Status = "Resolved", ResolvedBy = "Officer Rajesh Kumar", ResolvedTime = now.AddDays(-1).AddMinutes(15) }
            );
        }
    }
}
