
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Gestor_de_Proyectos.Entities.BancoEntities
{
    public class Transaction :AuditBaseModel
    {

        public string Transaction_type { get; set; }

        [Required]
        [StringLength(100)]
        public string description { get; set; }

        [Required]
        public double Amount { get; set; } = 0.00;
        
        public string fromAccount { get; set; }

        public string toAccount { get; set; }

        public string ApplicationUserId { get; set; }



    }
}
