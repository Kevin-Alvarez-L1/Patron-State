using System;
using System.Collections.Generic;
using System.Text;

namespace State
{
    // Estado 1: Cuando apenas abres la app
    public class EstadoSeleccionRestaurante : IEstadoPedido
    {
        public RespuestaUI Avanzar(ContextoPedido contexto)
        {
            
            contexto.EstadoActual = new EstadoPreparandoPedido();

            
            return new RespuestaUI
            {
                Mensaje = "El restaurante está preparando tu comida.",
                NombreImagen = "img_preparando"
            };
        }

        public RespuestaUI Cancelar(ContextoPedido contexto)
        {
            contexto.EstadoActual = new EstadoCancelado();
            return new RespuestaUI
            {
                Mensaje = "Cancelaste la búsqueda.",
                NombreImagen = "img_cancelado"
            };
        }
    }

    // Estado 2: Cuando el restaurante está cocinando
    public class EstadoPreparandoPedido : IEstadoPedido
    {
        public RespuestaUI Avanzar(ContextoPedido contexto)
        {
            
            contexto.EstadoActual = new EstadoEnCamino();
            return new RespuestaUI
            {
                Mensaje = "¡Tu pedido va en camino!",
                NombreImagen = "img_encamino"
            };
        }

        public RespuestaUI Cancelar(ContextoPedido contexto)
        {
            contexto.EstadoActual = new EstadoCancelado();
            return new RespuestaUI
            {
                Mensaje = "El restaurante no tenía ingredientes. Pedido cancelado.",
                NombreImagen = "img_cancelado"
            };
        }
    }
    // Estado 3: Cuando el repartidor ya lleva tu comida
    public class EstadoEnCamino : IEstadoPedido
    {
        public RespuestaUI Avanzar(ContextoPedido contexto)
        {
            
            contexto.EstadoActual = new EstadoPedidoEntregado();

            return new RespuestaUI
            {
                Mensaje = "¡Tu pedido ha sido entregado! ¡Buen provecho!",
                NombreImagen = "img_entregado"
            };
        }

        public RespuestaUI Cancelar(ContextoPedido contexto)
        {
            
            contexto.EstadoActual = new EstadoCancelado();

            return new RespuestaUI
            {
                Mensaje = "¡Problema en el camino! El pedido fue cancelado.",
                NombreImagen = "img_cancelado"
            };
        }
    }

    // Estado 4: Cuando ya recibiste la comida (Fin del ciclo)
    public class EstadoPedidoEntregado : IEstadoPedido
    {
        public RespuestaUI Avanzar(ContextoPedido contexto)
        {
            
            contexto.EstadoActual = new EstadoSeleccionRestaurante();

            return new RespuestaUI
            {
                Mensaje = "¡Tu pedido ha sido entregado!",
                NombreImagen = "img_entregado",
                PermitirCancelar = false, 
                TextoBotonAvanzar = "Nuevo Pedido" 
            };
        }

        public RespuestaUI Cancelar(ContextoPedido contexto)
        {
            
            return new RespuestaUI
            {
                Mensaje = "Error: El pedido ya fue entregado, no puedes cancelarlo.",
                NombreImagen = "img_entregado" 
            };
        }
    }

    // Estado Terminal: Cancelado
    public class EstadoCancelado : IEstadoPedido
    {
        public RespuestaUI Avanzar(ContextoPedido contexto)
        {
            contexto.EstadoActual = new EstadoSeleccionRestaurante();
            return new RespuestaUI
            {
                Mensaje = "Elige qué vas a comer hoy.",
                NombreImagen = "img_seleccion"
            };
        }

        public RespuestaUI Cancelar(ContextoPedido contexto)
        {
            return new RespuestaUI
            {
                Mensaje = "El pedido ya estaba cancelado.",
                NombreImagen = "img_cancelado"
            };
        }
    }
}
