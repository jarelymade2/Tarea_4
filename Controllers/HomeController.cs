using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Tarea_4.Models;

namespace Tarea_4.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index(string category = "Razas de Perros A-Z | Guía Completa")
    {
        var lista = new List<Perro>();
        var random = new Random();
        string[] tamaños = { "Pequeño", "Mediano", "Grande" };

        
        for (int i = 1; i <= 120; i++)
        {
            lista.Add(new Perro
            {
                Nombre = $"Perro {i}",
                Peso = $"{random.Next(3, 50)} kg",
                Tamaño = tamaños[random.Next(tamaños.Length)],
                Edad = random.Next(1, 15),
                Categoria = category
            });
        }

        ViewBag.Category = category;
        return View(lista);
    }  
    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
