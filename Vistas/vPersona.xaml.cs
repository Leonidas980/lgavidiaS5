using System;
using System.Collections.Generic;
using lgavidiaS5.Models;

namespace lgavidiaS5.Vistas
{
    public partial class vPersona : ContentPage
    {
        public vPersona()
        {
            InitializeComponent();
        }

        // ================== BOTÓN AGREGAR ==================
        private void btnAgregar_Clicked(object sender, EventArgs e)
        {
            lblMensaje.Text = string.Empty;

            App.personRepo.AddNewPerson(txtPersona.Text);
            lblMensaje.Text = App.personRepo.mensaje;

            // Limpiar caja de texto y refrescar lista
            txtPersona.Text = string.Empty;
            listaPersona.ItemsSource = App.personRepo.GetAllPeople();
        }

        // ================== BOTÓN LISTAR ==================
        private void btnListar_Clicked(object sender, EventArgs e)
        {
            lblMensaje.Text = string.Empty;

            List<Persona> person = App.personRepo.GetAllPeople();
            listaPersona.ItemsSource = person;
        }

        // ================== BOTÓN EDITAR ==================
        private async void BtnEditar_Clicked(object sender, EventArgs e)
        {
            // Obtenemos la persona desde el CommandParameter
            if (sender is Button btn && btn.CommandParameter is Persona persona)
            {
                // Pedimos el nuevo nombre
                string nuevoNombre = await DisplayPromptAsync(
                    "Editar persona",
                    $"Nuevo nombre para {persona.Name}:",
                    initialValue: persona.Name,
                    maxLength: 50,
                    keyboard: Keyboard.Text);

                // Si cancela o deja vacío, no hacemos nada
                if (string.IsNullOrWhiteSpace(nuevoNombre))
                    return;

                App.personRepo.UpdatePerson(persona.Id, nuevoNombre);
                lblMensaje.Text = App.personRepo.mensaje;

                // Refrescamos la lista
                listaPersona.ItemsSource = App.personRepo.GetAllPeople();
            }
        }

        // ================== BOTÓN ELIMINAR ==================
        private async void BtnEliminar_Clicked(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.CommandParameter is Persona persona)
            {
                bool confirmar = await DisplayAlert(
                    "Eliminar",
                    $"¿Seguro que deseas eliminar a {persona.Name} (Id: {persona.Id})?",
                    "Sí",
                    "No");

                if (!confirmar)
                    return;

                App.personRepo.DeletePerson(persona.Id);
                lblMensaje.Text = App.personRepo.mensaje;

                // Refrescamos la lista
                listaPersona.ItemsSource = App.personRepo.GetAllPeople();
            }
        }
    }
}
