using lgavidiaS5.Models;
using SQLite;
using System;
using System.Collections.Generic;

namespace lgavidiaS5.Clases
{
    public class PersonRepository
    {
        private readonly string ruta;
        private readonly SQLiteConnection conn;

        public string mensaje { get; private set; } = string.Empty;

        public PersonRepository(string path)
        {
            ruta = path ?? throw new ArgumentNullException(nameof(path));
            conn = new SQLiteConnection(ruta);
            conn.CreateTable<Persona>();
        }

        // --------- CREATE ---------
        public void AddNewPerson(string nombre)
        {
            int result = 0;

            try
            {
                if (string.IsNullOrWhiteSpace(nombre))
                    throw new Exception("Nombre requerido");

                Persona persona = new() { Name = nombre.Trim() };
                result = conn.Insert(persona);

                mensaje = $"Dato ingresado. Filas afectadas: {result}. Nombre: {nombre}";
            }
            catch (Exception ex)
            {
                mensaje = $"Error al insertar: {ex.Message}";
            }
        }

        // --------- READ (LISTAR) ---------
        public List<Persona> GetAllPeople()
        {
            try
            {
                return conn.Table<Persona>().ToList();
            }
            catch (Exception ex)
            {
                mensaje = $"Error al listar personas: {ex.Message}";
                return new List<Persona>();
            }
        }

        // --------- DELETE ---------
        public void DeletePerson(int id)
        {
            mensaje = string.Empty;

            if (id <= 0)
            {
                mensaje = "Id inválido para eliminar.";
                return;
            }

            try
            {
                var persona = conn.Find<Persona>(id);
                if (persona == null)
                {
                    mensaje = $"Persona con Id {id} no encontrada.";
                    return;
                }

                var filasAfectadas = conn.Delete(persona);

                if (filasAfectadas > 0)
                    mensaje = $"Persona eliminada correctamente: {persona.Name} (Id: {id})";
                else
                    mensaje = "No se pudo eliminar la persona. Intente nuevamente.";
            }
            catch (Exception ex)
            {
                mensaje = $"Error inesperado al eliminar (Id {id}): {ex.Message}";
            }
        }

        // --------- UPDATE ---------
        public void UpdatePerson(int id, string nuevoNombre)
        {
            mensaje = string.Empty;

            if (id <= 0)
            {
                mensaje = "Id inválido para actualizar.";
                return;
            }

            if (string.IsNullOrWhiteSpace(nuevoNombre))
            {
                mensaje = "El nuevo nombre no puede estar vacío.";
                return;
            }

            nuevoNombre = nuevoNombre.Trim();

            try
            {
                var persona = conn.Find<Persona>(id);
                if (persona == null)
                {
                    mensaje = $"Persona con Id {id} no encontrada.";
                    return;
                }

                if (persona.Name == nuevoNombre)
                {
                    mensaje = "El nuevo nombre es igual al actual. No se realizaron cambios.";
                    return;
                }

                persona.Name = nuevoNombre;
                var filasAfectadas = conn.Update(persona);

                if (filasAfectadas > 0)
                    mensaje = $"Persona actualizada correctamente: {persona.Name} (Id: {id})";
                else
                    mensaje = "No se pudo actualizar la persona. Intente nuevamente.";
            }
            catch (Exception ex)
            {
                mensaje = $"Error inesperado al actualizar (Id {id}): {ex.Message}";
            }
        }
    }
}


