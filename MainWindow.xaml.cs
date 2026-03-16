using Microsoft.UI;
using Microsoft.UI.Text;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Hosting;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Media.Imaging;
using Microsoft.UI.Xaml.Navigation;
using Preguntas.Modelos;
using Preguntas2._0.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text.Json;
using System.Threading.Tasks;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.UI;
using Windows.UI.ViewManagement;
using WinRT.Interop;

namespace Preguntas2._0
{
    /// <summary>
    /// An empty window that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainWindow : Window
    {
        private Window? _panelPreugntas;
        private List<Categorias> _categorias;
        private Windows.UI.Color participanteColor1;
        private Windows.UI.Color participanteColor2;
        private Windows.UI.Color participanteColor3;
        private Windows.UI.Color participanteColor4;
        private Windows.UI.Color participanteColor5;
        private Windows.UI.Color participanteColor6;
        // deferred save file prompt path
        private string? _pendingSaveFilePath;
        private Popup inicioPopup;

        public MainWindow(List<Categorias> categorias)
        {
            // 1. Obtener el HWND (identificador de ventana)
            IntPtr hWnd = WindowNative.GetWindowHandle(this);

            // 2. Obtener el WindowId
            Microsoft.UI.WindowId windowId = Microsoft.UI.Win32Interop.GetWindowIdFromWindow(hWnd);

            // 3. Obtener el AppWindow asociado
            AppWindow appWindow = AppWindow.GetFromWindowId(windowId);

            // 4. Cambiar el estado a Maximizado a través del Presenter
            if (appWindow.Presenter is OverlappedPresenter presenter)
            {
                presenter.Maximize();
            }




            InitializeComponent();

            _categorias = categorias;

            // Initialize participant colors and swatches
            participanteColor1 = Colors.Green;
            participanteColor2 = Colors.MediumBlue;
            participanteColor3 = Colors.Purple;
            participanteColor4 = Colors.Firebrick;
            participanteColor5 = Colors.MediumVioletRed;
            participanteColor6 = Colors.DarkSeaGreen;

            Participante1Swatch.Fill = new SolidColorBrush(participanteColor1);
            Participante2Swatch.Fill = new SolidColorBrush(participanteColor2);
            Participante3Swatch.Fill = new SolidColorBrush(participanteColor3);
            Participante4Swatch.Fill = new SolidColorBrush(participanteColor4);
            Participante5Swatch.Fill = new SolidColorBrush(participanteColor5);
            Participante6Swatch.Fill = new SolidColorBrush(participanteColor6);


            // If a savegame exists we defer asking the user until the Window is activated
            string saveFilePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "savegame.json");
            if (File.Exists(saveFilePath))
            {
                _pendingSaveFilePath = saveFilePath;
                // Show dialog after the window has a XamlRoot (on first activation)
                this.Activated += OnActivated_ShowSaveDialog;
            }



        }
        // Evento KeyDown personalizado (SIN tooltip)
        private void Grid_KeyDown(object sender, Microsoft.UI.Xaml.Input.KeyRoutedEventArgs e)
        {
            if (e.Key == Windows.System.VirtualKey.Space)
            {
                ManejarInicio();
                e.Handled = true;
            }
        }

        private async void ManejarInicio()
        {
            // 1. Esperamos a que todo se cargue (puedes hacer llamadas a API aquí)
            await Task.Delay(1000);

            // 2. Animación opcional de salida (Fade out)
            // Si no quieres complicarte, solo cámbialo a Collapsed
            OcultarConEfecto();
        }

        private void OcultarConEfecto()
        {
            Storyboard fadeOut = new Storyboard();
            DoubleAnimation anim = new DoubleAnimation()
            {
                From = 1.0,
                To = 0.0,
                Duration = TimeSpan.FromMilliseconds(500)
            };

            Storyboard.SetTarget(anim, SplashOverlay);
            Storyboard.SetTargetProperty(anim, "Opacity");

            fadeOut.Children.Add(anim);
            fadeOut.Completed += (s, e) => SplashOverlay.Visibility = Visibility.Collapsed;
            fadeOut.Begin();
        }

