using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gestor_de_Proyectos.Entities.BancoEntities;
using Gestor_de_Proyectos.Entities.Models;
using Gestor_de_Proyectos.Entities.RequestFeatures;

namespace Gestor_de_Proyectos.Contracts
{
    public interface ITransactionRepository
    {

        Task<List<Transaction>> GetAlllast(bool trackchanges, EmployeeParameters parameters);
        Task<List<Transaction>> GetAllParametro(string id, bool trackchanges);

        Task<List<Transaction>> GetAllTransactions(string id,bool trackchanges, EmployeeParameters parameters);
        Task<Transaction> GetTransaction(int Id, bool trackchanges);

        void CreateTransaction(Transaction entity);
        void DeleteTransaction(Transaction entity);

    }
}
