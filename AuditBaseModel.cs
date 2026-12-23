using System;

namespace Gestor_de_Proyectos.Entities.BancoEntities
{
    public class AuditBaseModel: BaseModel
    {
        public string CreatedBy { get; set; }
        public DateTime Created { get; set; } = DateTime.Now;
        public string LastModifiedBy { get; set; }
        public DateTime? LastModified { get; set; }

    }
}
