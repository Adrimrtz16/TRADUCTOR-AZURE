namespace TRADUCTOR2.Views;

public partial class SettingsPage : ContentPage
{
    public static Dictionary<string, object> settingsDictionary = new Dictionary<string, object>()
    {
        { "BrokerHost", "localhost" },
        { "From", "Traductor2" },
        { "To", "Traductor1" },
        { "QueueIn", "Traductor2_input" },
        { "QueueOut", "Traductor1_input" },
    };

    public SettingsPage()    
    {
        InitializeComponent();
        LoadSettings();
    }

    private void LoadSettings()
    {
        BrokerHostEntry.Text = settingsDictionary["BrokerHost"].ToString();
        FromEntry.Text = settingsDictionary["From"].ToString();
        ToEntry.Text = settingsDictionary["To"].ToString();
        QueueInEntry.Text = settingsDictionary["QueueIn"].ToString();
        QueueOutEntry.Text = settingsDictionary["QueueOut"].ToString();
    }

    private async void OnAcceptClicked(object sender, EventArgs e)
    {
        try
        {
            settingsDictionary["BrokerHost"] = BrokerHostEntry.Text;
            settingsDictionary["From"] = FromEntry.Text;
            settingsDictionary["To"] = ToEntry.Text;
            settingsDictionary["QueueIn"] = QueueInEntry.Text;
            settingsDictionary["QueueOut"] = QueueOutEntry.Text;

            await DisplayAlert("OK", "Ajustes guardados correctamente", "Cerrar");

            await Navigation.PopAsync();
        }
        catch (Exception)
        {
            await DisplayAlert("Error", "Revisa los campos numéricos (Temp, Tokens, Turns)", "Cerrar");
        }
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}