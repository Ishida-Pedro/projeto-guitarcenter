using crudcomdb.Models;
using crudcomdb.Interfaces;
using Microsoft.EntityFrameworkCore;
using crudcomdb.Data;

namespace crudcomdb.Repositories
{
    public class GuitarraRepository : IGuitarraRepository
    {
        private readonly AppDbContext _context;

        public GuitarraRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Guitarra>> Listar()
        {
            // Usamos o Include para que o nome da Categoria apareça na tela
            return await _context.Guitarras
                .Include(g => g.Categoria)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Guitarra?> BuscarPorId(int id)
        {
            return await _context.Guitarras.FindAsync(id);
        }

        public async Task Salvar(Guitarra guitarra)
        {
            _context.Guitarras.Add(guitarra);
            await _context.SaveChangesAsync();
        }

        public async Task Atualizar(Guitarra guitarra)
        {
            var local = _context.Guitarras
                .Local
                .FirstOrDefault(entry => entry.Id.Equals(guitarra.Id));

            if (local != null)
            {
                _context.Entry(local).State = EntityState.Detached;
            }

            _context.Entry(guitarra).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task Deletar(int id)
        {
            var guitarra = await BuscarPorId(id);
            if (guitarra != null)
            {
                _context.Guitarras.Remove(guitarra);
                await _context.SaveChangesAsync();
            }
        }
    }
}