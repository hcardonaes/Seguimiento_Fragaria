namespace Seguimiento_Fragaria
{
    /// <summary>
    /// Muestra todos los valores raw del dispositivo Tuya con sus divisores actuales
    /// y el valor calculado resultante, para detectar discrepancias con los sensores físicos.
    /// </summary>
    public class DiagnosticoSensores : Form
    {
        // Divisores actuales (deben coincidir con TuyaService.cs)
        private static readonly Dictionary<string, (double Divisor, string Sensor)> _mapa = new(StringComparer.OrdinalIgnoreCase)
        {
            { "ph",                (100,   "pH") },
            { "ph_value",          (100,   "pH") },
            { "ph_sensor",         (100,   "pH") },
            { "ec",                (1000,  "EC") },
            { "ec_value",          (1000,  "EC") },
            { "conductivity",      (1000,  "EC") },
            { "conductivity_value",(1000,  "EC") },
            { "temp",              (10,    "Temp") },
            { "temperature",       (10,    "Temp") },
            { "temp_current",      (10,    "Temp") },
            { "va_temperature",    (10,    "Temp") },
            { "orp",               (1,     "RedOx") },
            { "orp_value",         (1,     "RedOx") },
            { "redox",             (1,     "RedOx") },
        };

        private readonly TuyaService _tuya;
        private DataGridView _grid = new();
        private Button _btnRefrescar = new();
        private Label _lblInfo = new();

        public DiagnosticoSensores(TuyaService tuya)
        {
            _tuya = tuya;
            InicializarUI();
        }

        private void InicializarUI()
        {
            Text = "🔬 Diagnóstico de sensores Tuya";
            Size = new Size(780, 500);
            StartPosition = FormStartPosition.CenterParent;
            MinimumSize = new Size(600, 400);

            _lblInfo.Dock = DockStyle.Top;
            _lblInfo.Height = 40;
            _lblInfo.Padding = new Padding(6, 10, 0, 0);
            _lblInfo.Text = "Compara el valor calculado con el que muestra el sensor físico. Si no coincide, ajusta el divisor.";

            _grid.Dock = DockStyle.Fill;
            _grid.ReadOnly = false;
            _grid.AllowUserToAddRows = false;
            _grid.AllowUserToDeleteRows = false;
            _grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Codigo",     HeaderText = "Código",          ReadOnly = true });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "ValorRaw",   HeaderText = "Valor raw",        ReadOnly = true });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Divisor",    HeaderText = "Divisor actual",   ReadOnly = false });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Calculado",  HeaderText = "Valor calculado",  ReadOnly = true });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Sensor",     HeaderText = "Sensor asignado",  ReadOnly = true });

            _grid.Columns["Codigo"].FillWeight    = 20;
            _grid.Columns["ValorRaw"].FillWeight  = 15;
            _grid.Columns["Divisor"].FillWeight   = 15;
            _grid.Columns["Calculado"].FillWeight = 15;
            _grid.Columns["Sensor"].FillWeight    = 35;

            _grid.CellEndEdit += Grid_CellEndEdit;

            _btnRefrescar.Text = "🔄 Actualizar lectura";
            _btnRefrescar.Dock = DockStyle.Bottom;
            _btnRefrescar.Height = 36;
            _btnRefrescar.Click += async (s, e) => await CargarDatos();

            Controls.Add(_grid);
            Controls.Add(_btnRefrescar);
            Controls.Add(_lblInfo);

            Load += async (s, e) => await CargarDatos();
        }

        private async Task CargarDatos()
        {
            _btnRefrescar.Enabled = false;
            _btnRefrescar.Text = "⏳ Obteniendo...";
            _grid.Rows.Clear();

            try
            {
                var valores = await _tuya.ObtenerValoresRawAsync();

                foreach (var (codigo, valorRaw) in valores)
                {
                    _mapa.TryGetValue(codigo, out var info);
                    double divisor = info.Divisor > 0 ? info.Divisor : 1;
                    string sensor = !string.IsNullOrEmpty(info.Sensor) ? info.Sensor : "—";

                    string calculado = "—";
                    if (double.TryParse(valorRaw, System.Globalization.NumberStyles.Any,
                                        System.Globalization.CultureInfo.InvariantCulture, out double raw))
                        calculado = (raw / divisor).ToString("0.###");

                    int idx = _grid.Rows.Add();
                    _grid.Rows[idx].Cells["Codigo"].Value    = codigo;
                    _grid.Rows[idx].Cells["ValorRaw"].Value  = valorRaw;
                    _grid.Rows[idx].Cells["Divisor"].Value   = divisor.ToString("0.###");
                    _grid.Rows[idx].Cells["Calculado"].Value = calculado;
                    _grid.Rows[idx].Cells["Sensor"].Value    = sensor;

                    // Colorear filas con sensor asignado
                    if (sensor != "—")
                        _grid.Rows[idx].DefaultCellStyle.BackColor = Color.LightCyan;
                }

                _lblInfo.Text = $"Lectura obtenida: {DateTime.Now:HH:mm:ss}  ·  {valores.Count} códigos en el dispositivo.  " +
                                "Puedes editar el 'Divisor' para probar la conversión.";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al obtener datos de Tuya:\n\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _btnRefrescar.Enabled = true;
                _btnRefrescar.Text = "🔄 Actualizar lectura";
            }
        }

        private void Grid_CellEndEdit(object? sender, DataGridViewCellEventArgs e)
        {
            // Recalcular "Valor calculado" en tiempo real cuando el usuario cambia el divisor
            if (_grid.Columns[e.ColumnIndex].Name != "Divisor") return;

            var row = _grid.Rows[e.RowIndex];
            string rawStr     = row.Cells["ValorRaw"].Value?.ToString() ?? "";
            string divisorStr = row.Cells["Divisor"].Value?.ToString() ?? "1";

            if (double.TryParse(rawStr, System.Globalization.NumberStyles.Any,
                                System.Globalization.CultureInfo.InvariantCulture, out double raw) &&
                double.TryParse(divisorStr, System.Globalization.NumberStyles.Any,
                                System.Globalization.CultureInfo.InvariantCulture, out double div) &&
                div != 0)
            {
                row.Cells["Calculado"].Value = (raw / div).ToString("0.###");
            }
            else
            {
                row.Cells["Calculado"].Value = "—";
            }
        }

        // Helper para el diccionario con tupla
        private static Dictionary<string, (string Sensor, double Divisor)> BuildMapa()
            => new(StringComparer.OrdinalIgnoreCase);
    }
}
