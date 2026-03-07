using System.Collections.Generic;

namespace Preguntas.Modelos
{
    public class Categorias
    {
        public string Nombre { get; set; }
        public string Frase { get; set; }
        public string Color { get; set; }
        public List<PreguntaData> Preguntas { get; set; }
    }
}
