//szenzorokat és helymaghatározást kezelő ViewModel osztály

using System.Globalization;
using MobileMotionTracker.Models;

namespace MobileMotionTracker.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private readonly MotionData motionData = new();

        // Helymeghatározás mezők
        private string latitudeText = "–";
        private string longitudeText = "–";
        private string locationStatus = "Még nincs lekérdezés";
        private bool isLocationBusy;

        // Gyorsulásmérő mezők
        private bool isAccelerometerEnabled;
        private string accelXText = "–";
        private string accelYText = "–";
        private string accelZText = "–";
        private string accelMagnitudeText = "– g";
        private string motionState = "–";
        private string accelStatus = string.Empty;

        // Iránytű mezők
        private bool isCompassEnabled;
        private string compassHeadingText = "– °";
        private string compassDirection = "–";
        private string compassStatus = string.Empty;

        // --- Helymeghatározás tulajdonságok ---

        public string LatitudeText
        {
            get => latitudeText;
            private set
            {
                if (latitudeText == value) return;
                latitudeText = value;
                OnPropertyChanged();
            }
        }

        public string LongitudeText
        {
            get => longitudeText;
            private set
            {
                if (longitudeText == value) return;
                longitudeText = value;
                OnPropertyChanged();
            }
        }

        public string LocationStatus
        {
            get => locationStatus;
            private set
            {
                if (locationStatus == value) return;
                locationStatus = value;
                OnPropertyChanged();
            }
        }

        // --- Gyorsulásmérő tulajdonságok ---

        public bool IsAccelerometerEnabled
        {
            get => isAccelerometerEnabled;
            set
            {
                if (isAccelerometerEnabled == value) return;

                if (value)
                {
                    if (!StartAccelerometer())
                    {
                        isAccelerometerEnabled = false;
                        MainThread.BeginInvokeOnMainThread(() => OnPropertyChanged(nameof(IsAccelerometerEnabled)));
                        return;
                    }
                    isAccelerometerEnabled = true;
                }
                else
                {
                    StopAccelerometer();
                    isAccelerometerEnabled = false;
                }

                OnPropertyChanged();
            }
        }

        public string AccelXText
        {
            get => accelXText;
            private set
            {
                if (accelXText == value) return;
                accelXText = value;
                OnPropertyChanged();
            }
        }

        public string AccelYText
        {
            get => accelYText;
            private set
            {
                if (accelYText == value) return;
                accelYText = value;
                OnPropertyChanged();
            }
        }

        public string AccelZText
        {
            get => accelZText;
            private set
            {
                if (accelZText == value) return;
                accelZText = value;
                OnPropertyChanged();
            }
        }

        public string AccelMagnitudeText
        {
            get => accelMagnitudeText;
            private set
            {
                if (accelMagnitudeText == value) return;
                accelMagnitudeText = value;
                OnPropertyChanged();
            }
        }

        public string MotionState
        {
            get => motionState;
            private set
            {
                if (motionState == value) return;
                motionState = value;
                OnPropertyChanged();
            }
        }

        public string AccelStatus
        {
            get => accelStatus;
            private set
            {
                if (accelStatus == value) return;
                accelStatus = value;
                OnPropertyChanged();
            }
        }

        // --- Iránytű tulajdonságok ---

        public bool IsCompassEnabled
        {
            get => isCompassEnabled;
            set
            {
                if (isCompassEnabled == value) return;

                if (value)
                {
                    if (!StartCompass())
                    {
                        isCompassEnabled = false;
                        MainThread.BeginInvokeOnMainThread(() => OnPropertyChanged(nameof(IsCompassEnabled)));
                        return;
                    }
                    isCompassEnabled = true;
                }
                else
                {
                    StopCompass();
                    isCompassEnabled = false;
                }

                OnPropertyChanged();
            }
        }

        public string CompassHeadingText
        {
            get => compassHeadingText;
            private set
            {
                if (compassHeadingText == value) return;
                compassHeadingText = value;
                OnPropertyChanged();
            }
        }

        public string CompassDirection
        {
            get => compassDirection;
            private set
            {
                if (compassDirection == value) return;
                compassDirection = value;
                OnPropertyChanged();
            }
        }

        public string CompassStatus
        {
            get => compassStatus;
            private set
            {
                if (compassStatus == value) return;
                compassStatus = value;
                OnPropertyChanged();
            }
        }

        // --- Helymeghatározási művelet ---

        public async Task GetLocationAsync()
        {
            if (isLocationBusy) return;
            isLocationBusy = true;

            try
            {
                LocationStatus = "Engedély ellenőrzése...";

                PermissionStatus status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();
                if (status != PermissionStatus.Granted)
                {
                    status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
                }

                if (status != PermissionStatus.Granted)
                {
                    LocationStatus = "Helymeghatározási engedély megtagadva.";
                    return;
                }

                LocationStatus = "Helyzet lekérdezése...";

                GeolocationRequest request = new GeolocationRequest(
                    GeolocationAccuracy.Medium,
                    TimeSpan.FromSeconds(10));

                Location? location = await Geolocation.GetLocationAsync(request);

                if (location == null)
                {
                    LocationStatus = "A helyadat nem érhető el.";
                    return;
                }

                LatitudeText = location.Latitude.ToString("F4", CultureInfo.InvariantCulture);
                LongitudeText = location.Longitude.ToString("F4", CultureInfo.InvariantCulture);
                LocationStatus = "Helymeghatározás sikeres";
            }
            catch (FeatureNotSupportedException)
            {
                LocationStatus = "A helymeghatározás nem támogatott ezen az eszközön.";
            }
            catch (FeatureNotEnabledException)
            {
                LocationStatus = "A helymeghatározás ki van kapcsolva az eszközön.";
            }
            catch (PermissionException)
            {
                LocationStatus = "Nincs engedély a helymeghatározáshoz.";
            }
            catch (Exception ex)
            {
                LocationStatus = $"Hiba a helymeghatározás során: {ex.Message}";
            }
            finally
            {
                isLocationBusy = false;
            }
        }

        // --- Gyorsulásmérő vezérlése és számításai ---

