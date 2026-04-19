using System.ComponentModel;

namespace Seguimiento_Fragaria
{
    public partial class Form1 : Form
    {
        private readonly DatabaseService _databaseService;
        private TuyaService? _tuyaService;

        // Estabilización
        private System.Windows.Forms.Timer? _timerEstabilizacion;
        private bool _modoEstabilizacion = false;
        private int _lecturasEstablesConsecutivas = 0;
        private const double UMBRAL_PH = 0.05;
        private const double UMBRAL_EC = 0.02;
        private const int LECTURAS_ESTABLES_REQUERIDAS = 2;

        // Barra de progreso y cuenta atrás
        private Label _lblEstado = new Label();
        private ProgressBar _progressBar = new ProgressBar();
        private System.Windows.Forms.Timer _timerContador = new System.Windows.Forms.Timer();
        private int _segundosTranscurridos = 0;
        private const int INTERVALO_SEGUNDOS = 5 * 60; // 300 s

        public Form1()
        {
            InitializeComponent();

            // Crear base de datos en una ubicación fija (carpeta de documentos del usuario)
            string dbPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "Seguimiento_Fragaria",
                "seguimiento.db"
            );

            // Crear directorio si no existe
            Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);

            _databaseService = new DatabaseService(dbPath);
            InicializarTuya();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dvgDatos.Columns.Add("Tipo", "Tipo"); // Medición / Evento
            dvgDatos.Columns.Add("Dia", "Día");
            dvgDatos.Columns.Add("pH", "pH");
            dvgDatos.Columns.Add("EC", "EC");
            dvgDatos.Columns.Add("Temp", "Temp.");
            dvgDatos.Columns.Add("RedOx", "RedOx");
            dvgDatos.Columns.Add("DeltaNivel", "DeltaNivel");
            dvgDatos.Columns.Add("DeltaPH", "DeltaPH");
            dvgDatos.Columns.Add("DeltaEC", "DeltaEC");
            dvgDatos.Columns.Add("Diagnostico", "Diagnóstico");

            // Ajustar ancho de columnas según el nombre del encabezado
            foreach (DataGridViewColumn column in dvgDatos.Columns)
            {
                if (column.Name == "Diagnostico")
                {
                    column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                }
                else if (column.Name == "Dia")
                {
                    column.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                    column.Width = 300; // Ancho fijo para mostrar "yyyy-MM-dd HH:mm"
                }
                else
                {
                    column.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;
                }
            }

            // Establecer valor por defecto para la columna Tipo
            dvgDatos.Columns["Tipo"]!.DefaultCellStyle.NullValue = "Medición";

            dvgDatos.CellEndEdit += dvgDatos_CellEndEdit;
            dvgDatos.DefaultValuesNeeded += dvgDatos_DefaultValuesNeeded;
            dvgDatos.UserDeletedRow += dvgDatos_UserDeletedRow;

            // Cargar datos desde la base de datos
            CargarDatosDesdeDB();
            dvgDatos.Sort(dvgDatos.Columns["Dia"]!, ListSortDirection.Descending);

            // Reanudar estabilización si estaba en curso al cerrar
            ReanudarEstabilizacionSiPendiente();

            // Configurar evento para guardar al cerrar
            this.FormClosing += Form1_FormClosing;

