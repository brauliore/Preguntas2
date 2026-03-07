using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Preguntas.Modelos
{
    public class PreguntaData
    {
        public string PreguntaPrincipal {  get; set; }
        public string Imagen {  get; set; }
        public Opciones PosiblesRespuestas { get; set; }
        public string RespuestaCorrecta { get; set; }
        public string Pista {  get; set; }
        public int Valor { get; set; }
        public bool Habilitada { get; set; } = true;
    }
}
