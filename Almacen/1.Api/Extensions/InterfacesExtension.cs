using Almacen._4.DataBase.Security;
using Api._1.API.Utils;
using Api._2.Common.Models.Security;
using Api._4.DataBase;

namespace Almacen._1.Api.Extensions
{
    public static class InterfacesExtension
    {
        public static IServiceCollection ConfigureAppInterfaces(this IServiceCollection service)
        {
            service.AddScoped<RequestHelper>();
            service.AddScoped<EntityDao<Login>, LoginDao>();
            return service;
        }
    }
}
