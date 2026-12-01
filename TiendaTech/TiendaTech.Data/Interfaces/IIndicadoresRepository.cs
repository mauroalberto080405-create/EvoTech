using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TiendaTech.Models;

namespace TiendaTech.Data;

public interface IIndicadoresRepository
{
    decimal TotalVendido(DateTime desde, DateTime hasta);
    decimal Ganancia(DateTime desde, DateTime hasta);
    int ProductosStockBajo();
    List<ProductoTop> TopProductos(DateTime desde, DateTime hasta, int cantidad);
}