            // Mostrar ubicación de base de datos en el título
            string dbPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "Seguimiento_Fragaria"
            );
            this.Text = $"Seguimiento Fragaria - DB: {dbPath}";

            // Barra de estado (porción izquierda de la fila inferior)
            _lblEstado.Location = new Point(12, 556);
            _lblEstado.Size = new Size(dvgDatos.Width - 628, 30);
            _lblEstado.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            _lblEstado.TextAlign = ContentAlignment.MiddleLeft;
            _lblEstado.BackColor = SystemColors.Control;
            _lblEstado.BorderStyle = BorderStyle.FixedSingle;
            _lblEstado.Padding = new Padding(4, 0, 0, 0);
            _lblEstado.Text = "Listo";
            this.Controls.Add(_lblEstado);

            // Barra de progreso (porción derecha de la misma fila)
            _progressBar.Location = new Point(dvgDatos.Right - 616, 556);
            _progressBar.Size = new Size(616, 30);
            _progressBar.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            _progressBar.Minimum = 0;
            _progressBar.Maximum = INTERVALO_SEGUNDOS;
            _progressBar.Value = 0;
            _progressBar.Style = ProgressBarStyle.Continuous;
            _progressBar.Visible = false;
            this.Controls.Add(_progressBar);

            // Timer de cuenta atrás (1 segundo)
            _timerContador.Interval = 1000;
            _timerContador.Tick += TimerContador_Tick;

            // Menú contextual para marcar base manualmente (cuando no hay Tuya)
            var menuContextual = new ContextMenuStrip();
            var itemMarcarBase = new ToolStripMenuItem("📌 Marcar fila seleccionada como Base");
            itemMarcarBase.Click += (s, args) => MarcarFilaSeleccionadaComoBase();
            menuContextual.Items.Add(itemMarcarBase);
            dvgDatos.ContextMenuStrip = menuContextual;
        }

        private void dvgDatos_CellEndEdit(object? sender, DataGridViewCellEventArgs e)
        {
            string columnName = dvgDatos.Columns[e.ColumnIndex].Name;

            if (columnName == "pH" || columnName == "EC" || columnName == "Temp" || columnName == "DeltaNivel")
            {
                var cell = dvgDatos.Rows[e.RowIndex].Cells[e.ColumnIndex];
                if (cell.Value != null)
                {
                    string valor = cell.Value.ToString()!;

                    // Normalizar: reemplazar punto o coma por el separador decimal del sistema
                    string separadorDecimal = System.Globalization.CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;

                    if (separadorDecimal == ",")
                        valor = valor.Replace(".", ",");
                    else
                        valor = valor.Replace(",", ".");

                    cell.Value = valor;
                }
            }
        }

        private void dvgDatos_DefaultValuesNeeded(object? sender, DataGridViewRowEventArgs e)
        {
            e.Row.Cells["Tipo"].Value = "Medición";
            e.Row.Cells["Dia"].Value = DateTime.Now.ToString("yyyy-MM-dd");
        }

        private void dvgDatos_UserDeletedRow(object? sender, DataGridViewRowEventArgs e)
        {
            GuardarDatosAutomaticamente();
        }

        private void GuardarDatosAutomaticamente()
        {
            try
            {
                _databaseService.GuardarDatos(dvgDatos);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar datos automáticamente: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnAnalizar_Click(object sender, EventArgs e)
        {
            int procesadas = 0;
            int pendientes = 0;
            int errores = 0;
            List<string> mensajesError = new List<string>();

            for (int i = 0; i < dvgDatos.Rows.Count - 1; i++)
            {
                string? tipo = dvgDatos.Rows[i].Cells["Tipo"].Value?.ToString();

                // Solo procesar filas de tipo "Medición"
                if (tipo != "Medición") continue;

                try
                {
                    DataGridViewRow filaActual = dvgDatos.Rows[i];
                    DataGridViewRow? filaRef = BuscarReferencia(i);

                    if (filaRef == null)
                    {
                        filaActual.Cells["DeltaPH"].Value = null;
                        filaActual.Cells["DeltaEC"].Value = null;
                        filaActual.Cells["Diagnostico"].Value = "⏳ Pendiente: estabilizar tras intervención";
                        filaActual.DefaultCellStyle.BackColor = Color.LightYellow;
                        pendientes++;
                        continue;
                    }

                    if (!TieneValorValido(filaActual, "pH") || !TieneValorValido(filaActual, "EC"))
                    {
                        mensajesError.Add($"Fila {i + 1}: pH o EC vacíos");
                        errores++;
                        continue;
                    }

                    if (!TieneValorValido(filaRef, "pH") || !TieneValorValido(filaRef, "EC"))
                    {
                        mensajesError.Add($"Fila {i + 1}: la referencia no tiene pH o EC");
                        errores++;
                        continue;
                    }

                    double phHoy  = Convert.ToDouble(filaActual.Cells["pH"].Value);
                    double phBase = Convert.ToDouble(filaRef.Cells["pH"].Value);
                    double ecHoy  = Convert.ToDouble(filaActual.Cells["EC"].Value);
                    double ecBase = Convert.ToDouble(filaRef.Cells["EC"].Value);

                    double deltaPH = phHoy - phBase;
                    double deltaEC = ecHoy - ecBase;

                    filaActual.Cells["DeltaPH"].Value = deltaPH.ToString("0.00");
                    filaActual.Cells["DeltaEC"].Value = deltaEC.ToString("0.00");

                    double deltaNivel = 0;
                    if (TieneValorValido(filaActual, "DeltaNivel"))
                        deltaNivel = Convert.ToDouble(filaActual.Cells["DeltaNivel"].Value);

                    string diagnostico = ObtenerDiagnostico(deltaPH, deltaEC, deltaNivel);
                    filaActual.Cells["Diagnostico"].Value = diagnostico;
                    ColorearFila(filaActual, diagnostico);

                    procesadas++;
                }
                catch (Exception ex)
                {
                    mensajesError.Add($"Fila {i + 1}: {ex.Message}");
                    errores++;
                }
            }

            dvgDatos.Sort(dvgDatos.Columns["Dia"]!, ListSortDirection.Descending);
            GuardarDatosAutomaticamente();

            string mensaje = $"Análisis completado:\n\n";
            mensaje += $"✓ Filas procesadas: {procesadas}\n";
            if (pendientes > 0)
                mensaje += $"⏳ Pendientes de base: {pendientes}\n";

            if (errores > 0)
            {
                mensaje += $"⚠ Filas con errores: {errores}\n\n";
                mensaje += "Detalles de errores:\n";
                mensaje += string.Join("\n", mensajesError.Take(10));
                if (mensajesError.Count > 10)
                    mensaje += $"\n... y {mensajesError.Count - 10} más";
                MessageBox.Show(mensaje, "Análisis Completado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (procesadas > 0 || pendientes > 0)
            {
                MessageBox.Show(mensaje, "Análisis Completado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("No se encontraron filas de tipo 'Medición' para analizar.",
                               "Sin Datos", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnAñadirFila_Click(object sender, EventArgs e)
        {
            int index = dvgDatos.Rows.Add();
            dvgDatos.Rows[index].Cells["Tipo"].Value = "Medición";
            dvgDatos.Rows[index].Cells["Dia"].Value = DateTime.Now.ToString("yyyy-MM-dd");
            GuardarDatosAutomaticamente();
            dvgDatos.Sort(dvgDatos.Columns["Dia"]!, ListSortDirection.Descending);
        }

        private DataGridViewRow? BuscarReferencia(int indice)
        {
            for (int j = indice + 1; j < dvgDatos.Rows.Count - 1; j++)
            {
                string? tipo = dvgDatos.Rows[j].Cells["Tipo"].Value?.ToString();

                if (tipo == "Base")
                    return dvgDatos.Rows[j];

                if (tipo == "Evento")
                    return null;

                if (tipo == "Medición")
                    return dvgDatos.Rows[j];

                // "Estabilizando" → continuar buscando
            }
            return null;
        }

        private bool TieneValorValido(DataGridViewRow fila, string columna)
        {
            return fila.Cells[columna].Value != null &&
                   !string.IsNullOrWhiteSpace(fila.Cells[columna].Value.ToString());
        }

        private string ObtenerDiagnostico(double dPH, double dEC, double dNivel)
        {
            if (dPH > 0 && dEC < 0 && dNivel < 0)
                return "Crecimiento activo (consume agua y nutrientes)";

            if (dPH > 0 && dEC > 0 && dNivel < 0)
                return "Absorbe más agua que nutrientes";

            if (dPH > 0 && Math.Abs(dEC) < 0.05 && dNivel < 0)
                return "Equilibrio estable";

            if (dNivel > -0.1)
                return "Consumo bajo o planta inactiva";

            if (dPH < 0 && dEC > 0)
                return "⚠ Posible estrés radicular";

            return "Sin patrón claro";
        }

        private void ColorearFila(DataGridViewRow fila, string diagnostico)
        {
            if (diagnostico.Contains("Crecimiento activo"))
                fila.DefaultCellStyle.BackColor = Color.LightGreen;
            else if (diagnostico.Contains("Absorbe más agua"))
                fila.DefaultCellStyle.BackColor = Color.LightYellow;
            else if (diagnostico.Contains("Equilibrio estable"))
                fila.DefaultCellStyle.BackColor = Color.LightCyan;
            else if (diagnostico.Contains("Consumo bajo"))
                fila.DefaultCellStyle.BackColor = Color.LightGray;
            else if (diagnostico.Contains("estrés"))
                fila.DefaultCellStyle.BackColor = Color.LightCoral;
            else
                fila.DefaultCellStyle.BackColor = Color.White;
        }

        private void ColorearFilaPorTipo(DataGridViewRow fila, string tipo)
        {
            switch (tipo)
            {
                case "Base":
                    fila.DefaultCellStyle.BackColor = Color.LightSkyBlue;
                    fila.DefaultCellStyle.Font = new Font(dvgDatos.Font, FontStyle.Bold);
                    break;
                case "Estabilizando":
                    fila.DefaultCellStyle.BackColor = Color.Khaki;
                    break;
                case "Evento":
                    fila.DefaultCellStyle.BackColor = Color.Lavender;
                    break;
            }
        }

        private void CargarDatosDesdeDB()
        {
            try
            {
                var dataTable = _databaseService.CargarDatos();

                foreach (System.Data.DataRow row in dataTable.Rows)
                {
                    int index = dvgDatos.Rows.Add();
                    dvgDatos.Rows[index].Cells["Tipo"].Value = row["Tipo"];
                    dvgDatos.Rows[index].Cells["Dia"].Value = row["Dia"];
                    dvgDatos.Rows[index].Cells["pH"].Value = row["pH"] != DBNull.Value ? row["pH"] : null;
                    dvgDatos.Rows[index].Cells["EC"].Value = row["EC"] != DBNull.Value ? row["EC"] : null;
                    dvgDatos.Rows[index].Cells["Temp"].Value = row["Temp"] != DBNull.Value ? row["Temp"] : null;

                    if (dataTable.Columns.Contains("RedOx"))
                        dvgDatos.Rows[index].Cells["RedOx"].Value = row["RedOx"] != DBNull.Value ? row["RedOx"] : null;

                    dvgDatos.Rows[index].Cells["DeltaNivel"].Value = row["DeltaNivel"] != DBNull.Value ? row["DeltaNivel"] : null;
                    dvgDatos.Rows[index].Cells["DeltaPH"].Value = row["DeltaPH"] != DBNull.Value ? row["DeltaPH"] : null;
                    dvgDatos.Rows[index].Cells["DeltaEC"].Value = row["DeltaEC"] != DBNull.Value ? row["DeltaEC"] : null;
                    dvgDatos.Rows[index].Cells["Diagnostico"].Value = row["Diagnostico"];

                    string tipoFila = row["Tipo"]?.ToString() ?? "";
                    if (tipoFila is "Base" or "Estabilizando" or "Evento")
                    {
                        ColorearFilaPorTipo(dvgDatos.Rows[index], tipoFila);
                    }
                    else if (row["Diagnostico"] != DBNull.Value && !string.IsNullOrEmpty(row["Diagnostico"].ToString()))
                    {
                        ColorearFila(dvgDatos.Rows[index], row["Diagnostico"].ToString()!);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar datos: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            try
            {
                _databaseService.GuardarDatos(dvgDatos);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar datos: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAgua_Click(object sender, EventArgs e)
        {
            double litros = PedirValor("Litros añadidos");
            if (litros <= 0) return;

            double ecActual = ObtenerUltimoEC();
            double phActual = ObtenerUltimoPH();
            string fechaHora = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
            string prediccion = $"Agua +{litros:0.0}L · EC actual {ecActual:0.00} → diluirá · pH actual {phActual:0.00}";

            int idx = dvgDatos.Rows.Add();
            dvgDatos.Rows[idx].Cells["Tipo"].Value = "Evento";
            dvgDatos.Rows[idx].Cells["Dia"].Value = fechaHora;
            dvgDatos.Rows[idx].Cells["pH"].Value = phActual.ToString("0.00");
            dvgDatos.Rows[idx].Cells["EC"].Value = ecActual.ToString("0.00");
            dvgDatos.Rows[idx].Cells["DeltaNivel"].Value = $"+{litros:0.0} L";
            dvgDatos.Rows[idx].Cells["Diagnostico"].Value = prediccion;
            ColorearFilaPorTipo(dvgDatos.Rows[idx], "Evento");

            GuardarDatosAutomaticamente();
            dvgDatos.Sort(dvgDatos.Columns["Dia"]!, ListSortDirection.Descending);
            IniciarEstabilizacion($"Agua +{litros:0.0}L");
        }

        private void btnFert_Click(object sender, EventArgs e)
        {
            double ml = PedirValor("ml de fertilizante");
            if (ml <= 0) return;

            double ecActual = ObtenerUltimoEC();
            double ecEstimada = ecActual + (ml * 0.01);
            string fechaHora = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
            string prediccion = $"Fert. {ml:0}ml · EC prevista: {ecEstimada:0.00}";

            int idx = dvgDatos.Rows.Add();
            dvgDatos.Rows[idx].Cells["Tipo"].Value = "Evento";
            dvgDatos.Rows[idx].Cells["Dia"].Value = fechaHora;
            dvgDatos.Rows[idx].Cells["EC"].Value = ecEstimada.ToString("0.00");
            dvgDatos.Rows[idx].Cells["Diagnostico"].Value = prediccion;
            ColorearFilaPorTipo(dvgDatos.Rows[idx], "Evento");

            GuardarDatosAutomaticamente();
            dvgDatos.Sort(dvgDatos.Columns["Dia"]!, ListSortDirection.Descending);
            IniciarEstabilizacion($"Fertilizante {ml:0}ml · EC prevista {ecEstimada:0.00}");
        }

        private void btnNuevoCicloET_Click(object sender, EventArgs e)
        {
            var dlg = new FormCicloAnalisis();
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                _databaseService.GuardarCicloAnalisis(dlg.Ciclo);

                string resumen = AnalisisEvapotranspiracion.GenerarResumen(dlg.Ciclo);
                int idx = dvgDatos.Rows.Add();
                dvgDatos.Rows[idx].Cells["Tipo"].Value        = "Análisis ET";
                dvgDatos.Rows[idx].Cells["Dia"].Value         = dlg.Ciclo.FechaFinal.ToString("yyyy-MM-dd HH:mm");
                dvgDatos.Rows[idx].Cells["EC"].Value          = dlg.Ciclo.EC_Final.ToString("0.000");
                dvgDatos.Rows[idx].Cells["Diagnostico"].Value = resumen;
                ColorearFilaPorTipo(dvgDatos.Rows[idx], "Análisis ET");
                GuardarDatosAutomaticamente();
                dvgDatos.Sort(dvgDatos.Columns["Dia"]!, ListSortDirection.Descending);
            }
        }

        private void btnPH_Click(object sender, EventArgs e)
        {
            double ml = PedirValor("ml de pH Down");
            if (ml <= 0) return;

            double phActual = ObtenerUltimoPH();
            double phEstimado = phActual - (ml * 0.1);
            string fechaHora = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
            string prediccion = $"pH Down {ml:0}ml · pH previsto: {phEstimado:0.00}";

            int idx = dvgDatos.Rows.Add();
            dvgDatos.Rows[idx].Cells["Tipo"].Value = "Evento";
            dvgDatos.Rows[idx].Cells["Dia"].Value = fechaHora;
            dvgDatos.Rows[idx].Cells["pH"].Value = phEstimado.ToString("0.00");
            dvgDatos.Rows[idx].Cells["Diagnostico"].Value = prediccion;
            ColorearFilaPorTipo(dvgDatos.Rows[idx], "Evento");

            GuardarDatosAutomaticamente();
            dvgDatos.Sort(dvgDatos.Columns["Dia"]!, ListSortDirection.Descending);
            IniciarEstabilizacion($"pH Down {ml:0}ml · pH previsto {phEstimado:0.00}");
        }

        private double ObtenerUltimoEC()
        {
            for (int i = 0; i < dvgDatos.Rows.Count - 1; i++)
            {
                var cellValue = dvgDatos.Rows[i].Cells["EC"].Value;
                if (cellValue != null && double.TryParse(cellValue.ToString(), out double ec))
                    return ec;
            }
            return 0;
        }

        private double ObtenerUltimoPH()
        {
            for (int i = 0; i < dvgDatos.Rows.Count - 1; i++)
            {
                var cellValue = dvgDatos.Rows[i].Cells["pH"].Value;
                if (cellValue != null && double.TryParse(cellValue.ToString(), out double ph))
                    return ph;
            }
            return 7.0;
        }

        private double PedirValor(string mensaje)
        {
            string input = Microsoft.VisualBasic.Interaction.InputBox(mensaje, "Entrada", "0");

            if (string.IsNullOrWhiteSpace(input))
                return 0;

            if (double.TryParse(input, System.Globalization.NumberStyles.Any,
                                System.Globalization.CultureInfo.CurrentCulture, out double resultado))
                return resultado;

            MessageBox.Show("Por favor, introduce un valor numérico válido.", "Formato incorrecto",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return 0;
        }

        private void InicializarTuya()
        {
            try
            {
                if (File.Exists("tuya_config.json"))
                {
                    string json = File.ReadAllText("tuya_config.json");
                    var config = System.Text.Json.JsonSerializer.Deserialize<TuyaConfig>(json);

                    if (config != null &&
                        !string.IsNullOrWhiteSpace(config.ClientId) &&
                        !string.IsNullOrWhiteSpace(config.ClientSecret) &&
                        !string.IsNullOrWhiteSpace(config.DeviceId))
                    {
                        _tuyaService = new TuyaService(
                            config.ClientId,
                            config.ClientSecret,
                            config.DeviceId,
                            config.Region
                        );
                    }
                }
            }
            catch
            {
                // Si hay error al cargar la configuración, _tuyaService quedará null
            }
        }

        private async void btnObtenerTuya_Click(object sender, EventArgs e)
        {
            if (_modoEstabilizacion)
            {
                _timerEstabilizacion?.Stop();
                _timerContador.Stop();
                await TomarLecturaEstabilizacion();
                return;
            }

            if (_tuyaService == null)
            {
                MessageBox.Show("Primero debes configurar la conexión con Tuya.\n\n" +
                              "Haz clic en '⚙ Config Tuya' para configurar.",
                              "Configuración Requerida",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Information);
                return;
            }

            btnObtenerTuya.Enabled = false;
            btnObtenerTuya.Text = "⏳ Obteniendo...";

            try
            {
                var datos = await _tuyaService.ObtenerDatosDispositivoAsync();

                if (datos != null)
                {
                    int index = dvgDatos.Rows.Add();
                    dvgDatos.Rows[index].Cells["Tipo"].Value = "Medición";
                    dvgDatos.Rows[index].Cells["Dia"].Value = DateTime.Now.ToString("yyyy-MM-dd HH:mm");

                    if (datos.pH.HasValue)
                        dvgDatos.Rows[index].Cells["pH"].Value = datos.pH.Value.ToString("0.00");
                    if (datos.EC.HasValue)
                        dvgDatos.Rows[index].Cells["EC"].Value = datos.EC.Value.ToString("0.00");
                    if (datos.Temperatura.HasValue)
                        dvgDatos.Rows[index].Cells["Temp"].Value = datos.Temperatura.Value.ToString("0.0");
                    if (datos.RedOx.HasValue)
                        dvgDatos.Rows[index].Cells["RedOx"].Value = datos.RedOx.Value.ToString("0");

                    string mensaje = "Datos obtenidos de Tuya:\n\n";
                    if (datos.pH.HasValue)          mensaje += $"✓ pH: {datos.pH:0.00}\n";
                    if (datos.EC.HasValue)           mensaje += $"✓ EC: {datos.EC:0.00}\n";
                    if (datos.Temperatura.HasValue)  mensaje += $"✓ Temperatura: {datos.Temperatura:0.0}°C\n";
                    if (datos.RedOx.HasValue)        mensaje += $"✓ RedOx: {datos.RedOx:0}\n";

                    if (!datos.pH.HasValue && !datos.EC.HasValue)
                    {
                        mensaje += "\n⚠ No se detectaron valores de pH o EC.\n" +
                                 "Usa 'Ver códigos dispositivo' en la configuración " +
                                 "para identificar los códigos correctos.";
                    }

                    MessageBox.Show(mensaje, "Datos Obtenidos",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    GuardarDatosAutomaticamente();
                    dvgDatos.Sort(dvgDatos.Columns["Dia"]!, ListSortDirection.Descending);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al obtener datos de Tuya:\n\n{ex.Message}\n\n" +
                              "Verifica:\n" +
                              "1. La configuración de Tuya\n" +
                              "2. Tu conexión a Internet\n" +
                              "3. Que el dispositivo esté en línea",
                              "Error",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
            }
            finally
            {
                btnObtenerTuya.Enabled = true;
                btnObtenerTuya.Text = "📡 Obtener de Tuya";
            }
        }

        private void btnConfigTuya_Click(object sender, EventArgs e)
        {
            var configForm = new ConfiguracionTuya();
            if (configForm.ShowDialog() == DialogResult.OK)
            {
                InicializarTuya();
                MessageBox.Show("Configuración actualizada. Ya puedes usar el botón 'Obtener de Tuya'.",
                              "Configuración Lista",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Information);
            }
        }

        // ─── ESTABILIZACIÓN ───────────────────────────────────────────────────────

        private void ReanudarEstabilizacionSiPendiente()
        {
            bool hayEstabilizando = false;
            int lecturasConsecutivas = 0;

            for (int i = 0; i < dvgDatos.Rows.Count - 1; i++)
            {
                string? tipo = dvgDatos.Rows[i].Cells["Tipo"].Value?.ToString();

                if (tipo == "Base")
                    break;

                if (tipo == "Evento" && !hayEstabilizando)
                    break;

                if (tipo == "Estabilizando")
                {
                    hayEstabilizando = true;

                    string diag = dvgDatos.Rows[i].Cells["Diagnostico"].Value?.ToString() ?? "";
                    if (diag.StartsWith("✓ Estable"))
                    {
                        var partes = diag.Split(' ');
                        foreach (var p in partes)
                        {
                            if (p.Contains('/') && int.TryParse(p.Split('/')[0], out int n))
                            {
                                lecturasConsecutivas = n;
                                break;
                            }
                        }
                    }
                    break;
                }
            }

            if (!hayEstabilizando) return;

            _modoEstabilizacion = true;
            _lecturasEstablesConsecutivas = lecturasConsecutivas;

            if (_tuyaService != null)
            {
                _timerEstabilizacion?.Stop();
                _timerEstabilizacion?.Dispose();
                _timerEstabilizacion = new System.Windows.Forms.Timer();
                _timerEstabilizacion.Interval = 5 * 60 * 1000;
                _timerEstabilizacion.Tick += TimerEstabilizacion_Tick;
                _timerEstabilizacion.Start();

                _segundosTranscurridos = 0;
                _progressBar.Style = ProgressBarStyle.Continuous;
                _progressBar.Maximum = INTERVALO_SEGUNDOS;
                _progressBar.Value = 0;
                _progressBar.Visible = true;
                _timerContador.Start();

                string info = lecturasConsecutivas > 0
                    ? $"Reanudando... ({lecturasConsecutivas}/{LECTURAS_ESTABLES_REQUERIDAS} estables)"
                    : "Reanudando...";
                _lblEstado.Text = $"⏳ Estabilización recuperada  —  {info}  —  Próxima lectura en 5:00";
                _lblEstado.BackColor = Color.LightYellow;
            }
            else
            {
                _lblEstado.Text = "⏳ Estabilización pendiente (sin Tuya)  —  Toma lecturas manualmente y marca la base con clic derecho";
                _lblEstado.BackColor = Color.LightYellow;
            }
        }

        private void IniciarEstabilizacion(string descripcion)
        {
            _modoEstabilizacion = true;
            _lecturasEstablesConsecutivas = 0;

            if (_tuyaService == null)
            {
                _lblEstado.Text = $"⏳ Pendiente estabilización tras: {descripcion}  —  Toma lecturas manualmente y marca la base con clic derecho";
                _lblEstado.BackColor = Color.LightYellow;
                MessageBox.Show(
                    "No hay conexión con Tuya activa.\n\n" +
                    "Realiza lecturas manualmente (botón 'Obtener de Tuya' o añadir fila).\n" +
                    "Cuando el sistema esté estabilizado, haz clic derecho sobre esa fila\n" +
                    "y selecciona '📌 Marcar fila seleccionada como Base'.",
                    "Sin conexión Tuya", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _timerEstabilizacion?.Stop();
            _timerEstabilizacion?.Dispose();
            _timerEstabilizacion = new System.Windows.Forms.Timer();
            _timerEstabilizacion.Interval = 5 * 60 * 1000;
            _timerEstabilizacion.Tick += TimerEstabilizacion_Tick;
            _timerEstabilizacion.Start();

            _segundosTranscurridos = 0;
            _progressBar.Style = ProgressBarStyle.Continuous;
            _progressBar.Maximum = INTERVALO_SEGUNDOS;
            _progressBar.Value = 0;
            _progressBar.Visible = true;
            _timerContador.Start();

            _lblEstado.Text = $"⏳ Estabilizando tras: {descripcion}  —  Primera lectura en 5:00";
            _lblEstado.BackColor = Color.LightYellow;
        }

        private async void TimerEstabilizacion_Tick(object? sender, EventArgs e)
        {
            await TomarLecturaEstabilizacion();
        }

        private async Task TomarLecturaEstabilizacion()
        {
            if (_tuyaService == null) return;

            try
            {
                _timerContador.Stop();
                _progressBar.Style = ProgressBarStyle.Marquee;
                _progressBar.MarqueeAnimationSpeed = 25;
                _lblEstado.Text = "⏳ Obteniendo lectura de estabilización...";

                var datos = await _tuyaService.ObtenerDatosDispositivoAsync();
                if (datos == null) return;

                var nuevaFila = dvgDatos.Rows[dvgDatos.Rows.Add()];
                nuevaFila.Cells["Tipo"].Value = "Estabilizando";
                nuevaFila.Cells["Dia"].Value = DateTime.Now.ToString("yyyy-MM-dd HH:mm");

                if (datos.pH.HasValue)          nuevaFila.Cells["pH"].Value    = datos.pH.Value.ToString("0.00");
                if (datos.EC.HasValue)          nuevaFila.Cells["EC"].Value    = datos.EC.Value.ToString("0.00");
                if (datos.Temperatura.HasValue) nuevaFila.Cells["Temp"].Value  = datos.Temperatura.Value.ToString("0.1");
                if (datos.RedOx.HasValue)       nuevaFila.Cells["RedOx"].Value = datos.RedOx.Value.ToString("0");

                ColorearFilaPorTipo(nuevaFila, "Estabilizando");

                dvgDatos.Sort(dvgDatos.Columns["Dia"]!, ListSortDirection.Descending);
                int index = nuevaFila.Index;

                string lecturaStr = "";
                if (datos.pH.HasValue)         lecturaStr += $"pH {datos.pH:0.00}  ";
                if (datos.EC.HasValue)          lecturaStr += $"EC {datos.EC:0.000}  ";
                if (datos.Temperatura.HasValue) lecturaStr += $"T {datos.Temperatura:0.0}°C  ";
                if (datos.RedOx.HasValue)       lecturaStr += $"RedOx {datos.RedOx:0}";
                lecturaStr = lecturaStr.TrimEnd();

                string deltaStr = "";
                for (int j = index + 1; j < dvgDatos.Rows.Count - 1; j++)
                {
                    string? t = dvgDatos.Rows[j].Cells["Tipo"].Value?.ToString();
                    if (t == "Estabilizando")
                    {
                        if (datos.pH.HasValue && TieneValorValido(dvgDatos.Rows[j], "pH") &&
                            double.TryParse(dvgDatos.Rows[j].Cells["pH"].Value.ToString(), out double phP))
                            deltaStr += $"  ΔpH {datos.pH.Value - phP:+0.000;-0.000}";
                        if (datos.EC.HasValue && TieneValorValido(dvgDatos.Rows[j], "EC") &&
                            double.TryParse(dvgDatos.Rows[j].Cells["EC"].Value.ToString(), out double ecP))
                            deltaStr += $"  ΔEC {datos.EC.Value - ecP:+0.000;-0.000}";
                        break;
                    }
                    if (t is "Base" or "Evento") break;
                }

                if (VerificarEstabilidad(index))
                {
                    _lecturasEstablesConsecutivas++;
                    nuevaFila.Cells["Diagnostico"].Value =
                        $"✓ Estable {_lecturasEstablesConsecutivas}/{LECTURAS_ESTABLES_REQUERIDAS}";

                    if (_lecturasEstablesConsecutivas >= LECTURAS_ESTABLES_REQUERIDAS)
                    {
                        EstablecerComoBase(index);
                        _timerEstabilizacion?.Stop();
                        _timerContador.Stop();
                        _modoEstabilizacion = false;
                        _progressBar.Visible = false;
                        _lblEstado.Text = $"✓ Estabilizado  ·  {lecturaStr}";
                        _lblEstado.BackColor = Color.LightGreen;

                        MessageBox.Show(
                            "✓ El sistema se ha estabilizado.\n\n" +
                            $"pH:  {datos.pH:0.00}\n" +
                            $"EC:  {datos.EC:0.000}\n" +
                            (datos.Temperatura.HasValue ? $"Temp:  {datos.Temperatura:0.0}°C\n" : "") +
                            (datos.RedOx.HasValue ? $"RedOx:  {datos.RedOx:0}\n" : "") +
                            "\nEsta lectura queda guardada como nueva base de referencia.",
                            "Estabilización Completada", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        _segundosTranscurridos = 0;
                        _progressBar.Style = ProgressBarStyle.Continuous;
                        _progressBar.Value = 0;
                        _timerContador.Start();
                        int restantes = LECTURAS_ESTABLES_REQUERIDAS - _lecturasEstablesConsecutivas;
                        _lblEstado.Text = $"⏳ Casi estable ({_lecturasEstablesConsecutivas}/{LECTURAS_ESTABLES_REQUERIDAS})  ·  {lecturaStr}{deltaStr}  —  {restantes} lectura(s) más en 5:00";
                    }
                }
                else
                {
                    _lecturasEstablesConsecutivas = 0;
                    _segundosTranscurridos = 0;
                    _progressBar.Style = ProgressBarStyle.Continuous;
                    _progressBar.Value = 0;
                    _timerContador.Start();
                    nuevaFila.Cells["Diagnostico"].Value = "Estabilizando...";
                    _lblEstado.Text = $"⏳ Inestable  ·  {lecturaStr}{deltaStr}  —  Siguiente lectura en 5:00";
                }

                GuardarDatosAutomaticamente();
            }
            catch (Exception ex)
            {
                _timerContador.Stop();
                _progressBar.Visible = false;
                _lblEstado.Text = $"⚠ Error en lectura de estabilización: {ex.Message}";
            }
        }

        private bool VerificarEstabilidad(int rowIndex)
        {
            DataGridViewRow? prevRow = null;
            for (int j = rowIndex + 1; j < dvgDatos.Rows.Count - 1; j++)
            {
                string? tipo = dvgDatos.Rows[j].Cells["Tipo"].Value?.ToString();
                if (tipo == "Estabilizando") { prevRow = dvgDatos.Rows[j]; break; }
                if (tipo is "Base" or "Evento") break;
            }
            if (prevRow == null) return false;

            var current = dvgDatos.Rows[rowIndex];
            bool phEstable = true, ecEstable = true;

            if (TieneValorValido(current, "pH") && TieneValorValido(prevRow, "pH"))
                if (double.TryParse(current.Cells["pH"].Value.ToString(), out double phC) &&
                    double.TryParse(prevRow.Cells["pH"].Value.ToString(), out double phP))
                    phEstable = Math.Abs(phC - phP) < UMBRAL_PH;

            if (TieneValorValido(current, "EC") && TieneValorValido(prevRow, "EC"))
                if (double.TryParse(current.Cells["EC"].Value.ToString(), out double ecC) &&
                    double.TryParse(prevRow.Cells["EC"].Value.ToString(), out double ecP))
                    ecEstable = Math.Abs(ecC - ecP) < UMBRAL_EC;

            return phEstable && ecEstable;
        }

        private void EstablecerComoBase(int rowIndex)
        {
            dvgDatos.Rows[rowIndex].Cells["Tipo"].Value = "Base";
            dvgDatos.Rows[rowIndex].Cells["Diagnostico"].Value = "✓ Nueva base establecida";
            ColorearFilaPorTipo(dvgDatos.Rows[rowIndex], "Base");
        }

        private void TimerContador_Tick(object? sender, EventArgs e)
        {
            _segundosTranscurridos++;
            int restantes = INTERVALO_SEGUNDOS - _segundosTranscurridos;

            if (restantes <= 0)
            {
                _progressBar.Value = _progressBar.Maximum;
                _timerContador.Stop();
            }
            else
            {
                _progressBar.Value = _segundosTranscurridos;
                int min = restantes / 60;
                int seg = restantes % 60;
                string base_ = _lblEstado.Text.Contains("—")
                    ? _lblEstado.Text[.._lblEstado.Text.LastIndexOf('—')].TrimEnd()
                    : _lblEstado.Text;
                _lblEstado.Text = $"{base_}  —  {min}:{seg:00}";
            }
        }

        private void MarcarFilaSeleccionadaComoBase()
        {
            if (dvgDatos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona primero una fila.", "Sin selección", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            var fila = dvgDatos.SelectedRows[0];
            if (!TieneValorValido(fila, "pH") || !TieneValorValido(fila, "EC"))
            {
                MessageBox.Show("La fila seleccionada no tiene valores de pH y EC.", "Datos insuficientes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            EstablecerComoBase(fila.Index);
            _modoEstabilizacion = false;
            _timerEstabilizacion?.Stop();
            _timerContador.Stop();
            _progressBar.Visible = false;
            _lblEstado.Text = "✓ Base establecida manualmente";
            _lblEstado.BackColor = Color.LightGreen;
            GuardarDatosAutomaticamente();
        }
    }
}
