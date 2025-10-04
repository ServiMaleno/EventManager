namespace EventManager
{
    partial class frmInicio
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.administracionToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.participantesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.eventosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.reportesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.participantesConEventoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.eventosMásPopularesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.participantesConMenorNumeroDeEventosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.participantesConNumeroEspecíficoDeEventosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.salirToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.administracionToolStripMenuItem,
            this.reportesToolStripMenuItem,
            this.salirToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(777, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // administracionToolStripMenuItem
            // 
            this.administracionToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.participantesToolStripMenuItem,
            this.eventosToolStripMenuItem});
            this.administracionToolStripMenuItem.Name = "administracionToolStripMenuItem";
            this.administracionToolStripMenuItem.Size = new System.Drawing.Size(100, 20);
            this.administracionToolStripMenuItem.Text = "Administracion";
            // 
            // participantesToolStripMenuItem
            // 
            this.participantesToolStripMenuItem.Name = "participantesToolStripMenuItem";
            this.participantesToolStripMenuItem.Size = new System.Drawing.Size(142, 22);
            this.participantesToolStripMenuItem.Text = "Participantes";
            this.participantesToolStripMenuItem.Click += new System.EventHandler(this.participantesToolStripMenuItem_Click);
            // 
            // eventosToolStripMenuItem
            // 
            this.eventosToolStripMenuItem.Name = "eventosToolStripMenuItem";
            this.eventosToolStripMenuItem.Size = new System.Drawing.Size(142, 22);
            this.eventosToolStripMenuItem.Text = "Eventos";
            this.eventosToolStripMenuItem.Click += new System.EventHandler(this.eventosToolStripMenuItem_Click);
            // 
            // reportesToolStripMenuItem
            // 
            this.reportesToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.participantesConEventoToolStripMenuItem,
            this.eventosMásPopularesToolStripMenuItem,
            this.participantesConMenorNumeroDeEventosToolStripMenuItem,
            this.participantesConNumeroEspecíficoDeEventosToolStripMenuItem});
            this.reportesToolStripMenuItem.Name = "reportesToolStripMenuItem";
            this.reportesToolStripMenuItem.Size = new System.Drawing.Size(65, 20);
            this.reportesToolStripMenuItem.Text = "Reportes";
            this.reportesToolStripMenuItem.Click += new System.EventHandler(this.reportesToolStripMenuItem_Click);
            // 
            // participantesConEventoToolStripMenuItem
            // 
            this.participantesConEventoToolStripMenuItem.Name = "participantesConEventoToolStripMenuItem";
            this.participantesConEventoToolStripMenuItem.Size = new System.Drawing.Size(326, 22);
            this.participantesConEventoToolStripMenuItem.Text = "Participantes con Evento Específico";
            this.participantesConEventoToolStripMenuItem.Click += new System.EventHandler(this.participantesConEventoToolStripMenuItem_Click);
            // 
            // eventosMásPopularesToolStripMenuItem
            // 
            this.eventosMásPopularesToolStripMenuItem.Name = "eventosMásPopularesToolStripMenuItem";
            this.eventosMásPopularesToolStripMenuItem.Size = new System.Drawing.Size(326, 22);
            this.eventosMásPopularesToolStripMenuItem.Text = "Eventos más populares";
            // 
            // participantesConMenorNumeroDeEventosToolStripMenuItem
            // 
            this.participantesConMenorNumeroDeEventosToolStripMenuItem.Name = "participantesConMenorNumeroDeEventosToolStripMenuItem";
            this.participantesConMenorNumeroDeEventosToolStripMenuItem.Size = new System.Drawing.Size(326, 22);
            this.participantesConMenorNumeroDeEventosToolStripMenuItem.Text = "Participantes con menor numero de eventos";
            // 
            // participantesConNumeroEspecíficoDeEventosToolStripMenuItem
            // 
            this.participantesConNumeroEspecíficoDeEventosToolStripMenuItem.Name = "participantesConNumeroEspecíficoDeEventosToolStripMenuItem";
            this.participantesConNumeroEspecíficoDeEventosToolStripMenuItem.Size = new System.Drawing.Size(326, 22);
            this.participantesConNumeroEspecíficoDeEventosToolStripMenuItem.Text = "Participantes con número específico de eventos";
            // 
            // salirToolStripMenuItem
            // 
            this.salirToolStripMenuItem.Name = "salirToolStripMenuItem";
            this.salirToolStripMenuItem.Size = new System.Drawing.Size(41, 20);
            this.salirToolStripMenuItem.Text = "Salir";
            this.salirToolStripMenuItem.Click += new System.EventHandler(this.salirToolStripMenuItem_Click);
            // 
            // frmInicio
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(777, 394);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "frmInicio";
            this.Text = "Inicio";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem administracionToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem reportesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem salirToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem participantesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem eventosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem participantesConEventoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem eventosMásPopularesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem participantesConMenorNumeroDeEventosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem participantesConNumeroEspecíficoDeEventosToolStripMenuItem;
    }
}

