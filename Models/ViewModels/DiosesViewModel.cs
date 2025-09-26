namespace U2Actividad1.Models.ViewModels
{
    public class DiosesViewModel
    {
        public List<string> NombreCivilizaciones { get; set; } = new();
        public List<DiosModel> Dios { get; set; } = new();
        public string CivilizacionSeleccionada { get; set; } = null!;        
    }

    



    public class DiosModel
    {
        public int Id { get; set; }

        public string NombreGeneral { get; set; } = null!;

        public string NombreLocal { get; set; } = null!;

        public string? Genero { get; set; }

        public string? Dominio { get; set; }

        public string? Descripcion { get; set; }

        public string? Civilizacion {  get; set; }
    }
}
