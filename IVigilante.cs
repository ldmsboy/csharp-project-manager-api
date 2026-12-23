using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gestor_de_Proyectos.Entities.Models;
using Gestor_de_Proyectos.Entities.RequestFeatures;

namespace Gestor_de_Proyectos.Contracts
{
    public interface IVigilanteRepository
    {
        Task<PagedList<Vigilante>> GetAllVigilante(bool trackchanges, EmployeeParameters parameters);
       
        Task<int> GetAllVigilantesCount(bool trackchanges);

        Task<Vigilante> GetVigilante(int Id, bool trackchanges);

        Task<PagedList<Vigilante>> GetVigilanteByCondition(int departamento, int condition,bool estado, bool trackchanges,EmployeeParameters parameters);

        Task<bool> GetVigilanteByCedula(string cedula);
        Task<PagedList<Vigilante>> GetAllVigilanteSearch(bool trackchanges, EmployeeParameters parameters);

        void CreateVigilante(Vigilante entity);

        void DeleteVigilante(Vigilante entity);
    }
}
