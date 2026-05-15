using Marathon.Models;
using Newtonsoft.Json;

namespace Marathon;

public partial class MainPage : ContentPage
{
    private raceCollection RaceObject;
    
    public MainPage()
    {
        InitializeComponent();
        FillPicker();
    }

    public void FillPicker()
    {
        var client = new HttpClient();
        client.BaseAddress = new Uri("https://joewetzel.com/fvtc/marathon/");
        var response = client.GetAsync("races").Result;
        var wsJson = response.Content.ReadAsStringAsync().Result;

        var RaceObject = JsonConvert.DeserializeObject<raceCollection>(wsJson);

        RacePicker.ItemsSource = RaceObject.races;
    }

    private void RacePicker_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        var SelectedRace = ((Picker)sender).SelectedIndex;
        var RaceID = RaceObject.races[SelectedRace].id;
        
        var client = new HttpClient();
        client.BaseAddress = new Uri("https://joewetzel.com/fvtc/marathon/");
        var response = client.GetAsync("results/" +RaceID).Result;
        var wsJson = response.Content.ReadAsStringAsync().Result;

        var ResultObject = JsonConvert.DeserializeObject<resultCollection>(wsJson);

        var CellTemplate = new DataTemplate(typeof(TextCell));
        CellTemplate.SetBinding(TextCell.TextProperty, "name");
        CellTemplate.SetBinding(TextCell.DetailProperty, "detail");

        lstResults.ItemTemplate = CellTemplate;
        lstResults.ItemsSource = ResultObject.results;
    }
}