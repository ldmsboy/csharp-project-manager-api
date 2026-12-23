using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gestor_de_Proyectos.Entities.Models;

namespace Gestor_de_Proyectos.Contracts
{
    public interface IUsusarioRepository
    {
        IEnumerable<User> getAllusers(bool trackChanges); 
        User getUser(string user, bool trackchanges);

        void CreateUser(User user);
    }
}
