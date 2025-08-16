using ProyectoFinal.Forms;
using System;
using System.Windows.Forms;

namespace ProyectoFinal
{
    public class RegistroUsuarioForm : Form
    {
        private Label lblUsuario;
        private TextBox txtUsuario;
        private Label lblContraseña;
        private TextBox txtContraseña;
        private Button btnRegistrarse;

        public RegistroUsuarioForm()
        {
            this.Text = "Registro de Usuario";
            this.Width = 300;
            this.Height = 200;
            this.StartPosition = FormStartPosition.CenterScreen;

            lblUsuario = new Label() { Text = "Usuario", Left = 10, Top = 20, Width = 80 };
            txtUsuario = new TextBox() { Left = 100, Top = 20, Width = 150 };

            lblContraseña = new Label() { Text = "Contraseña", Left = 10, Top = 60, Width = 80 };
            txtContraseña = new TextBox() { Left = 100, Top = 60, Width = 150, UseSystemPasswordChar = true };

            btnRegistrarse = new Button() { Text = "Registrarse", Left = 100, Top = 100, Width = 150 };
            btnRegistrarse.Click += BtnRegistrarse_Click;

            this.Controls.Add(lblUsuario);
            this.Controls.Add(txtUsuario);
            this.Controls.Add(lblContraseña);
            this.Controls.Add(txtContraseña);
            this.Controls.Add(btnRegistrarse);
        }

        private void BtnRegistrarse_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text;
            string contraseña = txtContraseña.Text;

            if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(contraseña))
            {
                MessageBox.Show("Por favor, completa todos los campos.");
                return;
            }

            MessageBox.Show("Usuario registrado correctamente.");

            PublicarForm publicar = new PublicarForm();
            publicar.Show();
            this.Hide();
        }
    }
}
