using _03EscolaApi.Escola.Domain.Entities;

namespace _03EscolaApi.Escola.Domain.Interfaces;

public interface INotaRepository
{
    Task<Nota> GetById(int id);
    Task<List<Nota>> GetAllAsync();
    Task<Nota> AddAsync(Nota nota);
    Task<Nota> UpdateAsync(Nota nota);
    Task<Nota> DeleteAsync(int id);
}
