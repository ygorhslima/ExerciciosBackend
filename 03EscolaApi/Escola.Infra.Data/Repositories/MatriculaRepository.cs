using System;
using _03EscolaApi.Escola.Domain.Entities;
using _03EscolaApi.Escola.Domain.Interfaces;

namespace _03EscolaApi.Escola.Infra.Data.Repositories;

public class MatriculaRepository : IMatriculaRepository
{
    public Task<Matricula> AddAsync(Matricula matricula)
    {
        throw new NotImplementedException();
    }

    public Task<Matricula> DeleteAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<List<Matricula>> GetAllAsync()
    {
        throw new NotImplementedException();
    }

    public Task<Matricula> GetById(int id)
    {
        throw new NotImplementedException();
    }

    public Task<Matricula> UpdateAsync(Matricula matricula)
    {
        throw new NotImplementedException();
    }
}
