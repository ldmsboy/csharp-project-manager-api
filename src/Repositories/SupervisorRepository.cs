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

namespace Gestor_de_Proyectos.Repository
{
    public class SupervisorRepository: RepositoryBase<Supervisor>,ISupervisorRepository
    {
        public SupervisorRepository(RepositoryContext dbContext)
        :base(dbContext)
        {

        }


        public Task<List<Supervisor>> GetAllSupervisor(bool trackchanges, EmployeeParameters parameters)
        {
            var items = FindAll(trackchanges).DefaultIfEmpty().ToListAsync();

            return items;
        }
        public async Task<PagedList<Supervisor>> GetAllSupervisores(bool trackchanges, EmployeeParameters parameters)
        {
            var items = await FindAll(trackchanges).DefaultIfEmpty().Include(x => x.Zona).Include(x => x.Departamento)
                .ToListAsync();
            //Skip((parameters.PageNumber - 1) * -parameters.PageSize).Take(parameters.PageSize).ToListAsync();

            return PagedList<Supervisor>.ToPagedList(items, parameters.PageNumber, parameters.PageSize);
        }

        

        public Task<Supervisor> GetSupervisor(int Id, bool trackchanges)
        {
            var item = FindByCondition(x => x.Id.Equals(Id), trackchanges).FirstOrDefaultAsync();

            return item;
        }

        public Task<int> GetAllSupervisoresCount(bool trackchanges)
        {
            throw new NotImplementedException();
        }

        public async Task<PagedList<Supervisor>> GetSupervisorByCondition(bool condition, bool trackchanges, EmployeeParameters parameters)
        {
            var items = await FindByCondition(x => x.Estatus == condition,trackchanges).DefaultIfEmpty().ToListAsync();

            return PagedList<Supervisor>.ToPagedList(items, parameters.PageNumber, parameters.PageSize);
        }

        public async Task<PagedList<Supervisor>> GetSupervisorByCondition( bool trackchanges, EmployeeParameters parameters)
        {
            var items = await FindByCondition(x => x.Name.Contains(parameters.SearchTerm),trackchanges).DefaultIfEmpty()
                .ToListAsync();
            //Skip((parameters.PageNumber - 1) * -parameters.PageSize).Take(parameters.PageSize).ToListAsync();

            return PagedList<Supervisor>.ToPagedList(items, parameters.PageNumber, parameters.PageSize);
        }

        public void CreateSupervisor(Supervisor entity) => Create(entity);

        public void DeleteSupervisor(Supervisor entity)
        {
            throw new NotImplementedException();
        }
    }
}
