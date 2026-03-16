using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Hosting;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using Windows.UI;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading.Tasks;
using Windows.Foundation;
using Windows.Foundation.Collections;
using System.Numerics;
using Microsoft.UI;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Preguntas2._0
{
    public sealed partial class MyFlipCardControl : UserControl
    {
        public MyFlipCardControl()
        {
            InitializeComponent();

        }

        public void IniciarGiro()
        {
            // 1. Crear el Storyboard
            Storyboard flipAnimation = new Storyboard();

            // 2. Animación de Rotación (El giro completo de 0 a 180 grados)
            DoubleAnimation rotation = new DoubleAnimation()
            {
                From = 0,
                To = 360,
                Duration = TimeSpan.FromSeconds(0.6),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseInOut } // Movimiento fluido
            };


            Storyboard.SetTarget(rotation, this.CardProjection); // El PlaneProjection en tu XAML
            Storyboard.SetTargetProperty(rotation, "RotationY");

            // 3. Ocultar el frente a los 0.3s (mitad del giro)
            ObjectAnimationUsingKeyFrames frontVisibility = new ObjectAnimationUsingKeyFrames();
            Storyboard.SetTarget(frontVisibility, this.FrontImage);
            Storyboard.SetTargetProperty(frontVisibility, "Visibility");
            frontVisibility.KeyFrames.Add(new DiscreteObjectKeyFrame { KeyTime = TimeSpan.FromSeconds(0.3), Value = Visibility.Collapsed });

            // 4. Mostrar el dorso a los 0.3s
            ObjectAnimationUsingKeyFrames backVisibility = new ObjectAnimationUsingKeyFrames();
            Storyboard.SetTarget(backVisibility, this.BackImage);
            Storyboard.SetTargetProperty(backVisibility, "Visibility");
            backVisibility.KeyFrames.Add(new DiscreteObjectKeyFrame { KeyTime = TimeSpan.FromSeconds(0.3), Value = Visibility.Visible });
            

            // 5. Agregar y ejecutar
            flipAnimation.Children.Add(rotation);
            flipAnimation.Children.Add(frontVisibility);
            flipAnimation.Children.Add(backVisibility);

            flipAnimation.Begin();

            flipAnimation.Completed += (s, e) =>
            {
                // Después de completar el giro, mostrar el texto y la sombra
                TextoRespuesta.Visibility = Visibility.Visible;
                RespuestaShadow.Visibility = Visibility.Visible;
            };
            
        }

        public async Task DesvanecerYCerrar()
        {
            // 1. Crear el Storyboard de desvanecimiento
            Storyboard fadeOut = new Storyboard();

            DoubleAnimation opacityAnim = new DoubleAnimation()
            {
                From = 1.0,
                To = 0.0,
                Duration = TimeSpan.FromMilliseconds(400) // 0.4 segundos
            };

            // Aplicamos la animación al Grid principal (el que contiene todo)
            Storyboard.SetTarget(opacityAnim, this.CardRoot);
            Storyboard.SetTargetProperty(opacityAnim, "Opacity");

            fadeOut.Children.Add(opacityAnim);

            // 2. Ejecutar y esperar a que termine
            TaskCompletionSource<bool> tcs = new TaskCompletionSource<bool>();
            fadeOut.Completed += (s, e) => tcs.SetResult(true);

            fadeOut.Begin();

            await tcs.Task; // Espera hasta que termine la animación
        }

        public void ApplyNeonGlow(UIElement neonButton, Color color)
        {
            // 1. Obtenemos el "Visual" del botón (la capa de renderizado)
            var buttonVisual = ElementCompositionPreview.GetElementVisual(neonButton);
            var compositor = buttonVisual.Compositor;

            // 2. Creamos la sombra de color
            var dropShadow = compositor.CreateDropShadow();

            dropShadow.Color = color; // Color del neón
            dropShadow.BlurRadius = 100;   // Qué tan difuso es el brillo
            dropShadow.Opacity = 0.1f;    // Intensidad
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
    }
}
