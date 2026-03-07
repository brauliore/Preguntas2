using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using Preguntas.Modelos;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.Graphics;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Preguntas2._0
{
    /// <summary>
    /// An empty window that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class ModificarJugador : Window
    {
        internal List<Participante> _participantes;
        internal Participante _participanteActual;
        public ModificarJugador(List<Participante> participantes)
        {
            InitializeComponent();

            // ✅ Obtener ventana nativa
            IntPtr hwnd = WinRT.Interop.WindowNative.GetWindowHandle(this);

            // ✅ Obtener ventana de Win32
            WindowId windowId = Win32Interop.GetWindowIdFromWindow(hwnd);

            // ✅ Obtener controlador de ventana
            AppWindow appWindow = AppWindow.GetFromWindowId(windowId);

            // ✅ Cambiar tamaño y posición
            appWindow.Resize(new SizeInt32(390, 530));
            appWindow.Move(new PointInt32(100, 100));

            _participantes = participantes;
            comboBox1.ItemsSource = _participantes;
            comboBox1.DisplayMemberPath = "Nombre"; // Assuming 'Nombre' is the property to display
        }


        private void myComboBox_SelectionChanged(object sender, RoutedEventArgs e)
        {
            // Get the selected item
            if (comboBox1.SelectedItem != null)
            {
                _participanteActual = (Participante)comboBox1.SelectedItem;
                NombreJugador.Text = _participanteActual.Nombre;
                Puntaje.Text = _participanteActual.Puntaje.ToString();
                Comodin5050.Text = _participanteActual.Comodines["50/50"].ToString();
                ComdinVerOpciones.Text = _participanteActual.Comodines["Ver Opciones"].ToString();
                ComodinSkipPregunta.Text = _participanteActual.Comodines["Skip Pregunta"].ToString();
                ComodinRobarPregunta.Text = _participanteActual.Comodines["Robar Pregunta"].ToString();
                ComodinPista.Text = _participanteActual.Comodines["Pista"].ToString();
            }
        }

        public Color GetForgground(bool EsTitulo)
        {
            return EsTitulo ? Color.Green : Color.Red;
        }

        private async void GuardarCambios_Click(object sender, RoutedEventArgs e)
        {
            if (_participanteActual == null)
            {
                return;
            }

            // Recolectar los valores nuevos (como texto) para comparar
            string nuevoNombre = NombreJugador.Text ?? string.Empty;
            string nuevoPuntajeText = Puntaje.Text ?? string.Empty;
            string nuevo5050Text = Comodin5050.Text ?? string.Empty;
            string nuevoVerOpcionesText = ComdinVerOpciones.Text ?? string.Empty;
            string nuevoSkipText = ComodinSkipPregunta.Text ?? string.Empty;
            string nuevoRobarText = ComodinRobarPregunta.Text ?? string.Empty;
            string nuevoPistaText = ComodinPista.Text ?? string.Empty;

            var cambios = new List<string>();

            if (_participanteActual.Nombre != nuevoNombre)
                cambios.Add($"Nombre: '{_participanteActual.Nombre}' → '{nuevoNombre}'");

            if (_participanteActual.Puntaje.ToString() != nuevoPuntajeText)
                cambios.Add($"Puntaje: '{_participanteActual.Puntaje}' → '{nuevoPuntajeText}'");

            if (_participanteActual.Comodines["50/50"].ToString() != nuevo5050Text)
                cambios.Add($"50/50: '{_participanteActual.Comodines["50/50"]}' → '{nuevo5050Text}'");

            if (_participanteActual.Comodines["Ver Opciones"].ToString() != nuevoVerOpcionesText)
                cambios.Add($"Ver Opciones: '{_participanteActual.Comodines["Ver Opciones"]}' → '{nuevoVerOpcionesText}'");

            if (_participanteActual.Comodines["Skip Pregunta"].ToString() != nuevoSkipText)
                cambios.Add($"Skip Pregunta: '{_participanteActual.Comodines["Skip Pregunta"]}' → '{nuevoSkipText}'");

            if (_participanteActual.Comodines["Robar Pregunta"].ToString() != nuevoRobarText)
                cambios.Add($"Robar Pregunta: '{_participanteActual.Comodines["Robar Pregunta"]}' → '{nuevoRobarText}'");

            if (_participanteActual.Comodines["Pista"].ToString() != nuevoPistaText)
                cambios.Add($"Pista: '{_participanteActual.Comodines["Pista"]}' → '{nuevoPistaText}'");

            // Preparar diálogo de confirmación
            var xamlRoot = (this.Content as FrameworkElement)?.XamlRoot;

            if (cambios.Count == 0)
            {
                var noCambios = new ContentDialog
                {
                    Title = "Sin cambios",
                    Content = "No se detectaron cambios.",
                    CloseButtonText = "Aceptar",
                };
                if (xamlRoot != null) noCambios.XamlRoot = xamlRoot;
                await noCambios.ShowAsync();
                this.Close();
                return;
            }

            var panel = new StackPanel();
            foreach (var c in cambios)
            {
                panel.Children.Add(new TextBlock { Text = c, TextWrapping = TextWrapping.Wrap });
            }

            var confirm = new ContentDialog
            {
                Title = "Confirmar cambios",
                Content = panel,
                PrimaryButtonText = "Aceptar",
                CloseButtonText = "Cancelar",
            };
            if (xamlRoot != null) confirm.XamlRoot = xamlRoot;

            var result = await confirm.ShowAsync();
            if (result != ContentDialogResult.Primary)
            {
                // Usuario canceló
                return;
            }

            // Aplicar cambios (validar parseos)
            if (!int.TryParse(nuevoPuntajeText, out int nuevoPuntaje))
            {
                var err = new ContentDialog { Title = "Error", Content = "Puntaje no es un número válido.", CloseButtonText = "Aceptar" };
                if (xamlRoot != null) err.XamlRoot = xamlRoot;
                await err.ShowAsync();
                return;
            }

            if (!int.TryParse(nuevo5050Text, out int nuevo5050))
            {
                var err = new ContentDialog { Title = "Error", Content = "50/50 no es un número válido.", CloseButtonText = "Aceptar" };
                if (xamlRoot != null) err.XamlRoot = xamlRoot;
                await err.ShowAsync();
                return;
            }
            if (!int.TryParse(nuevoVerOpcionesText, out int nuevoVerOpciones))
            {
                var err = new ContentDialog { Title = "Error", Content = "Ver Opciones no es un número válido.", CloseButtonText = "Aceptar" };
                if (xamlRoot != null) err.XamlRoot = xamlRoot;
                await err.ShowAsync();
                return;
            }
            if (!int.TryParse(nuevoSkipText, out int nuevoSkip))
            {
                var err = new ContentDialog { Title = "Error", Content = "Skip Pregunta no es un número válido.", CloseButtonText = "Aceptar" };
                if (xamlRoot != null) err.XamlRoot = xamlRoot;
                await err.ShowAsync();
                return;
            }
            if (!int.TryParse(nuevoRobarText, out int nuevoRobar))
            {
                var err = new ContentDialog { Title = "Error", Content = "Robar Pregunta no es un número válido.", CloseButtonText = "Aceptar" };
                if (xamlRoot != null) err.XamlRoot = xamlRoot;
                await err.ShowAsync();
                return;
            }
            if (!int.TryParse(nuevoPistaText, out int nuevoPista))
            {
                var err = new ContentDialog { Title = "Error", Content = "Pista no es un número válido.", CloseButtonText = "Aceptar" };
                if (xamlRoot != null) err.XamlRoot = xamlRoot;
                await err.ShowAsync();
                return;
            }

            // Guardar
            _participanteActual.Nombre = nuevoNombre;
            _participanteActual.Puntaje = nuevoPuntaje;
            _participanteActual.Comodines["50/50"] = nuevo5050;
            _participanteActual.Comodines["Ver Opciones"] = nuevoVerOpciones;
            _participanteActual.Comodines["Skip Pregunta"] = nuevoSkip;
            _participanteActual.Comodines["Robar Pregunta"] = nuevoRobar;
            _participanteActual.Comodines["Pista"] = nuevoPista;

            // Opcional: refrescar el ComboBox
            comboBox1.ItemsSource = null;
            comboBox1.ItemsSource = _participantes;
            comboBox1.SelectedItem = _participanteActual;

            var success = new ContentDialog { Title = "Éxito", Content = "Cambios guardados correctamente.", CloseButtonText = "Aceptar" };
            if (xamlRoot != null) success.XamlRoot = xamlRoot;
            await success.ShowAsync();

            // Cerrar la ventana de modificación después de guardar
            // Esto disparará el evento Closed que espera PanelPreguntas
            this.Close();
        }

    }

    
}
