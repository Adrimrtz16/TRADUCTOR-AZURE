using Microsoft.Maui.Controls.Shapes;
using System.Text.Json;
using TRADUCTOR2.Models;
using TRADUCTOR2.Services;
using TRADUCTOR2.Views;

namespace TRADUCTOR2.Views
{
    public partial class MainPage : ContentPage
    {
        private RabbitMQService _rabbit;
        private SpeechService _speechService;
        private TranslatorService _translatorService;
        private TextToSpeechService _textToSpeechService;

        private Dictionary<string, string> _idiomas;

        public MainPage()
        {
            InitializeComponent();

            _speechService = new SpeechService();
            _translatorService = new TranslatorService();
            _textToSpeechService = new TextToSpeechService();

            _rabbit = new RabbitMQService();
            _rabbit.OnMessageReceived += Rabbit_OnMessageReceived;

            Task.Run(async () => await _rabbit.StartAsync());
        }

        private void Rabbit_OnMessageReceived(ChatMessage chat)
        {
            MainThread.BeginInvokeOnMainThread(async () =>
            {
                bool isMine = chat.From == (string)SettingsPage.settingsDictionary["From"];

                string nombreIdioma = LanguagePicker.SelectedItem?.ToString() ?? "English";
                string idiomaDestino = ObtenerCodigoIdioma(nombreIdioma);

                var traducido = await _translatorService.TraducirAsync(chat.Content, idiomaDestino);

                AddMessage(traducido, isMine);
            });
        }

        private async void OnSendClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(MessageEntry.Text))
                return;

            var text = MessageEntry.Text;

            string nombreIdioma = LanguagePicker.SelectedItem?.ToString() ?? "English";
            string idiomaDestino = ObtenerCodigoIdioma(nombreIdioma);

            var traducido = await _translatorService.TraducirAsync(text, idiomaDestino);

            await _rabbit.SendMessage(traducido);

            AddMessage(traducido, true);

            MessageEntry.Text = string.Empty;
        }

        private void AddMessage(string text, bool isMine)
        {
            var label = new Label
            {
                Text = text,
                TextColor = isMine ? Colors.White : Colors.Black,
                LineBreakMode = LineBreakMode.WordWrap,
                VerticalOptions = LayoutOptions.Center
            };

            var audioButtonContainer = new Border
            {
                Stroke = Colors.Transparent,
                BackgroundColor = isMine ? Colors.White : Color.FromArgb("#E5E5EA"),
                HeightRequest = 32,
                WidthRequest = 32,
                HorizontalOptions = LayoutOptions.End,
                VerticalOptions = LayoutOptions.Center,
                Padding = 0,
                StrokeShape = new RoundRectangle { CornerRadius = 16 },
                Margin = new Thickness(10, 0, 0, 0)
            };

            var innerGrid = new Grid();
            audioButtonContainer.Content = innerGrid;

            var playIconLabel = new Label
            {
                Text = "▶",
                TextColor = isMine ? Color.FromArgb("#007AFF") : Colors.Black,
                FontSize = 14,
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center,
                Margin = new Thickness(2, 0, 0, 0)
            };

            var audioLoader = new ActivityIndicator
            {
                Color = isMine ? Color.FromArgb("#007AFF") : Colors.Black,
                IsRunning = false,
                IsVisible = false,
                HeightRequest = 18,
                WidthRequest = 18,
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center
            };

            innerGrid.Children.Add(playIconLabel);
            innerGrid.Children.Add(audioLoader);

            var tapGesture = new TapGestureRecognizer();
            tapGesture.Tapped += async (s, e) =>
            {
                if (audioLoader.IsRunning) return;

                try
                {
                    SetAudioPlayingState(true, playIconLabel, audioLoader);

                    string nombreIdioma = LanguagePicker.SelectedItem?.ToString() ?? "English";
                    string idioma = ObtenerCodigoIdioma(nombreIdioma);

                    var voces = await _textToSpeechService.ObtenerVocesAsync();
                    var voz = voces.FirstOrDefault(v => v.Locale.StartsWith(idioma));

                    await _textToSpeechService.HablarAsync(text, voz?.ShortName ?? "en-US-JennyNeural");
                }
                catch (Exception ex)
                {
                    await DisplayAlert("Error", ex.Message, "OK");
                }
                finally
                {
                    SetAudioPlayingState(false, playIconLabel, audioLoader);
                }
            };
            audioButtonContainer.GestureRecognizers.Add(tapGesture);

            var horizontalLayout = new Grid
            {
                ColumnDefinitions =
        {
            new ColumnDefinition { Width = GridLength.Star },
            new ColumnDefinition { Width = GridLength.Auto }
        }
            };

            horizontalLayout.Add(label, 0, 0);
            horizontalLayout.Add(audioButtonContainer, 1, 0);

            var frame = new Frame
            {
                BackgroundColor = isMine ? Color.FromArgb("#007AFF") : Color.FromArgb("#F6F6F8"),
                CornerRadius = 18,
                Padding = 12,
                HasShadow = false,
                HorizontalOptions = isMine ? LayoutOptions.End : LayoutOptions.Start,
                MaximumWidthRequest = 280,
                Content = horizontalLayout
            };

            MessagesContainer.Add(frame);

            MainThread.BeginInvokeOnMainThread(async () =>
            {
                await Task.Delay(50);
                await ChatScrollView.ScrollToAsync(frame, ScrollToPosition.End, true);
            });
        }

        private void SetAudioPlayingState(bool isPlaying, Label playLabel, ActivityIndicator loader)
        {
            if (isPlaying)
            {
                playLabel.IsVisible = false;
                loader.IsVisible = true;
                loader.IsRunning = true;
            }
            else
            {
                playLabel.IsVisible = true;
                loader.IsVisible = false;
                loader.IsRunning = false;
            }
        }

        private async void OpenSettings(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new SettingsPage());
        }

        private async void OnMicrofonoClicked(object sender, EventArgs e)
        {
            try
            {
                // Voz a texto
                var texto = await _speechService.ReconocerVozAsync();

                if (string.IsNullOrEmpty(texto))
                    return;

                // Idioma seleccionado
                string nombreIdioma = LanguagePicker.SelectedItem?.ToString() ?? "English";
                string idiomaDestino = ObtenerCodigoIdioma(nombreIdioma);

                // Traducir
                var traducido = await _translatorService.TraducirAsync(texto, idiomaDestino);

                await _rabbit.SendMessage(traducido);

                AddMessage(traducido, true);
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", ex.Message, "OK");
            }
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            _idiomas = (await _translatorService.ObtenerIdiomasAsync())
                                                .OrderBy(x => x.Value)
                                                .ToDictionary(x => x.Key, x => x.Value);

            LanguagePicker.ItemsSource = _idiomas.Values.ToList();

            LanguagePicker.SelectedItem = "English";
        }

        private string ObtenerCodigoIdioma(string nombre)
        {
            return _idiomas.FirstOrDefault(x => x.Value == nombre).Key;
        }
    }
}
