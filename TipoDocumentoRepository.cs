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
    public class TipoDocumentoRepository: RepositoryBase<TipoDocumento>,ITipoDocumentoRepository
    {
        public TipoDocumentoRepository(RepositoryContext dbContext)
        :base(dbContext)
        {

        }


        public async Task<List<TipoDocumento>> GetAllTipoDocumento(bool trackchanges)
        {
            throw new NotImplementedException();
        }

        public async Task<PagedList<TipoDocumento>> GetAllTipoDocumentoPaged(bool trackchanges,EmployeeParameters parameters)
        {
            var documentos = await FindAll(trackchanges)
                .DefaultIfEmpty()
                .ToListAsync();
            //Skip((parameters.PageNumber - 1) * -parameters.PageSize).Take(parameters.PageSize).ToListAsync();

            return PagedList<TipoDocumento>.ToPagedList(documentos, parameters.PageNumber, parameters.PageSize);
        }

        public async Task<TipoDocumento> GetTipoDocumento(int Id, bool trackchanges)
        {
            var documento =await FindByCondition(x => x.Id.Equals(Id), trackchanges).FirstOrDefaultAsync();

            return documento;
        }

        public void CreateTipoDocumento(TipoDocumento entity) => Create(entity);

        public void DeleteDepartamento(TipoDocumento entity)
        {
            throw new NotImplementedException();
        }
    }
}
