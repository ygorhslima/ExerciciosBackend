
using Ex03SistemaDrones.Dtos;
using Ex03SistemaDrones.Model;

namespace Ex03SistemaDrones.Interfaces;

public interface IDroneService
{
    Task<DronePostDTO> Cadastrar();
    Task<List<DroneGetDTO>> Listar();
    Task<DroneGetDTO> BuscarPorid(int id);
    Task<DronePutDTO> Atualizar(int id);
    Task<Drone> Excluir(int id);
    Task<DronePutDTO> RecarregarBateriaService(int id);
    Task<List<DroneGetDTO>> ListarDronesComBateriaBaixaService();
}
