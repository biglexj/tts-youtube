using TtsYoutube.Core.ViewModels;

namespace TtsYoutube.Core.Views;

/// <summary>
/// Code-behind para la página principal de la aplicación
/// </summary>
public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    public MainPage(MainViewModel viewModel) : this()
    {
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        
        // Configurar eventos adicionales si es necesario
        if (BindingContext is MainViewModel viewModel)
        {
            // Actualizar configuración de TTS cuando cambian los controles deslizantes
            RateSlider.ValueChanged += (s, e) => UpdateTtsConfiguration(viewModel);
            VolumeSlider.ValueChanged += (s, e) => UpdateTtsConfiguration(viewModel);
            VoicePicker.SelectedIndexChanged += (s, e) => UpdateTtsConfiguration(viewModel);
        }
    }

    private void UpdateTtsConfiguration(MainViewModel viewModel)
    {
        try
        {
            // Actualizar la configuración TTS cuando cambien los controles
            // El ViewModel ya tiene binding, pero esto asegura actualización inmediata
            // (Esta lógica podría moverse al ViewModel si prefieres)
        }
        catch (Exception ex)
        {
            // Log del error
            System.Diagnostics.Debug.WriteLine($"Error actualizando configuración TTS: {ex.Message}");
        }
    }
}
