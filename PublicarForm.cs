using System;
using System.Windows.Forms;

namespace ProyectoFinal
{
    public class PublicarForm : Form
    {
        private Label lblTitulo;
        private TextBox txtTitulo;
        private Label lblDescripcion;
        private TextBox txtDescripcion;
        private Button btnPublicar;

        public PublicarForm()
        {
            this.Text = "Publicar Contenido";
            this.Width = 400;
            this.Height = 300;
            this.StartPosition = FormStartPosition.CenterScreen;

            lblTitulo = new Label() { Text = "Título", Left = 10, Top = 20, Width = 80 };
            txtTitulo = new TextBox() { Left = 100, Top = 20, Width = 250 };

            lblDescripcion = new Label() { Text = "Descripción", Left = 10, Top = 60, Width = 80 };
            txtDescripcion = new TextBox() { Left = 100, Top = 60, Width = 250, Height = 100, Multiline = true };

            btnPublicar = new Button() { Text = "Publicar", Left = 100, Top = 180, Width = 250 };
            btnPublicar.Click += BtnPublicar_Click;

            this.Controls.Add(lblTitulo);
            this.Controls.Add(txtTitulo);
            this.Controls.Add(lblDescripcion);
            this.Controls.Add(txtDescripcion);
            this.Controls.Add(btnPublicar);
        }

        private void BtnPublicar_Click(object sender, EventArgs e)
        {
            string titulo = txtTitulo.Text;
            string descripcion = txtDescripcion.Text;

            if (string.IsNullOrWhiteSpace(titulo) || string.IsNullOrWhiteSpace(descripcion))
            {
                MessageBox.Show("Completa todos los campos antes de publicar.");
                return;
            }

            MessageBox.Show($"Publicado:\nTítulo: {titulo}\nDescripción: {descripcion}");
            this.Close();
        }
    }
}
