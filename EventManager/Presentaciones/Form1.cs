using EventManager.Presentaciones;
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

namespace EventManager
{
    public partial class frmInicio : Form
    {
        SEvento sEvento = new SEvento();
        SParticipante sParticipante = new SParticipante();
        public frmInicio()
        {
            InitializeComponent();
        }

        private void participantesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(sEvento.ListarTodosLosEventos().Count == 0) { 
                MessageBox.Show("No hay eventos registrados. Por favor, registre un evento primero.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            FormParticipantes formParticipantes = new FormParticipantes();
            formParticipantes.ShowDialog();
        }

        private void eventosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormEventos formEventos = new FormEventos();
            formEventos.ShowDialog();
        }

        private void reportesToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void participantesConEventoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(sEvento.ListarTodosLosEventos().Count == 0 && sParticipante.ListarTodosLosParticipantes().Count == 0)
            {
                MessageBox.Show("No hay eventos o participantes registrados", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            FormReporteParticipantesConEvento formReporteParticipantesConEvento = new FormReporteParticipantesConEvento();
            formReporteParticipantesConEvento.ShowDialog();
        }
    }
}
