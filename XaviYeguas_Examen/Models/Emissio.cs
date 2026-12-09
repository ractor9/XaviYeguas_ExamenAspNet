using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Examen
{
    public class Emissio
    {
        public int EmissioID { get; set; }

        [Required, MaxLength(100)]
        public string Titol { get; set; }

        public Categoria Categoria { get; set; }

        public DateTime DataInici { get; set; }

        [Range(10, 720)]
        public int DuradaMinuts { get; set; }

        public int Espectadors { get; set; }

        public bool EnDirecte { get; set; }
        
        [JsonIgnore]
        public virtual Canal Canal { get; set; }

        public Emissio()
        {
            DataInici = DateTime.Now;
            Espectadors = 0;
            EnDirecte = false;
        }
    }
}