private bool StartAccelerometer()
{
    if (!Accelerometer.IsSupported)
    {
        AccelStatus = "A gyorsulásmérő nem támogatott ezen az eszközön.";
        return false;
    }

    try
    {
        AccelStatus = string.Empty;

        if (!Accelerometer.IsMonitoring)
        {
            Accelerometer.ReadingChanged -= OnAccelerometerReadingChanged; // avoid double subscription
            Accelerometer.ReadingChanged += OnAccelerometerReadingChanged;
            Accelerometer.Start(SensorSpeed.UI);
        }

        return true;
    }
    catch (FeatureNotSupportedException)
    {
        Accelerometer.ReadingChanged -= OnAccelerometerReadingChanged;
        AccelStatus = "A gyorsulásmérő nem támogatott ezen az eszközön.";
        return false;
    }
    catch (Exception ex)
    {
        Accelerometer.ReadingChanged -= OnAccelerometerReadingChanged;
        AccelStatus = $"A gyorsulásmérő indítása sikertelen: {ex.Message}";
        return false;
    }
}

private void StopAccelerometer()
{
    try
    {
        if (Accelerometer.IsMonitoring)
        {
            Accelerometer.Stop();
        }
    }
    catch (Exception ex)
    {
        AccelStatus = $"A gyorsulásmérő leállítása sikertelen: {ex.Message}";
    }
    finally
    {
        Accelerometer.ReadingChanged -= OnAccelerometerReadingChanged;
    }
}
        private void OnAccelerometerReadingChanged(object? sender, AccelerometerChangedEventArgs e)
        {
            AccelerometerData data = e.Reading;

            motionData.X = data.Acceleration.X;
            motionData.Y = data.Acceleration.Y;
            motionData.Z = data.Acceleration.Z;

            // Eredő gyorsulásvektor nagysága: a = √(x² + y² + z²)
            double a = Math.Sqrt(
                motionData.X * motionData.X +
                motionData.Y * motionData.Y +
                motionData.Z * motionData.Z);

            // Eltérés a gravitációs nyugalmi állapottól (1g): d = |a - 1|
            double d = Math.Abs(a - 1.0);

            string state;
            if (d < 0.15)
            {
                state = "Nyugalomban";
            }
            else if (d < 0.50)
            {
                state = "Enyhe mozgás";
            }
            else
            {
                state = "Erős mozgás";
            }

            MainThread.BeginInvokeOnMainThread(() =>
            {
                AccelXText = $"{motionData.X.ToString("F2", CultureInfo.InvariantCulture)} g";
                AccelYText = $"{motionData.Y.ToString("F2", CultureInfo.InvariantCulture)} g";
                AccelZText = $"{motionData.Z.ToString("F2", CultureInfo.InvariantCulture)} g";
                AccelMagnitudeText = $"{a.ToString("F2", CultureInfo.InvariantCulture)} g";
                MotionState = state;
            });
        }

        // --- Iránytű vezérlése és égtáj-meghatározása ---