        private async void OnActivated_ShowSaveDialog(object? sender, WindowActivatedEventArgs e)
        {
            // Unsubscribe so it only runs once
            this.Activated -= OnActivated_ShowSaveDialog;

            if (string.IsNullOrEmpty(_pendingSaveFilePath)) return;

            try
            {
                var contentDialog = new ContentDialog
                {
                    Title = "Cargar juego guardado",
                    Content = "Se encontró un juego guardado. ¿Deseas cargarlo?",
                    PrimaryButtonText = "Sí",
                    CloseButtonText = "No",
                    XamlRoot = (this.Content as FrameworkElement)?.XamlRoot
                };

                var result = await contentDialog.ShowAsync();
                if (result == ContentDialogResult.Primary)
                {
                    try
                    {
                        string saveJson = File.ReadAllText(_pendingSaveFilePath);
                        var saved = JsonSerializer.Deserialize<SavedGame>(saveJson);
                        if (saved != null)
                        {
                            var panel = new PanelPreguntas(saved.Categorias ?? new List<Categorias>(), saved.Participantes ?? new List<Participante>());
                            panel.Activate();
                            this.Close();
                        }
                    }
                    catch { }
                }
            }
            catch { }
            finally
            {
                _pendingSaveFilePath = null;
            }
        }

        private async void IniciarJuego_Click(object sender, RoutedEventArgs e)
        {
            List<Participante> participantes = new List<Participante>();

            if (Participante1.Text.Length > 0)
            {
                participantes.Add(new Participante() { Nombre = Participante1.Text, Color = participanteColor1 });
            }
            if (Participante2.Text.Length > 0)
            {
                participantes.Add(new Participante() { Nombre = Participante2.Text, Color = participanteColor2 });
            }
            if (Participante3.Text.Length > 0)
            {
                participantes.Add(new Participante() { Nombre = Participante3.Text, Color = participanteColor3 });
            }
            if (Participante4.Text.Length > 0)
            {
                participantes.Add(new Participante() { Nombre = Participante4.Text, Color = participanteColor4 });
            }
            if (Participante5.Text.Length > 0)
            {
                participantes.Add(new Participante() { Nombre = Participante5.Text, Color = participanteColor5 });
            }
            if (Participante6.Text.Length > 0)
            {
                participantes.Add(new Participante() { Nombre = Participante6.Text, Color = participanteColor6 });
            }



            if (Participante1.Text.Length == 0 && Participante2.Text.Length == 0 && Participante3.Text.Length == 0 && Participante4.Text.Length == 0 && Participante5.Text.Length == 0)
            {
                var dialog = new ContentDialog
                {
                    Title = "Atención",
                    Content = "Debe haber al menos un jugador",
                    CloseButtonText = "Aceptar",
                    XamlRoot = this.Content.XamlRoot
                };

                await dialog.ShowAsync();
                return;
            }
            else
            {
                _panelPreugntas = new PanelPreguntas(_categorias, participantes);
                _panelPreugntas.Activate();
                this.Close();
            }
        }

        private void IniciarJuego_PointerEntered(object sender, PointerRoutedEventArgs e)
        {
            try
            {
                // icono hover (agrega Assets/start-hover.png)
                StartIcon.Source = new BitmapImage(new Uri("ms-appx:///Assets/start-hover.png"));
            }
            catch { }

        }

        private void IniciarJuego_PointerExited(object sender, PointerRoutedEventArgs e)
        {
            try
            {
                // volver al icono normal
                StartIcon.Source = new BitmapImage(new Uri("ms-appx:///Assets/start.png"));
            }
            catch { }

        }

        private async void OpenColorPicker_Click(object sender, RoutedEventArgs e)
        {
            if (!(sender is Button btn) || !int.TryParse(btn.Tag?.ToString(), out int index))
                return;

            var cp = new ColorPicker { IsColorSliderVisible = true, IsColorChannelTextInputVisible = true };
            switch (index)
            {
                case 1: cp.Color = participanteColor1; break;
                case 2: cp.Color = participanteColor2; break;
                case 3: cp.Color = participanteColor3; break;
                case 4: cp.Color = participanteColor4; break;
                case 5: cp.Color = participanteColor5; break;
                case 6: cp.Color = participanteColor6; break;
            }

            var panel = new StackPanel { Padding = new Thickness(8) };
            panel.Children.Add(cp);

            var dialog = new ContentDialog
            {
                Title = "Seleccionar color",
                Content = panel,
                PrimaryButtonText = "Aceptar",
                CloseButtonText = "Cancelar",
                XamlRoot = this.Content.XamlRoot
            };

            var result = await dialog.ShowAsync();
            if (result == ContentDialogResult.Primary)
            {
                var selected = cp.Color;
                switch (index)
                {
                    case 1:
                        participanteColor1 = selected;
                        Participante1Swatch.Fill = new SolidColorBrush(selected);
                        if (Participante1.Text != "")
                            Participante1Stack.Background = new SolidColorBrush(selected);
                        break;
                    case 2:
                        participanteColor2 = selected;
                        Participante2Swatch.Fill = new SolidColorBrush(selected);
                        if (Participante2.Text != "")
                            Participante2Stack.Background = new SolidColorBrush(selected);
                        break;
                    case 3:
                        participanteColor3 = selected;
                        Participante3Swatch.Fill = new SolidColorBrush(selected);
                        if (Participante3.Text != "")
                            Participante3Stack.Background = new SolidColorBrush(selected);
                        break;
                    case 4:
                        participanteColor4 = selected;
                        Participante4Swatch.Fill = new SolidColorBrush(selected);
                        if (Participante4.Text != "")
                            Participante4Stack.Background = new SolidColorBrush(selected);
                        break;
                    case 5:
                        participanteColor5 = selected;
                        Participante5Swatch.Fill = new SolidColorBrush(selected);
                        if (Participante5.Text != "")
                            Participante5Stack.Background = new SolidColorBrush(selected);
                        break;
                    case 6:
                        participanteColor6 = selected;
                        Participante6Swatch.Fill = new SolidColorBrush(selected);
                        if (Participante5.Text != "")
                            Participante6Stack.Background = new SolidColorBrush(selected);
                        break;
                }
            }
        }

