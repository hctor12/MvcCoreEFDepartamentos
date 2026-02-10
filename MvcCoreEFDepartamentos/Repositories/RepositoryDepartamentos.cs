using Microsoft.EntityFrameworkCore;
using MvcCoreEFDepartamentos.Data;
using MvcCoreEFDepartamentos.Models;

namespace MvcCoreEFDepartamentos.Repositories
{
    public class RepositoryDepartamentos
    {
        private DepartamentoContext context;

        public RepositoryDepartamentos(DepartamentoContext context)
        {
            this.context = context;
        }

        public async Task<List<Departamento>> GetDepartamentosAsync()
        {
            var consulta = from datos in context.Departamentos select datos;
            return await consulta.ToListAsync();
        }

        public async Task<Departamento> FindDepartamentoAsync(int idDepartamento)
        {
            var consulta = from datos in this.context.Departamentos where datos.IdDepartamento == idDepartamento select datos;
            return await consulta.FirstOrDefaultAsync();
        }

        public async Task CreateDepartamentoAsync(int idDepartamento, string nombre, string localidad)
        {
            Departamento Departamento = new Departamento();
            Departamento.IdDepartamento = idDepartamento;
            Departamento.Nombre = nombre;
            Departamento.Localidad = localidad;

            await this.context.Departamentos.AddAsync(Departamento);
            await this.context.SaveChangesAsync();
        }

        public async Task DeleteDepartamentoAsync(int idDepartamento)
        {
            Departamento Departamento = await this.FindDepartamentoAsync(idDepartamento);
            this.context.Departamentos.Remove(Departamento);
            await this.context.SaveChangesAsync();
        }

        public async Task UpdateDepartamentoAsync(int idDepartamento, string nombre, string localidad)
        {
            Departamento Departamento = await this.FindDepartamentoAsync(idDepartamento);
            Departamento.Nombre = nombre;
            Departamento.Localidad = localidad;
            await this.context.SaveChangesAsync();
        }
    }
}
