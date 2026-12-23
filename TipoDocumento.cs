using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Gestor_de_Proyectos.Entities.Models
{
    public class TipoDocumento
    {
        public int Id { get; set; }
        public string Name { get; set; }

        [MaxLength(200)]
        public string? Descripcion { get; set; }

    }
}
