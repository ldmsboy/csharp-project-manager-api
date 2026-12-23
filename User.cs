using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace Gestor_de_Proyectos.Entities.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string LastName { get; set; }
        public string password { get; set; }
        public string Department { get; set; }
        public string usertype { get; set; }

        public string user { get; set; }

       
    }
}
