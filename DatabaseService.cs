using Microsoft.Data.Sqlite;
using System.Data;
using System.Windows.Forms;

namespace Seguimiento_Fragaria
{
    public class DatabaseService
    {
        private readonly string _connectionString;

        public DatabaseService(string dbPath = "seguimiento.db")
        {
            _connectionString = $"Data Source={dbPath}";
            InicializarBaseDeDatos();
        }

        // ── Inicialización ────────────────────────────────────────────────

        private void InicializarBaseDeDatos()
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"
                CREATE TABLE IF NOT EXISTS Mediciones (
                    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
                    Tipo        TEXT,
                    Dia         TEXT,
                    pH          REAL,
                    EC          REAL,
                    Temp        REAL,
                    RedOx       REAL,
                    Nivel       REAL,
                    DeltaPH     REAL,
                    DeltaEC     REAL,
                    DeltaNivel  REAL,
                    Diagnostico TEXT
                )";
            command.ExecuteNonQuery();

            // Agregar columnas opcionales para bases de datos existentes
            TryAlter(connection, "ALTER TABLE Mediciones ADD COLUMN Tipo TEXT");
            TryAlter(connection, "ALTER TABLE Mediciones ADD COLUMN Nivel REAL");
            TryAlter(connection, "ALTER TABLE Mediciones ADD COLUMN DeltaNivel REAL");
            TryAlter(connection, "ALTER TABLE Mediciones ADD COLUMN RedOx REAL");

            // Tabla de ciclos de análisis de evapotranspiración
            var cmdCiclos = connection.CreateCommand();
            cmdCiclos.CommandText = AnalisisEvapotranspiracion.SqlCrearTabla;
            cmdCiclos.ExecuteNonQuery();
        }

        private static void TryAlter(SqliteConnection connection, string sql)
        {
            try
            {
                var cmd = connection.CreateCommand();
                cmd.CommandText = sql;
                cmd.ExecuteNonQuery();
            }
            catch
            {
                // La columna ya existe, ignorar
            }
        }

        // ── Operaciones sobre Mediciones ──────────────────────────────────

        public void GuardarDatos(DataGridView dgv)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            using var transaction = connection.BeginTransaction();

            try
            {
                var deleteCmd = connection.CreateCommand();
                deleteCmd.CommandText = "DELETE FROM Mediciones";
                deleteCmd.ExecuteNonQuery();

                foreach (DataGridViewRow row in dgv.Rows)
                {
                    if (row.IsNewRow) continue;

                    var cmd = connection.CreateCommand();
                    cmd.CommandText =
                        "INSERT INTO Mediciones " +
                        "(Tipo, Dia, pH, EC, Temp, RedOx, DeltaPH, DeltaEC, DeltaNivel, Diagnostico) " +
                        "VALUES " +
                        "($tipo, $dia, $ph, $ec, $temp, $redox, $deltaPH, $deltaEC, $deltaNivel, $diagnostico)";

                    cmd.Parameters.AddWithValue("$tipo",        row.Cells["Tipo"]?.Value?.ToString()        ?? "");
                    cmd.Parameters.AddWithValue("$dia",         row.Cells["Dia"]?.Value?.ToString()         ?? "");
                    cmd.Parameters.AddWithValue("$ph",          ParseReal(row.Cells["pH"]?.Value));
                    cmd.Parameters.AddWithValue("$ec",          ParseReal(row.Cells["EC"]?.Value));
                    cmd.Parameters.AddWithValue("$temp",        ParseReal(row.Cells["Temp"]?.Value));
                    cmd.Parameters.AddWithValue("$redox",       ParseReal(row.Cells["RedOx"]?.Value));
                    cmd.Parameters.AddWithValue("$deltaPH",     ParseReal(row.Cells["DeltaPH"]?.Value));
                    cmd.Parameters.AddWithValue("$deltaEC",     ParseReal(row.Cells["DeltaEC"]?.Value));
                    cmd.Parameters.AddWithValue("$deltaNivel",  ParseReal(row.Cells["DeltaNivel"]?.Value));
                    cmd.Parameters.AddWithValue("$diagnostico", row.Cells["Diagnostico"]?.Value?.ToString() ?? "");

                    cmd.ExecuteNonQuery();
                }

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public DataTable CargarDatos()
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = "SELECT * FROM Mediciones ORDER BY Dia DESC";

            var dataTable = new DataTable();
            using var reader = command.ExecuteReader();
            dataTable.Load(reader);
            return dataTable;
        }

        // ── Ciclos de análisis de evapotranspiración ──────────────────────

        public void GuardarCicloAnalisis(CicloAnalisis ciclo)
        {
            DatabaseServiceET.GuardarCiclo(_connectionString, ciclo);
        }

        public System.Collections.Generic.List<CicloAnalisis> CargarCiclosAnalisis()
        {
            return DatabaseServiceET.CargarCiclos(_connectionString);
        }

        // ── Helpers ───────────────────────────────────────────────────────

        private static double ParseReal(object? value)
        {
            if (value == null || value == DBNull.Value) return 0;
            return double.TryParse(
                value.ToString(),
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.CurrentCulture,
                out double result) ? result : 0;
        }
    }
}
