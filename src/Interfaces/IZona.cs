using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gestor_de_Proyectos.Entities.Models;

namespace Gestor_de_Proyectos.Contracts
{
    public interface IZonaRepository
    {
        Task<List<Zona>> GetAllZonas(bool trackchanges);
        Task<Zona> GetZonas(int Id, bool trackchanges);
        Task<Zona> GetZonaByCondition(int tipo, bool condition, bool trackchanges);
        void CreateZona(Zona entity);
        void DeleteZona(Zona entity);
    }
}
