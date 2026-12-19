namespace ExamenFinal
{
    partial class frmReservas
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            l = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtHuesped = new TextBox();
            txtTelefono = new TextBox();
            txtNoches = new TextBox();
            txtHabitacion = new TextBox();
            cboTipo = new ComboBox();
            lblImporte = new Label();
            lblReserva = new Label();
            btnRegistrar = new Button();
            btnReserva = new Button();
            btnSalir = new Button();
            errorProvider1 = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // l
            // 
            l.AutoSize = true;
            l.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            l.ForeColor = SystemColors.ControlText;
            l.Location = new Point(38, 25);
            l.Name = "l";
            l.Size = new Size(90, 25);
            l.TabIndex = 0;
            l.Text = "Huesped:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            label1.ForeColor = SystemColors.ControlText;
            label1.Location = new Point(38, 79);
            label1.Name = "label1";
            label1.Size = new Size(105, 25);
            label1.TabIndex = 1;
            label1.Text = "Habitacion:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(471, 25);
            label2.Name = "label2";
            label2.Size = new Size(88, 25);
            label2.TabIndex = 2;
            label2.Text = "Telefono:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(349, 82);
            label3.Name = "label3";
            label3.Size = new Size(53, 25);
            label3.TabIndex = 3;
            label3.Text = "Tipo:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(658, 82);
            label4.Name = "label4";
            label4.Size = new Size(77, 25);
            label4.TabIndex = 4;
            label4.Text = "Noches:";
            // 
            // txtHuesped
            // 
            txtHuesped.Location = new Point(131, 22);
            txtHuesped.Name = "txtHuesped";
            txtHuesped.Size = new Size(314, 31);
            txtHuesped.TabIndex = 5;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(560, 25);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(314, 31);
            txtTelefono.TabIndex = 6;
            // 
            // txtNoches
            // 
            txtNoches.Location = new Point(739, 79);
            txtNoches.Name = "txtNoches";
            txtNoches.Size = new Size(116, 31);
            txtNoches.TabIndex = 7;
            // 
            // txtHabitacion
            // 
            txtHabitacion.Location = new Point(145, 79);
            txtHabitacion.Name = "txtHabitacion";
            txtHabitacion.Size = new Size(153, 31);
            txtHabitacion.TabIndex = 8;
            // 
            // cboTipo
            // 
            cboTipo.FormattingEnabled = true;
            cboTipo.Location = new Point(406, 79);
            cboTipo.Name = "cboTipo";
            cboTipo.Size = new Size(182, 33);
            cboTipo.TabIndex = 9;
            // 
            // lblImporte
            // 
            lblImporte.AutoSize = true;
            lblImporte.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblImporte.ForeColor = SystemColors.ControlText;
            lblImporte.Location = new Point(38, 133);
            lblImporte.Name = "lblImporte";
            lblImporte.Size = new Size(86, 25);
            lblImporte.TabIndex = 10;
            lblImporte.Text = "Importe:";
            // 
            // lblReserva
            // 
            lblReserva.AutoSize = true;
            lblReserva.ForeColor = SystemColors.ControlText;
            lblReserva.Location = new Point(38, 188);
            lblReserva.Name = "lblReserva";
            lblReserva.Size = new Size(84, 25);
            lblReserva.TabIndex = 11;
            lblReserva.Text = "Reservas:";
            // 
            // btnRegistrar
            // 
            btnRegistrar.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnRegistrar.Location = new Point(38, 266);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(231, 43);
            btnRegistrar.TabIndex = 12;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // btnReserva
            // 
            btnReserva.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnReserva.Location = new Point(284, 266);
            btnReserva.Name = "btnReserva";
            btnReserva.Size = new Size(231, 43);
            btnReserva.TabIndex = 13;
            btnReserva.Text = "Nueva Reserva";
            btnReserva.UseVisualStyleBackColor = true;
            btnReserva.Click += btnNuevaReserva_Click;
            // 
            // btnSalir
            // 
            btnSalir.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnSalir.Location = new Point(815, 266);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(181, 43);
            btnSalir.TabIndex = 14;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // frmReservas
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1008, 321);
            Controls.Add(btnSalir);
            Controls.Add(btnReserva);
            Controls.Add(btnRegistrar);
            Controls.Add(lblReserva);
            Controls.Add(lblImporte);
            Controls.Add(cboTipo);
            Controls.Add(txtHabitacion);
            Controls.Add(txtNoches);
            Controls.Add(txtTelefono);
            Controls.Add(txtHuesped);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(l);
            Name = "frmReservas";
            Text = "Hotel Brisas del Este - Reservas";
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label l;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtHuesped;
        private TextBox txtTelefono;
        private TextBox txtNoches;
        private TextBox txtHabitacion;
        private ComboBox cboTipo;
        private Label lblImporte;
        private Label lblReserva;
        private Button btnRegistrar;
        private Button btnReserva;
        private Button btnSalir;
        private ErrorProvider errorProvider1;
    }
}
