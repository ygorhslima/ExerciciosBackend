using System;
using Escola.Domain.Entities;

namespace _03EscolaApi.Escola.Domain.Entities;

public class Matricula
{
    public int Id {get;set;}
    public int TurmaId {get;set;}
    public int UsuarioId {get;set;}
    public DateTime DataMatricula {get;set;}
    public DateTime DataExpiracao {get;set;}

    // A matricula terá acesso a lista de notas
    public ICollection<Nota> Notas {get;set;}
    public Usuario Usuario {get;set;}
    public Turma Turma {get;set;}
}
