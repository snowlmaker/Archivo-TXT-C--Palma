using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }



        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string Apellidos = tbApellidos.Text;
            string Nombre = tbNombre.Text;
            string Tel = tbEstatura.Text;
            string Edad = tbEdad.Text;
            string Estatura = tbEstatura.Text;
            string Genero = "";
            if (rbFemenino.Checked)
            {
                Genero = "Femenino";

            }
            else if (rbMasculino.Checked)
            {
                Genero = "Masculino";
            }
            string datos = $"´Nombre: {Nombre}\n\r Apellidos: {Apellidos}\n\r" +
                $"Telefono: {Tel}\n\r Edad: {Edad}\n\r" +
                $"Estatura: {Estatura}\n\r Genero: {Genero}\n\r ";
            MessageBox.Show(datos, "Valores ingresados",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            string ruta = "C:\\Users\\52967\\OneDrive\\Documentos";
            bool archivoExiste = File.Exists(ruta);
            using (StreamWriter writer = new StreamWriter(ruta, true))
            {
                if (archivoExiste)
                {
                    writer.WriteLine();

                }
                writer.WriteLine(datos);
            }
            MessageBox.Show(datos, "Valores ingresados",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            tbApellidos.Clear();
            tbNombre.Clear();
            tbEstatura.Clear();
            tbTelefono.Clear();
            tbEdad.Clear();
            rbMasculino.Checked = false;
            rbFemenino.Checked = false;

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}
