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
    public class ZonaRepository: RepositoryBase<Zona>,IZonaRepository
    {
        public ZonaRepository(RepositoryContext dbContext)
        :base(dbContext)
        {

        }


        public Task<List<Zona>> GetAllZonas(bool trackchanges)
        {
            var items =  FindAll(trackchanges).DefaultIfEmpty().ToListAsync();

            return items;
        }

        public Task<Zona> GetZonas(int Id, bool trackchanges)
        {
            throw new NotImplementedException();
        }

        public Task<Zona> GetZonaByCondition(int tipo, bool condition, bool trackchanges)
        {
            throw new NotImplementedException();
        }

        public void CreateZona(Zona entity)
        {
            throw new NotImplementedException();
        }

        public void DeleteZona(Zona entity)
        {
            throw new NotImplementedException();
        }
    }
}
