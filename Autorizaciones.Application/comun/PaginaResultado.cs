using System;
using System.Collections.Generic;
using System.Text;

namespace Autorizaciones.Application.comun
{
    public record PaginaResultado<T>(IReadOnlyList<T> Items, int Pagina, int TamanoPagina, int Total)
    {
        public int TotalPaginas => (int)Math.Ceiling(Total / (double)TamanoPagina);
    }
}
