using System;
using System.Collections.Generic;
using System.Text;

namespace State
{
    public class RespuestaUI
    {
        public string Mensaje { get; set; }
        public string NombreImagen { get; set; }
        public bool PermitirAvanzar { get; set; } = true;
        public bool PermitirCancelar { get; set; } = true;
        public string TextoBotonAvanzar { get; set; } = "Avanzar";
    }

}
