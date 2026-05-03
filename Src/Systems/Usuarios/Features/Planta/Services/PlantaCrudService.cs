using WepAPI.Src.Systems.Usuarios.Features.Planta.Dtos;
using WepAPI.Src.Systems.Usuarios.Modules.Planta.Entities;
using WepAPI.Src.Systems.Usuarios.Repositories;

namespace WepAPI.Src.Systems.Usuarios.Modules.Planta.Services
{

    /// <summary>
    /// Clase encargada de la logica del CRUD de las plantas
    /// </summary>
    public class PlantaCrudService
    {

        private readonly ICrudRepositoryPlanta _repository;

        public PlantaCrudService(ICrudRepositoryPlanta repository)
        {
            _repository = repository;
        }
        
        public async Task<List<PlantaReponseDto>> GetAllAsync()
        {
            var plantas = await _repository.GetAllAsync();

            return plantas
                    .Select(PlantaReponseDto.FromEntity)
                    .ToList();
        }

        public async Task<PlantaEntity?> GetByIdAsync(int id)
        {
            var planta = await _repository.GetByIdAsync(id);

            if (planta is null || planta.EstaEliminado) return null;
            return planta;
        }

        
        public async Task<PlantaReponseDto> Create(CreatePlantaDto dto)
        {

            var planta = new PlantaEntity
            {
                Nombre = dto.Nombre
            };

            await _repository.Create(planta);
            await _repository.SaveAsyncChanges();

            return PlantaReponseDto.FromEntity(planta);
        }

        public async Task<PlantaEntity?> Update(int id, UpdatePlantaDto dto)
        {
            PlantaEntity? planta = await GetByIdAsync(id);

            if (planta == null)
                return null;

            if(dto.Nombre is not null) planta.Nombre = dto.Nombre;
            
            if(dto.EstaEliminado is not null) planta.EstaEliminado = dto.EstaEliminado.Value;

            await _repository.Update(planta);
            await _repository.SaveAsyncChanges();
            return planta;
        }

        public async Task<PlantaEntity?> Delete(int id)
        {
            PlantaEntity? planta = await GetByIdAsync(id);

            if (planta == null)
                return null;

            planta.EstaEliminado = true;
            await _repository.Delete(planta);
            await _repository.SaveAsyncChanges();
            return planta;
        }

    }
}
