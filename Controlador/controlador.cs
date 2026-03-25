using proyectoRecu.Modelo;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using System.Security.Cryptography;

namespace proyectoRecu.Controlador
{
    public class controlador
    {
        private string rutaBD = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Biblioteca (2).db");

        private SQLiteConnection GetConexion()
        {
            return new SQLiteConnection($"Data Source={rutaBD};Version=3;");
        }

        // ========== LIBROS ==========

        public List<Libro> GetLibros()
        {
            var lista = new List<Libro>();
            using (var conn = GetConexion())
            {
                conn.Open();
                var cmd = new SQLiteCommand("SELECT * FROM Libros", conn);
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new Libro
                    {
                        ID = Convert.ToInt32(reader["ID"]),
                        Titulo = reader["Titulo"].ToString(),
                        Escritor = reader["Escritor"].ToString(),
                        Ano_Edicion = Convert.ToInt32(reader["Ano_Edicion"]),
                        Sinopsis = reader["Sinopsis"].ToString(),
                        Disponible = Convert.ToInt32(reader["Disponible"])
                    });
                }
                reader.Close();
                conn.Close();
            }
            SQLiteConnection.ClearAllPools();
            return lista;
        }

        public Libro GetLibroPorId(int id)
        {
            Libro libro = null;
            using (var conn = GetConexion())
            {
                conn.Open();
                var cmd = new SQLiteCommand("SELECT * FROM Libros WHERE ID = @id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    libro = new Libro
                    {
                        ID = Convert.ToInt32(reader["ID"]),
                        Titulo = reader["Titulo"].ToString(),
                        Escritor = reader["Escritor"].ToString(),
                        Ano_Edicion = Convert.ToInt32(reader["Ano_Edicion"]),
                        Sinopsis = reader["Sinopsis"].ToString(),
                        Disponible = Convert.ToInt32(reader["Disponible"])
                    };
                }
                reader.Close();
                conn.Close();
            }
            SQLiteConnection.ClearAllPools();
            return libro;
        }

        public void InsertarLibro(Libro l)
        {
            using (var conn = GetConexion())
            {
                conn.Open();
                var cmd = new SQLiteCommand(
                    "INSERT INTO Libros (Titulo, Escritor, Ano_Edicion, Sinopsis, Disponible) " +
                    "VALUES (@titulo, @escritor, @anio, @sinopsis, @disponible)", conn);
                cmd.Parameters.AddWithValue("@titulo", l.Titulo);
                cmd.Parameters.AddWithValue("@escritor", l.Escritor);
                cmd.Parameters.AddWithValue("@anio", l.Ano_Edicion);
                cmd.Parameters.AddWithValue("@sinopsis", l.Sinopsis);
                cmd.Parameters.AddWithValue("@disponible", l.Disponible);
                cmd.ExecuteNonQuery();
            }
            SQLiteConnection.ClearAllPools();
        }

        public void ActualizarLibro(Libro l)
        {
            using (var conn = GetConexion())
            {
                conn.Open();
                var cmd = new SQLiteCommand(
                    "UPDATE Libros SET Titulo=@titulo, Escritor=@escritor, " +
                    "Ano_Edicion=@anio, Sinopsis=@sinopsis, Disponible=@disponible WHERE ID=@id", conn);
                cmd.Parameters.AddWithValue("@titulo", l.Titulo);
                cmd.Parameters.AddWithValue("@escritor", l.Escritor);
                cmd.Parameters.AddWithValue("@anio", l.Ano_Edicion);
                cmd.Parameters.AddWithValue("@sinopsis", l.Sinopsis);
                cmd.Parameters.AddWithValue("@disponible", l.Disponible);
                cmd.Parameters.AddWithValue("@id", l.ID);
                cmd.ExecuteNonQuery();
            }
            SQLiteConnection.ClearAllPools();
        }

        public void EliminarLibro(int id)
        {
            SQLiteConnection.ClearAllPools();
            using (var conn = GetConexion())
            {
                conn.Open();
                var cmd = new SQLiteCommand("DELETE FROM Libros WHERE ID = @id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
                conn.Close();
            }
            SQLiteConnection.ClearAllPools();
        }

        public void DevolverLibro(int idPrestamo)
        {
            using (var conn = GetConexion())
            {
                conn.Open();

                // Obtener el ID del libro del préstamo
                var cmdSelect = new SQLiteCommand("SELECT ID_Libro FROM Prestamos WHERE ID = @id", conn);
                cmdSelect.Parameters.AddWithValue("@id", idPrestamo);
                var idLibro = cmdSelect.ExecuteScalar();

                if (idLibro == null)
                {
                    conn.Close();
                    throw new Exception("No se encontró el préstamo.");
                }

                // Marcar el libro como disponible
                var cmdUpdate = new SQLiteCommand("UPDATE Libros SET Disponible = 1 WHERE ID = @idLibro", conn);
                cmdUpdate.Parameters.AddWithValue("@idLibro", idLibro);
                cmdUpdate.ExecuteNonQuery();

                // Eliminar el préstamo
                var cmdDelete = new SQLiteCommand("DELETE FROM Prestamos WHERE ID = @id", conn);
                cmdDelete.Parameters.AddWithValue("@id", idPrestamo);
                cmdDelete.ExecuteNonQuery();

                conn.Close();
            }
            SQLiteConnection.ClearAllPools();
        }

        // ========== USUARIOS ==========

        public List<Usuario> GetUsuarios()
        {
            var lista = new List<Usuario>();
            using (var conn = GetConexion())
            {
                conn.Open();
                var cmd = new SQLiteCommand("SELECT * FROM Usuarios", conn);
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new Usuario
                    {
                        ID = Convert.ToInt32(reader["ID"]),
                        Nombre = reader["Nombre"].ToString(),
                        Apellido_1 = reader["Apellido_1"].ToString(),
                        Apellido_2 = reader["Apellido_2"].ToString(),
                        Telefono = reader["Telefono"].ToString()
                    });
                }
            }
            SQLiteConnection.ClearAllPools();
            return lista;
        }

        public Usuario GetUsuarioPorId(int id)
        {
            using (var conn = GetConexion())
            {
                conn.Open();
                var cmd = new SQLiteCommand("SELECT * FROM Usuarios WHERE ID = @id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new Usuario
                    {
                        ID = Convert.ToInt32(reader["ID"]),
                        Nombre = reader["Nombre"].ToString(),
                        Apellido_1 = reader["Apellido_1"].ToString(),
                        Apellido_2 = reader["Apellido_2"].ToString(),
                        Telefono = reader["Telefono"].ToString()
                    };
                }
            }
            return null;
        }

        public void InsertarUsuario(Usuario u)
        {
            using (var conn = GetConexion())
            {
                conn.Open();
                var cmd = new SQLiteCommand(
                    "INSERT INTO Usuarios (Nombre, Apellido_1, Apellido_2, Telefono) " +
                    "VALUES (@nombre, @apellido1, @apellido2, @telefono)", conn);
                cmd.Parameters.AddWithValue("@nombre", u.Nombre);
                cmd.Parameters.AddWithValue("@apellido1", u.Apellido_1);
                cmd.Parameters.AddWithValue("@apellido2", u.Apellido_2);
                cmd.Parameters.AddWithValue("@telefono", u.Telefono);
                cmd.ExecuteNonQuery();
            }
            SQLiteConnection.ClearAllPools();
        }

        public void ActualizarUsuario(Usuario u)
        {
            using (var conn = GetConexion())
            {
                conn.Open();
                var cmd = new SQLiteCommand(
                    "UPDATE Usuarios SET Nombre=@nombre, Apellido_1=@apellido1, " +
                    "Apellido_2=@apellido2, Telefono=@telefono WHERE ID=@id", conn);
                cmd.Parameters.AddWithValue("@nombre", (object)u.Nombre ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@apellido1", (object)u.Apellido_1 ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@apellido2", (object)u.Apellido_2 ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@telefono", (object)u.Telefono ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@id", u.ID);
                cmd.ExecuteNonQuery();
                conn.Close();
            }
            SQLiteConnection.ClearAllPools();
        }

        public void EliminarUsuario(int id)
        {
            using (var conn = GetConexion())
            {
                conn.Open();
                var cmd = new SQLiteCommand("DELETE FROM Usuarios WHERE ID = @id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
            SQLiteConnection.ClearAllPools();
        }

        // ========== PRESTAMOS ==========

        public List<Prestamo> GetPrestamos()
        {
            var lista = new List<Prestamo>();
            using (var conn = GetConexion())
            {
                conn.Open();
                var cmd = new SQLiteCommand("SELECT * FROM Prestamos", conn);
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new Prestamo
                    {
                        ID = Convert.ToInt32(reader["ID"]),
                        ID_Libro = Convert.ToInt32(reader["ID_Libro"]),
                        ID_Usuario = Convert.ToInt32(reader["ID_Usuario"]),
                        Fecha_Inicio = reader["Fecha_Inicio"].ToString(),
                        Fecha_Fin = reader["Fecha_Fin"].ToString()
                    });
                }
            }
            SQLiteConnection.ClearAllPools();
            return lista;
        }

        public Prestamo GetPrestamoPorId(int id)
        {
            using (var conn = GetConexion())
            {
                conn.Open();
                var cmd = new SQLiteCommand("SELECT * FROM Prestamos WHERE ID = @id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new Prestamo
                    {
                        ID = Convert.ToInt32(reader["ID"]),
                        ID_Libro = Convert.ToInt32(reader["ID_Libro"]),
                        ID_Usuario = Convert.ToInt32(reader["ID_Usuario"]),
                        Fecha_Inicio = reader["Fecha_Inicio"].ToString(),
                        Fecha_Fin = reader["Fecha_Fin"].ToString()
                    };
                }
            }
            return null;
        }

        public void InsertarPrestamo(Prestamo p)
        {
            using (var conn = GetConexion())
            {
                conn.Open();
                var cmd = new SQLiteCommand(
                    "INSERT INTO Prestamos (ID_Libro, ID_Usuario, Fecha_Inicio, Fecha_Fin) " +
                    "VALUES (@idLibro, @idUsuario, @fechaInicio, @fechaFin)", conn);
                cmd.Parameters.AddWithValue("@idLibro", p.ID_Libro);
                cmd.Parameters.AddWithValue("@idUsuario", p.ID_Usuario);
                cmd.Parameters.AddWithValue("@fechaInicio", p.Fecha_Inicio);
                cmd.Parameters.AddWithValue("@fechaFin", p.Fecha_Fin);
                cmd.ExecuteNonQuery();
            }
            SQLiteConnection.ClearAllPools();
        }

        public void ActualizarPrestamo(Prestamo p)
        {
            using (var conn = GetConexion())
            {
                conn.Open();
                var cmd = new SQLiteCommand(
                    "UPDATE Prestamos SET ID_Libro=@idLibro, ID_Usuario=@idUsuario, " +
                    "Fecha_Inicio=@fechaInicio, Fecha_Fin=@fechaFin WHERE ID=@id", conn);
                cmd.Parameters.AddWithValue("@idLibro", p.ID_Libro);
                cmd.Parameters.AddWithValue("@idUsuario", p.ID_Usuario);
                cmd.Parameters.AddWithValue("@fechaInicio", p.Fecha_Inicio);
                cmd.Parameters.AddWithValue("@fechaFin", p.Fecha_Fin);
                cmd.Parameters.AddWithValue("@id", p.ID);
                cmd.ExecuteNonQuery();
            }
            SQLiteConnection.ClearAllPools();
        }

        public void EliminarPrestamo(int id)
        {
            using (var conn = GetConexion())
            {
                conn.Open();
                var cmd = new SQLiteCommand("DELETE FROM Prestamos WHERE ID = @id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
            SQLiteConnection.ClearAllPools();
        }
    }
}