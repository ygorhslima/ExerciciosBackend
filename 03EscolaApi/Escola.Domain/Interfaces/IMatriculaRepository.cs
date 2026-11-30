using System;
using _03EscolaApi.Escola.Domain.Entities;

namespace Escola.Domain.Interfaces;

public interface IMatriculaRepository
{
    Task<Matricula> GetById(int id);
    Task<List<Matricula>> GetAllAsync();
    Task<Matricula> AddAsync(Matricula matricula);
    Task<Matricula> UpdateAsync(Matricula matricula);
    Task<Matricula> DeleteAsync(int id);
}
