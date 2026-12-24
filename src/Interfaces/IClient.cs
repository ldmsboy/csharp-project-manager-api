using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gestor_de_Proyectos.Entities.BancoEntities;
using Gestor_de_Proyectos.Entities.Models;
using Gestor_de_Proyectos.Entities.RequestFeatures;

namespace Gestor_de_Proyectos.Contracts
{
    public interface IClientRepository
    {

        Task<List<Client>> GetAllClients(bool trackchanges, EmployeeParameters parameters);
        Task<Client> GetAccount(string Id, bool trackchanges);

        void CreateClient(Client entity);
        void DeleteClient(Client entity);




    }
}
