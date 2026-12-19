using System;
using System.Globalization;
using System.Windows.Forms;

namespace ExamenFinal
{
    public partial class frmReservas : Form
    {
        private const decimal ITBIS_PORCENTAJE = 0.18m;
        private const decimal DESCUENTO_PORCENTAJE = 0.10m;
        private const int NOCHES_PARA_DESCUENTO = 5;
        private const int NOCHES_ALERTA_GERENCIA = 15;

        private int contadorReservas = 0;
        private decimal acumuladorIngresos = 0m;

        public frmReservas()
        {
            InitializeComponent();
            CargarTiposHabitacion();
            InicializarTextosSalida();
        }

        private void CargarTiposHabitacion()
        {
            if (cboTipo.Items.Count == 0)
            {
                cboTipo.Items.AddRange(new object[] { "Sencilla", "Doble", "Suite" });
            }
        }

        private void InicializarTextosSalida()
        {
            lblImporte.Text = "Importe: RD$ 0.00   ITBIS: RD$ 0.00   Total: RD$ 0.00";
            ActualizarLabelAcumulados();
        }

        private void ActualizarLabelAcumulados()
        {
            string ingresosFormateados = acumuladorIngresos.ToString("N2", CultureInfo.InvariantCulture);
            lblReserva.Text = $"Reservas: {contadorReservas}   Ingresos: RD$ {ingresosFormateados}";
        }

        private decimal ObtenerTarifaPorNoche(string tipo)
        {
            switch (tipo)
            {
                case "Sencilla":
                    return 2000m;
                case "Doble":
                    return 3200m;
                case "Suite":
                    return 5500m;
                default:
                    return 0m;
            }
        }

        private bool EsNombreValido(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
                return false;

            foreach (char c in texto)
            {
                if (!char.IsLetter(c) && c != ' ')
                    return false;
            }

            return true;
        }

        private bool EsTelefonoValido(string texto)
        {
            string limpio = texto.Trim();
            if (string.IsNullOrEmpty(limpio))
                return false;

            int digitos = 0;
            foreach (char c in limpio)
            {
                if (char.IsDigit(c))
                {
                    digitos++;
                }
                else if (c != '-')
                {
                    return false;
                }
            }

            return digitos == 10;
        }

        private bool ValidarCampos(out int habitacion, out int noches)
        {
            errorProvider1.Clear();
            habitacion = 0;
            noches = 0;
            bool valido = true;

            if (!EsNombreValido(txtHuesped.Text.Trim()))
            {
                errorProvider1.SetError(txtHuesped, "Ingrese un nombre válido (sin números ni símbolos).");
                valido = false;
            }

            if (!EsTelefonoValido(txtTelefono.Text))
            {
                errorProvider1.SetError(txtTelefono, "Debe tener 10 dígitos (se permiten guiones).");
                valido = false;
            }

            if (!int.TryParse(txtHabitacion.Text.Trim(), out habitacion) || habitacion < 101 || habitacion > 120)
            {
                errorProvider1.SetError(txtHabitacion, "La habitación debe estar entre 101 y 120.");
                valido = false;
            }

            if (cboTipo.SelectedIndex == -1 || cboTipo.SelectedItem == null)
            {
                errorProvider1.SetError(cboTipo, "Seleccione un tipo de habitación.");
                valido = false;
            }

            if (!int.TryParse(txtNoches.Text.Trim(), out noches) || noches < 1 || noches > 30)
            {
                errorProvider1.SetError(txtNoches, "Ingrese un número entero de noches entre 1 y 30.");
                valido = false;
            }

            if (!valido)
            {
                MessageBox.Show(
                    "Hay campos inválidos. Revise los campos marcados.",
                    "Error de validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }

            return valido;
        }

        private void EstablecerCamposEntrada(bool habilitado)
        {
            txtHuesped.Enabled = habilitado;
            txtTelefono.Enabled = habilitado;
            txtHabitacion.Enabled = habilitado;
            cboTipo.Enabled = habilitado;
            txtNoches.Enabled = habilitado;
            btnRegistrar.Enabled = habilitado;
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos(out int habitacion, out int noches))
                return;

            if (noches > NOCHES_ALERTA_GERENCIA)
            {
                MessageBox.Show(
                    "La estadía supera las 15 noches y requiere confirmación de gerencia.",
                    "Confirmación de gerencia",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }

            DialogResult confirmacion = MessageBox.Show(
                "¿Desea confirmar y registrar esta reserva?",
                "Confirmar reserva",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirmacion != DialogResult.Yes)
                return;

            string tipo = cboTipo.SelectedItem.ToString();
            decimal tarifa = ObtenerTarifaPorNoche(tipo);
            decimal subtotal = tarifa * noches;
            decimal importe = noches >= NOCHES_PARA_DESCUENTO
                ? subtotal * (1m - DESCUENTO_PORCENTAJE)
                : subtotal;

            decimal itbis = importe * ITBIS_PORCENTAJE;
            decimal total = importe + itbis;

            contadorReservas++;
            acumuladorIngresos += total;

            string importeStr = importe.ToString("N2", CultureInfo.InvariantCulture);
            string itbisStr = itbis.ToString("N2", CultureInfo.InvariantCulture);
            string totalStr = total.ToString("N2", CultureInfo.InvariantCulture);

            lblImporte.Text = $"Importe: RD$ {importeStr}   ITBIS: RD$ {itbisStr}   Total: RD$ {totalStr}";
            ActualizarLabelAcumulados();

            EstablecerCamposEntrada(false);

            MessageBox.Show(
                $"Reserva registrada.\nHabitación: {habitacion}\nTotal a pagar: RD$ {totalStr}",
                "Reserva registrada",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void btnNuevaReserva_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            txtHuesped.Clear();
            txtTelefono.Clear();
            txtHabitacion.Clear();
            cboTipo.SelectedIndex = -1;
            txtNoches.Clear();

            EstablecerCamposEntrada(true);
            txtHuesped.Focus();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro de que desea salir de la aplicación?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (respuesta == DialogResult.Yes)
            {
                Close();
            }
        }
    }
}