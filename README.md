<div align="center">

# 🧮 Práctica 6 — Calculadora con Arquitectura MVVM (.NET MAUI)

**Refactorización de calculadora multiplataforma a arquitectura MVVM profesional con `INotifyPropertyChanged`, `RelayCommand`, `CommandParameter` e historial en `ObservableCollection`**

[![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![.NET MAUI](https://img.shields.io/badge/.NET%20MAUI-Multiplatform-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://learn.microsoft.com/dotnet/maui/)
[![C#](https://img.shields.io/badge/C%23-13-239120?style=for-the-badge&logo=csharp&logoColor=white)](https://learn.microsoft.com/dotnet/csharp/)
[![Android](https://img.shields.io/badge/Android-API%2033-3DDC84?style=for-the-badge&logo=android&logoColor=black)](https://developer.android.com/)
[![ITLA](https://img.shields.io/badge/ITLA-Desarrollo%20de%20Software-0A2E6E?style=for-the-badge)](https://itla.edu.do/)

[Arquitectura](#-arquitectura-mvvm) • [Flujo de Comandos](#-flujo-de-cálculo-y-binding) • [Componentes](#-componentes-implementados) • [Estructura](#-estructura-del-proyecto) • [Ejecución](#-instalación-y-ejecución)

</div>

---

## 📋 Descripción

Aplicación móvil desarrollada en **.NET MAUI (.NET 9.0)** para la asignatura **Introducción al Desarrollo de Aplicaciones Móviles (ITLA)**.

Refactoriza la calculadora original (basada en eventos de code-behind) hacia una arquitectura **MVVM** limpia, testeable y reutilizable. Reduce el code-behind (`MainPage.xaml.cs`) de más de 100 líneas a solo 3 líneas, delegando toda la lógica de cálculo, validación e **historial de operaciones *(Bonus)*** al ViewModel mediante **Data Binding**, `RelayCommand` y `CommandParameter`.

---

## 🧭 Arquitectura MVVM

```mermaid
flowchart TD
    V[MainPage.xaml<br/>Display + Botones + CommandParameter + Historial] -->|DataBinding & ICommand| VM[CalculatorViewModel<br/>INotifyPropertyChanged]
    V -.->|Solo InitializeComponent| CB[MainPage.xaml.cs<br/>Code-Behind limpio]
    VM -->|Enlaza acciones| CMD[Helpers/RelayCommand.cs<br/>ICommand]
    VM -->|Registra cálculos Bonus| H[ObservableCollection<br/>Historial de Operaciones]
    VM -->|Usa modelos de cálculo| M[Models/<br/>Estructura de Operación]
```

---

## ⚡ Flujo de Cálculo y Binding

Ciclo de ejecución al presionar dígitos, operadores y el botón igual (`=`):

```mermaid
sequenceDiagram
    actor Usuario
    participant UI as MainPage (XAML)
    participant CMD as RelayCommand (ICommand)
    participant VM as CalculatorViewModel
    participant HIS as ObservableCollection (Historial)

    Usuario->>UI: Presiona botón con CommandParameter ("7", "+", "3", "=")
    UI->>CMD: Execute(parameter)
    CMD->>VM: Invoca método de número / operador / calcular
    VM->>VM: Evalúa operación y actualiza DisplayText
    alt Operación completada (=)
        VM->>HIS: Agrega registro al historial (Bonus)
    end
    VM-->>UI: OnPropertyChanged(nameof(DisplayText))
    UI-->>Usuario: Actualiza pantalla e historial automáticamente
```

---

## 🧩 Componentes Implementados

| Capa | Carpeta / Archivo | Responsabilidad |
| :--- | :--- | :--- |
| **Vista** | `MainPage.xaml` | Interfaz de la calculadora con botones enlazados mediante `Command` y `CommandParameter`, pantalla reactiva y lista de historial. |
| **Code-Behind** | `MainPage.xaml.cs` | Reducido a lo mínimo (solo inicialización de la vista), sin lógica de negocio ni manejadores de eventos `Clicked`. |
| **ViewModel** | `ViewModels/` | Implementa `INotifyPropertyChanged`, gestiona el estado de la pantalla, operaciones aritméticas, limpieza (`C`) y el historial con `ObservableCollection` *(Bonus)*. |
| **Helpers** | `Helpers/RelayCommand.cs` | Implementación reutilizable de `ICommand` con soporte para parámetros (`CommandParameter`). |
| **Modelos** | `Models/` | Representación de operaciones y datos del historial de cálculos. |

---

## 📁 Estructura del Proyecto

```text
CalculadoraMVVM_Practica6_AnderssonBeltre/
├── Helpers/
│   └── RelayCommand.cs         # Implementación de ICommand
├── Models/                     # Modelos de cálculo / historial
├── ViewModels/                 # Lógica de negocio MVVM e historial (ObservableCollection)
├── Platforms/                  # Configuración nativa (Android, iOS, Windows)
├── Resources/                  # Estilos, fuentes, colores e íconos
├── App.xaml / AppShell.xaml    # Configuración global y navegación
├── MainPage.xaml(.cs)          # Vista XAML con Binding + Code-Behind limpio
└── MauiProgram.cs              # Configuración de la aplicación MAUI
```

---

## 🚀 Instalación y Ejecución

### Requisitos
* **Visual Studio 2022** con la carga de trabajo **.NET Multi-platform App UI (.NET MAUI)**.
* **.NET 9.0 SDK**.
* Emulador Android (probado en **Pixel 5 — Android 13.0 / API 33**) o dispositivo físico.

### Pasos
1. Clonar el repositorio:
   ```bash
   git clone [https://github.com/AnderssonBeltreMorillo/CalculadoraMVVM_Practica6_AnderssonBeltre.git](https://github.com/AnderssonBeltreMorillo/CalculadoraMVVM_Practica6_AnderssonBeltre.git)
   cd CalculadoraMVVM_Practica6_AnderssonBeltre
   ```
2. Abrir la solución `.sln` en **Visual Studio 2022**.
3. Restaurar paquetes y recompilar (`Ctrl + Shift + B`).
4. Seleccionar el emulador **Pixel 5 - API 33** y ejecutar con **`F5`**.

---

## 👨‍💻 Autor

**Andersson Hipólito Beltre Morillo** — Matrícula `2021-0853`  
*Instituto Tecnológico de Las Américas (ITLA) • Profesor: Michael Grullon*

[![GitHub](https://img.shields.io/badge/GitHub-AnderssonBeltreMorillo-181717?style=flat-square&logo=github)](https://github.com/AnderssonBeltreMorillo)
[![LinkedIn](https://img.shields.io/badge/LinkedIn-Andersson%20Beltre-0A66C2?style=flat-square&logo=linkedin)](https://www.linkedin.com/in/andersson-hipolito-beltre-morillo-b55212285)