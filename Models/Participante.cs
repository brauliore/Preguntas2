using Microsoft.UI.Text;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Windows.UI;
using Windows.UI.Text;

namespace Preguntas.Modelos
{
    public class Participante
    {
        public string Nombre { get; set; }
        public int Puntaje { get; set; } = 0;
        public int RespuestasCorrectas { get; set; } = 0;
        public int RespuestasIncorrectas { get; set; } = 0;
        public Color Color { get; set; }
        public Dictionary<string, int> Comodines { get; set; } = new Dictionary<string, int>
            {
                { "50/50", 2 },
                { "Ver Opciones", 3 },
                { "Skip Pregunta", 2 },
                { "Robar Pregunta", 4 },
                { "Pista", 6 }
            };
    }

    // Crear una clase simple para los items
    public class ParticipanteDisplayItem
    {
        public string Titulo { get; set; }
        public string Valor { get; set; }
        public string ColorHex { get; set; }
        public bool EsTitulo { get; set; }
        public bool EsPuntaje { get; set; }

        public FontWeight FontWeightTitulo
        {
            get
            {
                return EsTitulo || EsPuntaje ? FontWeights.Bold : FontWeights.Normal;
            }
        }
    }

    // Grupo de participantes (para grouping en ListView)
    public class ParticipanteGroup : List<ParticipanteDisplayItem>
    {
        public string Nombre { get; set; }
        public Color Color { get; set; }
        public int Index { get; set; } // Posición en el ranking
    }
}
