using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using Gestor_de_Proyectos.Contracts;
using Gestor_de_Proyectos.Entities;
using Gestor_de_Proyectos.Entities.Dashboard;
using Gestor_de_Proyectos.Entities.Models;
using Gestor_de_Proyectos.Entities.RequestFeatures;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using Gestor_de_Proyectos.Repository.Extensions;
using Gestor_de_Proyectos.Entities.BancoEntities;

namespace Gestor_de_Proyectos.Repository
{
    public class ClienttRepository: RepositoryBase<Client>,IClientRepository
    {
        public ClienttRepository(RepositoryContext dbContext)
        :base(dbContext)
        {

        }

        public void CreateClient(Client entity) => Create(entity);

        public void DeleteClient(Client entity) => Delete(entity);

        public async Task<Client> GetAccount(string Id, bool trackchanges)
        {
            var client = await FindByCondition(x => x.Cedula.Equals(Id), true).FirstOrDefaultAsync();

            return client;
        }

        public Task<List<Client>> GetAllClients(bool trackchanges, EmployeeParameters parameters)
        {
            throw new NotImplementedException();
        }
    }
}
