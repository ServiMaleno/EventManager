using EventManager.Entidades;
using EventManager.Servicios;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EventManager.Presentaciones
{
    public partial class FormEventos : Form
    {
        SEvento sEvento = new SEvento();
        public FormEventos()
        {
            InitializeComponent();
        }

        public void MostrarEventos(List<CEvento> eventos)
        {
            dgvEventos.DataSource = null;
            if (eventos.Count == 0) return;
            else
                dgvEventos.DataSource = eventos;
        }
        private void btnRegistrarEvento_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtIdEvento.Text) && string.IsNullOrEmpty(cmbNombreEvento.Text) && string.IsNullOrEmpty(cmbTipoEvento.Text))
            {
                MessageBox.Show("Por favor, rellene todos los campos", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
            }
            if (sEvento.EventoExiste(int.Parse(txtIdEvento.Text)))
            {
                MessageBox.Show("El evento ya existe", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtIdEvento.Clear();
                cmbNombreEvento.Text = "";
                cmbTipoEvento.Text = "";
                return;
            }
            sEvento.RegistrarEvento(new Entidades.CEvento()
            {
                IdEvento = int.Parse(txtIdEvento.Text),
                NombreEvento = cmbNombreEvento.Text,
                TipoEvento = cmbTipoEvento.Text
            });
            MostrarEventos(sEvento.ListarTodosLosEventos());
            txtIdEvento.Clear();
            cmbNombreEvento.Text = "";
            cmbTipoEvento.Text = "";
            txtIdEvento.Focus();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtIdEvento.Clear();
            cmbNombreEvento.Text = "";
            cmbTipoEvento.Text = "";
            dgvEventos.DataSource = null;
        }

        private void btnMostrar_Click(object sender, EventArgs e)
        {
            MostrarEventos(sEvento.ListarTodosLosEventos());
        }

        private void FormEventos_Load(object sender, EventArgs e)
        {
            MostrarEventos(sEvento.ListarTodosLosEventos());
        }
    }
}
