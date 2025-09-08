# TTS YouTube Live Chat

Una aplicación .NET MAUI que captura el chat de transmisiones en vivo de YouTube y lo convierte a voz utilizando el narrador de Windows.

## 📋 Características

- ✅ Captura de chat de YouTube Live en tiempo real
- 🎤 Conversión de texto a voz usando el narrador de Windows
- 🔧 Configuración personalizable de voz, velocidad y volumen
- 🎯 Filtros de mensajes (spam, longitud, tipo de usuario)
- 📱 Interfaz moderna con .NET MAUI
- 🏗️ Arquitectura MVVM limpia y escalable

## 🏗️ Arquitectura del Proyecto

### Estructura de Carpetas

```
Core/
├── Models/           # Modelos de datos
│   ├── ChatMessage.cs    - Representa mensajes del chat
│   └── AppConfig.cs      - Configuración de la aplicación
├── Services/         # Servicios de negocio
│   ├── IYouTubeChatService.cs      - Interfaz para captura de chat
│   ├── YouTubeChatService.cs       - Implementación de captura (simulada)
│   ├── ITextToSpeechService.cs     - Interfaz para TTS
│   └── WindowsTextToSpeechService.cs - Implementación TTS con Windows Speech
├── ViewModels/       # ViewModels para MVVM
│   └── MainViewModel.cs - ViewModel principal
├── Views/           # Vistas XAML
│   ├── MainPage.xaml    - Vista principal
│   └── MainPage.xaml.cs - Code-behind
├── Helpers/         # Utilidades y helpers
│   └── MessageFilterHelper.cs - Filtrado y limpieza de mensajes
└── Main.cs          # Coordinador principal de la aplicación
```

### Componentes Principales

#### 1. **Main.cs** - Coordinador Central
- Inicializa todos los servicios
- Configura la inyección de dependencias
- Gestiona el ciclo de vida de la aplicación

#### 2. **Services** - Lógica de Negocio
- **YouTubeChatService**: Captura mensajes del chat (actualmente simulado)
- **WindowsTextToSpeechService**: Convierte texto a voz usando `System.Speech.Synthesis`

#### 3. **ViewModels** - Capa de Presentación
- **MainViewModel**: Coordina la UI con los servicios, maneja comandos y datos observables

#### 4. **Helpers** - Utilidades
- **MessageFilterHelper**: Filtra spam, limpia texto para TTS, formatea mensajes

## 🚀 Cómo Usar

### Requisitos
- Windows 10/11
- .NET 8 o superior
- Visual Studio 2022 o VS Code con extensión C#

### Instalación
1. Clona el repositorio
2. Abre el proyecto en Visual Studio
3. Restaura los paquetes NuGet
4. Compila y ejecuta

### Uso Básico
1. **Ingresa la URL**: Pega la URL de un YouTube Live en el campo de texto
2. **Inicia Captura**: Haz clic en "Iniciar Captura" para comenzar
3. **Configura TTS**: Ajusta la voz, velocidad y volumen según prefieras
4. **Control de Voz**: Usa los botones para pausar/reanudar/detener la lectura

### Configuración

#### Filtros de Chat
- **FilterSpam**: Filtra mensajes con spam automáticamente
- **OnlyReadSuperChat**: Solo lee mensajes de Super Chat
- **OnlyReadModerators**: Solo lee mensajes de moderadores
- **MinMessageLength/MaxMessageLength**: Controla la longitud de mensajes

#### Configuración TTS
- **TtsVoice**: Voz del narrador (selecciona entre las disponibles)
- **TtsRate**: Velocidad de lectura (-10 a 10)
- **TtsVolume**: Volumen (0 a 100)

## ⚠️ Limitaciones Actuales

### Captura de Chat
La implementación actual usa **datos simulados**. Para uso en producción necesitarás:

1. **YouTube Data API v3**:
   - Obtén una API key de Google Cloud Console
   - Implementa la captura real en `YouTubeChatService.cs`

2. **Web Scraping**:
   - Usa bibliotecas como HtmlAgilityPack
   - Maneja la estructura del chat de YouTube

3. **Bibliotecas Especializadas**:
   - Considera usar `yt-dlp` o `pytchat` (requiere Python)
   - Implementa un wrapper para .NET

## 🔧 Desarrollo

### Comandos de Desarrollo

```bash
# Restaurar dependencias
dotnet restore

# Compilar
dotnet build

# Ejecutar (Windows)
dotnet run --framework net10.0-windows10.0.19041.0

# Limpiar
dotnet clean
```

### Agregar Nuevas Funcionalidades

#### Nuevo Servicio
1. Crear interfaz en `Core/Services/`
2. Implementar la interfaz
3. Registrar en `Main.ConfigureServices()`
4. Inyectar en el ViewModel que lo necesite

#### Nueva Vista
1. Crear XAML en `Core/Views/`
2. Crear ViewModel correspondiente
3. Configurar databinding en XAML
4. Registrar en el sistema de navegación

### Testing
Para agregar tests:
1. Crea proyecto de pruebas unitarias
2. Mock las interfaces de servicios
3. Prueba la lógica del ViewModel
4. Prueba los helpers y filtros

## 📦 Dependencias Principales

- **Microsoft.Maui.Controls**: Framework de UI multiplataforma
- **Microsoft.Extensions.DependencyInjection**: Inyección de dependencias
- **System.Speech**: Text-to-Speech de Windows
- **Newtonsoft.Json**: Serialización JSON (para API de YouTube)

## 🤝 Contribuir

1. Fork el repositorio
2. Crea una rama para tu feature (`git checkout -b feature/AmazingFeature`)
3. Commit tus cambios (`git commit -m 'Add some AmazingFeature'`)
4. Push a la rama (`git push origin feature/AmazingFeature`)
5. Abre un Pull Request

## 📄 Licencia

Este proyecto está bajo la Licencia MIT - ver el archivo [LICENSE](LICENSE) para detalles.

## 🐛 Problemas Conocidos

- La captura de chat actual es simulada
- Solo funciona en Windows (por System.Speech)
- No hay persistencia de configuración
- No hay límite de rate para YouTube API

## 🎯 Roadmap

- [ ] Implementar captura real de YouTube Chat API
- [ ] Agregar soporte para otros idiomas de TTS
- [ ] Implementar persistencia de configuración
- [ ] Agregar filtros avanzados de usuarios
- [ ] Soporte para múltiples streams simultáneos
- [ ] Interfaz web opcional
- [ ] Modo de línea de comandos
