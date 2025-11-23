using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Timers;
using System.Collections.ObjectModel;   
using Galatasaray.Data;
using Galatasaray.Models;
using Galatasaray.Services;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Devices.Sensors;

namespace Galatasaray.ViewModels
{
    public class SensorViewModel : INotifyPropertyChanged
    {
        private readonly ISensorsService _svc;
        private readonly SensorDatabase _database;
        private readonly System.Timers.Timer _logTimer;

        // =============================
        // ESTADO GENERAL
        // =============================
        private string _statusText = "Listo";
        public string StatusText
        {
            get => _statusText;
            set => SetProperty(ref _statusText, value);
        }

        public bool AccelSupported => _svc.IsAccelSupported;
        public bool CompassSupported => _svc.IsCompassSupported;
        public bool BaroSupported => _svc.IsBarometerSupported;
        public bool GyroSupported => _svc.IsGyroSupported;

        // =============================
        // ACELERÓMETRO
        // =============================
        private double _accelX;
        public double AccelX
        {
            get => _accelX;
            set => SetProperty(ref _accelX, value);
        }

        private double _accelY;
        public double AccelY
        {
            get => _accelY;
            set => SetProperty(ref _accelY, value);
        }

        private double _accelZ;
        public double AccelZ
        {
            get => _accelZ;
            set => SetProperty(ref _accelZ, value);
        }

        private bool _accelOn;
        public bool AccelOn
        {
            get => _accelOn;
            set
            {
                if (SetProperty(ref _accelOn, value))
                {
                    if (value) _svc.StartAccel();
                    else _svc.StopAccel();
                    UpdateStatus();
                }
            }
        }

        // =============================
        // BRÚJULA
        // =============================
        private double _compassHeading;
        public double CompassHeading
        {
            get => _compassHeading;
            set => SetProperty(ref _compassHeading, value);
        }

        private bool _compassOn;
        public bool CompassOn
        {
            get => _compassOn;
            set
            {
                if (SetProperty(ref _compassOn, value))
                {
                    if (value) _svc.StartCompass();
                    else _svc.StopCompass();
                    UpdateStatus();
                }
            }
        }

        // =============================
        // BARÓMETRO
        // =============================
        private double _baroHpa;
        public double BaroHpa
        {
            get => _baroHpa;
            set => SetProperty(ref _baroHpa, value);
        }

        private bool _baroOn;
        public bool BaroOn
        {
            get => _baroOn;
            set
            {
                if (SetProperty(ref _baroOn, value))
                {
                    if (value) _svc.StartBarometer();
                    else _svc.StopBarometer();
                    UpdateStatus();
                }
            }
        }

        // =============================
        // GIROSCOPIO
        // =============================
        private double _gyroX;
        public double GyroX
        {
            get => _gyroX;
            set => SetProperty(ref _gyroX, value);
        }

        private double _gyroY;
        public double GyroY
        {
            get => _gyroY;
            set => SetProperty(ref _gyroY, value);
        }

        private double _gyroZ;
        public double GyroZ
        {
            get => _gyroZ;
            set => SetProperty(ref _gyroZ, value);
        }

        private bool _gyroOn;
        public bool GyroOn
        {
            get => _gyroOn;
            set
            {
                if (SetProperty(ref _gyroOn, value))
                {
                    if (value) _svc.StartGyro();
                    else _svc.StopGyro();
                    UpdateStatus();
                }
            }
        }

        // =============================
        // HISTORIAL
        // =============================
        public ObservableCollection<SensorReading> HistoryReadings { get; }
            = new ObservableCollection<SensorReading>();

        // =============================
        // COMANDOS
        // =============================
        public ICommand StartAllCommand { get; }
        public ICommand StopAllCommand { get; }
        public ICommand ShowCountCommand { get; }
        public ICommand LoadHistoryCommand { get; }   // 👈 para el botón "Cargar historial"

        // =============================
        // CONSTRUCTOR
        // =============================
        public SensorViewModel(ISensorsService svc, SensorDatabase database)
        {
            _svc = svc;
            _database = database;

            // Eventos de sensores
            _svc.AccelChanged += OnAccelChanged;
            _svc.CompassChanged += OnCompassChanged;
            _svc.BarometerChanged += OnBarometerChanged;
            _svc.GyroChanged += OnGyroChanged;

            StartAllCommand = new Command(StartAll);
            StopAllCommand = new Command(StopAll);
            ShowCountCommand = new Command(async () => await ShowCount());
            LoadHistoryCommand = new Command(async () => await LoadHistoryAsync());

            // Timer de guardado cada 15 segundos
            _logTimer = new System.Timers.Timer(15000);
            _logTimer.AutoReset = true;
            _logTimer.Elapsed += LogTimerElapsed;
        }

