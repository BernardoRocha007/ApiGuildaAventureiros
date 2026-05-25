using Npgsql;
namespace ApiGuildaAventureiros.Classes
    
{
    public class MissaoDAO
    {
        private string connString =
           "Host = aws-1-sa-east-1.pooler.supabase.com;Port=6543;Database=postgres;Username=postgres.lqduuusgxyeubnjscefh;Password=1234";
        public async Task<List<Missao>> BuscarAbertasAsync()
        {
            var lista = new List<Missao>();
            using var conn = new NpgsqlConnection(connString);
            await conn.OpenAsync();
            using var cmd = new NpgsqlCommand("SELECT * FROM Missoes WHERE Concluida = FALSE", conn);
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                lista.Add(new Missao
                {
                    Id = reader.GetInt32(0),
                    Titulo = reader.GetString(1),
                    Dificuldade = reader.GetString(2),
                    Recompensa = reader.GetDecimal(3),
                    Concluida = reader.GetBoolean(4)
                });
            }
            return lista;
        }

        public async Task NovaMissaoAsync(Missao m)
        {
            using var conn = new NpgsqlConnection(connString);
            await conn.OpenAsync();
            using var cmd = new NpgsqlCommand(
                "INSERT INTO Missoes (Titulo, Dificuldade, Recompensa) VALUES (@titulo, @dificuldade, @recompensa)", conn);
            cmd.Parameters.AddWithValue("titulo", m.Titulo);
            cmd.Parameters.AddWithValue("dificuldade", m.Dificuldade);
            cmd.Parameters.AddWithValue("recompensa", m.Recompensa);
            await cmd.ExecuteNonQueryAsync();
        }

        public async Task ConcluirMissaoAsync(int id)
        {
            using var conn = new NpgsqlConnection(connString);
            await conn.OpenAsync();
            using var cmd = new NpgsqlCommand(
                "UPDATE Missoes SET Concluida = TRUE WHERE Id = @id", conn);
            cmd.Parameters.AddWithValue("id", id);
            await cmd.ExecuteNonQueryAsync();
        }

    }
}
