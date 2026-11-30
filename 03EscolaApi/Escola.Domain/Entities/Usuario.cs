namespace _03EscolaApi.Escola.Domain.Entities;

public class Usuario
{
    public int Id {get;set;}
    public string ?Nome {get;set;}
    public byte[] ?PasswordHash {get;set;}

    // serve para verificar o passwordHash
    public byte[] ?PasswordSalt {get;set;}
    public string ?Perfil {get;set;}

    public ICollection<Matricula> ?Matriculas {get;set;}
}