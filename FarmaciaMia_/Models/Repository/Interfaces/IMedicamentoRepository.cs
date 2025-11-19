using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FarmaciaMia_.Models.DTO;

namespace FarmaciaMia_.Models.Repository.Interfaces
{
    public interface IMedicamentoRepository<T>
    {
        Task<IEnumerable<MedicamentoDTO>> GetAllAsync();
       /* Task<T> GetByIdAsync(int id);
        Task<T> CreateAsync(object dto);
        Task<bool> UpdateAsync(int id, object dto);
        Task<bool> DeleteAsync(int id); */
        Task<IEnumerable<MedicamentoDTO>> GetMedicamentosPorCategoriaAsync(int categoriaId);
    }
}
