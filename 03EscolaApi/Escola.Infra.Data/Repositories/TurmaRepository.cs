using System;
using _03EscolaApi.Escola.Domain.Entities;
using _03EscolaApi.Escola.Domain.Interfaces;

namespace _03EscolaApi.Escola.Infra.Data.Repositories;

public class TurmaRepository : ITurmaRepository
{
    public Task<Turma> AddAsync(Turma turma)
    {
        throw new NotImplementedException();
    }

    public Task<Turma> DeleteAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<List<Turma>> GetAllAsync()
    {
        throw new NotImplementedException();
    }

    public Task<Turma> GetById(int id)
    {
        throw new NotImplementedException();
    }

    public Task<Turma> UpdateAsync(Turma turma)
    {
        throw new NotImplementedException();
    }
}
