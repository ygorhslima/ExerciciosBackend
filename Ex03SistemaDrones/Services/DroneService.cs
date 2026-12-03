using Ex03SistemaDrones.Data;
using Ex03SistemaDrones.Dtos;
using Ex03SistemaDrones.Interfaces;
using Ex03SistemaDrones.Model;
using Microsoft.EntityFrameworkCore;

namespace Ex03SistemaDrones.Services;

public class DroneService : IDroneService
{
    public readonly AppDbContext _context;
    public DroneService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Drone> Atualizar(DronePutDTO dronePutDTO)
    {
        throw new NotImplementedException();
    }

    public async Task<DroneGetDTO> BuscarPorid(int id)
    {
        return await _context.Drone
        .AsNoTracking()
        .Where(d => d.Id == id)
        .Select(d => new DroneGetDTO
        {
            Id = d.Id,
            Codigo = d.Codigo,
            Modelo = d.Modelo,
            Fabricante = d.Fabricante,
            CapacidadeCarga = d.CapacidadeCarga,
            NivelBateria = d.NivelBateria
        })
        .FirstOrDefaultAsync();
    }

    public async Task<Drone> Cadastrar(DronePostDTO dronePostDTO)
    {
        throw new NotImplementedException();
    }

    public async Task<Drone> Excluir(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<List<DroneGetDTO>> Listar()
    {
        return await _context.Drone
             .AsNoTracking()
             .Select(drone => new DroneGetDTO
             {
                 Id = drone.Id,
                 Codigo = drone.Codigo,
                 Modelo = drone.Modelo,
                 Fabricante = drone.Fabricante,
                 CapacidadeCarga = drone.CapacidadeCarga,
                 NivelBateria = drone.NivelBateria
             })
             .ToListAsync();

    }

    public async Task<List<Drone>> ListarDronesComBateriaBaixaService()
    {
        throw new NotImplementedException();
    }

    public async Task<Drone> RecarregarBateriaService(int id)
    {
        throw new NotImplementedException();
    }
}
