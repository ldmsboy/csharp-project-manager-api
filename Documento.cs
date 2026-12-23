using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace Gestor_de_Proyectos.Entities.Models
{
    public class Documento
    {
        public int Id { get; set; }

        public DateTime FechaEmision { get; set; }
        public DateTime FechaVencimiento { get; set; }

        [ForeignKey(nameof(Empleado))]
        public int EmpleadoId { get; set; }
        public virtual Vigilante Empleado { get; set; }
        
        [ForeignKey(nameof(TipoDocumento))]
        public int tipoDocumentoId { get; set; }

        public virtual TipoDocumento TipoDocumento { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public int Estado { get; set; }

        public bool Activo { get; set; }
        public bool Pendiente { get; set; }

    }
}
