namespace U2Actividad1.Models.ViewModels
{
    public class CivilizacionesViewModel
    {
        public List<CivilizacionesModel> Civilizaciones { get; set; } = new();
    }

    public class CivilizacionesModel
    {
        public int IdCivilizacion { get; set; }

        public string Nombre { get; set; } = null!;

        public int? PeriodoInicio { get; set; }

        public int? PeriodoFin { get; set; }        

        public string? Region { get; set; }

        public string? Capital { get; set; }

        public string? Lengua { get; set; }

        public string? Descripcion { get; set; }

        public string Periodo { get; set; } = null!;
    }
    

}
