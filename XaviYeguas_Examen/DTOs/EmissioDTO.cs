using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Examen;

namespace Examen;

public class EmissioDTO
{
    [Required, MaxLength(100)]
    public string Titol { get; set; }

    public string Categoria { get; set; }

    [Range(10, 720)]
    public int DuradaMinuts { get; set; }

    public int CanalID { get; set; }
}