using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using Microsoft.UI.Xaml.Shapes;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.ApplicationModel;
using Windows.ApplicationModel.Activation;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Microsoft.Extensions.Configuration;
using Preguntas.Modelos;
using System.Text.Json;
using Preguntas2._0.Models;
using System.Threading.Tasks;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Preguntas2._0
{
    
    /// <summary>
    /// Provides application-specific behavior to supplement the default Application class.
    /// </summary>
    public partial class App : Application
    {
        private Window? _window;
        /// <summary>
        /// Initializes the singleton application object.  This is the first line of authored code
        /// executed, and as such is the logical equivalent of main() or WinMain().
        /// </summary>
        public App()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Invoked when the application is launched.
        /// </summary>
        /// <param name="args">Details about the launch request and process.</param>
        protected override async void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs args)
        {
            List<Categorias> categorias = new List<Categorias>();
            List<Participante> participantes = new List<Participante>();

            // Pregunta primero por savegame.json, si existe, para cargar el estado guardado. Si no, intenta cargar preguntas.json para la configuración inicial.
            // Intentar localizar 'preguntas.json' en varias ubicaciones comunes
            string? jsonPath = null;
            try
            {
                
                // 1) Output / runtime directory
                string baseDir = AppContext.BaseDirectory ?? string.Empty;
                string candidate = System.IO.Path.Combine(baseDir, "preguntas.json");
                if (File.Exists(candidate))
                {
                    jsonPath = candidate;
                }

                // 2) Current working directory
                if (jsonPath == null)
                {
                    candidate = System.IO.Path.Combine(Environment.CurrentDirectory, "preguntas.json");
                    if (File.Exists(candidate)) jsonPath = candidate;
                }

                // 3) If packaged, InstalledLocation
                if (jsonPath == null)
                {
                    try
                    {
                        var installed = Windows.ApplicationModel.Package.Current.InstalledLocation.Path;
                        candidate = System.IO.Path.Combine(installed, "preguntas.json");
                        if (File.Exists(candidate)) jsonPath = candidate;
                    }
                    catch
                    {
                        // ignore - Package may not be available for unpackaged apps
                    }
                }
                
                
            }
            catch
            {
                // ignore probing failures
            }

            if (jsonPath != null)
            {
                try
                {
                    string json = File.ReadAllText(jsonPath);
                    if (!string.IsNullOrWhiteSpace(json))
                    {
                        categorias = JsonSerializer.Deserialize<List<Categorias>>(json) ?? new List<Categorias>();
                    }
                }
                catch
                {
                    // If reading or deserialization fails, leave categorias empty.
                }
            }


            _window = new MainWindow(categorias);
            _window.Activate();
        }
    }
}
