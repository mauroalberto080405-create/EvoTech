using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Windows.Forms;
using TiendaTech.Business;
using TiendaTech.Models;

namespace TiendaTech.UI;

public class FrmPanelIndicadores : FormBase
{
    private readonly IIndicadoresService _servicio;

    private Label _lblVendidoHoyValor = null!;
    private Label _lblVendidoMesValor = null!;
    private Label _lblGananciaMesValor = null!;
    private Label _lblStockBajoValor = null!;
    private Panel _pnlTopContenedor = null!;

    public FrmPanelIndicadores(IIndicadoresService servicio)
    {
        _servicio = servicio;
        ConstruirInterfaz();
        Load += (_, _) => CargarIndicadores();
    }

    private void ConstruirInterfaz()
    {
        Text = "Panel de indicadores";
        ClientSize = new Size(720, 560);
        StartPosition = FormStartPosition.CenterScreen;

        UiHelper.Etiqueta(this, "Panel de indicadores", 20, 15, true);

        var btnActualizar = UiHelper.Boton(this, "Actualizar", 580, 15, 120, color: Tema.Secundario);
        btnActualizar.Click += (_, _) => CargarIndicadores();

        _lblVendidoHoyValor = CrearTarjeta("Vendido hoy", 20, 60, Tema.Primario);
        _lblVendidoMesValor = CrearTarjeta("Vendido este mes", 370, 60, Tema.Secundario);
        _lblGananciaMesValor = CrearTarjeta("Ganancia este mes", 20, 165, Tema.Secundario);
        _lblStockBajoValor = CrearTarjeta("Stock bajo", 370, 165, Tema.Primario);

        UiHelper.Etiqueta(this, "Top 5 productos del mes", 20, 275, true);

        _pnlTopContenedor = new Panel
        {
            Location = new Point(20, 305),
            Size = new Size(680, 235),
            BackColor = Color.Transparent
        };
        Controls.Add(_pnlTopContenedor);
    }

    private Label CrearTarjeta(string titulo, int x, int y, Color colorFondo)
    {
        var tarjeta = new Panel
        {
            Location = new Point(x, y),
            Size = new Size(330, 90),
            BackColor = colorFondo
        };

        var lblTitulo = new Label
        {
            Text = titulo,
            Location = new Point(14, 10),
            AutoSize = true,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Regular)
        };

        var lblValor = new Label
        {
            Text = "-",
            Location = new Point(14, 38),
            AutoSize = true,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 20f, FontStyle.Bold)
        };

        tarjeta.Controls.Add(lblTitulo);
        tarjeta.Controls.Add(lblValor);
        Controls.Add(tarjeta);

        return lblValor;
    }

    private void CargarIndicadores()
    {
        try
        {
            var datos = _servicio.Obtener();

            _lblVendidoHoyValor.Text = $"S/ {datos.VendidoHoy:N2}";
            _lblVendidoMesValor.Text = $"S/ {datos.VendidoMes:N2}";
            _lblGananciaMesValor.Text = $"S/ {datos.GananciaMes:N2}";
            _lblStockBajoValor.Text = datos.ProductosStockBajo.ToString();

            DibujarTopProductos(datos.TopProductos);
        }
        catch (Exception ex)
        {
            UiHelper.ErrorBd(ex);
        }
    }

    private void DibujarTopProductos(List<ProductoTop> topProductos)
    {
        _pnlTopContenedor.Controls.Clear();

        if (topProductos == null || topProductos.Count == 0)
        {
            var lblVacio = new Label
            {
                Text = "Aún no hay ventas este mes.",
                Location = new Point(0, 10),
                AutoSize = true,
                Font = new Font("Segoe UI", 10f, FontStyle.Regular)
            };
            _pnlTopContenedor.Controls.Add(lblVacio);
            return;
        }

        int maxUnidades = topProductos[0].Unidades;
        if (maxUnidades <= 0)
        {
            maxUnidades = 1;
        }

        const int anchoMaximoBarra = 380;
        int yActual = 5;

        foreach (var item in topProductos)
        {
            var lblNombre = new Label
            {
                Text = item.Producto,
                Location = new Point(0, yActual + 2),
                Size = new Size(200, 22),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Regular)
            };

            int anchoBarra = (item.Unidades * anchoMaximoBarra) / maxUnidades;
            if (anchoBarra < 4)
            {
                anchoBarra = 4;
            }

            var barra = new Panel
            {
                Location = new Point(210, yActual),
                Size = new Size(anchoBarra, 22),
                BackColor = Tema.Primario
            };

            var lblUnidades = new Label
            {
                Text = item.Unidades.ToString(),
                Location = new Point(210 + anchoBarra + 8, yActual + 2),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };

            _pnlTopContenedor.Controls.Add(lblNombre);
            _pnlTopContenedor.Controls.Add(barra);
            _pnlTopContenedor.Controls.Add(lblUnidades);

            yActual += 34;
        }
    }
}