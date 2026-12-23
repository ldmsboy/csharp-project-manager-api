using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gestor_de_Proyectos.Contracts
{
    public interface IRepositoryManager
    {
        

        IZonaRepository Zona { get; }

        IVigilanteRepository Vigilante { get; }
        ISupervisorRepository Supervisor { get; }
        IDepartamentoRepository Departamento { get; }

        ITipoDocumentoRepository TipoDocumento { get; }
        IDocumentoRepository Documento { get; }

        IUsusarioRepository ususario { get; }

        IAccountRepository Account { get; }

        ITransactionRepository Transaction { get; }

        IClientRepository Clients { get; }


        void Save();
        Task SaveAsync();
    }
}
