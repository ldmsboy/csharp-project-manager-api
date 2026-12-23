using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gestor_de_Proyectos.Entities.Models;
using Gestor_de_Proyectos.Entities.RequestFeatures;

namespace Gestor_de_Proyectos.Contracts
{
    public interface ISupervisorRepository
    {
        Task<List<Supervisor>> GetAllSupervisor(bool trackchanges, EmployeeParameters parameters);
       
        Task<PagedList<Supervisor>> GetAllSupervisores(bool trackchanges, EmployeeParameters parameters);
        Task<PagedList<Supervisor>> GetSupervisorByCondition(bool trackchanges, EmployeeParameters parameters);
        Task<Supervisor> GetSupervisor(int Id, bool trackchanges);

        Task<int> GetAllSupervisoresCount(bool trackchanges);
        Task<PagedList<Supervisor>> GetSupervisorByCondition(bool condition, bool trackchanges, EmployeeParameters parameters);
        void CreateSupervisor(Supervisor entity);
        void DeleteSupervisor(Supervisor entity);
    }
}