private bool StartCompass()
{
    if (!Compass.IsSupported)
    {
        CompassStatus = "Az iránytű nem támogatott ezen az eszközön.";
        return false;
    }

    try
    {
        CompassStatus = string.Empty;

        if (!Compass.IsMonitoring)
        {
            Compass.ReadingChanged -= OnCompassReadingChanged;
            Compass.ReadingChanged += OnCompassReadingChanged;
            Compass.Start(SensorSpeed.UI);
        }

        return true;
    }
    catch (FeatureNotSupportedException)
    {
        Compass.ReadingChanged -= OnCompassReadingChanged;
        CompassStatus = "Az iránytű nem támogatott ezen az eszközön.";
        return false;
    }
    catch (Exception ex)
    {
        Compass.ReadingChanged -= OnCompassReadingChanged;
        CompassStatus = $"Az iránytű indítása sikertelen: {ex.Message}";
        return false;
    }
}

private void StopCompass()
{
    try
    {
        if (Compass.IsMonitoring)
        {
            Compass.Stop();
        }
    }
    catch (Exception ex)
    {
        CompassStatus = $"Az iránytű leállítása sikertelen: {ex.Message}";
    }
    finally
    {
        Compass.ReadingChanged -= OnCompassReadingChanged;
    }
}

        private void OnCompassReadingChanged(object? sender, CompassChangedEventArgs e)
        {
        try
            {
            double heading = e.Reading.HeadingMagneticNorth;

        // figyelmen kívül hagyjuk a NaN és végtelen értékeket, hogy elkerüljük a hibás iránytű kijelzést
        if (double.IsNaN(heading) || double.IsInfinity(heading))
            return;

        double normalized = ((heading % 360.0) + 360.0) % 360.0;
        int roundedDegrees = (int)Math.Round(normalized, MidpointRounding.AwayFromZero) % 360;
        string direction = GetCompassDirection(roundedDegrees);

        MainThread.BeginInvokeOnMainThread(() =>
        {
            CompassHeadingText = $"{roundedDegrees}°";
            CompassDirection = direction;
        });
    }
    catch (Exception ex)
    {
        MainThread.BeginInvokeOnMainThread(() =>
            CompassStatus = $"Iránytű hiba: {ex.Message}");
    }
}

        private static string GetCompassDirection(double degree)
        {
            if (degree >= 337.5 || degree < 22.5) return "Észak";
            if (degree >= 22.5 && degree < 67.5) return "Északkelet";
            if (degree >= 67.5 && degree < 112.5) return "Kelet";
            if (degree >= 112.5 && degree < 157.5) return "Délkelet";
            if (degree >= 157.5 && degree < 202.5) return "Dél";
            if (degree >= 202.5 && degree < 247.5) return "Délnyugat";
            if (degree >= 247.5 && degree < 292.5) return "Nyugat";
            return "Északnyugat";
        }

        public void StopAllSensors()
        {
            IsAccelerometerEnabled = false;
            IsCompassEnabled = false;
        }
    }
}