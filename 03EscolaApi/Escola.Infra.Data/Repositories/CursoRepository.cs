using _03EscolaApi.Escola.Domain.Entities;
using _03EscolaApi.Escola.Domain.Interfaces;

namespace _03EscolaApi.Escola.Infra.Data.Repositories;

public class CursoRepository : ICursoRepository
{
    public Task<Curso> AddAsync(Curso curso)
    {
        throw new NotImplementedException();
    }

    public Task<Curso> DeleteAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<List<Curso>> GetAllAsync()
    {
        throw new NotImplementedException();
    }

    public Task<Curso> GetById(int id)
    {
        throw new NotImplementedException();
    }

    public Task<Curso> UpdateAsync(Curso curso)
    {
        throw new NotImplementedException();
    }
}
