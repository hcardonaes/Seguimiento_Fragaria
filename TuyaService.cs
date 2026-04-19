using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Seguimiento_Fragaria
{
    public class TuyaService
    {
        private readonly string _clientId;
        private readonly string _clientSecret;
        private readonly string _deviceId;
        private readonly string _baseUrl;
        private string? _accessToken;
        private DateTime _tokenExpiry;

        public TuyaService(string clientId, string clientSecret, string deviceId, string region = "eu")
        {
            _clientId = clientId;
            _clientSecret = clientSecret;
            _deviceId = deviceId;
            _baseUrl = region.ToLower() switch
            {
                "us" => "https://openapi.tuyaus.com",
                "eu" => "https://openapi.tuyaeu.com",
                "cn" => "https://openapi.tuyacn.com",
                "in" => "https://openapi.tuyain.com",
                _ => "https://openapi.tuyaeu.com"
            };
        }

        public async Task<TuyaDeviceData?> ObtenerDatosDispositivoAsync()
        {
            try
            {
                // Renovar token si es necesario
                if (string.IsNullOrEmpty(_accessToken) || DateTime.Now >= _tokenExpiry)
                {
                    await ObtenerTokenAsync();
                }

                using var client = new HttpClient();

                string timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds().ToString();
                string path = $"/v1.0/devices/{_deviceId}/status";
                string method = "GET";

                // Calcular hash del body (vacío para GET)
                string bodyHash = CalcularSHA256("");

                // Calcular signature según formato Tuya
                string stringToSign = $"{method}\n{bodyHash}\n\n{path}";
                string signStr = _clientId + _accessToken + timestamp + stringToSign;
                string sign = CalcularHMACSHA256(signStr, _clientSecret);

                string url = $"{_baseUrl}{path}";

                client.DefaultRequestHeaders.Add("client_id", _clientId);
                client.DefaultRequestHeaders.Add("access_token", _accessToken);
                client.DefaultRequestHeaders.Add("sign", sign);
                client.DefaultRequestHeaders.Add("t", timestamp);
                client.DefaultRequestHeaders.Add("sign_method", "HMAC-SHA256");

                var response = await client.GetAsync(url);
                var content = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception($"Error al obtener datos de Tuya: {response.StatusCode} - {content}");
                }

                var jsonDoc = JsonDocument.Parse(content);
                var root = jsonDoc.RootElement;

                if (!root.GetProperty("success").GetBoolean())
                {
                    throw new Exception($"API Tuya devolvió error: {content}");
                }

                var result = root.GetProperty("result");
                var deviceData = new TuyaDeviceData();

                foreach (var item in result.EnumerateArray())
                {
                    string code = item.GetProperty("code").GetString() ?? "";
                    string value = item.GetProperty("value").ToString();

                    // Mapear códigos comunes de sensores de pH y EC
                    switch (code.ToLower())
                    {
                        case "ph":
                        case "ph_value":
                        case "ph_sensor":
                            if (double.TryParse(value, out double ph))
                                deviceData.pH = ph / 100.0; // Dividir por 100
                            break;

                        case "ec":
                        case "ec_value":
                        case "conductivity":
                        case "conductivity_value":
                            if (double.TryParse(value, out double ec))
                                deviceData.EC = ec / 1000.0; // Dividir por 1000
                            break;

                        case "temp":
                        case "temperature":
                        case "temp_current":
                        case "va_temperature":
                            if (double.TryParse(value, out double temp))
                                deviceData.Temperatura = temp / 10.0; // Dividir por 10
                            break;

                        case "orp":
                        case "orp_value":
                        case "redox":
                            if (double.TryParse(value, out double orp))
                                deviceData.RedOx = orp;
                            break;

                        case "water_level":
                        case "level":
                            if (double.TryParse(value, out double nivel))
                                deviceData.Nivel = nivel;
                            break;
                    }
                }

                return deviceData;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al conectar con Tuya: {ex.Message}", ex);
            }
        }

        private async Task ObtenerTokenAsync()
        {
            using var client = new HttpClient();

            string timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds().ToString();
            string path = "/v1.0/token?grant_type=1";
            string method = "GET";

            // Calcular hash del body (vacío para GET)
            string bodyHash = CalcularSHA256("");

            // Calcular signature según formato Tuya para obtener token
            string stringToSign = $"{method}\n{bodyHash}\n\n{path}";
            string signStr = _clientId + timestamp + stringToSign;
            string sign = CalcularHMACSHA256(signStr, _clientSecret);

            string url = $"{_baseUrl}{path}";

            client.DefaultRequestHeaders.Add("client_id", _clientId);
            client.DefaultRequestHeaders.Add("sign", sign);
            client.DefaultRequestHeaders.Add("t", timestamp);
            client.DefaultRequestHeaders.Add("sign_method", "HMAC-SHA256");

            var response = await client.GetAsync(url);
            var content = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Error al obtener token de Tuya: {response.StatusCode} - {content}");
            }

            var jsonDoc = JsonDocument.Parse(content);
            var root = jsonDoc.RootElement;

            if (!root.GetProperty("success").GetBoolean())
            {
                throw new Exception($"API Tuya devolvió error al obtener token: {content}");
            }

            var result = root.GetProperty("result");
            _accessToken = result.GetProperty("access_token").GetString();
            int expiresIn = result.GetProperty("expire_time").GetInt32();
            _tokenExpiry = DateTime.Now.AddSeconds(expiresIn - 60); // Renovar 60 segundos antes
        }

        private string CalcularHMACSHA256(string message, string secret)
        {
            var encoding = new UTF8Encoding();
            byte[] keyByte = encoding.GetBytes(secret);
            byte[] messageBytes = encoding.GetBytes(message);

            using var hmac = new HMACSHA256(keyByte);
            byte[] hashMessage = hmac.ComputeHash(messageBytes);

            return BitConverter.ToString(hashMessage).Replace("-", "").ToUpper();
        }

        private string CalcularSHA256(string input)
        {
            var encoding = new UTF8Encoding();
            byte[] inputBytes = encoding.GetBytes(input);

            using var sha256 = SHA256.Create();
            byte[] hashBytes = sha256.ComputeHash(inputBytes);

            return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
        }

        public async Task<List<(string Codigo, string ValorRaw)>> ObtenerValoresRawAsync()
        {
            if (string.IsNullOrEmpty(_accessToken) || DateTime.Now >= _tokenExpiry)
                await ObtenerTokenAsync();

            using var client = new HttpClient();
            string timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds().ToString();
            string path = $"/v1.0/devices/{_deviceId}/status";
            string bodyHash = CalcularSHA256("");
            string stringToSign = $"GET\n{bodyHash}\n\n{path}";
            string sign = CalcularHMACSHA256(_clientId + _accessToken + timestamp + stringToSign, _clientSecret);

            client.DefaultRequestHeaders.Add("client_id", _clientId);
            client.DefaultRequestHeaders.Add("access_token", _accessToken);
            client.DefaultRequestHeaders.Add("sign", sign);
            client.DefaultRequestHeaders.Add("t", timestamp);
            client.DefaultRequestHeaders.Add("sign_method", "HMAC-SHA256");

            var response = await client.GetAsync($"{_baseUrl}{path}");
            var content = await response.Content.ReadAsStringAsync();
            var root = JsonDocument.Parse(content).RootElement;

            if (!root.GetProperty("success").GetBoolean())
                throw new Exception($"API Tuya error: {content}");

            var lista = new List<(string, string)>();
            foreach (var item in root.GetProperty("result").EnumerateArray())
            {
                string code = item.GetProperty("code").GetString() ?? "";
                string value = item.GetProperty("value").ToString();
                lista.Add((code, value));
            }
            return lista;
        }

        public async Task<List<string>> ObtenerCodigosDispositivoAsync()
        {
            try
            {
                if (string.IsNullOrEmpty(_accessToken) || DateTime.Now >= _tokenExpiry)
                {
                    await ObtenerTokenAsync();
                }

                using var client = new HttpClient();

                string timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds().ToString();
                string path = $"/v1.0/devices/{_deviceId}/status";
                string method = "GET";

                // Calcular hash del body (vacío para GET)
                string bodyHash = CalcularSHA256("");

                // Calcular signature según formato Tuya
                string stringToSign = $"{method}\n{bodyHash}\n\n{path}";
                string signStr = _clientId + _accessToken + timestamp + stringToSign;
                string sign = CalcularHMACSHA256(signStr, _clientSecret);

                string url = $"{_baseUrl}{path}";

                client.DefaultRequestHeaders.Add("client_id", _clientId);
                client.DefaultRequestHeaders.Add("access_token", _accessToken);
                client.DefaultRequestHeaders.Add("sign", sign);
                client.DefaultRequestHeaders.Add("t", timestamp);
                client.DefaultRequestHeaders.Add("sign_method", "HMAC-SHA256");

                var response = await client.GetAsync(url);
                var content = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception($"Error: {response.StatusCode} - {content}");
                }

                var jsonDoc = JsonDocument.Parse(content);
                var root = jsonDoc.RootElement;

                if (!root.GetProperty("success").GetBoolean())
                {
                    throw new Exception($"Error: {content}");
                }

                var result = root.GetProperty("result");
                var codigos = new List<string>();

                foreach (var item in result.EnumerateArray())
                {
                    string code = item.GetProperty("code").GetString() ?? "";
                    string value = item.GetProperty("value").ToString();
                    codigos.Add($"{code} = {value}");
                }

                return codigos;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener códigos: {ex.Message}", ex);
            }
        }
    }

    public class TuyaDeviceData
    {
        public double? pH { get; set; }
        public double? EC { get; set; }
        public double? Temperatura { get; set; }
        public double? Nivel { get; set; }
        public double? RedOx { get; set; }
    }
}
