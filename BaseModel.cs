using System;
using System.ComponentModel.DataAnnotations;

namespace Gestor_de_Proyectos.Entities.BancoEntities
{
    public class BaseModel
    {
        [Key]
        public virtual Guid Id { get; set; } = Guid.NewGuid();
    }
}