        // =============================
        // EVENTOS DE LECTURA
        // =============================
        private void OnAccelChanged(object sender, AccelerometerChangedEventArgs e)
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                AccelX = e.Reading.Acceleration.X;
                AccelY = e.Reading.Acceleration.Y;
                AccelZ = e.Reading.Acceleration.Z;
            });
        }

        private void OnCompassChanged(object sender, CompassChangedEventArgs e)
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                CompassHeading = e.Reading.HeadingMagneticNorth;
            });
        }

        private void OnBarometerChanged(object sender, BarometerChangedEventArgs e)
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                BaroHpa = e.Reading.PressureInHectopascals;
            });
        }

        private void OnGyroChanged(object sender, GyroscopeChangedEventArgs e)
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                GyroX = e.Reading.AngularVelocity.X;
                GyroY = e.Reading.AngularVelocity.Y;
                GyroZ = e.Reading.AngularVelocity.Z;
            });
        }

        // =============================
        // MÉTODOS PRINCIPALES
        // =============================
        private void StartAll()
        {
            if (AccelSupported) AccelOn = true;
            if (CompassSupported) CompassOn = true;
            if (BaroSupported) BaroOn = true;
            if (GyroSupported) GyroOn = true;

            _logTimer.Start();
            UpdateStatus();
        }

        private void StopAll()
        {
            AccelOn = CompassOn = BaroOn = GyroOn = false;
            _logTimer.Stop();
            UpdateStatus();
        }

        private void UpdateStatus()
        {
            int active = (AccelOn ? 1 : 0) +
                         (CompassOn ? 1 : 0) +
                         (BaroOn ? 1 : 0) +
                         (GyroOn ? 1 : 0);

            StatusText = active > 0
                ? $"Sensores activos: {active}"
                : "Listo";
        }

        // =============================
        // TIMER → GUARDA EN SQLITE
        // =============================
        private async void LogTimerElapsed(object sender, ElapsedEventArgs e)
        {
            try
            {
                var reading = new SensorReading
                {
                    Timestamp = DateTime.Now,   
                    AccelX = AccelX,
                    AccelY = AccelY,
                    AccelZ = AccelZ,
                    CompassHeading = CompassHeading,
                    BaroHpa = BaroHpa,
                    GyroX = GyroX,
                    GyroY = GyroY,
                    GyroZ = GyroZ
                };

                await _database.SaveReadingAsync(reading);

                MainThread.BeginInvokeOnMainThread(() =>
                {
                    StatusText = $"Guardado a las {DateTime.Now:HH:mm:ss}";
                });
            }
            catch (Exception ex)
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    StatusText = $"Error guardando: {ex.Message}";
                });
            }
        }


        // =============================
        // MOSTRAR CUÁNTOS REGISTROS HAY
        // =============================
        private async Task ShowCount()
        {
            var list = await _database.GetReadingsAsync();
            StatusText = $"Registros almacenados: {list.Count}";
        }

        // =============================
        // CARGAR HISTORIAL (para MainPage)
        // =============================
        private async Task LoadHistoryAsync()
        {
            try
            {
                var list = await _database.GetLastReadingsAsync(50);

                MainThread.BeginInvokeOnMainThread(() =>
                {
                    HistoryReadings.Clear();

                    foreach (var item in list)
                        HistoryReadings.Add(item);

                    StatusText = list.Count > 0
                        ? $"Historial cargado: {list.Count} registros"
                        : "Historial vacío (aún no hay lecturas guardadas)";
                });
            }
            catch (Exception ex)
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    StatusText = $"Error cargando historial: {ex.Message}";
                });
            }
        }

        // =============================
        // CICLO DE VIDA — USADO EN MainPage.xaml.cs
        // =============================
        public void OnAppearing()
        {
            
        }

        public void OnDisappearing()
        {
            StopAll();
        }

        // =============================
        // NOTIFICACIONES UI
        // =============================
        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            });
        }

        protected bool SetProperty<T>(ref T backingStore, T value,
            [CallerMemberName] string propertyName = "")
        {
            if (Equals(backingStore, value))
                return false;

            backingStore = value;
            OnPropertyChanged(propertyName);
            return true;
        }
    }
}
