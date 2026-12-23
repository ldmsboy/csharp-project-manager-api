using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace Gestor_de_Proyectos.Entities.Models
{
    public class Vigilante
    {
        [Key]
        public int Id { get; set; }
        public DateTime FechaIngreso { get; set; }
        public DateTime Ingreso { get; set; }
        public DateTime MesIngreso { get; set; }

        [Required]
        public string Name { get; set; }

        [MaxLength(11)]
        [Required]
        public string Identificacion { get; set; }

        [ForeignKey(nameof(Zona))]
        public int ZonaId { get; set; }
        public virtual Zona Zona { get; set; }


        [ForeignKey(nameof(Departamento))]
        public int DepartamentoId { get; set; }
        public virtual Departamento Departamento { get; set; }

        //[ForeignKey(nameof(Supervisor))]
        //public int SupervisorId { get; set; }
        //public virtual Supervisor Supervisor { get; set; }

        public bool Estatus { get; set; }

        [Required]
        public string Usuario { get; set; }
    }
}
