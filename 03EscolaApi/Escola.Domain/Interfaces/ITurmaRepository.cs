
using _03EscolaApi.Escola.Domain.Entities;

namespace _03EscolaApi.Escola.Domain.Interfaces;

public interface ITurmaRepository
{
    Task<Turma> GetById(int id);
    Task<List<Turma>> GetAllAsync();
    Task<Turma> AddAsync(Turma turma);
    Task<Turma> UpdateAsync(Turma turma);
    Task<Turma> DeleteAsync(int id);
}
