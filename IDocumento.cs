using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gestor_de_Proyectos.Entities.Models;
using Gestor_de_Proyectos.Entities.RequestFeatures;

namespace Gestor_de_Proyectos.Contracts
{
    public interface IDocumentoRepository
    {
        Task<PagedList<Documento>> GetAllDocuments(bool trackchanges, EmployeeParameters parameters);
        Task<PagedList<Documento>> GetAllDocumentsSearch(bool trackchanges, EmployeeParameters parameters);
        Task<Documento> GetDocumento(int Id, bool trackchanges);
        Task<PagedList<Documento>> GetDocumentosVencidosDia(EmployeeParameters parameters);
        Task<int> GetDocumentoVencido();
        Task<int> GetDocumentoVencidohoy();
        Task<PagedList<Documento>> GetDocumentByCondition(int tipo,int estado,int condition,EmployeeParameters parameters);
        void CreateDocumento(Documento entity);
        void DeleteDocumento(Documento entity);
    }
}
