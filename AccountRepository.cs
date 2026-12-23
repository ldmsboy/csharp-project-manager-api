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
using Gestor_de_Proyectos.Entities.BancoEntities;

namespace Gestor_de_Proyectos.Repository
{
    public class AccountRepository: RepositoryBase<Account>,IAccountRepository
    {
        public AccountRepository(RepositoryContext dbContext)
        :base(dbContext)
        {

        }

        public async Task<Account> GetAccount(string Id, bool trackchanges)
        {
            Account account = await FindByCondition(x => x.Id.Equals(Id), trackchanges).FirstOrDefaultAsync();

            return account;
        }

        public void CreateAccount(Account entity) => Create(entity);

        public void DeleteAccount(Account entity) => Delete(entity);

        async Task<List<Account>> IAccountRepository.GetAll(bool trackchanges, EmployeeParameters parameters)
        {
            List<Account> accounts = await FindAll(trackchanges).ToListAsync();

            return accounts;

        }

        Task<List<Account>> IAccountRepository.GetAllParametro(bool trackchanges)
        {
            throw new NotImplementedException();
        }     

        public async Task<List<Account>> GetAllAccounts(string id, bool trackchanges, EmployeeParameters parameters)
        {
            List<Account> accounts = await FindByCondition(x => x.OwnerDocument.Equals(id.ToUpper()),trackchanges).ToListAsync();
            return accounts;

        }

        public async Task makeTransaction(string from, string to, double amount)
        {
                
        }
    }
}
