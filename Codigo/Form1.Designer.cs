namespace Practica_ControlesAvanzados
{
    partial class Form1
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
            pnlEncabezado = new Panel();
            label5 = new Label();
            label4 = new Label();
            pnlResumen = new Panel();
            lblTotal = new Label();
            lblRecargo = new Label();
            lblDescuento = new Label();
            lblSubtotal = new Label();
            pnlBotones = new Panel();
            btnSalir = new Button();
            btnLimpiar = new Button();
            btnCalcular = new Button();
            txtNombre = new TextBox();
            grpCliente = new GroupBox();
            label3 = new Label();
            nudEdad = new NumericUpDown();
            label2 = new Label();
            txtTelefono = new TextBox();
            label1 = new Label();
            grpPlan = new GroupBox();
            rbPremium = new RadioButton();
            rbEstandar = new RadioButton();
            rbBasico = new RadioButton();
            grpPago = new GroupBox();
            rbTransferencia = new RadioButton();
            rbTarjeta = new RadioButton();
            rbEfectivo = new RadioButton();
            grpServicios = new GroupBox();
            chkSpinning = new CheckBox();
            chkCasillero = new CheckBox();
            chkEntrenador = new CheckBox();
            pnlEncabezado.SuspendLayout();
            pnlResumen.SuspendLayout();
            pnlBotones.SuspendLayout();
            grpCliente.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudEdad).BeginInit();
            grpPlan.SuspendLayout();
            grpPago.SuspendLayout();
            grpServicios.SuspendLayout();
            SuspendLayout();
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.Controls.Add(label5);
            pnlEncabezado.Controls.Add(label4);
            pnlEncabezado.Location = new Point(12, 12);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(776, 78);
            pnlEncabezado.TabIndex = 0;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10F);
            label5.Location = new Point(295, 43);
            label5.Name = "label5";
            label5.Size = new Size(194, 16);
            label5.TabIndex = 5;
            label5.Text = "Formulario de inscripcion mensual";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 22F);
            label4.Location = new Point(252, 8);
            label4.Name = "label4";
            label4.Size = new Size(268, 35);
            label4.TabIndex = 4;
            label4.Text = "GIMNASIO FITZONA";
            // 
            // pnlResumen
            // 
            pnlResumen.Controls.Add(lblTotal);
            pnlResumen.Controls.Add(lblRecargo);
            pnlResumen.Controls.Add(lblDescuento);
            pnlResumen.Controls.Add(lblSubtotal);
            pnlResumen.Location = new Point(12, 383);
            pnlResumen.Name = "pnlResumen";
            pnlResumen.Size = new Size(776, 118);
            pnlResumen.TabIndex = 1;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 18F);
            lblTotal.Location = new Point(423, 43);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(65, 28);
            lblTotal.TabIndex = 3;
            lblTotal.Text = "label9";
            // 
            // lblRecargo
            // 
            lblRecargo.AutoSize = true;
            lblRecargo.Font = new Font("Segoe UI", 12F);
            lblRecargo.Location = new Point(37, 71);
            lblRecargo.Name = "lblRecargo";
            lblRecargo.Size = new Size(45, 19);
            lblRecargo.TabIndex = 2;
            lblRecargo.Text = "label8";
            // 
            // lblDescuento
            // 
            lblDescuento.AutoSize = true;
            lblDescuento.Font = new Font("Segoe UI", 12F);
            lblDescuento.Location = new Point(37, 43);
            lblDescuento.Name = "lblDescuento";
            lblDescuento.Size = new Size(44, 19);
            lblDescuento.TabIndex = 1;
            lblDescuento.Text = "label7";
            // 
            // lblSubtotal
            // 
            lblSubtotal.AutoSize = true;
            lblSubtotal.Font = new Font("Segoe UI", 12F);
            lblSubtotal.Location = new Point(37, 14);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(45, 19);
            lblSubtotal.TabIndex = 0;
            lblSubtotal.Text = "label6";
            // 
            // pnlBotones
            // 
            pnlBotones.Controls.Add(btnSalir);
            pnlBotones.Controls.Add(btnLimpiar);
            pnlBotones.Controls.Add(btnCalcular);
            pnlBotones.Location = new Point(12, 507);
            pnlBotones.Name = "pnlBotones";
            pnlBotones.Size = new Size(776, 55);
            pnlBotones.TabIndex = 1;
            // 
            // btnSalir
            // 
            btnSalir.Font = new Font("Segoe UI", 12F);
            btnSalir.Location = new Point(541, 12);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(88, 29);
            btnSalir.TabIndex = 2;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Font = new Font("Segoe UI", 12F);
            btnLimpiar.Location = new Point(328, 12);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(88, 29);
            btnLimpiar.TabIndex = 1;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            // 
            // btnCalcular
            // 
            btnCalcular.Font = new Font("Segoe UI", 12F);
            btnCalcular.Location = new Point(104, 12);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(88, 29);
            btnCalcular.TabIndex = 0;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = true;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(163, 22);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(421, 23);
            txtNombre.TabIndex = 2;
            // 
            // grpCliente
            // 
            grpCliente.Controls.Add(label3);
            grpCliente.Controls.Add(nudEdad);
            grpCliente.Controls.Add(label2);
            grpCliente.Controls.Add(txtTelefono);
            grpCliente.Controls.Add(label1);
            grpCliente.Controls.Add(txtNombre);
            grpCliente.Location = new Point(12, 96);
            grpCliente.Name = "grpCliente";
            grpCliente.Size = new Size(776, 125);
            grpCliente.TabIndex = 3;
            grpCliente.TabStop = false;
            grpCliente.Text = "Datos del cliente";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F);
            label3.Location = new Point(423, 78);
            label3.Name = "label3";
            label3.Size = new Size(35, 16);
            label3.TabIndex = 7;
            label3.Text = "Edad:";
            // 
            // nudEdad
            // 
            nudEdad.Font = new Font("Segoe UI", 10F);
            nudEdad.Location = new Point(464, 72);
            nudEdad.Maximum = new decimal(new int[] { 80, 0, 0, 0 });
            nudEdad.Minimum = new decimal(new int[] { 14, 0, 0, 0 });
            nudEdad.Name = "nudEdad";
            nudEdad.Size = new Size(120, 25);
            nudEdad.TabIndex = 6;
            nudEdad.Value = new decimal(new int[] { 14, 0, 0, 0 });
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F);
            label2.Location = new Point(104, 78);
            label2.Name = "label2";
            label2.Size = new Size(62, 16);
            label2.TabIndex = 5;
            label2.Text = "Telefono:";
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(163, 71);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(187, 23);
            txtTelefono.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F);
            label1.Location = new Point(104, 24);
            label1.Name = "label1";
            label1.Size = new Size(54, 16);
            label1.TabIndex = 3;
            label1.Text = "Nombre:";
            // 
            // grpPlan
            // 
            grpPlan.Controls.Add(rbPremium);
            grpPlan.Controls.Add(rbEstandar);
            grpPlan.Controls.Add(rbBasico);
            grpPlan.Location = new Point(12, 227);
            grpPlan.Name = "grpPlan";
            grpPlan.Size = new Size(238, 150);
            grpPlan.TabIndex = 4;
            grpPlan.TabStop = false;
            grpPlan.Text = "Plan";
            // 
            // rbPremium
            // 
            rbPremium.AutoSize = true;
            rbPremium.Font = new Font("Segoe UI", 10F);
            rbPremium.Location = new Point(19, 90);
            rbPremium.Name = "rbPremium";
            rbPremium.Size = new Size(71, 20);
            rbPremium.TabIndex = 2;
            rbPremium.TabStop = true;
            rbPremium.Text = "Premium";
            rbPremium.UseVisualStyleBackColor = true;
            // 
            // rbEstandar
            // 
            rbEstandar.AutoSize = true;
            rbEstandar.Font = new Font("Segoe UI", 10F);
            rbEstandar.Location = new Point(19, 65);
            rbEstandar.Name = "rbEstandar";
            rbEstandar.Size = new Size(73, 20);
            rbEstandar.TabIndex = 1;
            rbEstandar.TabStop = true;
            rbEstandar.Text = "Estandar";
            rbEstandar.UseVisualStyleBackColor = true;
            // 
            // rbBasico
            // 
            rbBasico.AutoSize = true;
            rbBasico.Font = new Font("Segoe UI", 10F);
            rbBasico.Location = new Point(19, 39);
            rbBasico.Name = "rbBasico";
            rbBasico.Size = new Size(63, 20);
            rbBasico.TabIndex = 0;
            rbBasico.TabStop = true;
            rbBasico.Text = "Basico";
            rbBasico.UseVisualStyleBackColor = true;
            // 
            // grpPago
            // 
            grpPago.Controls.Add(rbTransferencia);
            grpPago.Controls.Add(rbTarjeta);
            grpPago.Controls.Add(rbEfectivo);
            grpPago.Location = new Point(536, 227);
            grpPago.Name = "grpPago";
            grpPago.Size = new Size(252, 150);
            grpPago.TabIndex = 5;
            grpPago.TabStop = false;
            grpPago.Text = "Pago";
            // 
            // rbTransferencia
            // 
            rbTransferencia.AutoSize = true;
            rbTransferencia.Font = new Font("Segoe UI", 10F);
            rbTransferencia.Location = new Point(33, 90);
            rbTransferencia.Name = "rbTransferencia";
            rbTransferencia.Size = new Size(101, 20);
            rbTransferencia.TabIndex = 3;
            rbTransferencia.TabStop = true;
            rbTransferencia.Text = "Transferencia";
            rbTransferencia.UseVisualStyleBackColor = true;
            // 
            // rbTarjeta
            // 
            rbTarjeta.AutoSize = true;
            rbTarjeta.Font = new Font("Segoe UI", 10F);
            rbTarjeta.Location = new Point(33, 64);
            rbTarjeta.Name = "rbTarjeta";
            rbTarjeta.Size = new Size(67, 20);
            rbTarjeta.TabIndex = 2;
            rbTarjeta.TabStop = true;
            rbTarjeta.Text = "Tarjeta";
            rbTarjeta.UseVisualStyleBackColor = true;
            // 
            // rbEfectivo
            // 
            rbEfectivo.AutoSize = true;
            rbEfectivo.Font = new Font("Segoe UI", 10F);
            rbEfectivo.Location = new Point(33, 38);
            rbEfectivo.Name = "rbEfectivo";
            rbEfectivo.Size = new Size(72, 20);
            rbEfectivo.TabIndex = 1;
            rbEfectivo.TabStop = true;
            rbEfectivo.Text = "Efectivo";
            rbEfectivo.UseVisualStyleBackColor = true;
            // 
            // grpServicios
            // 
            grpServicios.Controls.Add(chkSpinning);
            grpServicios.Controls.Add(chkCasillero);
            grpServicios.Controls.Add(chkEntrenador);
            grpServicios.Location = new Point(275, 227);
            grpServicios.Name = "grpServicios";
            grpServicios.Size = new Size(238, 150);
            grpServicios.TabIndex = 5;
            grpServicios.TabStop = false;
            grpServicios.Text = "Servicios";
            // 
            // chkSpinning
            // 
            chkSpinning.AutoSize = true;
            chkSpinning.Font = new Font("Segoe UI", 10F);
            chkSpinning.Location = new Point(32, 91);
            chkSpinning.Name = "chkSpinning";
            chkSpinning.Size = new Size(121, 20);
            chkSpinning.TabIndex = 2;
            chkSpinning.Text = "Clases de spinning";
            chkSpinning.UseVisualStyleBackColor = true;
            // 
            // chkCasillero
            // 
            chkCasillero.AutoSize = true;
            chkCasillero.Font = new Font("Segoe UI", 10F);
            chkCasillero.Location = new Point(32, 65);
            chkCasillero.Name = "chkCasillero";
            chkCasillero.Size = new Size(75, 20);
            chkCasillero.TabIndex = 1;
            chkCasillero.Text = "Casillero";
            chkCasillero.UseVisualStyleBackColor = true;
            // 
            // chkEntrenador
            // 
            chkEntrenador.AutoSize = true;
            chkEntrenador.Font = new Font("Segoe UI", 10F);
            chkEntrenador.Location = new Point(32, 39);
            chkEntrenador.Name = "chkEntrenador";
            chkEntrenador.Size = new Size(138, 20);
            chkEntrenador.TabIndex = 0;
            chkEntrenador.Text = "Entrenador personal";
            chkEntrenador.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(6F, 14F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 192, 192);
            ClientSize = new Size(800, 574);
            Controls.Add(grpServicios);
            Controls.Add(grpPago);
            Controls.Add(grpPlan);
            Controls.Add(grpCliente);
            Controls.Add(pnlBotones);
            Controls.Add(pnlResumen);
            Controls.Add(pnlEncabezado);
            Name = "Form1";
            Text = "FitZona-Formulario";
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            pnlResumen.ResumeLayout(false);
            pnlResumen.PerformLayout();
            pnlBotones.ResumeLayout(false);
            grpCliente.ResumeLayout(false);
            grpCliente.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudEdad).EndInit();
            grpPlan.ResumeLayout(false);
            grpPlan.PerformLayout();
            grpPago.ResumeLayout(false);
            grpPago.PerformLayout();
            grpServicios.ResumeLayout(false);
            grpServicios.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlEncabezado;
        private Panel pnlResumen;
        private Panel pnlBotones;
        private TextBox txtNombre;
        private GroupBox grpCliente;
        private GroupBox grpPlan;
        private GroupBox grpPago;
        private GroupBox grpServicios;
        private Label label1;
        private Label label5;
        private Label label4;
        private Label label3;
        private NumericUpDown nudEdad;
        private Label label2;
        private TextBox txtTelefono;
        private RadioButton rbPremium;
        private RadioButton rbEstandar;
        private RadioButton rbBasico;
        private RadioButton rbTransferencia;
        private RadioButton rbTarjeta;
        private RadioButton rbEfectivo;
        private CheckBox chkSpinning;
        private CheckBox chkCasillero;
        private CheckBox chkEntrenador;
        private Label lblTotal;
        private Label lblRecargo;
        private Label lblDescuento;
        private Label lblSubtotal;
        private Button btnSalir;
        private Button btnLimpiar;
        private Button btnCalcular;
    }
}
