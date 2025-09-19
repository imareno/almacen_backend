using System.ComponentModel.DataAnnotations.Schema;
using Api._2.Common.Models.Generic;

namespace Almacen._2.Common.Models.Almacenes
{
    [Table("Ingresos")]
    public class Ingreso : Entity
    {
        public string Codigo { get; set; }
        public string Descripcion { get; set; } 
        public string Comprobante { get; set; }
        public DateTime FechaIngreso { get; set; }
        public Guid IdProveedor { get; set; }
        public Guid IdAlmacen { get; set; }
        public Guid IdSubAlmacen { get; set; }
        public int GestionInicial { get; set; }
        public string Estado { get; set; }
    }
}
