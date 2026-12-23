using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gestor_de_Proyectos.Contracts;
using Gestor_de_Proyectos.Entities;
using Gestor_de_Proyectos.Entities.Models;

namespace Gestor_de_Proyectos.Repository
{
    public class UserRepository: RepositoryBase<User>,IUsusarioRepository
    {
        public UserRepository(RepositoryContext dbContext)
        :base(dbContext)
        {

        }

        public IEnumerable<User> getAllusers(bool trackChanges) =>FindAll(trackChanges);
        public User getUser(string user, bool trackchanges) => FindByCondition(c => c.user.Equals(user), trackchanges).FirstOrDefault();

        public User getUser(Guid userId, bool trackchanges) => FindByCondition(c => c.Id.Equals(userId),trackchanges).FirstOrDefault();
        public void CreateUser(User user) => Create(user);
    }
}
