using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TalentFlow.Dominio.Modelos;
using TalentFlow.Dominio.Repositorios;

namespace TalentFlow
{
    public partial class FrmPrincipal : Form
    {
        private EmpleadoRepositorio repo;
        public FrmPrincipal()
        {
            InitializeComponent();
            repo = new EmpleadoRepositorio();

            // Suscribirse al evento
            repo.EmpleadoAgregado += Repo_EmpleadoAgregado;
        }
        private void Repo_EmpleadoAgregado(Empleado empleado)
        {
            MessageBox.Show($"Empleado agregado: {empleado.ObtenerIdentificador()}");
        }
        

        private void btnAgregar_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtApellido.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Completar campos obligatorios");
                return;
            }
            if (!txtEmail.Text.Contains("@"))
            {
                MessageBox.Show("Email inválido");
                return;
            }
            Empleado nuevo;

            if (cmbTipoEmpleado.SelectedItem != null &&
                cmbTipoEmpleado.SelectedItem.ToString() == "Temporal")
            {
                nuevo = new EmpleadoTemporal();
            }
            else
            {
                nuevo = new EmpleadoPermanente();
            }

            nuevo.Id = new Random().Next(1000, 9999);
            nuevo.Nombre = txtNombre.Text;
            nuevo.Apellido = txtApellido.Text;
            nuevo.Email = txtEmail.Text;
            nuevo.Cargo = txtCargo.Text;
            nuevo.FechaIngreso = DateTime.Now;
            nuevo.Sueldo = 100000;
            nuevo.Activo = true;

            repo.Agregar(nuevo);

            dgvEmpleados.DataSource = null;
            dgvEmpleados.DataSource = repo.ObtenerTodos();

            txtNombre.Clear();
            txtApellido.Clear();
            txtEmail.Clear();
            txtCargo.Clear();

        }

        private void btnListar_Click_1(object sender, EventArgs e)
        {
            dgvEmpleados.DataSource = null;
            dgvEmpleados.DataSource = repo.ObtenerTodos();
        }

        private void btnActivos_Click_1(object sender, EventArgs e)
        {
            dgvEmpleados.DataSource = null;
            dgvEmpleados.DataSource = repo.ObtenerActivos();
        }
        //filtrar por nombre
        private void btnBuscarNombre_Click_1(object sender, EventArgs e)
        {
            var resultado = repo.BuscarPorNombre(txtNombre.Text.Trim());

            dgvEmpleados.DataSource = null;
            dgvEmpleados.DataSource = resultado;
        }

        private void FrmPrincipal_Load(object sender, EventArgs e)
        {
            cmbTipoEmpleado.Items.Add("Permanente");
            cmbTipoEmpleado.Items.Add("Temporal");

            cmbTipoEmpleado.SelectedIndex = 0;

            cmbTipoEmpleado.DropDownStyle = ComboBoxStyle.DropDownList;

            dgvEmpleados.DataSource = repo.ObtenerTodos();
        }

        private void btnOrdenarNacimiento_Click(object sender, EventArgs e)
        {
            dgvEmpleados.DataSource = null;
            dgvEmpleados.DataSource = repo.OrdenarPorFechaNacimientoDesc();
        }

        private void btnFiltrarCargo_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCargo.Text))
            {
                MessageBox.Show("Ingrese un texto para filtrar por cargo");
                return;
            }

            dgvEmpleados.DataSource = null;
            dgvEmpleados.DataSource = repo.FiltrarPorCargo(txtCargo.Text);
        }
    }
}
