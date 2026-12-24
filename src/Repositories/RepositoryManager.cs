using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gestor_de_Proyectos.Contracts;
using Gestor_de_Proyectos.Entities;
using Gestor_de_Proyectos.Entities.Models;

namespace Gestor_de_Proyectos.Repository
{
    public class RepositoryManager: IRepositoryManager
    {
        private RepositoryContext _dbContext; 
        
        
      
        private IUsusarioRepository _usuaRepository;

        private IVigilanteRepository _VigilanteRepository;
        private ISupervisorRepository _SupervisorRepository;
        private IDepartamentoRepository _DepartamentoRepository;
        private IZonaRepository _ZonaRepository;
        private IDocumentoRepository _DocumentoRepository;
        private ITipoDocumentoRepository _TipoDocumentoRepository;
        private IAccountRepository _AccountRepository;
        private ITransactionRepository _TransactionRepository;
        private IClientRepository _ClientRepository;


        public RepositoryManager(RepositoryContext repositoryContext) { _dbContext = repositoryContext; }


        public IZonaRepository Zona
        {
        get{
            if ( _ZonaRepository == null) _ZonaRepository = new ZonaRepository(_dbContext);
            return _ZonaRepository;
        }
        }
        public IVigilanteRepository Vigilante
        {
            get
            {
                if (_VigilanteRepository == null) _VigilanteRepository = new VigilanteRepository(_dbContext);
                return _VigilanteRepository;

            }
        }

        public ISupervisorRepository Supervisor
        {
            get
            {
                if (_SupervisorRepository == null) _SupervisorRepository = new SupervisorRepository(_dbContext);
                return _SupervisorRepository;
            }
        }

        public IDepartamentoRepository Departamento
        {
            get
            {
                if (_DepartamentoRepository == null) _DepartamentoRepository = new DepartamentoRepository(_dbContext);
                return _DepartamentoRepository;
            }
        }

        public ITipoDocumentoRepository TipoDocumento
        {
            get
            {
                if (_TipoDocumentoRepository == null) _TipoDocumentoRepository = new TipoDocumentoRepository(_dbContext);
                return _TipoDocumentoRepository;
            }
        }
        public IDocumentoRepository Documento
        {
            get
            {
                if (_DocumentoRepository == null) _DocumentoRepository = new DocumentoRepository(_dbContext);
                return _DocumentoRepository;
            }
        }

        public IUsusarioRepository ususario
        {
            get
            {
                if (_usuaRepository == null) _usuaRepository = new UserRepository(_dbContext);
                return _usuaRepository;

            }
        }
   

        public IAccountRepository Account
        {
            get
            {
                if (_AccountRepository == null) _AccountRepository = new AccountRepository(_dbContext);
                return _AccountRepository;

            }
        }

        public ITransactionRepository Transaction
        {
            get
            {
                if (_TransactionRepository == null) _TransactionRepository = new TransactionRepository(_dbContext);
                return _TransactionRepository;

            }
        }

        public IClientRepository Clients
        {
            get
            {
                if (_ClientRepository == null) _ClientRepository = new ClienttRepository(_dbContext);
                return _ClientRepository;

            }
        }


        public void Save() => _dbContext.SaveChanges();

        public Task SaveAsync() => _dbContext.SaveChangesAsync();
    }
}
