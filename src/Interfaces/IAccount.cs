using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gestor_de_Proyectos.Entities.BancoEntities;
using Gestor_de_Proyectos.Entities.Models;
using Gestor_de_Proyectos.Entities.RequestFeatures;

namespace Gestor_de_Proyectos.Contracts
{
    public interface IAccountRepository
    {

        Task<List<Account>> GetAll(bool trackchanges, EmployeeParameters parameters);
        Task<List<Account>> GetAllParametro(bool trackchanges);

        Task<List<Account>> GetAllAccounts(string id,bool trackchanges, EmployeeParameters parameters);

        Task<Account> GetAccount(string Id, bool trackchanges);

        Task makeTransaction(string from, string to, double amount);

        void CreateAccount(Account entity);
        void DeleteAccount(Account entity);

    }
}
