using ClinicaVida.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaVida.Web.Controllers;

public class EspecialidadesController : Controller
{
    public IActionResult Index()
    {
        ViewData["Titulo"] = "Especialidades da Clínica Vida+";

        // Quantos médicos atendem em cada especialidade: chave = Id da especialidade
        var contagem = new Dictionary<int, int>();

        foreach (var e in ClinicaEmMemoria.Especialidades)
        {
            contagem[e.Id] = ClinicaEmMemoria.Medicos.Count(m => m.EspecialidadeId == e.Id);
        }

        ViewBag.MedicosPorEspecialidade = contagem;
        return View(ClinicaEmMemoria.Especialidades);   // @model IEnumerable<Especialidade>
    }

    public IActionResult Details(int id, string nome)
    {
        if (id < 1 || id > 3)
        {
            return NotFound();      // 404: essa especialidade não existe na clínica
        }

        ViewData["Id"] = id;
        ViewData["Nome"] = nome;

        return View();
    }
}
