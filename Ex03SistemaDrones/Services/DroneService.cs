using Ex03SistemaDrones.Dtos;
using Ex03SistemaDrones.Interfaces;
using Ex03SistemaDrones.Model;

namespace Ex03SistemaDrones.Services;

public class DroneService : IDroneService
{
    public async Task<DronePutDTO> Atualizar(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<DroneGetDTO> BuscarPorid(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<DronePostDTO> Cadastrar()
    {
        throw new NotImplementedException();
    }

    public async Task<Drone> Excluir(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<List<DroneGetDTO>> Listar()
    {
        throw new NotImplementedException();
    }

    public async Task<List<DroneGetDTO>> ListarDronesComBateriaBaixaService()
    {
        throw new NotImplementedException();
    }

    public async Task<DronePutDTO> RecarregarBateriaService(int id)
    {
        throw new NotImplementedException();
    }
}
