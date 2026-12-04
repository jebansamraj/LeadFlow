using Microsoft.EntityFrameworkCore;using LeadFlow.Web.Models;
namespace LeadFlow.Web.Data;
public class LeadFlowDbContext(DbContextOptions<LeadFlowDbContext> o):DbContext(o){public DbSet<Lead> Leads=>Set<Lead>();protected override void OnModelCreating(ModelBuilder m){m.Entity<Lead>().HasIndex(x=>x.Email);m.Entity<Lead>().Property(x=>x.ExpectedValue).HasPrecision(18,2);}}