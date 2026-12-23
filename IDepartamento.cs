using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gestor_de_Proyectos.Entities.Models;
using Gestor_de_Proyectos.Entities.RequestFeatures;

namespace Gestor_de_Proyectos.Contracts
{
    public interface IDepartamentoRepository
    {

        Task<List<Departamento>> GetAllDepartaments(bool trackchanges, EmployeeParameters parameters);
        Task<List<Departamento>> GetAllDepartamentsParametro(bool trackchanges);

        Task<List<Departamento>> GetAllDepartaments(bool trackchanges);
        Task<Departamento> GetDepartamento(int Id, bool trackchanges);
        void CreateDepartamento(Departamento entity);
        void DeleteDepartamento(Departamento entity);

    }
}
