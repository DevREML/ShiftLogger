using ShiftLogger.Api.Models;
namespace ShiftLogger.Api.Services;

public interface IShiftService
{
    List<Shift> GetAll();
    Shift? GetById(int Id);
    Shift Create(Shift shift);

}