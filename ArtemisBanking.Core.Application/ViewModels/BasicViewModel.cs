using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArtemisBanking.Core.Application.ViewModels
{
    public class BasicViewModel
    {
        // Mensaje informativo o de éxito
        public string? Message { get; set; }
        // Mensaje de error
        public string? Error { get; set; }
        // Indicador de éxito de operación reciente
        public bool Success { get; set; }

        // Paginación común cuando aplique
        public int Page { get; set; }
        public int Size { get; set; }
        public int Total { get; set; }
    }
}
