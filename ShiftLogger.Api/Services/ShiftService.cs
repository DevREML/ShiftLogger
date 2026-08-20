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

    public Shift? Update(int Id, Shift updatedShift)
    {
        var existing = _context.Shifts.Find(Id);
        if (existing == null) return null;

        existing.Name = updatedShift.Name;
        existing.StartTime = updatedShift.StartTime;
        existing.EndTime = updatedShift.EndTime;

        _context.SaveChanges();
        return existing; 
    }

    public bool Delete(int Id)
    {
        var existing = _context.Shifts.Find(Id);
        if (existing == null) return false;

        _context.Shifts.Remove(existing);
        _context.SaveChanges();
        return true;
    }
}