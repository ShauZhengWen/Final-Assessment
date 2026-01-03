using Microsoft.Maui.Devices.Sensors;
using Microsoft.Maui.Networking;

namespace FInal_Assessment; // <--- This MUST match the x:Class in Step 1

public partial class MainPage : ContentPage
{
    string currentLat = "";
    string currentLong = "";

    public MainPage()
    {
        InitializeComponent(); // This error will disappear now
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await GetLocationAndConnectivity();
    }

    private async Task GetLocationAndConnectivity()
    {
        NetworkAccess accessType = Connectivity.Current.NetworkAccess;

        if (accessType == NetworkAccess.Internet)
            lblConnectivity.Text = "Connected (Internet)";
        else
            lblConnectivity.Text = $"Restricted ({accessType})";

        try
        {
            var request = new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10));
            var location = await Geolocation.Default.GetLocationAsync(request);

            if (location != null)
            {
                currentLat = location.Latitude.ToString("F5");
                currentLong = location.Longitude.ToString("F5");

                lblLat.Text = currentLat;
                lblLong.Text = currentLong;
            }
            else
            {
                lblLat.Text = "Unknown";
                lblLong.Text = "Unknown";
            }
        }
        catch (Exception)
        {
            lblLat.Text = "Error";
            await DisplayAlert("Location Error", "Ensure GPS is enabled.", "OK");
        }
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        string inputId = txtTripId.Text;

        if (string.IsNullOrWhiteSpace(inputId))
        {
            lblError.Text = "Trip ID cannot be empty.";
            lblError.IsVisible = true;
            txtTripId.BackgroundColor = Colors.LightPink;
            return;
        }

        if (inputId.Length < 5)
        {
            lblError.Text = "Trip ID must be 5+ chars.";
            lblError.IsVisible = true;
            txtTripId.BackgroundColor = Colors.LightPink;
            return;
        }

        lblError.IsVisible = false;
        txtTripId.BackgroundColor = Colors.White;

        // Ensure DatabaseService is also using the correct namespace!
        await DatabaseService.AddTripAsync(inputId, currentLat, currentLong);

        lblStatus.Text = "Saved successfully!";
        txtTripId.Text = string.Empty;
    }
}