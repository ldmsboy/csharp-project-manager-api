using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gestor_de_Proyectos.Entities.RequestFeatures
{
    public abstract class RequestParameters
    {
        const int maxPageSize = 50000;
        public int PageNumber { get; set; } = 1;
        private int _pageSize = 10;
        public int PageSize
        {
            get
            {
                return _pageSize;
            }
            set
            {
                _pageSize = (value > maxPageSize) ? maxPageSize : value;
            }
        }

        public string OrderBy { get; set; }

    }

    public class EmployeeParameters : RequestParameters
    {

        public EmployeeParameters()
        {
            OrderBy = "date_arrived";
        }

        public DateTime MinDate { get; set; }
        public DateTime MaxDate { get; set; }
        


        public int Zona { get; set; }
        public int Activo { get; set; }

        public int Condition { get; set; }


        public bool ValidRange => MaxDate > MinDate;
        public string SearchTerm { get; set; }
        

    }

}
