using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PaginasRazorDB.Data;
using PaginasRazorDB.Models;

namespace PaginasRazorDB.Pages
{
    public class IndexModel : PageModel
    {
        private readonly PaginasRazorDB.Data.TareaDbContext _context;

        public IndexModel(PaginasRazorDB.Data.TareaDbContext context)
        {
            _context = context;
        }

        public IList<Tarea> Tarea { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Tarea = await _context.Tareas.ToListAsync();
        }
    }
}
