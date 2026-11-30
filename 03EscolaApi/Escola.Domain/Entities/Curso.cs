using System;

namespace Escola.Domain.Entities;

public class Curso
{
    public int Id {get;set;}
    public string Nome {get;set;}
    public ICollection<Turma> Turmas {get;set;}
}
