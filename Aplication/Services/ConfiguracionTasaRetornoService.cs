using Aplication.Dtos;
using Persistence.Contexts;
using Persistence.Entities;
using Persistence.Repositories;

namespace Aplication.Services
{
    public class ConfiguracionTasaRetornoService
    {
        private readonly ConfiguracionTasaRetornoRepository _repository;

        public ConfiguracionTasaRetornoService(HorizonFutureVestAppContext context)
        {
            _repository = new ConfiguracionTasaRetornoRepository(context);
        }

        public async Task<bool> SaveAsync(ConfiguracionTasaRetornoDto dto)
        {
            if (dto.TasaMinimaRetorno >= dto.TasaMaximaRetorno)
                return false;

            var entity = await _repository.GetFirstAsync();

            if (entity == null)
            {
                entity = new ConfiguracionTasaRetorno
                {
                    Id = 0,
                    TasaMinimaRetorno = dto.TasaMinimaRetorno,
                    TasaMaximaRetorno = dto.TasaMaximaRetorno
                };

                return await _repository.AddAsync(entity) != null;
            }
            else
            {
                entity.TasaMinimaRetorno = dto.TasaMinimaRetorno;
                entity.TasaMaximaRetorno = dto.TasaMaximaRetorno;

                return await _repository.UpdateAsync(entity.Id, entity) != null;
            }
        }

        public async Task<ConfiguracionTasaRetornoDto?> Get()
        {
            var entity = await _repository.GetFirstAsync();

            if (entity == null)
                return null;

            return new ConfiguracionTasaRetornoDto
            {
                TasaMinimaRetorno = entity.TasaMinimaRetorno,
                TasaMaximaRetorno = entity.TasaMaximaRetorno
            };
        }
    }
}
