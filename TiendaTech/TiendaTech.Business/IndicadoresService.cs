using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TiendaTech.Data;
using TiendaTech.Models;

namespace TiendaTech.Business;

public interface IIndicadoresService
{
    Indicadores Obtener();
}

public class IndicadoresService : IIndicadoresService
{
    private readonly IIndicadoresRepository _repo;

    public IndicadoresService(IIndicadoresRepository repo)
    {
        _repo = repo;
    }

    public Indicadores Obtener()
    {
        var hoy = DateTime.Today;
        var inicioMes = new DateTime(hoy.Year, hoy.Month, 1);
        var finMes = inicioMes.AddMonths(1);

        return new Indicadores
        {
            VendidoHoy = _repo.TotalVendido(hoy, hoy.AddDays(1)),
            VendidoMes = _repo.TotalVendido(inicioMes, finMes),
            GananciaMes = _repo.Ganancia(inicioMes, finMes),
            ProductosStockBajo = _repo.ProductosStockBajo(),
            TopProductos = _repo.TopProductos(inicioMes, finMes, 5)
        };
    }
}