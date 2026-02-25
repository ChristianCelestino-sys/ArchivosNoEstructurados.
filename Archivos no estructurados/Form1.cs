using System;
using System.IO;
using System.Windows.Forms;
using System.Drawing;

namespace Archivos_no_estructurados_
{
    public partial class Form1 : Form
    {
        string rutaArchivo = "";

        public Form1()
        {
            InitializeComponent();
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
        }

        private void btnAbrir_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Todos los archivos|*.*";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                rutaArchivo = ofd.FileName;

                FileInfo info = new FileInfo(rutaArchivo);

                lblInfo.Text =
                    "Nombre: " + info.Name + "\n" +
                    "Tamaño: " + (info.Length / 1024) + " KB\n" +
                    "Tipo: " + info.Extension + "\n" +
                    "Ruta: " + info.FullName;

                // Si es imagen, mostrarla
                if (info.Extension.ToLower() == ".jpg" ||
                    info.Extension.ToLower() == ".png" ||
                    info.Extension.ToLower() == ".bmp")
                {
                    pictureBox1.Image = Image.FromFile(rutaArchivo);
                }
                else
                {
                    pictureBox1.Image = null;
                }
            }
        }

        private void btnCopiar_Click(object sender, EventArgs e)
        {
            if (rutaArchivo == "")
            {
                MessageBox.Show("Primero seleccione un archivo.");
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.FileName = Path.GetFileName(rutaArchivo);

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                File.Copy(rutaArchivo, sfd.FileName, true);
                MessageBox.Show("Archivo copiado correctamente.");
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (rutaArchivo == "")
            {
                MessageBox.Show("No hay archivo seleccionado.");
                return;
            }

            DialogResult resultado = MessageBox.Show(
                "¿Seguro que desea eliminar el archivo?",
                "Confirmar",
                MessageBoxButtons.YesNo);

            if (resultado == DialogResult.Yes)
            {
                File.Delete(rutaArchivo);
                MessageBox.Show("Archivo eliminado.");
                pictureBox1.Image = null;
                lblInfo.Text = "";
                rutaArchivo = "";
            }
        }
    }
}