        private void Participate_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (sender is not TextBox tb) return;

            if (!int.TryParse(tb.Tag?.ToString(), out int index)) return;

            bool hasText = !string.IsNullOrWhiteSpace(tb.Text);

            SolidColorBrush? brush = null;
            if (hasText)
            {
                brush = index switch
                {
                    1 => new SolidColorBrush(participanteColor1),
                    2 => new SolidColorBrush(participanteColor2),
                    3 => new SolidColorBrush(participanteColor3),
                    4 => new SolidColorBrush(participanteColor4),
                    5 => new SolidColorBrush(participanteColor5),
                    6 => new SolidColorBrush(participanteColor6),
                    _ => null
                };
            }

            switch (index)
            {
                case 1:
                    Participante1Stack.Background = brush ?? new SolidColorBrush(Colors.Transparent);
                    break;
                case 2:
                    Participante2Stack.Background = brush ?? new SolidColorBrush(Colors.Transparent);
                    break;
                case 3:
                    Participante3Stack.Background = brush ?? new SolidColorBrush(Colors.Transparent);
                    break;
                case 4:
                    Participante4Stack.Background = brush ?? new SolidColorBrush(Colors.Transparent);
                    break;
                case 5:
                    Participante5Stack.Background = brush ?? new SolidColorBrush(Colors.Transparent);
                    break;
                case 6:
                    Participante6Stack.Background = brush ?? new SolidColorBrush(Colors.Transparent);
                    break;
            }
        }

        private void Participante1ColorPicker_ColorChanged(ColorPicker sender, ColorChangedEventArgs args)
        {
            Participante1Swatch.Fill = new SolidColorBrush(args.NewColor);
            if (Participante1.Text != "")
                Participante1Stack.Background = new SolidColorBrush(args.NewColor);
        }
        private void Participante2ColorPicker_ColorChanged(ColorPicker sender, ColorChangedEventArgs args)
        {
            Participante2Swatch.Fill = new SolidColorBrush(args.NewColor);
            if (Participante2.Text != "")
                Participante2Stack.Background = new SolidColorBrush(args.NewColor);
        }
        private void Participante3ColorPicker_ColorChanged(ColorPicker sender, ColorChangedEventArgs args)
        {
            Participante3Swatch.Fill = new SolidColorBrush(args.NewColor);
            if (Participante3.Text != "")
                Participante3Stack.Background = new SolidColorBrush(args.NewColor);
        }
        private void Participante4ColorPicker_ColorChanged(ColorPicker sender, ColorChangedEventArgs args)
        {
            Participante4Swatch.Fill = new SolidColorBrush(args.NewColor);
            if (Participante4.Text != "")
                Participante4Stack.Background = new SolidColorBrush(args.NewColor);
        }
        private void Participante5ColorPicker_ColorChanged(ColorPicker sender, ColorChangedEventArgs args)
        {
            Participante5Swatch.Fill = new SolidColorBrush(args.NewColor);
            if (Participante5.Text != "")
                Participante5Stack.Background = new SolidColorBrush(args.NewColor);
        }
        private void Participante6ColorPicker_ColorChanged(ColorPicker sender, ColorChangedEventArgs args)
        {
            Participante6Swatch.Fill = new SolidColorBrush(args.NewColor);
            if (Participante6.Text != "")
                Participante6Stack.Background = new SolidColorBrush(args.NewColor);
        }

    }


}
