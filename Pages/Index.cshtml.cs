using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ProyectoWeb19858939.Pages;

public class IndexModel : PageModel
{
    public DateTime fecha { get; set; } = new DateTime(2026, 5, 18); // Fecha de "creación"
    public int DiasTranscurridos { get; set; }
    public string Visitante { get; set; }

    public List<string> visitantes  = new List<string>();
    public void OnGet()
    {
        Visitante = "Jazmin";
        DateTime fechaActual = DateTime.Now;

        //diferencia
        DiasTranscurridos = (fechaActual - fecha).Days;

        visitantes.Add("Matías");
        visitantes.Add("Micaela");
        visitantes.Add("Andres");
        visitantes.Add("Marta|");
    }
}
