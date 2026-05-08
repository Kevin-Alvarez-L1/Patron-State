using System;
using System.Collections.Generic;
using System.Text;

namespace State
{
   
    public interface IEstadoPedido
    {
        RespuestaUI Avanzar(ContextoPedido contexto);
        RespuestaUI Cancelar(ContextoPedido contexto);
    }

   
    public class ContextoPedido
    {
        public IEstadoPedido EstadoActual { get; set; }

        public ContextoPedido(IEstadoPedido estadoInicial)
        {
            EstadoActual = estadoInicial;
        }
    }
}
