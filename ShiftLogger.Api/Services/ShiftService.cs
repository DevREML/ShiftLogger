using Microsoft.EntityFrameworkCore;
using ShiftLogger.Api.Data;
using ShiftLogger.Api.Models;

namespace ShiftLogger.Api.Services;

public class ShiftService : IShiftService
{
    private readonly ShiftLoggerContext _context;

    public ShiftService(ShiftLoggerContext context)
    {
        _context = context;
    }

    public List<Shift> GetAll() => _context.Shifts.ToList();
    public Shift? GetById(int Id) => _context.Shifts.Find(Id);

    public Shift Create(Shift shift)
    {
        _context.Shifts.Add(shift);
        _context.SaveChanges();
        return shift;
    }
}