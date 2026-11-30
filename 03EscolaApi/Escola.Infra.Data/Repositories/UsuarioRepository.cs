using System;
using _03EscolaApi.Escola.Domain.Entities;
using _03EscolaApi.Escola.Domain.Interfaces;

namespace _03EscolaApi.Escola.Infra.Data.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    public Task<Usuario> AddAsync(Usuario usuario)
    {
        throw new NotImplementedException();
    }

    public Task<Usuario> DeleteAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<List<Usuario>> GetAllAsync()
    {
        throw new NotImplementedException();
    }

    public Task<Usuario> GetById(int id)
    {
        throw new NotImplementedException();
    }

    public Task<Usuario> UpdateAsync(Usuario usuario)
    {
        throw new NotImplementedException();
    }
}
