using Microsoft.UI;
using Microsoft.UI.Text;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Microsoft.UI.Xaml.Navigation;
using Preguntas.Modelos;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text.Json;
using System.Threading.Tasks;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.Storage;
using Windows.System;
using Windows.UI;
using Windows.UI.Text;
using Windows.Web.Http;
using WinRT.Interop;


// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Preguntas2._0;

/// <summary>
/// An empty window that can be used on its own or navigated to within a Frame.
/// </summary>
public sealed partial class PanelPreguntas : Window
{

    public List<Categorias> _categorias;
    public List<Participante> _participantes;
    public Participante participanteActual;
    public int participanteActualIndex;
    // Colección agrupada para el ListView
    public ObservableCollection<ParticipanteDisplayItem> ParticipantesGrupos { get; set; }


    public List<Participante> _participantesOrden;
    public PanelPreguntas(List<Categorias> categorias, List<Participante> participantes)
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
        _participantes = participantes;

        int index = 0;

        // 1. Crear el Grid principal
        Grid grid = new Grid();

        grid.VerticalAlignment = VerticalAlignment.Top;
        grid.HorizontalAlignment = HorizontalAlignment.Stretch;
        // 2. Definir columnas
        for (int i = 0; i < categorias.Count; i++)
        {
            ColumnDefinition colDef = new ColumnDefinition
            {
                Width = new GridLength(1, GridUnitType.Star)
            };
            grid.ColumnDefinitions.Add(colDef); // ✅ No usar = new ColumnDefinitionCollection()
        }

        foreach (Categorias categoria in categorias)
        {
            Color baseColor = Colors.Red;  // Usar System.Windows.Media.Color
            if (categoria.Color == "Green") baseColor = Colors.MediumSeaGreen;
            else if (categoria.Color == "Turquoise") baseColor = Colors.Turquoise;
            else if (categoria.Color == "LightBlue") baseColor = Colors.LightSkyBlue;
            else if (categoria.Color == "Blue") baseColor = Colors.CornflowerBlue;
            else if (categoria.Color == "Purple") baseColor = Colors.MediumPurple;
            else if (categoria.Color == "Pink") baseColor = Colors.PaleVioletRed;
            else if (categoria.Color == "Red") baseColor = Colors.IndianRed;
            else if (categoria.Color == "Orange") baseColor = Colors.Orange;
            else if (categoria.Color == "Yellow") baseColor = Colors.Gold;


            // 3. Definir filas
            for (int i = 0; i < (categoria.Preguntas.Count / categorias.Count)+1; i++)
            {
                RowDefinition rowDef = new RowDefinition
                {
                    Height = new GridLength(1, GridUnitType.Auto)
                };
                grid.RowDefinitions.Add(rowDef);
            }



            // Crear TextBlock para el título (equivalente a Label)
            TextBlock titulo = new TextBlock();
            titulo.Text = categoria.Nombre;
            titulo.Name = categoria.Nombre;  // Nota: En WPF, Name es para XAML; usa x:Name si es necesario
            titulo.TextAlignment = TextAlignment.Center;
            titulo.TextWrapping = TextWrapping.Wrap;
            titulo.FontFamily = new FontFamily("Century Gothic");
            titulo.FontSize = 20;
            titulo.FontWeight = FontWeights.Bold;
            titulo.Foreground = new SolidColorBrush(Windows.UI.Color.FromArgb(baseColor.A, baseColor.R, baseColor.G, baseColor.B));

            Grid.SetColumn(titulo, index);
            Grid.SetRow(titulo, 0);

            grid.Children.Add(titulo);
            //// Crear TextBlock para la frase (equivalente a Label)
            //TextBlock frase = new TextBlock();
            //frase.Text = categoria.Frase;
            //Canvas.SetLeft(frase, PreguntaPointX);
            //Canvas.SetTop(frase, PreguntaPointYLabel);  // Nota: En el original, Y es el mismo que titulo; ajusta si es un error
            //frase.Width = 150;
            //frase.Height = 150;
            //frase.Name = categoria.Frase;  // Similar nota
            //frase.TextAlignment = TextAlignment.Center;
            //frase.FontFamily = new FontFamily("Century Gothic");
            //frase.FontSize = 8;
            //frase.FontWeight = FontWeights.Bold;
            //MainCanvas.Children.Add(frase);
            int rowIndex = 1; 
            foreach (PreguntaData pregunta in categoria.Preguntas)
            {

                int i = (pregunta.Valor / 50) - 2;

                // Calcula el factor de intensidad (igual que en el original)
                float intensityFactor = 1.0f - (float)i / categoria.Preguntas.Count;

                // Ajusta el color usando el factor de intensidad
                Color adjustedColor = AdjustColorIntensity(baseColor, intensityFactor);

                Button botonPregunta = new Button()
                {
                    Name = categoria.Nombre + ":" + pregunta.Valor,
                    HorizontalAlignment = HorizontalAlignment.Stretch,
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(10,2,10,2),
                    Height = 75,
                    FontSize = 30,
                    Content = pregunta.Valor.ToString(),
                    Background = new SolidColorBrush(Windows.UI.Color.FromArgb(adjustedColor.A, adjustedColor.R, adjustedColor.G, adjustedColor.B)),
                    FontFamily = new FontFamily("Century Gothic"),
                    FontWeight = FontWeights.Bold,
                    Visibility = pregunta.Habilitada ? Visibility.Visible : Visibility.Collapsed,
                    CornerRadius = new CornerRadius(5)
                };

                botonPregunta.Click += Button_Click;
                
                // Configurar Grid para el botón
                Grid.SetColumn(botonPregunta, index);
                Grid.SetRow(botonPregunta, rowIndex);

                grid.Children.Add(botonPregunta);
                rowIndex++;
            }

            index++;
        }
       
