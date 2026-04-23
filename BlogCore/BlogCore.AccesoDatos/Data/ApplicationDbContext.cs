using BlogCore.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BlogCore.Data;

public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    //Poner aqui todos los modelos que se vayan creando
    public DbSet<Categoria> Categoria { get; set; }
    public DbSet<Articulo> Articulo { get; set; }
    public DbSet<Slider> Slider { get; set; }
    public DbSet<ApplicationUser> ApplicationUser { get; set; }

    public DbSet<TipoEvento> TipoEvento { get; set; }
    public DbSet<Evento> Evento { get; set; }
    public DbSet<EstadoReserva> EstadoReserva { get; set; }
    public DbSet<Reserva> Reserva { get; set; }
    public DbSet<ReservaDetalle> ReservaDetalle { get; set; }
    public DbSet<Bitacora> Bitacora { get; set; }
    public DbSet<HistorialReserva> HistorialReserva { get; set; }

}
