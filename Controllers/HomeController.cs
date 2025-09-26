using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using U2Actividad1.Models.Entities;
using U2Actividad1.Models.ViewModels;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace U2Actividad1.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            MitologiaMexicanaContext context = new();
            IndexViewModel vm = new();


            var DatosCivilizacion = context.Civilizaciones.
                Select(x => new CivilizacionModel { Nombre = x.Nombre, Descripcion = x.Descripcion })
                .OrderBy(x => EF.Functions.Random()).Take(3);

            vm.Civilizaciones.AddRange(DatosCivilizacion);

            return View(vm);
        }

        public IActionResult Civilizaciones()
        {
            MitologiaMexicanaContext context = new();
            CivilizacionesViewModel vm = new();

            var InfoCivilizacion = context.Civilizaciones.Select(x => new CivilizacionesModel
            {
                Nombre = x.Nombre,
                Descripcion = x.Descripcion,
                Region = x.Region,
                Capital = x.Capital,
                Lengua = x.Lengua,
                Periodo = $"{Math.Abs((double)x.PeriodoInicio)} {(x.PeriodoInicio < 0 ? "a.C." : "d.C.")} - {Math.Abs((double)x.PeriodoFin)} {(x.PeriodoFin < 0 ? "a.C." : "d.C.")}"

            });

            vm.Civilizaciones.AddRange(InfoCivilizacion);

            return View(vm);
        }

        public IActionResult Dioses(string? id)
        {
            MitologiaMexicanaContext context = new();
            DiosesViewModel vm = new();

            var datos = context.Civilizaciones.Select(x => x.Nombre);
            vm.NombreCivilizaciones.AddRange(datos);

            if (id == null)
            {
                
                vm.Dios = context.CivilizacionDios.Include(d => d.IdCivilizacionNavigation).Include(x => x.IdDiosNavigation)
                    .Where(c => c.IdCivilizacionNavigation.Nombre == datos.First()).Select(c => new DiosModel
                    {
                        Id = c.IdDiosNavigation.Id,
                        NombreLocal = c.NombreLocal,
                        NombreGeneral = c.IdDiosNavigation.NombreGeneral,
                        Civilizacion = c.IdCivilizacionNavigation.Nombre,
                        Dominio = c.IdDiosNavigation.Dominio,
                        Genero = c.IdDiosNavigation.Genero,
                        Descripcion = c.IdDiosNavigation.Descripcion,
                    }).ToList();

            }
            else
            {
                vm.CivilizacionSeleccionada = context.Civilizaciones.Where(s => s.Nombre == id).Select(x => x.Nombre).First();
                vm.Dios = context.CivilizacionDios.Include(x => x.IdCivilizacionNavigation).Include(a => a.IdDiosNavigation)
                    .Where(c => c.IdCivilizacionNavigation.Nombre == id).Select(c => new DiosModel
                    {
                        Id = c.IdDiosNavigation.Id,
                        NombreLocal = c.NombreLocal,
                        NombreGeneral = c.IdDiosNavigation.NombreGeneral,
                        Civilizacion = c.IdCivilizacionNavigation.Nombre,
                        Dominio = c.IdDiosNavigation.Dominio,
                        Genero = c.IdDiosNavigation.Genero,
                        Descripcion = c.IdDiosNavigation.Descripcion,
                    }).ToList();

               

            }


            return View(vm);
        }

        
    }
}
