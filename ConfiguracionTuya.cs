using System.Text.Json;

namespace Seguimiento_Fragaria
{
    public partial class ConfiguracionTuya : Form
    {
        private const string ConfigFile = "tuya_config.json";

        public ConfiguracionTuya()
        {
            InitializeComponent();
            cmbRegion.SelectedIndex = 0; // EU por defecto
            CargarConfiguracion();
        }

        private void CargarConfiguracion()
        {
            try
            {
                if (File.Exists(ConfigFile))
                {
                    string json = File.ReadAllText(ConfigFile);
                    var config = JsonSerializer.Deserialize<TuyaConfig>(json);

                    if (config != null)
                    {
                        txtClientId.Text = config.ClientId;
                        txtClientSecret.Text = config.ClientSecret;
                        txtDeviceId.Text = config.DeviceId;
                        
                        int regionIndex = config.Region?.ToLower() switch
                        {
                            "eu" => 0,
                            "us" => 1,
                            "cn" => 2,
                            "in" => 3,
                            _ => 0
                        };
                        cmbRegion.SelectedIndex = regionIndex;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar configuración: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtClientId.Text) ||
                string.IsNullOrWhiteSpace(txtClientSecret.Text) ||
                string.IsNullOrWhiteSpace(txtDeviceId.Text))
            {
                MessageBox.Show("Por favor, completa todos los campos.", "Validación", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string region = cmbRegion.SelectedIndex switch
                {
                    0 => "eu",
                    1 => "us",
                    2 => "cn",
                    3 => "in",
                    _ => "eu"
                };

                var config = new TuyaConfig
                {
                    ClientId = txtClientId.Text.Trim(),
                    ClientSecret = txtClientSecret.Text.Trim(),
                    DeviceId = txtDeviceId.Text.Trim(),
                    Region = region
                };

                string json = JsonSerializer.Serialize(config, new JsonSerializerOptions 
                { 
                    WriteIndented = true 
                });
                File.WriteAllText(ConfigFile, json);

                MessageBox.Show("Configuración guardada correctamente.", "Éxito", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar configuración: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private async void btnDiagnostico_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtClientId.Text) ||
                string.IsNullOrWhiteSpace(txtClientSecret.Text) ||
                string.IsNullOrWhiteSpace(txtDeviceId.Text))
            {
                MessageBox.Show("Por favor, completa todos los campos.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string region = cmbRegion.SelectedIndex switch
            {
                0 => "eu", 1 => "us", 2 => "cn", 3 => "in", _ => "eu"
            };
            var tuya = new TuyaService(
                txtClientId.Text.Trim(),
                txtClientSecret.Text.Trim(),
                txtDeviceId.Text.Trim(),
                region
            );

            new DiagnosticoSensores(tuya).ShowDialog(this);
        }

        private async void btnProbar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtClientId.Text) ||
                string.IsNullOrWhiteSpace(txtClientSecret.Text) ||
                string.IsNullOrWhiteSpace(txtDeviceId.Text))
            {
                MessageBox.Show("Por favor, completa todos los campos.", "Validación", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnProbar.Enabled = false;
            lblEstado.Text = "Probando conexión...";
            lblEstado.ForeColor = Color.Blue;

            try
            {
                string region = cmbRegion.SelectedIndex switch
                {
                    0 => "eu",
                    1 => "us",
                    2 => "cn",
                    3 => "in",
                    _ => "eu"
                };

                var tuya = new TuyaService(
                    txtClientId.Text.Trim(),
                    txtClientSecret.Text.Trim(),
                    txtDeviceId.Text.Trim(),
                    region
                );

                var datos = await tuya.ObtenerDatosDispositivoAsync();

                if (datos != null)
                {
                    lblEstado.Text = "✓ Conexión exitosa";
                    lblEstado.ForeColor = Color.Green;

                    string mensaje = "Datos obtenidos:\n\n";
                    if (datos.pH.HasValue)
                        mensaje += $"pH: {datos.pH:0.00}\n";
                    if (datos.EC.HasValue)
                        mensaje += $"EC: {datos.EC:0.00}\n";
                    if (datos.Temperatura.HasValue)
                        mensaje += $"Temperatura: {datos.Temperatura:0.0}°C\n";
                    if (datos.Nivel.HasValue)
                        mensaje += $"Nivel: {datos.Nivel:0.0}\n";

                    if (!datos.pH.HasValue && !datos.EC.HasValue && !datos.Temperatura.HasValue)
                        mensaje += "No se detectaron valores de pH, EC o Temperatura.\n" +
                                 "Usa el botón 'Ver códigos dispositivo' para identificar los códigos correctos.";

                    MessageBox.Show(mensaje, "Conexión Exitosa", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                lblEstado.Text = "✗ Error de conexión";
                lblEstado.ForeColor = Color.Red;
                MessageBox.Show($"Error al conectar con Tuya:\n\n{ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnProbar.Enabled = true;
            }
        }

        private async void btnVerCodigos_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtClientId.Text) ||
                string.IsNullOrWhiteSpace(txtClientSecret.Text) ||
                string.IsNullOrWhiteSpace(txtDeviceId.Text))
            {
                MessageBox.Show("Por favor, completa todos los campos.", "Validación", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnVerCodigos.Enabled = false;

            try
            {
                string region = cmbRegion.SelectedIndex switch
                {
                    0 => "eu",
                    1 => "us",
                    2 => "cn",
                    3 => "in",
                    _ => "eu"
                };

                var tuya = new TuyaService(
                    txtClientId.Text.Trim(),
                    txtClientSecret.Text.Trim(),
                    txtDeviceId.Text.Trim(),
                    region
                );

                var codigos = await tuya.ObtenerCodigosDispositivoAsync();

                if (codigos.Count > 0)
                {
                    string mensaje = "Códigos disponibles del dispositivo:\n\n";
                    mensaje += string.Join("\n", codigos);
                    mensaje += "\n\n" +
                              "Modifica TuyaService.cs para mapear los códigos correctos " +
                              "en el método ObtenerDatosDispositivoAsync().";

                    MessageBox.Show(mensaje, "Códigos del Dispositivo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("No se encontraron códigos en el dispositivo.", "Sin Datos", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al obtener códigos:\n\n{ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnVerCodigos.Enabled = true;
            }
        }
    }

    public class TuyaConfig
    {
        public string ClientId { get; set; } = "";
        public string ClientSecret { get; set; } = "";
        public string DeviceId { get; set; } = "";
        public string Region { get; set; } = "eu";
    }
}
