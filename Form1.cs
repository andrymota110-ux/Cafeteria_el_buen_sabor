
using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace WindowsFormsApp4
{
    public partial class Form1 : Form
    {
        const decimal GRANDE = 25m;
        const decimal EXTRA = 30m;
        const decimal EMPAQUE = 20m;
        const decimal DESCUENTO = 0.10m;
        const decimal ITBIS = 0.18m;

        decimal subtotal = 0m;

        TextBox txtCliente, txtProducto, txtPrecio;
        DateTimePicker dtpFecha;
        CheckBox chkFrecuente, chkPorcionExtra;
        NumericUpDown nudCantidad;
        RadioButton rbtNormal, rbtGrande;
        RadioButton rbtLocal, rbtLlevar;
        ListBox lstPedido;

        Label lblEncabezado, lblSubtotal, lblDescuento;
        Label lblEmpaque, lblItbis, lblTotal;

        Button btnAgregar, btnCalcular, btnLimpiar, btnSalir;

        public Form1()
        {
            InitializeComponent();
            CrearInterfaz();
            NuevoPedido();
        }

        private T Crear<T>(string nombre, string texto,
            int x, int y, int ancho, int alto,
            Control padre = null) where T : Control, new()
        {
            T control = new T();
            control.Name = nombre;
            control.Text = texto;
            control.Location = new Point(x, y);
            control.Size = new Size(ancho, alto);

            (padre ?? this).Controls.Add(control);

            return control;
        }

        private void CrearInterfaz()
        {
            this.Name = "frmPedidos";
            this.Text = "Cafetería El Buen Sabor - Pedidos";
            this.ClientSize = new Size(960, 510);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Font = new Font("Segoe UI", 10);

            Crear<Label>("lblCliente", "Cliente:",
                20, 25, 90, 25);

            txtCliente = Crear<TextBox>("txtCliente", "",
                125, 25, 310, 25);

            chkFrecuente = Crear<CheckBox>(
                "chkFrecuente", "Cliente frecuente",
                125, 65, 250, 25);

            Crear<Label>("lblFecha", "Fecha:",
                20, 105, 90, 25);

            dtpFecha = Crear<DateTimePicker>(
                "dtpFecha", "", 125, 105, 310, 25);

            dtpFecha.Format = DateTimePickerFormat.Short;

            Crear<Label>("lblProducto", "Producto:",
                20, 150, 90, 25);

            txtProducto = Crear<TextBox>(
                "txtProducto", "", 125, 150, 310, 25);

            Crear<Label>("lblPrecio", "Precio:",
                20, 190, 90, 25);

            txtPrecio = Crear<TextBox>(
                "txtPrecio", "", 125, 190, 310, 25);

            Crear<Label>("lblCantidad", "Cantidad:",
                20, 230, 90, 25);

            nudCantidad = Crear<NumericUpDown>(
                "nudCantidad", "", 125, 230, 130, 25);

            nudCantidad.Minimum = 1;
            nudCantidad.Maximum = 20;

            GroupBox grpTamano = Crear<GroupBox>(
                "grpTamano", "Tamaño",
                20, 275, 200, 105);

            rbtNormal = Crear<RadioButton>(
                "rbtNormal", "Normal",
                10, 30, 175, 25, grpTamano);

            rbtGrande = Crear<RadioButton>(
                "rbtGrande", "Grande (+RD$25)",
                10, 65, 180, 25, grpTamano);

            GroupBox grpServicio = Crear<GroupBox>(
                "grpServicio", "Servicio",
                235, 275, 200, 105);

            rbtLocal = Crear<RadioButton>(
                "rbtLocal", "Consumir en local",
                10, 30, 180, 25, grpServicio);

            rbtLlevar = Crear<RadioButton>(
                "rbtLlevar", "Para llevar (+RD$20)",
                10, 65, 185, 25, grpServicio);

            chkPorcionExtra = Crear<CheckBox>(
                "chkPorcionExtra", "Porción extra (+RD$30)",
                20, 395, 300, 30);

            btnAgregar = Crear<Button>(
                "btnAgregar", "Agregar al pedido",
                455, 25, 480, 45);

            lblEncabezado = Crear<Label>(
                "lblEncabezado",
                "Cant".PadRight(6) +
                "Producto".PadRight(24) +
                "Precio".PadLeft(10) +
                "Total".PadLeft(12),
                455, 85, 480, 25);

            lblEncabezado.Font = new Font("Consolas", 10);

            lstPedido = Crear<ListBox>(
                "lstPedido", "",
                455, 115, 480, 175);

            lstPedido.Font = new Font("Consolas", 10);
            lstPedido.HorizontalScrollbar = true;

            lblSubtotal = CrearResultado(
                "lblSubtotal", "Subtotal:", 305);

            lblDescuento = CrearResultado(
                "lblDescuento", "Descuento:", 340);

            lblEmpaque = CrearResultado(
                "lblEmpaque", "Empaque:", 375);

            lblItbis = CrearResultado(
                "lblItbis", "ITBIS (18%):", 410);

            lblTotal = CrearResultado(
                "lblTotal", "TOTAL A PAGAR:", 455);

            lblTotal.Font = new Font(
                "Segoe UI", 13, FontStyle.Bold);

            lblTotal.ForeColor = Color.DarkGreen;

            btnCalcular = Crear<Button>(
                "btnCalcular", "Calcular total",
                20, 450, 140, 40);

            btnLimpiar = Crear<Button>(
                "btnLimpiar", "Nuevo pedido",
                170, 450, 140, 40);

            btnSalir = Crear<Button>(
                "btnSalir", "Salir",
                320, 450, 115, 40);

            btnAgregar.Click += (s, e) => AgregarPedido();
            btnCalcular.Click += (s, e) => CalcularTotal();
            btnLimpiar.Click += (s, e) => NuevoPedido();
            btnSalir.Click += (s, e) => Salir();

            this.Load += (s, e) => NuevoPedido();
        }

        private Label CrearResultado(
            string nombre, string texto, int y)
        {
            Crear<Label>(
                "titulo_" + nombre, texto,
                455, y, 200, 30);

            Label resultado = Crear<Label>(
                nombre, "RD$ 0.00",
                700, y, 235, 30);

            resultado.BorderStyle = BorderStyle.FixedSingle;
            resultado.BackColor = Color.White;
            resultado.TextAlign = ContentAlignment.MiddleRight;

            return resultado;
        }

        private string Moneda(decimal valor)
        {
            return "RD$ " + valor.ToString(
                "0.00", CultureInfo.InvariantCulture);
        }

        private void AgregarPedido()
        {
            decimal precio;

            if (string.IsNullOrWhiteSpace(txtCliente.Text))
            {
                MessageBox.Show("Ingrese el nombre del cliente.");
                txtCliente.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtProducto.Text))
            {
                MessageBox.Show("Ingrese el nombre del producto.");
                txtProducto.Focus();
                return;
            }

            string entrada = txtPrecio.Text.Trim().Replace(',', '.');

            if (!decimal.TryParse(entrada,
                NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture, out precio)
                || precio <= 0)
            {
                MessageBox.Show("Ingrese un precio válido.");
                txtPrecio.Focus();
                return;
            }

            int cantidad = (int)nudCantidad.Value;

            string tamano = rbtGrande.Checked
                ? "Grande" : "Normal";

            if (rbtGrande.Checked)
                precio += GRANDE;

            if (chkPorcionExtra.Checked)
            {
                precio += EXTRA;
                tamano += ", Extra";
            }

            decimal totalLinea = precio * cantidad;

            string producto = txtProducto.Text.Trim()
                + " (" + tamano + ")";

            string linea =
                cantidad.ToString().PadRight(6) +
                producto.PadRight(24) +
                precio.ToString("0.00",
                    CultureInfo.InvariantCulture).PadLeft(10) +
                totalLinea.ToString("0.00",
                    CultureInfo.InvariantCulture).PadLeft(12);

            lstPedido.Items.Add(linea);

            subtotal += totalLinea;

            lblSubtotal.Text = Moneda(subtotal);

            lblDescuento.Text = Moneda(0);
            lblEmpaque.Text = Moneda(0);
            lblItbis.Text = Moneda(0);
            lblTotal.Text = Moneda(0);

            txtProducto.Clear();
            txtPrecio.Clear();
            nudCantidad.Value = 1;
            rbtNormal.Checked = true;
            chkPorcionExtra.Checked = false;

            txtProducto.Focus();
        }

        private void CalcularTotal()
        {
            if (lstPedido.Items.Count == 0)
            {
                MessageBox.Show(
                    "Debe agregar productos al pedido.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            decimal descuento = chkFrecuente.Checked
                ? subtotal * DESCUENTO : 0m;

            decimal empaque = rbtLlevar.Checked
                ? EMPAQUE : 0m;

            decimal baseImponible =
                subtotal - descuento + empaque;

            decimal impuesto = baseImponible * ITBIS;

            decimal total = baseImponible + impuesto;

            lblSubtotal.Text = Moneda(subtotal);
            lblDescuento.Text = Moneda(descuento);
            lblEmpaque.Text = Moneda(empaque);
            lblItbis.Text = Moneda(impuesto);
            lblTotal.Text = Moneda(total);
        }

        private void NuevoPedido()
        {
            txtCliente.Clear();
            txtProducto.Clear();
            txtPrecio.Clear();

            dtpFecha.Value = DateTime.Today;

            chkFrecuente.Checked = false;
            chkPorcionExtra.Checked = false;

            nudCantidad.Value = 1;

            rbtNormal.Checked = true;
            rbtLocal.Checked = true;

            lstPedido.Items.Clear();

            subtotal = 0m;

            lblSubtotal.Text = Moneda(0);
            lblDescuento.Text = Moneda(0);
            lblEmpaque.Text = Moneda(0);
            lblItbis.Text = Moneda(0);
            lblTotal.Text = Moneda(0);

            txtCliente.Focus();
        }

        private void Salir()
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro de que desea salir?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
