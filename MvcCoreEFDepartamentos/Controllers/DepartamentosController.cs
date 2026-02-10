using Microsoft.AspNetCore.Mvc;
using MvcCoreEFDepartamentos.Models;
using MvcCoreEFDepartamentos.Repositories;

namespace MvcCoreEFDepartamentos.Controllers
{
    public class DepartamentosController : Controller
    {
        private RepositoryDepartamentos repo;

        public DepartamentosController(RepositoryDepartamentos repo)
        {
            this.repo = repo;
        }

        public async Task<IActionResult> Index()
        {
            List<Departamento> Departamentos = await this.repo.GetDepartamentosAsync();
            return View(Departamentos);
        }

        public async Task<IActionResult> Details(int idDepartamento)
        {
            Departamento Departamento = await this.repo.FindDepartamentoAsync(idDepartamento);
            return View(Departamento);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Departamento Departamento)
        {
            await this.repo.CreateDepartamentoAsync(Departamento.IdDepartamento, Departamento.Nombre, Departamento.Localidad);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int idDepartamento)
        {
            await this.repo.DeleteDepartamentoAsync(idDepartamento);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Edit(int idDepartamento)
        {
            Departamento Departamento = await this.repo.FindDepartamentoAsync(idDepartamento);
            return View(Departamento);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Departamento Departamento)
        {
            await this.repo.UpdateDepartamentoAsync(Departamento.IdDepartamento, Departamento.Nombre, Departamento.Localidad);
            return RedirectToAction("Index");
        }
    }
}
