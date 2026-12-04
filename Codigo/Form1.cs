using System;
using System.Windows.Forms;

namespace Practica_ControlesAvanzados
{
    public partial class Form1 : Form
    {
        // precios de los planes
        private const decimal PLAN_BASICO = 1200m;
        private const decimal PLAN_ESTANDAR = 1800m;
        private const decimal PLAN_PREMIUM = 2500m;

        // precios de los servicios adicionales
        private const decimal SERV_ENTRENADOR = 1000m;
        private const decimal SERV_CASILLERO = 300m;
        private const decimal SERV_SPINNING = 500m;

        // ajustes por forma de pago
        private const decimal DESCUENTO_EFECTIVO = 0.05m;
        private const decimal RECARGO_TARJETA = 0.03m;

        // limites de la edad
        private const int EDAD_MIN = 14;
        private const int EDAD_MAX = 80;

        public Form1()
        {
            InitializeComponent();

            // conecta los eventos
            Load += Form1_Load;
            rbBasico.CheckedChanged += Plan_CheckedChanged;
            rbEstandar.CheckedChanged += Plan_CheckedChanged;
            rbPremium.CheckedChanged += Plan_CheckedChanged;
            btnCalcular.Click += btnCalcular_Click;
            btnLimpiar.Click += btnLimpiar_Click;
            btnSalir.Click += btnSalir_Click;
        }

        // configura la edad y deja el formulario inicial
        private void Form1_Load(object? sender, EventArgs e)
        {
            nudEdad.Minimum = EDAD_MIN;
            nudEdad.Maximum = EDAD_MAX;
            ReiniciarFormulario();
        }

        // habilita los servicios cuando se elige un plan
        private void Plan_CheckedChanged(object? sender, EventArgs e)
        {
            grpServicios.Enabled = rbBasico.Checked || rbEstandar.Checked || rbPremium.Checked;
        }

        // valida y calcula el total
        private void btnCalcular_Click(object? sender, EventArgs e)
        {
            // valida nombre
            if (txtNombre.Text.Trim() == "")
            {
                MessageBox.Show("Escriba el nombre del cliente.");
                txtNombre.Focus();
                return;
            }

            // valida teléfono
            if (txtTelefono.Text.Trim() == "")
            {
                MessageBox.Show("Escriba el teléfono del cliente.");
                txtTelefono.Focus();
                return;
            }

            // valida plan
            if (!rbBasico.Checked && !rbEstandar.Checked && !rbPremium.Checked)
            {
                MessageBox.Show("Seleccione un plan.");
                return;
            }

            // valida forma de pago
            if (!rbEfectivo.Checked && !rbTarjeta.Checked && !rbTransferencia.Checked)
            {
                MessageBox.Show("Seleccione una forma de pago.");
                return;
            }

            // suma el plan
            decimal subtotal = 0m;
            if (rbBasico.Checked) subtotal += PLAN_BASICO;
            else if (rbEstandar.Checked) subtotal += PLAN_ESTANDAR;
            else subtotal += PLAN_PREMIUM;

            // suma los servicios adicionales
            if (chkEntrenador.Checked) subtotal += SERV_ENTRENADOR;
            if (chkCasillero.Checked) subtotal += SERV_CASILLERO;
            if (chkSpinning.Checked) subtotal += SERV_SPINNING;

            // descuento o recargo según la forma de pago
            decimal descuento = rbEfectivo.Checked ? subtotal * DESCUENTO_EFECTIVO : 0m;
            decimal recargo = rbTarjeta.Checked ? subtotal * RECARGO_TARJETA : 0m;

            // total
            decimal total = subtotal - descuento + recargo;

            // muestra los resultados
            lblSubtotal.Text = "Subtotal: " + Dinero(subtotal);
            lblDescuento.Text = "Descuento: " + Dinero(descuento);
            lblRecargo.Text = "Recargo: " + Dinero(recargo);
            lblTotal.Text = "TOTAL A PAGAR: " + Dinero(total);
            pnlResumen.Visible = true;
        }

        // devuelve el formulario a su estado inicial
        private void btnLimpiar_Click(object? sender, EventArgs e)
        {
            ReiniciarFormulario();
        }

        // pide confirmación antes de cerrar
        private void btnSalir_Click(object? sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show("¿Desea salir de la aplicación?",
                "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
                Close();
        }

        // deja todo en su estado inicial
        private void ReiniciarFormulario()
        {
            txtNombre.Clear();
            txtTelefono.Clear();
            nudEdad.Value = EDAD_MIN;

            rbBasico.Checked = false;
            rbEstandar.Checked = false;
            rbPremium.Checked = false;

            chkEntrenador.Checked = false;
            chkCasillero.Checked = false;
            chkSpinning.Checked = false;

            rbEfectivo.Checked = false;
            rbTarjeta.Checked = false;
            rbTransferencia.Checked = false;

            grpServicios.Enabled = false;
            pnlResumen.Visible = false;

            txtNombre.Focus();
        }

        // da formato de dinero: RD$ 2,600.00
        private string Dinero(decimal valor)
        {
            return "RD$ " + valor.ToString("N2");
        }
    }
}
