using Microsoft.EntityFrameworkCore;
using ShiftLogger.Api.Models;

namespace ShiftLogger.Api.Data;

public class ShiftLoggerContext : DbContext
{
    public ShiftLoggerContext (DbContextOptions<ShiftLoggerContext> options) : base(options) {}
    
    public DbSet<Shift> Shifts { get; set; }
}