using MauiAppTempoAgora.Models;
using MauiAppTempoAgora.Services;

namespace MauiAppTempoAgora
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void Button_Clicked_Previsao(object sender, EventArgs e)
        {
            try
            {
                if (txt_cidade.Text != "")
                {
                    Tempo? t = await DataService.GetTempo(txt_cidade.Text);

                    if (t != null)
                    {
                        string dados_previsao = "";

                        dados_previsao = $"Latitude: {t.lat} \n " +
                                         $"Longitude: {t.lon} \n " +
                                         $"Temperatura: {t.temp} \n ";

                        lbl_previsao.Text = dados_previsao;

                        string mapa = $"https://embed.windy.com/embed.html?" +
                                      $"type=map&location=coordinates&metricRain=mm&" +
                                      $"metricTemp=°C&metricWind=km/h&zoom=5&overlay=wind&" +
                                      $"product=ecmwf&level=surface&" +
                                      $"lat={t.lat.ToString().Replace(",", ".")}&" +
                                      $"lon={t.lon.ToString().Replace(",", ".")}";
                        
                        wv_mapa.Source = mapa;
                    }
                }
                else
                    throw new Exception("Informe a cidade.");
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Ops", ex.Message, "OK");
            }
        }

        private async void GetCidade(double lat, double lon)
        {
            try             
            {
                IEnumerable<Placemark> places = await Geocoding.Default.GetPlacemarksAsync(lat, lon);
                Placemark? place = places.FirstOrDefault();
                if (place != null)
                {
                    txt_cidade.Text = place.Locality; 
                }
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Ops", ex.Message, "OK");
            }
        }

        private async void Button_Clicked_Localizacao(object sender, EventArgs e)
        {
            try
            {
                //codigo para obter a geolocalizacao 

            }
            catch (FeatureNotSupportedException fnsEx)
            {
                await DisplayAlertAsync("Ops", "dispositivo não suporta serviços de localização.", fnsEx.Message ,"OK");

            }
            catch (FeatureNotEnabledException fneEx)
            {
                await DisplayAlertAsync("Ops", "Por favor, habilite os serviços de localização.", fneEx.Message, "OK");
            }
            catch (PermissionException pEx)
            {
                await DisplayAlertAsync("Ops", "Permissão negada para acessar a localização.", pEx.Message, "OK");
            }
            catch (Exception Ex)
            {
                await DisplayAlertAsync("Ops", Ex.Message, "OK");
            }
        }
    }
}
