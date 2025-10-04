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
    public partial class FormReporteParticipantesConEvento : Form
    {
        SParticipante sParticipante = new SParticipante();
        SEvento sEvento = new SEvento();
        public FormReporteParticipantesConEvento()
        {
            InitializeComponent();
        }

        private void btnListar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(cmbTipoEvento.Text))
            {
                MessageBox.Show("Por favor, seleccione un tipo de evento.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string tipoEventoSeleccionado = cmbTipoEvento.Text;
            var participantes = sParticipante.ListarParticipantesConEventoEspecifico(tipoEventoSeleccionado);

            if (participantes == null || participantes.Count == 0)
            {
                MessageBox.Show("No se encontraron participantes para el tipo de evento seleccionado.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dgvParticipantesEvento.DataSource = null;
                return;
            }

            // Si CParticipante tiene una lista de eventos, puede causar problemas de serialización en el DataGridView.
            // Se recomienda proyectar solo las propiedades necesarias.
            var listaMostrar = participantes.Select(p => new
            {
                IdParticipante = p.IdParticipante,
                NombreParticipante = p.NombreParticipante,
                Eventos = string.Join(", ", p.Eventos?.Where(ev => ev.TipoEvento == tipoEventoSeleccionado).Select(ev => ev.NombreEvento) ?? new List<string>())
            }).ToList();

            dgvParticipantesEvento.DataSource = null;
            dgvParticipantesEvento.DataSource = listaMostrar;
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
