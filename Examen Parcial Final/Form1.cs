using System;
using System.Globalization;
using System.Windows.Forms;

namespace Examen_Parcial_Final
{
    public partial class Form1 : Form
    {
        private string codigoRegistrado, productoRegistrado;
        private decimal costoRegistrado;
        private int existenciaRegistrada, minimoRegistrado;
        private bool productoRegistradoFlag;

        public Form1()
        {
            InitializeComponent();
        }

        private void Registrar_Click(object sender, EventArgs e)
        {
            LimpiarErrores();
            bool valido = true;
            int existencia, minimo;
            decimal costo;

            string codigoTexto = txtCodigo.Text.Trim();
            if (!CodigoTieneTresDigitos(codigoTexto))
            { errores.SetError(txtCodigo, "El código debe tener exactamente 3 dígitos."); valido = false; }
            if (string.IsNullOrWhiteSpace(txtProducto.Text))
            { errores.SetError(txtProducto, "Escribe el nombre del producto."); valido = false; }
            if (!TryDecimal(txtCosto.Text, out costo) || costo <= 0)
            { errores.SetError(txtCosto, "Ingresa un costo decimal mayor que 0."); valido = false; }
            if (!int.TryParse(txtExistencia.Text.Trim(), out existencia) || existencia < 0)
            { errores.SetError(txtExistencia, "Ingresa un entero desde 0."); valido = false; }
            if (!int.TryParse(txtMinimo.Text.Trim(), out minimo) || minimo <= 0)
            { errores.SetError(txtMinimo, "Ingresa un entero mayor que 0."); valido = false; }

            if (!valido)
            {
                MessageBox.Show("Hay campos inválidos. Corrige los errores señalados.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            codigoRegistrado = txtCodigo.Text.Trim();
            productoRegistrado = txtProducto.Text.Trim();
            costoRegistrado = costo;
            existenciaRegistrada = existencia;
            minimoRegistrado = minimo;
            productoRegistradoFlag = true;

            txtCodigo.Enabled = txtProducto.Enabled = txtCosto.Enabled = txtExistencia.Enabled = txtMinimo.Enabled = false;
            btnRegistrar.Enabled = false;
            ActualizarResumen();
            MessageBox.Show("Producto registrado correctamente.", "Inventario", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private static bool TryDecimal(string texto, out decimal valor)
        {
            return decimal.TryParse(texto.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out valor)
                || decimal.TryParse(texto.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out valor);
        }

        private static bool CodigoTieneTresDigitos(string codigo)
        {
            if (codigo.Length != 3) return false;

            for (int i = 0; i < codigo.Length; i++)
            {
                if (codigo[i] < '0' || codigo[i] > '9') return false;
            }
            return true;
        }

        private void ActualizarResumen()
        {
            decimal valor = existenciaRegistrada * costoRegistrado;
            lblResumen.Text = string.Format(CultureInfo.InvariantCulture,
                "Existencia actual: {0}     Valor del inventario: RD$ {1:N2}", existenciaRegistrada, valor);
        }

        private void LimpiarErrores()
        {
            errores.SetError(txtCodigo, ""); errores.SetError(txtProducto, "");
            errores.SetError(txtCosto, ""); errores.SetError(txtExistencia, "");
            errores.SetError(txtMinimo, ""); errores.SetError(txtMovimiento, "");
        }

        private void Aplicar_Click(object sender, EventArgs e)
        {
            LimpiarErrores();
            if (!productoRegistradoFlag)
            {
                MessageBox.Show("Primero debes registrar un producto.", "Producto no registrado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int cantidad;
            if (!int.TryParse(txtMovimiento.Text.Trim(), out cantidad) || cantidad <= 0)
            {
                errores.SetError(txtMovimiento, "El movimiento debe ser un entero mayor que 0.");
                MessageBox.Show("Hay campos inválidos. Corrige el movimiento indicado.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            bool esSalida = rbtSalida.Checked;
            if (esSalida && cantidad > existenciaRegistrada)
            {
                errores.SetError(txtMovimiento, "La salida no puede superar la existencia actual.");
                MessageBox.Show("La salida supera la existencia disponible.", "Movimiento inválido", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (esSalida)
            {
                DialogResult confirmar = MessageBox.Show(
                    "¿Confirmas la salida de " + cantidad + " unidades de " + productoRegistrado + "?",
                    "Confirmar salida", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirmar != DialogResult.Yes) return;
                existenciaRegistrada -= cantidad;
            }
            else
            {
                if (cantidad > int.MaxValue - existenciaRegistrada)
                {
                    errores.SetError(txtMovimiento, "La cantidad excede el máximo que se puede registrar.");
                    MessageBox.Show("La entrada excede el máximo permitido.", "Movimiento inválido", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                existenciaRegistrada += cantidad;
            }

            txtMovimiento.Clear();
            ActualizarResumen();
            MessageBox.Show("Movimiento aplicado correctamente.", "Inventario", MessageBoxButtons.OK, MessageBoxIcon.Information);

            if (existenciaRegistrada <= minimoRegistrado)
            {
                MessageBox.Show("El producto " + productoRegistrado + " requiere reposición. Existencia actual: " + existenciaRegistrada + ".",
                    "Producto por reponer", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void Nuevo_Click(object sender, EventArgs e)
        {
            LimpiarErrores();
            txtCodigo.Clear(); txtProducto.Clear(); txtCosto.Clear();
            txtExistencia.Clear(); txtMinimo.Clear(); txtMovimiento.Clear();
            txtCodigo.Enabled = txtProducto.Enabled = txtCosto.Enabled = txtExistencia.Enabled = txtMinimo.Enabled = true;
            rbtEntrada.Checked = true;
            lblResumen.Text = "Existencia actual: —     Valor del inventario: —";
            productoRegistradoFlag = false;
            codigoRegistrado = productoRegistrado = null;
            costoRegistrado = 0;
            existenciaRegistrada = minimoRegistrado = 0;
            btnRegistrar.Enabled = true;
        }

        private void Salir_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult confirmar = MessageBox.Show("¿Deseas salir de la aplicación?", "Confirmar salida",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmar != DialogResult.Yes) e.Cancel = true;
        }
    }
}
