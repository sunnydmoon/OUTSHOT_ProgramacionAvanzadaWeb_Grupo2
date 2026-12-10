using Outshot.Models;

namespace Outshot.ViewModels
{
    // Productos que se muestran en el panel administrativo.
    public class ProductosPanelViewModel
    {
        public List<Producto> Disponibles { get; set; } = new();

        public int TotalDisponibles { get; set; }

        public List<Producto> Recientes { get; set; } = new();
    }
}