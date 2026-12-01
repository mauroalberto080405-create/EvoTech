using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using TiendaTech.Models;

namespace TiendaTech.Data;

public class IndicadoresSqlRepository : IIndicadoresRepository
{
    private readonly IConexionFactory _fabrica;

    public IndicadoresSqlRepository(IConexionFactory fabrica)
    {
        _fabrica = fabrica;
        EsquemaVentas.Asegurar(_fabrica);
        EsquemaProductos.Asegurar(_fabrica);
    }

    public decimal TotalVendido(DateTime desde, DateTime hasta)
    {
        using var cn = _fabrica.Abrir();
        using var cmd = cn.Comando("""
            SELECT COALESCE(SUM(Total), 0)
            FROM Venta
            WHERE Anulada = 0 AND Fecha >= @desde AND Fecha < @hasta;
            """)
            .Param("@desde", desde.ToString(DbExtensiones.FormatoFecha))
            .Param("@hasta", hasta.ToString(DbExtensiones.FormatoFecha));

        var valor = cmd.ExecuteScalar();
        return valor == null || valor == DBNull.Value ? 0m : Convert.ToDecimal(valor);
    }

    public decimal Ganancia(DateTime desde, DateTime hasta)
    {
        using var cn = _fabrica.Abrir();
        using var cmd = cn.Comando("""
            SELECT COALESCE(SUM((d.PrecioUnitario - d.CostoUnitario) * d.Cantidad), 0)
            FROM DetalleVenta d
            INNER JOIN Venta v ON v.Id = d.VentaId
            WHERE v.Anulada = 0 AND v.Fecha >= @desde AND v.Fecha < @hasta;
            """)
            .Param("@desde", desde.ToString(DbExtensiones.FormatoFecha))
            .Param("@hasta", hasta.ToString(DbExtensiones.FormatoFecha));

        var valor = cmd.ExecuteScalar();
        return valor == null || valor == DBNull.Value ? 0m : Convert.ToDecimal(valor);
    }

    public int ProductosStockBajo()
    {
        using var cn = _fabrica.Abrir();
        using var cmd = cn.Comando("""
            SELECT COUNT(*)
            FROM Producto
            WHERE Stock <= StockMinimo;
            """);

        var valor = cmd.ExecuteScalar();
        return valor == null || valor == DBNull.Value ? 0 : Convert.ToInt32(valor);
    }

    public List<ProductoTop> TopProductos(DateTime desde, DateTime hasta, int cantidad)
    {
        using var cn = _fabrica.Abrir();
        using var cmd = cn.Comando("""
            SELECT p.Nombre AS Producto, SUM(d.Cantidad) AS Unidades
            FROM DetalleVenta d
            INNER JOIN Venta v    ON v.Id = d.VentaId
            INNER JOIN Producto p ON p.Id = d.ProductoId
            WHERE v.Anulada = 0 AND v.Fecha >= @desde AND v.Fecha < @hasta
            GROUP BY p.Id, p.Nombre
            ORDER BY Unidades DESC, p.Nombre
            LIMIT @n;
            """)
            .Param("@desde", desde.ToString(DbExtensiones.FormatoFecha))
            .Param("@hasta", hasta.ToString(DbExtensiones.FormatoFecha))
            .Param("@n", cantidad);

        var lista = new List<ProductoTop>();
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            lista.Add(new ProductoTop
            {
                Producto = r.Texto("Producto"),
                Unidades = r.Entero("Unidades")
            });
        }

        return lista;
    }
}
