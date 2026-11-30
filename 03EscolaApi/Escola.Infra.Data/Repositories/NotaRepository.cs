using System;
using _03EscolaApi.Escola.Domain.Entities;
using _03EscolaApi.Escola.Domain.Interfaces;

namespace _03EscolaApi.Escola.Infra.Data.Repositories;

public class NotaRepository : INotaRepository
{
    public Task<Nota> AddAsync(Nota nota)
    {
        throw new NotImplementedException();
    }

    public Task<Nota> DeleteAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<List<Nota>> GetAllAsync()
    {
        throw new NotImplementedException();
    }

    public Task<Nota> GetById(int id)
    {
        throw new NotImplementedException();
    }

    public Task<Nota> UpdateAsync(Nota nota)
    {
        throw new NotImplementedException();
    }
}