        MainGrid.Children.Add(grid);  // Agregar al Canvas (ajusta el nombre si es diferente)

        ParticipantesGrupos = new ObservableCollection<ParticipanteDisplayItem>();
        listView1.ItemsSource = ParticipantesGrupos;
        Ordenar_por_puntaje();


        Random _rand = new Random();
        _participantesOrden = _participantes.OrderBy(_ => _rand.Next()).ToList();

        participanteActualIndex = 0;
        participanteActual = _participantesOrden[participanteActualIndex % _participantesOrden.Count];
        JugadorActual.Text = participanteActual.Nombre;
        SiguienteJugador.Text = _participantesOrden[(participanteActualIndex + 1) % _participantesOrden.Count].Nombre;
    }

    private void Ordenar_por_puntaje()
    {
        ParticipantesGrupos.Clear();

        _participantes = _participantes.OrderByDescending(p => p.Puntaje).ToList();

        int indexParticipante = 0;
        foreach (Participante participante in _participantes)
        {
            string colorHex = ConvertToHex(participante.Color);

            // Nombre del participante (como header)
            ParticipantesGrupos.Add(new ParticipanteDisplayItem
            {
                Titulo = participante.Nombre,
                Valor = (indexParticipante + 1).ToString() + "°",
                ColorHex = colorHex,
                EsTitulo = true
            });

            // Comodines
            foreach (KeyValuePair<string, int> comodin in participante.Comodines)
            {
                ParticipantesGrupos.Add(new ParticipanteDisplayItem
                {
                    Titulo = "  " + comodin.Key,
                    Valor = comodin.Value.ToString(),
                    ColorHex = colorHex,
                    EsTitulo = false
                });
            }

            // Puntaje
            ParticipantesGrupos.Add(new ParticipanteDisplayItem
            {
                Titulo = "  Puntaje",
                Valor = participante.Puntaje.ToString(),
                ColorHex = colorHex,
                EsPuntaje = true
            });

            

            indexParticipante++;
        }

        SaveGameAsync();
    }

    private async Task SaveGameAsync()
    {
        try
        {
            // ✅ PASO 1: Obtener LocalFolder
            StorageFolder localFolder = ApplicationData.Current.LocalFolder;

            // ✅ PASO 2: Crear archivo (SIEMPRE ASYNC)
            StorageFile saveFile = await localFolder.CreateFileAsync(
                "savegame.json",
                CreationCollisionOption.ReplaceExisting);

            // ✅ PASO 3: Crear JSON
            string json = JsonSerializer.Serialize(new
            {
                Categorias = _categorias ?? new List<Categorias>(),
                Participantes = _participantes ?? new List<Participante>(),
                Fecha = DateTime.Now
            }, new JsonSerializerOptions { WriteIndented = true });

            // ✅ PASO 4: ESCRIBIR (SIEMPRE ASYNC)
            await FileIO.WriteTextAsync(saveFile, json);

            System.Diagnostics.Debug.WriteLine("✅ ¡Savegame GUARDADO!");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"❌ Error: {ex.Message}");
        }

    }

    private string ConvertToHex(Color color)
    {
        return $"#{color.R:X2}{color.G:X2}{color.B:X2}";
    }
    private void AgregarBotonPodio()
    {
        //// Verificar si el botón ya existe
        //if (this.FindName("buttonPodio") == null)
        //{
        //    Button buttonPodio = new Button
        //    {
        //        Name = "buttonPodio",
        //        Content = "Podio",
        //        Width = 135,
        //        Height = 26,
        //        HorizontalAlignment = HorizontalAlignment.Right,
        //        VerticalAlignment = Top,
        //        Margin = new Thickness(693, 12, 0, 0)
        //    };
        //    buttonPodio.Click += buttonPodio_Click;

        //    // Agregar al Grid principal (ajusta el nombre según tu layout)
        //    var rootGrid = (Grid)this.Content;
        //    rootGrid.Children.Add(buttonPodio);
        //}
    }


    private void buttonPodio_Click(object sender, RoutedEventArgs e)
    {
        // Tu lógica para el botón Podio
    }

    private async void Button_Click(object sender, RoutedEventArgs e)
    {
        Button button = (sender as Button);
        List<string> CategoriaValor = button.Name.Split(':').ToList();
        PreguntaData preguntaEscogida = _categorias.Find(categoria => categoria.Nombre == CategoriaValor[0]).Preguntas.Find(pregunta => pregunta.Valor.ToString() == CategoriaValor[1]);
        var preguntaObj = _categorias.Find(categoria => categoria.Nombre == CategoriaValor[0]).Preguntas.Find(pregunta => pregunta.Valor.ToString() == CategoriaValor[1]);

        if (preguntaObj != null)
        {
            preguntaObj.Habilitada = false;
        }

        // Ocultar el botón inmediatamente
        button.Content = string.Empty;
        button.Visibility = Visibility.Collapsed;

        // Crear y mostrar la ventana de pregunta
        Pregunta principalPreguntas = new Pregunta(participanteActual, preguntaEscogida.PreguntaPrincipal, preguntaEscogida.Imagen, preguntaEscogida.PosiblesRespuestas, preguntaEscogida.RespuestaCorrecta, preguntaEscogida.Valor, preguntaEscogida.Pista, _participantes);

        await EnviarMensajeTelegram($"{CategoriaValor[0]}:{preguntaEscogida.Valor} -> {preguntaEscogida.RespuestaCorrecta}");

        var tcs = new TaskCompletionSource<bool>();

        //Desactivar temporalmente la ventana principal para evitar que el usuario interactúe con ella mientras la ventana de pregunta está abierta
        // Para ocultar la ventana:
        var hWnd = WinRT.Interop.WindowNative.GetWindowHandle(this);
        var myAppWindow = AppWindow.GetFromWindowId(Microsoft.UI.Win32Interop.GetWindowIdFromWindow(hWnd));
        myAppWindow.Hide(); // ¡Aquí está el método oculto!

        void OnClosed(object s, WindowEventArgs args)
        {
            principalPreguntas.Closed -= OnClosed;
            tcs.TrySetResult(true);
            this.Activate(); // Reactivar la ventana principal cuando se cierre la ventana de pregunta
        }
        principalPreguntas.Title = $"{CategoriaValor[0]} - {preguntaEscogida.Valor} puntos";
        principalPreguntas.Closed += OnClosed;
        principalPreguntas.Activate();

        // Esperar a que la ventana de pregunta se cierre antes de continuar
        await tcs.Task;

        // Actualizar participante con los posibles cambios realizados en la ventana de pregunta
        if (principalPreguntas._participanteActual != null)
        {
            ActualizarParticipante(principalPreguntas._participanteActual);
        }

        Ordenar_por_puntaje();
        SiguienteParticipante();
    }
    public async Task EnviarMensajeTelegram(string Respuesta)
    {
        string token = "8562606157:AAES-X4Mc6O-g_kg9mQgZq3XV4wjr15bbaU";
        string chatId = "729277615";
        string mensaje = Respuesta;

        using var client = new HttpClient();
        var url = new Uri($"https://api.telegram.org/bot{token}/sendMessage?chat_id={chatId}&text={Uri.EscapeDataString(mensaje)}");

        await client.GetAsync(url);
    }

    private void SiguienteParticipante()
    {
        participanteActualIndex += 1;
        participanteActual = _participantesOrden[participanteActualIndex % _participantesOrden.Count];
        JugadorActual.Text = participanteActual.Nombre;
        SiguienteJugador.Text = _participantesOrden[(participanteActualIndex + 1) % _participantesOrden.Count].Nombre;
    }





    // Función auxiliar para ajustar la intensidad del color (implementación básica)
    private Color AdjustColorIntensity(Color color, float intensityFactor)
    {
        // Establece un límite inferior para el factor de intensidad
        float minIntensity = 0.4f; // Puedes ajustar este valor
        intensityFactor = Math.Max(minIntensity, intensityFactor);

        // Ajusta los componentes RGB del color
        int a = 255;
        int red = (int)(color.R * intensityFactor);
        int green = (int)(color.G * intensityFactor);
        int blue = (int)(color.B * intensityFactor);

        // Asegura que los valores RGB estén dentro del rango válido (0-255)
        a = Math.Max(0, Math.Min(255, a));
        red = Math.Max(0, Math.Min(255, red));
        green = Math.Max(0, Math.Min(255, green));
        blue = Math.Max(0, Math.Min(255, blue));

        return Color.FromArgb((byte)a, (byte)red, (byte)green, (byte)blue);
    }

    private void CambiarJugador_Click(object sender, RoutedEventArgs e)
    {
        SiguienteParticipante();
    }

    private async void ModificarJugador_Click(object sender, RoutedEventArgs e)
    {
        ModificarJugador modificarJugadorWindow = new ModificarJugador(_participantes);

        var tcs = new TaskCompletionSource<bool>();

        void OnClosed(object s, WindowEventArgs args)
        {
            // Unsubscribe and complete the task
            modificarJugadorWindow.Closed -= OnClosed;
            tcs.TrySetResult(true);
        }

        modificarJugadorWindow.Closed += OnClosed;
        modificarJugadorWindow.Activate();

        // Wait until the window is closed (preserve UI context so continuation can update UI safely)
        await tcs.Task;

        // After closed, if the window set the selected participant, update it
        if (modificarJugadorWindow._participanteActual != null)
        {
            ActualizarParticipante(modificarJugadorWindow._participanteActual);
            Ordenar_por_puntaje();
        }

    }

    private void ActualizarParticipante(Participante participanteParaActualizar)
    {
        //MOdificar el participante actual en la lista de participantes
        int index = _participantes.FindIndex(p => p.Nombre == participanteParaActualizar.Nombre);
        if (index == -1)
        {
            _participantes.Add(participanteParaActualizar);
        }
        else
        {
            _participantes[index] = participanteParaActualizar;
        }
    }

    private void CambiarJugador_PointerEntered(object sender, PointerRoutedEventArgs e)
    {
        try
        {
            // icono hover (agrega Assets/start-hover.png)
            CambiarJugadorIcon.Source = new BitmapImage(new Uri("ms-appx:///Assets/cambioJugadorFilled.png"));
        }
        catch { }

    }

    private void CambiarJugador_PointerExited(object sender, PointerRoutedEventArgs e)
    {
        try
        {
            // volver al icono normal
            CambiarJugadorIcon.Source = new BitmapImage(new Uri("ms-appx:///Assets/cambioJugadorNormal.png"));
        }
        catch { }

    }

    private void ModificarJugador_PointerEntered(object sender, PointerRoutedEventArgs e)
    {
        try
        {
            // icono hover (agrega Assets/start-hover.png)
            ModificarJugadorIcon.Source = new BitmapImage(new Uri("ms-appx:///Assets/editarJugadorFilled.png"));
        }
        catch { }

    }

    private void ModificarJugador_PointerExited(object sender, PointerRoutedEventArgs e)
    {
        try
        {
            // volver al icono normal
            ModificarJugadorIcon.Source = new BitmapImage(new Uri("ms-appx:///Assets/editarJugadorNormal.png"));
        }
        catch { }

    }
}
