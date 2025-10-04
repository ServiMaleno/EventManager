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
    public partial class FormParticipantes : Form
    {
        SParticipante sParticipante = new SParticipante();
        SEvento sEvento = new SEvento();
        public FormParticipantes()
        {
            InitializeComponent();
        }

        private void FormParticipantes_Load(object sender, EventArgs e)
        {
            lboxEventos.DisplayMember = "NombreEvento";
            lboxEventos.ValueMember = "IdEvento";
            lboxEventos.DataSource = sEvento.ListarTodosLosEventos(); //Cargar todos los eventos registrados en el ListBox
            dgvParticipantes.DataSource = sParticipante.ListarTodosLosParticipantes(); //Cargar todos los participantes registrados en el DataGridView
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            //Verificar que los campos no estén vacíos, si son diferentes de vacío, continuar
            if (txtIdParticipante.Text != "" && txtNombreParticipante.Text != "")
            {
                //Verificar si se ha seleccionado al menos un evento del ListBox
                if (lboxEventos.Text == "")
                {
                    MessageBox.Show("Por favor, seleccione un evento", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                //Verificar si el participante ya existe, sino retornamos mensaje de error
                if (sParticipante.ParticipanteExiste(int.Parse(txtIdParticipante.Text)))
                {
                    MessageBox.Show("El participante con el ID " + txtIdParticipante.Text + " ya está registrado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                //Crear nuevo objeto de la clase CParticipante
                CParticipante participante = new CParticipante()
                {
                    IdParticipante = int.Parse(txtIdParticipante.Text),
                    NombreParticipante = txtNombreParticipante.Text
                };
                //Añadir participante a los eventos seleccionados
                foreach (CEvento evento in lboxEventos.SelectedItems)
                    sParticipante.RegistrarParticipanteEnEvento(evento.IdEvento, participante);

                dgvParticipantes.DataSource = null;
                dgvParticipantes.DataSource = sParticipante.ListarTodosLosParticipantes();
                //Limpiar campos
                txtIdParticipante.Clear();
                txtNombreParticipante.Clear();
                txtIdParticipante.Focus();
            }
            else
            {
                MessageBox.Show("Por favor, complete todos los campos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
