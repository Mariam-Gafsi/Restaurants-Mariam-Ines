namespace RestoManager_MariamGafsi_InesGardabbou.Models.RestosModel
{
    public class Proprietaire
    {
        public int Numero { get; set; }
        public string? Nom { get; set; }
        public string? Email { get; set; }
        public string? Gsm { get; set; }

        // Propriété de navigation (1 -> *)
        public ICollection<Restaurant>? LesRestos { get; set; }
    }
}