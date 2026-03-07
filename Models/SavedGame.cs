using Preguntas.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Preguntas2._0.Models
{
    public class SavedGame
    {
        public List<Categorias> Categorias { get; set; }
        public List<Participante> Participantes { get; set; }
    }
}
