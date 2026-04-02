using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Hosting;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Media.Imaging;
using Microsoft.UI.Xaml.Shapes;
using Preguntas.Modelos;
using Preguntas2._0.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Runtime.Intrinsics.X86;
using System.Threading.Tasks;
using Windows.Foundation;
using Windows.Media.Core;
using Windows.Media.Playback;
using Windows.Storage;
using Windows.UI;
using Windows.UI.Core.AnimationMetrics;
using WinRT.Interop;


// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Preguntas2._0
{
    /// <summary>
    /// An empty window that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class Pregunta : Window
    {
        public Participante _participanteActual;
        public List<Participante> _todosParticipantes;
        public int _valorPregunta;
        public string _respuestaCorrecta;
        public Opciones _opciones;
        public string _pista;
        public string _textoPregunta;
        public TimeSpan _timeleft;
        private DispatcherTimer timer1;
        private MediaPlayerElement mediaPlayerElement;
        private List<ConfetiParticula> particulas = new List<ConfetiParticula>();
        private Random rand = new Random();

        private readonly List<SolidColorBrush> ColoresConfeti = new List<SolidColorBrush>
        {
            new SolidColorBrush(Colors.Gold),
            new SolidColorBrush(Colors.DeepSkyBlue),
            new SolidColorBrush(Colors.Magenta),
            new SolidColorBrush(Colors.LimeGreen),
            new SolidColorBrush(Colors.OrangeRed),
            new SolidColorBrush(Colors.Cyan)
        };


        public Pregunta(Preguntas.Modelos.Participante participanteActual, string preguntaPrincipal, string imagen, Preguntas.Modelos.Opciones posiblesRespuestas, string respuestaCorrecta, int valor, string pista, List<Preguntas.Modelos.Participante> participantes)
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

            _textoPregunta = preguntaPrincipal;

            // Inicializar el timer (equivalente a System.Windows.Forms.Timer)
            timer1 = new DispatcherTimer();
            // Duración total de la pregunta (3 minutos por defecto)
            _timeleft = TimeSpan.FromMinutes(3);
            // Tick cada segundo para actualizar el contador
            timer1.Interval = TimeSpan.FromSeconds(1);
            TimerLabel.Text = _timeleft.ToString(@"mm\:ss");
            timer1.Tick += Timer1_Tick;
            timer1.Stop(); // Detener el timer mientras se carga el video

            // Asumiendo que 'imagen' es una variable string con el nombre del archivo (ej. "video.mp4" o "imagen.jpg")
            // Asumiendo que 'MainGrid' es un Grid en tu XAML donde agregar los controles.
            // Asumiendo que 'PreguntaLabel', 'timer1' y 'BotonMostarOcultarPregunta' existen en XAML.

            if (imagen.EndsWith("4"))  // Caso para video (termina con '4')
            {
                try
                {
                    PreguntaLabel.Text = "";
                    mediaPlayerElement = new MediaPlayerElement();
                    mediaPlayerElement.Name = "mediaPlayerElement1";
                    mediaPlayerElement.Width = 900;
                    mediaPlayerElement.Height = 500;
                    mediaPlayerElement.TabIndex = 18; 
                    mediaPlayerElement.Stretch = Microsoft.UI.Xaml.Media.Stretch.UniformToFill;
                    mediaPlayerElement.AreTransportControlsEnabled = true; 
                    // Opcional: controles visibles 
                    // Crear MediaPlayer y configurar
                    MediaPlayer mediaPlayer = new MediaPlayer(); 
                    mediaPlayer.AutoPlay = false;
                    // Si quieres que inicie automáticamente
                    mediaPlayerElement.SetMediaPlayer(mediaPlayer); 
                     
                    // Asignar el MediaSource al MediaPlayer (no al MediaPlayerElement)
                    mediaPlayer.Source = MediaSource.CreateFromUri(new Uri($"ms-appx:///Imagenes/{imagen}")); 
                    // Agregar al Grid principal
                    Media.Children.Add(mediaPlayerElement);

                    Debug.WriteLine("Video: carga asíncrona iniciada.");
                }
                catch (UnauthorizedAccessException ex)
                {
                    Debug.WriteLine($"Error de acceso: {ex.Message}. Verifica permisos en Package.appxmanifest.");
                    // Muestra un mensaje al usuario
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Error general al cargar video: {ex.Message}");
                    // Muestra un mensaje al usuario
                }
            }
            else  // Caso para imagen
            {
                // Actualizar el label (iniciar el timer más abajo para aplicarse en ambos casos)
                PreguntaLabel.Text = _textoPregunta;

                // Crear Image control para mostrar la imagen
                Image imagenPregunta = new Image();
                imagenPregunta.Width = 1436;
                imagenPregunta.Height = 500;
                imagenPregunta.Stretch = Microsoft.UI.Xaml.Media.Stretch.Uniform;
                imagenPregunta.Name = "ImagenPregunta";
                imagenPregunta.TabIndex = 7;

                // Cargar la imagen desde la ruta relativa
                imagenPregunta.Source = new BitmapImage(new Uri($"ms-appx:///Imagenes/{imagen}"));
                

                // Agregar al Grid principal
                Media.Children.Add(imagenPregunta);
                // Deshabilitar botón (asumiendo que existe en XAML)
                BotonMostarOcultarPregunta.IsEnabled = false;
            }

            // Iniciar el timer una vez que se haya configurado el tiempo y el UI
            timer1.Start();

            OpcionAText.Text = posiblesRespuestas.OpcionA;
            OpcionBText.Text = posiblesRespuestas.OpcionB;
            OpcionCText.Text = posiblesRespuestas.OpcionC;
            OpcionDText.Text = posiblesRespuestas.OpcionD;

            OpcionA.Visibility = Visibility.Collapsed;
            OpcionB.Visibility = Visibility.Collapsed;
            OpcionC.Visibility = Visibility.Collapsed;
            OpcionD.Visibility = Visibility.Collapsed;

            if (valor >= 300)
            {
                BotonSkipPregunta.Visibility = Visibility.Collapsed;
                BotonSkipPreguntaShadow.Visibility = Visibility.Collapsed;
                SkipPreguntaCount.Visibility = Visibility.Collapsed;
                SkipPreguntaGrid.Visibility = Visibility.Collapsed;
            }

            _opciones = posiblesRespuestas;
            _participanteActual = participanteActual;
            _valorPregunta = valor;
            _respuestaCorrecta = respuestaCorrecta;
            _pista = pista;
            _todosParticipantes = participantes;
            Jugador.Text = _participanteActual.Nombre;
            ValorPregunta.Text = _valorPregunta.ToString();

            MostrarPreguntaCount.Value = _participanteActual.Comodines["Ver Opciones"];
            SkipPreguntaCount.Value = _participanteActual.Comodines["Skip Pregunta"];
            CincuentaCincuentaCount.Value = _participanteActual.Comodines["50/50"];
            PistaCount.Value = _participanteActual.Comodines["Pista"];

            if (_participanteActual.Comodines["50/50"] == 0)
            {
                BotonCincuentaCincuenta.IsEnabled = false;
            }
            if (_participanteActual.Comodines["Ver Opciones"] == 0)
            {
                BotonMostrarOpciones.IsEnabled = false;
            }
            if (_participanteActual.Comodines["Skip Pregunta"] == 0)
            {
                BotonSkipPregunta.IsEnabled = false;
            }
            if (_participanteActual.Comodines["Pista"] == 0)
            {
                BotonPista.IsEnabled = false;
            }

            ApplyNeonGlow(BotonRobarPreguntaShadow, Colors.Yellow);
            ApplyNeonGlow(BotonMostrarOpcionesShadow, Colors.Magenta);
            ApplyNeonGlow(BotonSkipPreguntaShadow, Colors.Lime);
            ApplyNeonGlow(BotonCincuentaCincuentaShadow, Colors.Cyan);
            ApplyNeonGlow(BotonPistaShadow, Colors.Orange);
        }

        private void ApplyNeonGlow(UIElement neonButton, Color color)
        {
            // 1. Obtenemos el "Visual" del botón (la capa de renderizado)
            var buttonVisual = ElementCompositionPreview.GetElementVisual(neonButton);
            var compositor = buttonVisual.Compositor;

            // 2. Creamos la sombra de color
            var dropShadow = compositor.CreateDropShadow();

            dropShadow.Color = color; // Color del neón
            dropShadow.BlurRadius = 40;   // Qué tan difuso es el brillo
            dropShadow.Opacity = 0.8f;    // Intensidad
            dropShadow.Offset = new Vector3(0, 0, 0); // Centrado detrás del botón            

            // 3. Creamos un SpriteVisual para sostener la sombra
            var shadowVisual = compositor.CreateSpriteVisual();
            shadowVisual.Shadow = dropShadow;


            // 4. Hacemos que la sombra tenga el mismo tamaño que el botón
            var bindSizeAnimation = compositor.CreateExpressionAnimation("hostVisual.Size");
            bindSizeAnimation.SetReferenceParameter("hostVisual", buttonVisual);
            shadowVisual.StartAnimation("Size", bindSizeAnimation);

            // 5. Insertamos la sombra debajo del contenido del botón
            ElementCompositionPreview.SetElementChildVisual(neonButton, shadowVisual);
        }

        // Equivalente a FormClosing
        private void MainWindow_Closed(object sender, WindowEventArgs e)
        {
            Dispose();
        }

        // Equivalente a Load
        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // Lógica de inicialización aquí
        }

        // Timer Tick
        private async void Timer1_Tick(object sender, object e)
        {
            // Decrement first so the label shows the new time immediately on tick
            if (_timeleft.TotalSeconds > 0)
            {
                _timeleft = _timeleft.Subtract(TimeSpan.FromSeconds(1));
                TimerLabel.Text = _timeleft.ToString(@"mm\:ss");
            }
            else
            {
                timer1.Stop();
                TimerLabel.Text = "00:00";

                var dialog = new ContentDialog
                {
                    Title = "Atención",
                    Content = "Tiempo agotado! Da tu respuesta",
                    CloseButtonText = "Aceptar",
                    XamlRoot = this.Content.XamlRoot
                };

                await dialog.ShowAsync();
            }
        }

        // Placeholders para eventos (implementa la lógica real)
        private void MostrarOpciones_Click(object sender, RoutedEventArgs e) 
        {
            OpcionA.Visibility = Visibility.Visible;
            OpcionB.Visibility = Visibility.Visible;
            OpcionC.Visibility = Visibility.Visible;
            OpcionD.Visibility = Visibility.Visible;

            _participanteActual.Comodines["Ver Opciones"] -= 1;
            MostrarPreguntaCount.Value = _participanteActual.Comodines["Ver Opciones"];
            BotonMostrarOpciones.IsEnabled = false;
            BotonRobarPregunta.IsEnabled = false;
            BotonCincuentaCincuenta.IsEnabled = false;
            BotonPista.IsEnabled = false;

        }
        private void OpcionA_Click(object sender, RoutedEventArgs e) { RespuestaCorrectaSeleccion("A"); }
        private void OpcionB_Click(object sender, RoutedEventArgs e) { RespuestaCorrectaSeleccion("B"); }
        private void OpcionC_Click(object sender, RoutedEventArgs e) { RespuestaCorrectaSeleccion("C"); }
        private void OpcionD_Click(object sender, RoutedEventArgs e) { RespuestaCorrectaSeleccion("D"); }
        private async void RespuestaCorrecta_Click(object sender, RoutedEventArgs e)
        {
            IniciarConfeti();
            _participanteActual.Puntaje += _valorPregunta;
            await MostrarRespuesta();
            Dispose();
            this.Close();
        }

        private async Task MostrarRespuesta()
        {
            await MostrarDialogoGiro();
        }
        private async void RespuestaIncorrecta_Click(object sender, RoutedEventArgs e)
        {
            Dispose();

            await MostrarRespuesta();

            this.Close();
        }

        private async void MostrarRespuesta_Click(object sender, RoutedEventArgs e)
        {
            await MostrarRespuesta();
        }
        private void CincuentaCincuenta_Click(object sender, RoutedEventArgs e) 
        {
            OpcionA.Visibility = Visibility.Visible;
            OpcionB.Visibility = Visibility.Visible;
            OpcionC.Visibility = Visibility.Visible;
            OpcionD.Visibility = Visibility.Visible;


            List<string> respuestasPorQuitar = new List<string>();
            if (_opciones.OpcionA == _respuestaCorrecta)
            {
                respuestasPorQuitar.Add(_opciones.OpcionB);
                respuestasPorQuitar.Add(_opciones.OpcionC);
                respuestasPorQuitar.Add(_opciones.OpcionD);
            }
            else if (_opciones.OpcionB == _respuestaCorrecta)
            {
                respuestasPorQuitar.Add(_opciones.OpcionA);
                respuestasPorQuitar.Add(_opciones.OpcionC);
                respuestasPorQuitar.Add(_opciones.OpcionD);
            }
            else if (_opciones.OpcionC == _respuestaCorrecta)
            {
                respuestasPorQuitar.Add(_opciones.OpcionA);
                respuestasPorQuitar.Add(_opciones.OpcionB);
                respuestasPorQuitar.Add(_opciones.OpcionD);
            }
            else
            {
                respuestasPorQuitar.Add(_opciones.OpcionA);
                respuestasPorQuitar.Add(_opciones.OpcionB);
                respuestasPorQuitar.Add(_opciones.OpcionC);
            }

            Random rnd = new Random();
            respuestasPorQuitar.RemoveAt(rnd.Next(0, 3));

            foreach (string respuestaPorQuitar in respuestasPorQuitar)
            {
                if (_opciones.OpcionA == respuestaPorQuitar)
                {
                    OpcionA.Visibility = Visibility.Collapsed;
                }
                else if (_opciones.OpcionB == respuestaPorQuitar)
                {
                    OpcionB.Visibility = Visibility.Collapsed;
                }
                else if (_opciones.OpcionC == respuestaPorQuitar)
                {
                    OpcionC.Visibility = Visibility.Collapsed;
                }
                else
                {
                    OpcionD.Visibility = Visibility.Collapsed;
                }
            }


            _participanteActual.Comodines["50/50"] -= 1;
            CincuentaCincuentaCount.Value = _participanteActual.Comodines["50/50"];
            BotonCincuentaCincuenta.IsEnabled = false;
            BotonMostrarOpciones.IsEnabled = false;
            BotonRobarPregunta.IsEnabled = false;
            BotonPista.IsEnabled = false;
        }
        private async void SkipPregunta_Click(object sender, RoutedEventArgs e)
        {
            _participanteActual.Comodines["Skip Pregunta"] -= 1;
            _participanteActual.Puntaje += _valorPregunta / 2;
            Dispose();
            await MostrarRespuesta();
            this.Close();
        }
        private void RobarPregunta_Click(object sender, RoutedEventArgs e)
        {
            MostrarDialogoRobarPregunta();

        }
        private async void MostrarDialogoRobarPregunta()
        {
            // Crear el diálogo
            ContentDialog dialog = new ContentDialog
            {
                Title = "Question",
                Content = "Quien quiere robar la pregunta?",
                PrimaryButtonText = "Seleccionar",
                SecondaryButtonText = "Cancel",
                DefaultButton = ContentDialogButton.Primary,
                Background = new SolidColorBrush(Colors.DarkBlue) { Opacity = 0.9 },
                XamlRoot = this.Content.XamlRoot
            };

            // Crear RadioButtons para los participantes
            RadioButtons radioButtons = new RadioButtons();
            foreach (Participante participante in _todosParticipantes.Where(p => p.Nombre != _participanteActual.Nombre && p.Comodines["Robar Pregunta"] > 0))
            {
                RadioButton radioButton = new RadioButton
                {
                    Content = participante.Nombre + " (" + participante.Comodines["Robar Pregunta"] + ")",
                    Tag = participante, // Almacena el participante para fácil acceso
                    FontFamily = new FontFamily("Super Wonder"),
                    FontSize = 40
                };
                radioButtons.Items.Add(radioButton);
            }

            // Si no hay participantes, muestra un mensaje y sale
            if (radioButtons.Items.Count == 0)
            {
                await new ContentDialog
                {
                    Title = "No hay participantes disponibles",
                    Content = "Ningún participante tiene comodines para robar pregunta.",
                    CloseButtonText = "OK",
                    XamlRoot = this.Content.XamlRoot
                }.ShowAsync();
                return;
            }

            // Asignar RadioButtons al contenido del diálogo
            dialog.Content = new StackPanel
            {
                Children =
                {
                    new TextBlock { Text = "Quien quiere robar la pregunta?", Margin = new Thickness(0, 0, 0, 10), FontFamily = new FontFamily("Super Wonder"), FontSize = 40 },
                    radioButtons
                }
            };

            // Mostrar el diálogo y esperar el resultado
            ContentDialogResult result = await dialog.ShowAsync();

            if (result == ContentDialogResult.Primary)
            {
                // Obtener el participante seleccionado
                RadioButton selectedRadio = radioButtons.SelectedItem as RadioButton;
                if (selectedRadio != null)
                {
                    Participante participanteSeleccionado = selectedRadio.Tag as Participante;
                    if (participanteSeleccionado != null)
                    {
                        _participanteActual = participanteSeleccionado;
                        _participanteActual.Comodines["Robar Pregunta"] -= 1;
                        Jugador.Text = _participanteActual.Nombre;
                    }
                }
            }

            // Deshabilitar el botón después de usar
            BotonRobarPregunta.IsEnabled = false;
        }
        private void Pista_Click(object sender, RoutedEventArgs e) 
        {
            TextBlock contentText = new TextBlock()
            {
                Text = _pista == "" ? "No hay pista disponible para esta pregunta." : _pista,
                FontFamily = new FontFamily("Super Wonder"),
                FontSize = 60,
                Foreground = new SolidColorBrush(Colors.White),
                TextWrapping = TextWrapping.Wrap,
                TextAlignment = TextAlignment.Center,
                Margin = new Thickness(20)
            };

            _ = new ContentDialog
            {
                Title = "Pista",
                Content = contentText, 
                Background = new SolidColorBrush(Colors.DarkBlue) { Opacity = 0.9 },
                CloseButtonText = "Cerrar",
                XamlRoot = this.Content.XamlRoot
            }.ShowAsync();

            BotonPista.IsEnabled = false;
            _participanteActual.Comodines["Pista"] -= 1;
            PistaCount.Value = _participanteActual.Comodines["Pista"];
            BotonMostrarOpciones.IsEnabled = false;
        }
        private void MostarOcultarPregunta_Click(object sender, RoutedEventArgs e) 
        {
            if (PreguntaLabel.Text == "")
            {
                PreguntaLabel.Text = _textoPregunta;
                BotonMostarOcultarPregunta.Content = "Ocultar";
                timer1.Start();
            }
            else
            {
                PreguntaLabel.Text = "";
                BotonMostarOcultarPregunta.Content = "Mostrar";
                timer1.Stop();
            }
        }

        private void RespuestaCorrectaSeleccion(string seleccionada)
        {
            if (OpcionA.Content.ToString() == _respuestaCorrecta)
            {
                OpcionA.IsEnabled = true;
                OpcionB.IsEnabled = false;
                OpcionC.IsEnabled = false;
                OpcionD.IsEnabled = false;
                if (seleccionada == "A")
                {
                    IniciarConfeti();
                }
            }
            else if (OpcionB.Content.ToString() == _respuestaCorrecta)
            {
                OpcionA.IsEnabled = false;
                OpcionB.IsEnabled = true;
                OpcionC.IsEnabled = false;
                OpcionD.IsEnabled = false;
                if (seleccionada == "B")
                {
                    IniciarConfeti();
                }
            }
            else if (OpcionC.Content.ToString() == _respuestaCorrecta)
            {
                OpcionA.IsEnabled = false;
                OpcionB.IsEnabled = false;
                OpcionC.IsEnabled = true;
                OpcionD.IsEnabled = false;
                if (seleccionada == "C")
                {
                    IniciarConfeti();
                }
            }
            else
            {
                OpcionA.IsEnabled = false;
                OpcionB.IsEnabled = false;
                OpcionC.IsEnabled = false;
                OpcionD.IsEnabled = true;
                if (seleccionada == "D")
                {
                    IniciarConfeti();
                }
            }

        }

        private void RespuestaIncorrecta_PointerEntered(object sender, PointerRoutedEventArgs e)
        {
            try
            {
                RespuestaIncorrecta.Background = new SolidColorBrush(Colors.Transparent);
                RespuestaIncorrectaBorder.Background = new SolidColorBrush(Colors.Transparent);
                RespuestaIncorrectaStackPanel.Background = new SolidColorBrush(Colors.Transparent);
                // icono hover (agrega Assets/start-hover.png)
                RespuestaIncorrectaIcon.Source = new BitmapImage(new Uri("ms-appx:///Assets/RespuestaIncorrectaFilled96.png"));
            }
            catch { }

        }

        private void RespuestaIncorrecta_PointerExited(object sender, PointerRoutedEventArgs e)
        {
            try
            {
                RespuestaIncorrecta.Background = new SolidColorBrush(Colors.Transparent);
                RespuestaIncorrectaBorder.Background = new SolidColorBrush(Colors.Transparent);
                RespuestaIncorrectaStackPanel.Background = new SolidColorBrush(Colors.Transparent);
                // volver al icono normal
                RespuestaIncorrectaIcon.Source = new BitmapImage(new Uri("ms-appx:///Assets/RespuestaIncorrecta96.png"));
            }
            catch { }

        }

        private void RespuestaCorrecta_PointerEntered(object sender, PointerRoutedEventArgs e)
        {
            try
            {
                RespuestaCorrecta.Background = new SolidColorBrush(Colors.Transparent);
                RespuestaCorrectaBorder.Background = new SolidColorBrush(Colors.Transparent);
                RespuestaCorrectaStackPanel.Background = new SolidColorBrush(Colors.Transparent);
                // icono hover (agrega Assets/start-hover.png)
                RespuestaCorrectaIcon.Source = new BitmapImage(new Uri("ms-appx:///Assets/RespuestaCorrectaFilled96.png"));
            }
            catch { }

        }

        private void RespuestaCorrecta_PointerExited(object sender, PointerRoutedEventArgs e)
        {
            try
            {
                RespuestaCorrecta.Background = new SolidColorBrush(Colors.Transparent);
                RespuestaCorrectaBorder.Background = new SolidColorBrush(Colors.Transparent);
                RespuestaCorrectaStackPanel.Background = new SolidColorBrush(Colors.Transparent);
                // volver al icono normal
                RespuestaCorrectaIcon.Source = new BitmapImage(new Uri("ms-appx:///Assets/RespuestaCorrecta96.png"));
            }
            catch { }

        }

        private void MostrarRespuesta_PointerEntered(object sender, PointerRoutedEventArgs e)
        {
            try
            {
                MostrarRespuestaBorder.Background = new SolidColorBrush(Colors.Transparent);
                BotonMostrarRespuesta.Background = new SolidColorBrush(Colors.Transparent);
                MostrarRespuestaStackPanel.Background = new SolidColorBrush(Colors.Transparent);
                // icono hover (agrega Assets/start-hover.png)
                MostrarRespuestaIcon.Source = new BitmapImage(new Uri("ms-appx:///Assets/MostrarRespuestaFilled96.png"));
            }
            catch { }

        }

        private void MostrarRespuesta_PointerExited(object sender, PointerRoutedEventArgs e)
        {
            try
            {
                MostrarRespuestaBorder.Background = new SolidColorBrush(Colors.Transparent);
                BotonMostrarRespuesta.Background = new SolidColorBrush(Colors.Transparent);
                MostrarRespuestaStackPanel.Background = new SolidColorBrush(Colors.Transparent);
                // volver al icono normal
                MostrarRespuestaIcon.Source = new BitmapImage(new Uri("ms-appx:///Assets/MostrarRespuesta96.png"));
            }
            catch { }

        }

        private Task MostrarDialogoGiro()
        {
            var tarjeta = new MyFlipCardControl();
            tarjeta.TextoRespuesta.Visibility = Visibility.Collapsed;
            tarjeta.RespuestaShadow.Visibility = Visibility.Collapsed;

            tarjeta.TextoRespuesta.Text = _respuestaCorrecta;
            ApplyNeonGlow(tarjeta.RespuestaShadow, Colors.Cyan);

            Popup flipPopup = new Popup()
            {
                XamlRoot = this.Content.XamlRoot,
                Child = tarjeta,
                IsOpen = true
            };

            var bounds = this.Bounds; // tamaño de la ventana
            flipPopup.HorizontalOffset = (bounds.Width - tarjeta.ActualWidth) / 4;
            flipPopup.VerticalOffset = (bounds.Height - tarjeta.ActualHeight) / 5;

            var tcs = new TaskCompletionSource<bool>();


            // Llamamos al giro después de un breve delay para asegurar que el control esté renderizado
            DispatcherQueue.TryEnqueue(async () =>
            {
                try
                {
                    await Task.Delay(1000);
                    tarjeta.IniciarGiro();
                    await Task.Delay(4000);
                    await tarjeta.DesvanecerYCerrar();
                }
                catch
                {
                    // ignore errors in the animation sequence
                }
                finally
                {
                    flipPopup.IsOpen = false;
                    tcs.TrySetResult(true);
                }
            });

            return tcs.Task;
        }

        private void IniciarConfeti()
        {
            for (int i = 0; i < 100; i++)
            {
                var colorAleatorio = ColoresConfeti[rand.Next(ColoresConfeti.Count)];
                //cambia de forma aleatoriamente entre rectángulos y elipses
                if(colorAleatorio != null) {
                    Shape forma = null;  
                    if (rand.Next(2) == 0)
                    {
                        forma = new Ellipse { Width = 10, Height = 10, Fill = colorAleatorio, RenderTransformOrigin = new Point(0.5, 0.5) };
                    }
                    else
                    {
                        forma = new Rectangle { Width = 10, Height = 10, Fill = colorAleatorio, RenderTransformOrigin = new Point(0.5, 0.5) };
                    }

                    ConfettiCanvas.Children.Add(forma);
                    particulas.Add(new ConfetiParticula
                    {
                        Forma = forma,
                        X = rand.NextDouble() * this.Content.ActualSize.X,
                        Y = -10, // Empiezan fuera de la pantalla arriba
                        VelocidadY = rand.NextDouble() * 5 + 2,
                        VelocidadX = rand.NextDouble() * 2 - 1
                    });
                }
            }

            DispatcherTimer timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(16) };
            timer.Tick += (s, e) => {
                foreach (var p in particulas)
                {
                    p.Y += p.VelocidadY;
                    p.X += p.VelocidadX;

                    Canvas.SetLeft(p.Forma, p.X);
                    Canvas.SetTop(p.Forma, p.Y);
                }
            };
            timer.Start();
        }

        
        // Dispose (opcional, para liberar recursos)
        public void Dispose()
        {
            if (timer1 != null)
            {
                timer1.Stop();
                timer1 = null;
            }
            if (mediaPlayerElement is not null)
            {
                if (mediaPlayerElement.MediaPlayer.CanPause)                
                    mediaPlayerElement.MediaPlayer.Pause();
                
            }
        }

    }
}
