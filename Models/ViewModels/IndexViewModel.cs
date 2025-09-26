using U2Actividad1.Models.Entities;

namespace U2Actividad1.Models.ViewModels
{
    public class IndexViewModel
    {
        public List<CivilizacionModel> Civilizaciones { get; set; } = new();
        
    }

    public class CivilizacionModel 
    {
        public string Nombre { get; set; } = null!;
        public string Descripcion { get; set; } = null!;
    }

}
