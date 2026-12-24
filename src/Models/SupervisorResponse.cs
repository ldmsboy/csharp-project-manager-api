using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gestor_de_Proyectos.Entities.Models;
using Gestor_de_Proyectos.Entities.RequestFeatures;

namespace Gestor_de_Proyectos.Entities.Profiles
{
    public class SupervisorResponse
    {
        public PagedList<Supervisor> Supervisores { get; set; }

        public MetaData Paginacion { get; set; }
    }
}
