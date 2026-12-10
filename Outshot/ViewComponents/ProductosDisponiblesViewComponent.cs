using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Outshot.Data;
using Outshot.ViewModels;

namespace Outshot.ViewComponents
{
    // Muestra en el panel los productos disponibles y los últimos ingresados.
    public class ProductosDisponiblesViewComponent : ViewComponent
    {
        private readonly OutshotContext _context;

        public ProductosDisponiblesViewComponent(OutshotContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync(int cantidad = 8)
        {
            // Disponible = activo y con existencias en inventario.
            var disponibles = _context.Productos
                .Include(p => p.Categoria)
                .Include(p => p.Inventario)
                .Where(p =>
                    p.Activo &&
                    p.Inventario != null &&
                    p.Inventario.Existencias > 0);

            var modelo = new ProductosPanelViewModel
            {
                TotalDisponibles = await disponibles.CountAsync(),

                Disponibles = await disponibles
                    .OrderByDescending(p => p.FechaRegistro)
                    .Take(cantidad)
                    .ToListAsync(),

                Recientes = await _context.Productos
                    .Include(p => p.Categoria)
                    .Include(p => p.Inventario)
                    .OrderByDescending(p => p.FechaRegistro)
                    .Take(5)
                    .ToListAsync()
            };

            return View(modelo);
        }
    }
}