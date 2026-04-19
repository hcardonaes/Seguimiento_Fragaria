using System;
using Microsoft.Data.Sqlite;

namespace Seguimiento_Fragaria
{
    /// <summary>
    /// Extensión de DatabaseService para persistir ciclos de análisis ET.
    ///
    /// INTEGRACIÓN:
    ///   1. En DatabaseService.InicializarBaseDatos() añade:
    ///      DatabaseServiceET.CrearTablasSiNoExisten(connectionString);
    ///
    ///   2. En Form1, botón "Nuevo ciclo análisis ET":
    ///      var dlg = new FormCicloAnalisis();
    ///      if (dlg.ShowDialog() == DialogResult.OK)
    ///      {
    ///          DatabaseServiceET.GuardarCiclo(connectionString, dlg.Ciclo);
    ///          RegistrarCicloEnGrid(dlg.Ciclo);
    ///      }
    /// </summary>
    public static class DatabaseServiceET
    {
        public static void CrearTablasSiNoExisten(string connectionString)
        {
            using var con = new SqliteConnection(connectionString);
            con.Open();
            using var cmd = con.CreateCommand();
            cmd.CommandText = AnalisisEvapotranspiracion.SqlCrearTabla;
            cmd.ExecuteNonQuery();
        }

        public static void GuardarCiclo(string connectionString, CicloAnalisis ciclo)
        {
            using var con = new SqliteConnection(connectionString);
            con.Open();
            using var cmd = con.CreateCommand();
            cmd.CommandText = $"""
                INSERT INTO {AnalisisEvapotranspiracion.NombreTabla}
                    (FechaInicio, EC_Inicial, pH_Inicial, VolumenRef_L,
                     FechaReposicion, EC_AntesReposicion, pH_AntesReposicion, LitrosRepuestos,
                     FechaFinal, EC_Final, pH_Final, Diagnostico)
                VALUES
                    ($fi, $eci, $phi, $vol,
                     $fr, $eca, $pha, $lts,
                     $ff, $ecf, $phf, $diag);
                """;

            cmd.Parameters.AddWithValue("$fi",   ciclo.FechaInicio.ToString("yyyy-MM-dd HH:mm"));
            cmd.Parameters.AddWithValue("$eci",  ciclo.EC_Inicial);
            cmd.Parameters.AddWithValue("$phi",  ciclo.pH_Inicial);
            cmd.Parameters.AddWithValue("$vol",  ciclo.VolumenRef_L);
            cmd.Parameters.AddWithValue("$fr",   ciclo.FechaReposicion.ToString("yyyy-MM-dd HH:mm"));
            cmd.Parameters.AddWithValue("$eca",  ciclo.EC_AntesReposicion);
            cmd.Parameters.AddWithValue("$pha",  ciclo.pH_AntesReposicion);
            cmd.Parameters.AddWithValue("$lts",  ciclo.LitrosRepuestos);
            cmd.Parameters.AddWithValue("$ff",   ciclo.FechaFinal.ToString("yyyy-MM-dd HH:mm"));
            cmd.Parameters.AddWithValue("$ecf",  ciclo.EC_Final);
            cmd.Parameters.AddWithValue("$phf",  ciclo.pH_Final);
            cmd.Parameters.AddWithValue("$diag", ciclo.Diagnostico);

            cmd.ExecuteNonQuery();
        }

        /// <summary>
        /// Carga todos los ciclos para mostrar en un informe o gráfico.
        /// </summary>
        public static System.Collections.Generic.List<CicloAnalisis> CargarCiclos(string connectionString)
        {
            var lista = new System.Collections.Generic.List<CicloAnalisis>();

            using var con = new SqliteConnection(connectionString);
            con.Open();
            using var cmd = con.CreateCommand();
            cmd.CommandText = $"""
                SELECT FechaInicio, EC_Inicial, pH_Inicial, VolumenRef_L,
                       FechaReposicion, EC_AntesReposicion, pH_AntesReposicion, LitrosRepuestos,
                       FechaFinal, EC_Final, pH_Final
                FROM {AnalisisEvapotranspiracion.NombreTabla}
                ORDER BY FechaInicio DESC;
                """;

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new CicloAnalisis
                {
                    FechaInicio        = DateTime.Parse(reader.GetString(0)),
                    EC_Inicial         = reader.GetDouble(1),
                    pH_Inicial         = reader.GetDouble(2),
                    VolumenRef_L       = reader.GetDouble(3),
                    FechaReposicion    = reader.IsDBNull(4) ? default : DateTime.Parse(reader.GetString(4)),
                    EC_AntesReposicion = reader.IsDBNull(5) ? 0 : reader.GetDouble(5),
                    pH_AntesReposicion = reader.IsDBNull(6) ? 0 : reader.GetDouble(6),
                    LitrosRepuestos    = reader.IsDBNull(7) ? 0 : reader.GetDouble(7),
                    FechaFinal         = reader.IsDBNull(8) ? default : DateTime.Parse(reader.GetString(8)),
                    EC_Final           = reader.IsDBNull(9) ? 0 : reader.GetDouble(9),
                    pH_Final           = reader.IsDBNull(10) ? 0 : reader.GetDouble(10),
                });
            }

            return lista;
        }
    }
}
