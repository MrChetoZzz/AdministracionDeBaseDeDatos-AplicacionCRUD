using InventarioIT.Models;
using InventarioIT.Repositories;

namespace BaseDeDatos
{
    public partial class Form1 : Form
    {
        private HardwareRepository _repo = new HardwareRepository();
        private string _idSeleccionado;
        public Form1()
        {
            InitializeComponent();
            RefrescarGrid();
        }
        private void RefrescarGrid() => dgvActivos.DataSource = _repo.GetAll();

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            var nuevo = new Hardware
            {
                Codigo = txtCodigo.Text,
                Tipo = cmbTipo.Text,
                Marca = txtMarca.Text,
                Modelo = txtModelo.Text,
                Estado = "Disponible"
            };
            _repo.Create(nuevo);
            RefrescarGrid();
            MessageBox.Show("Activo creado exitosamente");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(_idSeleccionado))
            {
                _repo.Delete(_idSeleccionado);
                RefrescarGrid();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(_idSeleccionado))
            {
                var editado = new Hardware
                {
                    Id = _idSeleccionado,
                    Codigo = txtCodigo.Text,
                    Tipo = cmbTipo.Text,
                    Marca = txtMarca.Text,
                    Modelo = txtModelo.Text,
                    Estado = cmbEstado.Text
                };
                _repo.Update(_idSeleccionado, editado);
                RefrescarGrid();
            }
        }
    }
}
