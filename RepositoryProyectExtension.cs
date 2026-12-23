using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Gestor_de_Proyectos.Entities.Models;
using System.Linq.Dynamic.Core;

namespace Gestor_de_Proyectos.Repository.Extensions
{
    public static class RepositoryProyectExtension
    {
        //public static IQueryable<Proyecto> Filter(this IQueryable<Proyecto> proyectos, DateTime datemin,
        //    DateTime dateMax) => proyectos.Where(c => (c.date_arrived >= datemin && c.date_arrived <= dateMax));

        //public static IQueryable<Proyecto> Search(this IQueryable<Proyecto> proyectos, string searchTerm)
        //{
        //    if (string.IsNullOrWhiteSpace(searchTerm))
        //        return proyectos;
        //    var lowerCaseTerm = searchTerm.Trim().ToLower();

        //    return proyectos.Where(e => e.Name.ToLower().Contains(lowerCaseTerm));

        //}

        //public static IQueryable<Proyecto> Sort(this IQueryable<Proyecto> proyectos, string orderByQueryString)
        //{
        //    if (string.IsNullOrWhiteSpace(orderByQueryString)) return proyectos.OrderBy(e => e.Name);

        //    var orderParams = orderByQueryString.Trim().Split(',');
        //    var propertyInfos = typeof(Proyecto).GetProperties(BindingFlags.Public | BindingFlags.Instance);
        //    var orderQueryBuilder = new StringBuilder();

        //    foreach (var param in orderParams)
        //    {
        //        if (string.IsNullOrWhiteSpace(param)) continue;

        //        var propertyFromQueryName = param.Split(" ")[0];
        //        var objectProperty = propertyInfos.FirstOrDefault(pi =>
        //            pi.Name.Equals(propertyFromQueryName, StringComparison.InvariantCultureIgnoreCase));

        //        if (objectProperty == null) continue;

        //        var direction = param.EndsWith(" desc") ? "descending" : "ascending";

        //        orderQueryBuilder.Append($"{objectProperty.Name.ToString()} {direction}, ");
        //    }

        //    var orderQuery = orderQueryBuilder.ToString().TrimEnd(',', ' ');

        //    if (string.IsNullOrWhiteSpace(orderQuery)) return proyectos.OrderBy(e => e.date_arrived);

        //    return proyectos.OrderBy(orderQuery);
        //}
    }
}
