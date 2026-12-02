using Autorizaciones.Domain.Entidades;
using Microsoft.EntityFrameworkCore;

namespace Autorizaciones.Infrastructure.Persistencia;

public static class SeedData
{
    public static void Aplicar(ModelBuilder mb)
    {
        mb.Entity<TipoPrestador>().HasData(
            new TipoPrestador { Id = 1, Nombre = "Médico" },
            new TipoPrestador { Id = 2, Nombre = "Farmacia" },
            new TipoPrestador { Id = 3, Nombre = "Clínica" },
            new TipoPrestador { Id = 4, Nombre = "Laboratorio" });

        mb.Entity<TipoServicio>().HasData(
            new TipoServicio { Id = 1, Nombre = "Consulta" },
            new TipoServicio { Id = 2, Nombre = "Emergencia" },
            new TipoServicio { Id = 3, Nombre = "Hospitalización" },
            new TipoServicio { Id = 4, Nombre = "Laboratorio" },
            new TipoServicio { Id = 5, Nombre = "Imágenes" });

        mb.Entity<Intermediario>().HasData(
            new Intermediario { Id = 1, Nombre = "Corredora Seguros Caribe" },
            new Intermediario { Id = 2, Nombre = "Asesores Unidos" },
            new Intermediario { Id = 3, Nombre = "Venta Directa" });

        mb.Entity<Contratante>().HasData(
            new Contratante { Id = 1, Nombre = "Industrias del Este SRL" },
            new Contratante { Id = 2, Nombre = "Grupo Comercial Dominicano" },
            new Contratante { Id = 3, Nombre = "Universidad Metropolitana" });

        mb.Entity<Afiliado>().HasData(
            new Afiliado { Id = 1, Documento = "00100000011", Nombre = "Juan Pérez", Activo = true },
            new Afiliado { Id = 2, Documento = "00100000022", Nombre = "María Rodríguez", Activo = true },
            new Afiliado { Id = 3, Documento = "00100000033", Nombre = "Carlos Martínez", Activo = true },
            new Afiliado { Id = 4, Documento = "00100000044", Nombre = "Ana Gómez", Activo = true },
            new Afiliado { Id = 5, Documento = "00100000055", Nombre = "Luis Fernández", Activo = false });

        mb.Entity<Prestador>().HasData(
            new Prestador { Id = 1, Nombre = "Dr. Roberto Santos", TipoPrestadorId = 1, Activo = true },
            new Prestador { Id = 2, Nombre = "Farmacia Carol", TipoPrestadorId = 2, Activo = true },
            new Prestador { Id = 3, Nombre = "Clínica Corazones Unidos", TipoPrestadorId = 3, Activo = true },
            new Prestador { Id = 4, Nombre = "Laboratorio Referencia", TipoPrestadorId = 4, Activo = true },
            new Prestador { Id = 5, Nombre = "Centro Médico Real", TipoPrestadorId = 3, Activo = true },
            new Prestador { Id = 6, Nombre = "Dra. Laura Díaz", TipoPrestadorId = 1, Activo = false });
    }
}
