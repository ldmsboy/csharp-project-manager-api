using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gestor_de_Proyectos.Entities.Models;
using Gestor_de_Proyectos.Entities.RequestFeatures;

namespace Gestor_de_Proyectos.Contracts
{
    public interface ITipoDocumentoRepository
    {
        Task<List<TipoDocumento>> GetAllTipoDocumento(bool trackchanges);
        Task<PagedList<TipoDocumento>> GetAllTipoDocumentoPaged(bool trackchanges,EmployeeParameters parameters);
        Task<TipoDocumento> GetTipoDocumento(int Id, bool trackchanges);
        void CreateTipoDocumento(TipoDocumento entity);
        void DeleteDepartamento(TipoDocumento entity);
    }
}
