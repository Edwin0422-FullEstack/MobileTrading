using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Views;

namespace MobileTrading;

[Activity(Theme = "@style/Maui.SplashTheme",
          MainLauncher = true,
          ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
public class MainActivity : MauiAppCompatActivity
{
    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);

        // Ejecutamos la inmersión total
        HideSystemBars();
    }

    private void HideSystemBars()
    {
        // 1. Soporte para Notch/Cámara en pantalla (Moderno)
        if (OperatingSystem.IsAndroidVersionAtLeast(28)) // Android 9+
        {
            Window!.Attributes!.LayoutInDisplayCutoutMode = LayoutInDisplayCutoutMode.ShortEdges;
        }

        // 2. Ocultar Barras (Lógica Moderna vs Legacy)
        if (OperatingSystem.IsAndroidVersionAtLeast(30)) // Android 11+ (API 30+)
        {
            // ✅ CÓDIGO MODERNO (WindowInsetsController)
            Window!.SetDecorFitsSystemWindows(false);

            var controller = Window.InsetsController;
            if (controller != null)
            {
                // Ocultar barras de estado y navegación
                controller.Hide(WindowInsets.Type.SystemBars());

                // Comportamiento "Sticky": Aparecen al deslizar y se van solas
                // SOLUCIÓN AL ERROR: Casteo explícito a (int)
                controller.SystemBarsBehavior = (int)WindowInsetsControllerBehavior.ShowTransientBarsBySwipe;
            }
        }
        else
        {
            // ⚠️ CÓDIGO LEGACY (Para Android 10 e inferiores)
            // Se mantiene encapsulado aquí por si un usuario usa un móvil viejo.
            // El #pragma silencia la advertencia de "obsoleto" solo en este bloque.
#pragma warning disable CS0618
            var uiOptions = SystemUiFlags.Fullscreen |
                            SystemUiFlags.HideNavigation |
                            SystemUiFlags.ImmersiveSticky |
                            SystemUiFlags.LayoutStable |
                            SystemUiFlags.LayoutHideNavigation |
                            SystemUiFlags.LayoutFullscreen;

            Window!.DecorView.SystemUiVisibility = (StatusBarVisibility)uiOptions;
#pragma warning restore CS0618
        }
    }
}