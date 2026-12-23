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
    public class DocumentoRepository: RepositoryBase<Documento>,IDocumentoRepository
    {
        public DocumentoRepository(RepositoryContext dbContext)
        :base(dbContext)
        {

        }


        public async Task<PagedList<Documento>> GetAllDocuments(bool trackchanges, EmployeeParameters parameters)
        {
            var documentos = await FindByCondition(x => x.Empleado.Estatus == true,trackchanges)
                .DefaultIfEmpty()
                .Include(x => x.Empleado)
                .Include(x => x.TipoDocumento)
                .OrderByDescending(x => x.Empleado.Ingreso)
                .ToListAsync();
            //Skip((parameters.PageNumber - 1) * -parameters.PageSize).Take(parameters.PageSize).ToListAsync();

            return PagedList<Documento>.ToPagedList(documentos, parameters.PageNumber, parameters.PageSize);
        }

        public async Task<PagedList<Documento>> GetAllDocumentsSearch(bool trackchanges, EmployeeParameters parameters)
        {

            var documentos = await FindByCondition(x => (x.Empleado.Name.Contains(parameters.SearchTerm) || x.Empleado.Identificacion.Contains(parameters.SearchTerm)) && x.Empleado.Estatus == true, trackchanges)
                .DefaultIfEmpty()
                .Include(x => x.Empleado)
                .Include(x => x.TipoDocumento)
                .ToListAsync();
           

            return PagedList<Documento>.ToPagedList(documentos, parameters.PageNumber, parameters.PageSize);
        }

        public async Task<Documento> GetDocumento(int Id, bool trackchanges)
        {
            var documento = await FindByCondition(x => x.Id == Id, trackchanges).DefaultIfEmpty().FirstOrDefaultAsync();

            return documento;
        }

        public async Task<int> GetDocumentoVencido()
        {
            var count = await FindByCondition(x => x.Activo && x.Estado == 1 && x.Empleado.Estatus == true, true)
                .Include(x => x.Empleado)
                .CountAsync();

            return count;
        }
        public async Task<int> GetDocumentoVencidohoy()
        {
            var count = await FindByCondition(x => x.Activo && x.Estado == 1 && x.FechaVencimiento.Date == DateTime.Today.Date, true).CountAsync();

            return count;
        }
        public async Task<PagedList<Documento>> GetDocumentosVencidosDia(EmployeeParameters parameters)
        {
            List<Documento> documentos = new List<Documento>();
            documentos = await FindByCondition(x =>  x.Estado == 1  && x.Activo && x.FechaVencimiento.Date == DateTime.Today.Date, true)
                .DefaultIfEmpty()
                .Include(x => x.Empleado)
                .Include(x => x.TipoDocumento)
                .OrderByDescending(x => x.Empleado.Name)
                .ToListAsync();


            return PagedList<Documento>.ToPagedList(documentos, parameters.PageNumber, parameters.PageSize);
        }
        public async Task<PagedList<Documento>> GetDocumentByCondition(int tipo, int estado, int condition, EmployeeParameters parameters)
        {
            List<Documento> documentos = new List<Documento>();


            if (condition == 1 || condition == 2)
            {
                documentos = await FindByCondition(x => x.tipoDocumentoId == tipo && x.Estado == estado && x.Empleado.Estatus == true , true)
                    .DefaultIfEmpty()
                    .Include(x => x.Empleado)
                    .Include(x => x.TipoDocumento)
                    .OrderBy(x => x.Empleado.Name)
                    .ToListAsync();
            }
            if (condition == 3)
            {
                documentos = await FindByCondition(x => x.tipoDocumentoId == tipo  && x.Activo && x.Empleado.Estatus == true, true)
                    .DefaultIfEmpty()
                    .Include(x => x.Empleado)
                    .Include(x => x.TipoDocumento)
                    .OrderBy(x => x.Empleado.Name)
                    .ToListAsync();

            }

            return PagedList<Documento>.ToPagedList(documentos, parameters.PageNumber, parameters.PageSize);
        }

        public void CreateDocumento(Documento entity) => Create(entity);

        public void DeleteDocumento(Documento entity) => Delete(entity);
    }
}
