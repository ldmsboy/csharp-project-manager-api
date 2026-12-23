
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestor_de_Proyectos.Entities.BancoEntities
{
    public  class Account : AuditBaseModel
    {
        public double Account_Balance { get; set; }
        public int Branch_id { get; set; }
        public DateTime Date_Opened { get; set; }
        public string Account_Type { get; set; }

        public string OwnerDocument { get; set; }

        public string AccountAlias { get; set; }
    }
}
