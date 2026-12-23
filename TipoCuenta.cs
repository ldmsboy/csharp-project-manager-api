using System.ComponentModel.DataAnnotations;

namespace Gestor_de_Proyectos.Entities.BancoEntities
{

    public class Tipocuenta: AuditBaseModel
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; }

        public bool Status { get; set; }

        public string Description { get; set; }

    }
}
