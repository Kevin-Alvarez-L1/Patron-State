namespace State
{
    public partial class Form1 : Form
    {
        
        private ContextoPedido miOrden;
        public Form1()
        {
            InitializeComponent();

            
            miOrden = new ContextoPedido(new EstadoSeleccionRestaurante());

            lblMensaje.Text = "Elige qué vas a comer hoy.";
            pbImagen.Image = Properties.Resources.img_seleccion;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        
        private void ActualizarPantalla(RespuestaUI respuesta)
        {
            
            lblMensaje.Text = respuesta.Mensaje;

            
            object imagenRecurso = Properties.Resources.ResourceManager.GetObject(respuesta.NombreImagen);

            if (imagenRecurso != null)
            {
                pbImagen.Image = (Image)imagenRecurso;
            }
            lblMensaje.Text = respuesta.Mensaje;
            lstHistorial.Items.Add($"[{DateTime.Now.ToShortTimeString()}] - {respuesta.Mensaje}");
        }

        
        private void btnAvanzar_Click(object sender, EventArgs e)
        {
            RespuestaUI respuesta = miOrden.EstadoActual.Avanzar(miOrden);
            ActualizarPantalla(respuesta);
        }

      
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            RespuestaUI respuesta = miOrden.EstadoActual.Cancelar(miOrden);
            ActualizarPantalla(respuesta);
        }

    }
}
