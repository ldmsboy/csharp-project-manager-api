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
    public class DepartamentoRepository: RepositoryBase<Departamento>,IDepartamentoRepository
    {
        public DepartamentoRepository(RepositoryContext dbContext)
        :base(dbContext)
        {

        }


        public async Task<List<Departamento>> GetAllDepartaments(bool trackchanges, EmployeeParameters parameters)
        {
            throw new NotImplementedException();
        }

        public async Task<List<Departamento>> GetAllDepartamentsParametro(bool trackchanges)
        {
            var items = await FindAll(true).DefaultIfEmpty().ToListAsync();

            return items;
        }

        public async Task<List<Departamento>> GetAllDepartaments(bool trackchanges)
        {
            var items = await FindAll(true).DefaultIfEmpty().ToListAsync();

            return items;
        }

        public async Task<Departamento> GetDepartamento(int Id, bool trackchanges)
        {
            throw new NotImplementedException();
        }

        public void CreateDepartamento(Departamento entity)
        {
            throw new NotImplementedException();
        }

        public void DeleteDepartamento(Departamento entity)
        {
            throw new NotImplementedException();
        }
    }
}
