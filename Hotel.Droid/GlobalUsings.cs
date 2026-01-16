// Global using directives to resolve ambiguity between Android and MAUI types
// Prefer Android types for this Android-native project

// MAUI Essentials namespaces (replaces Xamarin.Essentials)
global using Microsoft.Maui.ApplicationModel;
global using Microsoft.Maui.ApplicationModel.DataTransfer;
global using Microsoft.Maui.Devices;
global using Microsoft.Maui.Devices.Sensors;
global using Microsoft.Maui.Networking;
global using Microsoft.Maui.Storage;

global using View = Android.Views.View;
global using Button = Android.Widget.Button;
global using ProgressBar = Android.Widget.ProgressBar;
global using RadioButton = Android.Widget.RadioButton;
global using Switch = Android.Widget.Switch;
global using SearchView = Android.Widget.SearchView;
global using ListView = Android.Widget.ListView;
global using CheckBox = Android.Widget.CheckBox;
global using DatePicker = Android.Widget.DatePicker;
global using TimePicker = Android.Widget.TimePicker;
global using Spinner = Android.Widget.Spinner;
global using ImageView = Android.Widget.ImageView;
global using TextView = Android.Widget.TextView;
global using EditText = Android.Widget.EditText;
global using SeekBar = Android.Widget.SeekBar;
global using ScrollView = Android.Widget.ScrollView;
global using WebView = Android.Webkit.WebView;
global using Location = Android.Locations.Location;
global using Application = Android.App.Application;
global using Color = Android.Graphics.Color;
global using Point = Android.Graphics.Point;
global using Rect = Android.Graphics.Rect;
global using Path = Android.Graphics.Path;
global using Font = Android.Graphics.Typeface;
global using ImageButton = Android.Widget.ImageButton;
global using Grid = Android.Widget.GridLayout;
global using Frame = Android.Widget.FrameLayout;
global using Paint = Android.Graphics.Paint;
global using IContainer = Autofac.IContainer;
global using TextAlignment = Android.Views.TextAlignment;
