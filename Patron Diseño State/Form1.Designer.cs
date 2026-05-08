namespace State
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblMensaje = new Label();
            pbImagen = new PictureBox();
            btnAvanzar = new Button();
            btnCancelar = new Button();
            lstHistorial = new ListBox();
            ((System.ComponentModel.ISupportInitialize)pbImagen).BeginInit();
            SuspendLayout();
            // 
            // lblMensaje
            // 
            lblMensaje.AutoSize = true;
            lblMensaje.Location = new Point(120, 114);
            lblMensaje.Name = "lblMensaje";
            lblMensaje.Size = new Size(54, 20);
            lblMensaje.TabIndex = 0;
            lblMensaje.Text = "Estado";
            // 
            // pbImagen
            // 
            pbImagen.Location = new Point(120, 173);
            pbImagen.Margin = new Padding(3, 4, 3, 4);
            pbImagen.Name = "pbImagen";
            pbImagen.Size = new Size(168, 151);
            pbImagen.SizeMode = PictureBoxSizeMode.Zoom;
            pbImagen.TabIndex = 1;
            pbImagen.TabStop = false;
            // 
            // btnAvanzar
            // 
            btnAvanzar.BackColor = Color.FromArgb(128, 255, 128);
            btnAvanzar.Location = new Point(50, 388);
            btnAvanzar.Margin = new Padding(3, 4, 3, 4);
            btnAvanzar.Name = "btnAvanzar";
            btnAvanzar.Size = new Size(86, 31);
            btnAvanzar.TabIndex = 2;
            btnAvanzar.Text = "Avanzar";
            btnAvanzar.UseVisualStyleBackColor = false;
            btnAvanzar.Click += btnAvanzar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.Red;
            btnCancelar.Location = new Point(283, 388);
            btnCancelar.Margin = new Padding(3, 4, 3, 4);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(86, 31);
            btnCancelar.TabIndex = 3;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // lstHistorial
            // 
            lstHistorial.FormattingEnabled = true;
            lstHistorial.Location = new Point(473, 154);
            lstHistorial.Name = "lstHistorial";
            lstHistorial.Size = new Size(389, 144);
            lstHistorial.TabIndex = 4;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(914, 600);
            Controls.Add(lstHistorial);
            Controls.Add(btnCancelar);
            Controls.Add(btnAvanzar);
            Controls.Add(pbImagen);
            Controls.Add(lblMensaje);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pbImagen).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblMensaje;
        private PictureBox pbImagen;
        private Button btnAvanzar;
        private Button btnCancelar;
        private ListBox lstHistorial;
    }
}
