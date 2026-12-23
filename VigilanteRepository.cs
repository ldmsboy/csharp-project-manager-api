using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle;
using Gestor_de_Proyectos.Contracts;
using Gestor_de_Proyectos.Entities;
using Gestor_de_Proyectos.Entities.Dashboard;
using Gestor_de_Proyectos.Entities.Models;
using Gestor_de_Proyectos.Entities.RequestFeatures;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using Gestor_de_Proyectos.Repository.Extensions;
using Microsoft.AspNetCore.Mvc;

namespace Gestor_de_Proyectos.Repository
{
    public class VigilanteRepository: RepositoryBase<Vigilante>,IVigilanteRepository
    {
        public VigilanteRepository(RepositoryContext dbContext)
        :base(dbContext)
        {

        }


        public async Task<PagedList<Vigilante>> GetAllVigilante(bool trackchanges, EmployeeParameters parameters)
        {
            var documentos = await FindAll(trackchanges)
                .DefaultIfEmpty()
                .Include(x => x.Zona)
                .Include(x => x.Departamento)
                .ToListAsync();
            //Skip((parameters.PageNumber - 1) * -parameters.PageSize).Take(parameters.PageSize).ToListAsync();

            return PagedList<Vigilante>.ToPagedList(documentos, parameters.PageNumber, parameters.PageSize);
        }

        public async Task<int> GetAllVigilantesCount(bool trackchanges)
        {
            var count = await FindByCondition(x => x.Estatus,true).DefaultIfEmpty().CountAsync();

            return count;
        }

        public async Task<Vigilante> GetVigilante(int Id, bool trackchanges)
        {
            var vigilante = await FindByCondition(x => x.Id.Equals(Id), trackchanges).DefaultIfEmpty().FirstOrDefaultAsync();

            return vigilante;
        }

        public async Task<PagedList<Vigilante>> GetVigilanteByCondition(int departamento, int condition,bool estado, bool trackchanges,EmployeeParameters parameters)
        {

            List<Vigilante> documentos = new List<Vigilante>();


            if (condition == 1 || condition == 2)
            {
                documentos = await FindByCondition(x => x.DepartamentoId == departamento && x.Estatus == estado , true)
                    .DefaultIfEmpty()
                    .Include(x => x.Departamento)
                    .Include(x => x.Zona)
                    .OrderBy(x =>x.Name)
                    .ToListAsync();
            }
            if (condition == 3)
            {
                documentos = await FindByCondition(x => x.DepartamentoId == departamento, true)
                    .DefaultIfEmpty()
                    .Include(x => x.Departamento)
                    .Include(x => x.Zona)
                    .OrderBy(x => x.Name)
                    .ToListAsync();
            }

            return PagedList<Vigilante>.ToPagedList(documentos, parameters.PageNumber, parameters.PageSize);
            

        }

        public async Task<PagedList<Vigilante>> GetAllVigilanteSearch(bool trackchanges, EmployeeParameters parameters)
        {
            var vigilantes = await FindByCondition(x => (x.Name.Contains(parameters.SearchTerm) || x.Identificacion.Contains(parameters.SearchTerm)), trackchanges)
                .DefaultIfEmpty()
                .Include(x => x.Departamento)
                .Include(x => x.Zona)
                .OrderBy(x => x.Name)
                .ToListAsync();

            return PagedList<Vigilante>.ToPagedList(vigilantes, parameters.PageNumber, parameters.PageSize);

        }

        public Task<Vigilante> GetVigilanteByCondition(int tipo, bool condition, bool trackchanges)
        {
            throw new NotImplementedException();
        }

        public void CreateVigilante(Vigilante entity) => Create(entity);

        public void DeleteVigilante(Vigilante entity)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> GetVigilanteByCedula(string cedula)
        {
            Vigilante vigilante = await FindByCondition(x => x.Identificacion.Equals(cedula), false).FirstOrDefaultAsync();
            
            if (vigilante == null) return false;

            return true;
        }
    }
}
