
using Gestor_de_Proyectos.Entities.BancoEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestor_de_Proyectos.Entities.BancoEntities
{
    public class Client : AuditBaseModel
    {
        public string Nombre { get; set; }

        public string Dirreccion { get; set; }

        public string Telefono { get; set; }

        public string Correo_electronico { get; set; }

        public string Cedula { get; set; }

        public DateTime dateofBirth { get; set; }

    }
}
