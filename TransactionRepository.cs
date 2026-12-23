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
using DocumentFormat.OpenXml.Spreadsheet;

namespace Gestor_de_Proyectos.Repository
{
    public class TransactionRepository: RepositoryBase<Transaction>,ITransactionRepository
    {
        public TransactionRepository(RepositoryContext dbContext)
        :base(dbContext)
        {

        }

        public void CreateTransaction(Transaction entity) => Create(entity);    

        public void DeleteTransaction(Transaction entity) => Delete(entity);

        public async Task<List<Transaction>> GetAlllast(bool trackchanges, EmployeeParameters parameters)
        {
            List<Transaction> transactions = await FindByCondition(x => x.ApplicationUserId == parameters.SearchTerm, trackchanges)
                .OrderByDescending(x => x.Created)
                .Take(10)
                .ToListAsync();

            return transactions;
        }

        public  async Task<List<Transaction>> GetAllParametro(string id,bool trackchanges)
        {
            List<Transaction> transactions = await FindByCondition(x => x.ApplicationUserId == id, trackchanges)
                .OrderByDescending(x => x.Created)
                .ToListAsync();

            return transactions;
        }

        public async Task<List<Transaction>> GetAllTransactions(string id, bool trackchanges, EmployeeParameters parameters)
        {
            List<Transaction> transactions = await FindByCondition(x => x.fromAccount == parameters.SearchTerm, trackchanges)
                 .OrderByDescending(x => x.Created)
                 .ToListAsync();
           
            return transactions;
        }

        public Task<Transaction> GetTransaction(int Id, bool trackchanges)
        {
            throw new NotImplementedException();
        }
    }
}
