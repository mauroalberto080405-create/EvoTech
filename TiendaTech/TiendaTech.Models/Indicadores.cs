using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TiendaTech.Models;

public class Indicadores
{
    public decimal VendidoHoy { get; set; }
    public decimal VendidoMes { get; set; }
    public decimal GananciaMes { get; set; }
    public int ProductosStockBajo { get; set; }
    public List<ProductoTop> TopProductos { get; set; } = new();
}

public class ProductoTop
{
    public string Producto { get; set; } = "";
    public int Unidades { get; set; }
}
