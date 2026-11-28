using ApiTarefas.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiTarefas.Database;

public class TarefasDbContext : DbContext
{
    public TarefasDbContext(DbContextOptions<TarefasDbContext> options) : base(options) { }
    public DbSet<TarefaModel> Tarefas { get; set; }
}
