using Refit;
using ShapesApp.Shapes;
/* COMMENT out the line to use Approov SDK */
using System.Net.Http;
/* UNCOMMENT the lines bellow to use Approov SDK */
//using Approov;
namespace ShapesApp;

public partial class MainPage : ContentPage, ShapesRequest.IReceiver
{
    /* The shapes server URL */
    static string baseURL = "https://shapes.approov.io";
    /* The secret key: REPLACE with shapes_api_key_placeholder if using SECRETS-PROTECTION */
    string shapes_api_key = "yXClypapWNHIifHUWmBIyPFAm";
    // Refit API interface
    private IApiInterface apiClient;
    /* COMMENT this line if using Approov */
    private static HttpClient httpClient;
    /* UNCOMMENT this line if using Approov */
    //private static ApproovHttpClient httpClient;
    public MainPage()
    {
        InitializeComponent();
        /* COMMENT out the line to use Approov SDK */
        httpClient = new HttpClient();
        /* UNCOMMENT the lines bellow to use Approov SDK */
        //ApproovService.Initialize("<enter-your-config-string-here>");
        //httpClient = ApproovService.CreateHttpClient();
        // Add substitution header: Uncomment if using SECRETS-PROTECTION
        //ApproovService.AddSubstitutionHeader("Api-Key", null);
        httpClient.BaseAddress = new Uri(baseURL);
        httpClient.DefaultRequestHeaders.Add("Api-Key", shapes_api_key);
        apiClient = RestService.For<IApiInterface>(httpClient);
        endpoints = new ShapesEndpoints(httpClient, apiClient.GetHello, apiClient.GetShape,
            ShapesEndpoints.UrlOf<IApiInterface>(httpClient, nameof(IApiInterface.GetHello)),
            ShapesEndpoints.UrlOf<IApiInterface>(httpClient, nameof(IApiInterface.GetShape)));
    }

    // The request logic is in Shapes/ShapesRequest.cs
    ShapesEndpoints endpoints;

    protected override void OnAppearing()
    {
        base.OnAppearing();
        ShapesRequest.Shared.Attach(this);
    }

    protected override void OnDisappearing()
    {
        ShapesRequest.Shared.Detach(this);
        base.OnDisappearing();
    }

    private void OnHelloButtonClicked(object sender, EventArgs e) => ShapesRequest.Shared.Start(endpoints, hello: true);

    private void OnShapeButtonClicked(object sender, EventArgs e) => ShapesRequest.Shared.Start(endpoints, hello: false);

    void ShapesRequest.IReceiver.Loading(bool hello) =>
        textMessage.Text = "Calling " + Outcome.PathOf(hello ? endpoints.HelloUrl : endpoints.ShapesUrl) + "…";

    void ShapesRequest.IReceiver.Show(Outcome outcome, bool animate)
    {
        logoImage.Source = outcome.Graphic switch
        {
            Graphic.Hello => "hello.png",
            Graphic.Circle => "circle.png",
            Graphic.Square => "square.png",
            Graphic.Triangle => "triangle.png",
            Graphic.Rectangle => "rectangle.png",
            _ => "confused.png",
        };
        textMessage.Text = string.Join("\n", new[] { outcome.Pill + " " + outcome.Title, outcome.Body, outcome.Hint }
            .Where(line => !string.IsNullOrEmpty(line)));
    }
}


/* Sent on every request so the Shapes API can count each quickstart */
[Headers("X-Approov-Quickstart: quickstart-maui-refit")]
public interface IApiInterface
{
    // Each method returns the HttpResponseMessage, so the app reads the body and headers whatever the status
    [Get("/hello")]
    Task<HttpResponseMessage> GetHello(CancellationToken cancel);
    /* The shapes endpoint: v1 for the API key only and v3 for Approov API protection */
    [Get("/v1/shapes/")]
    Task<HttpResponseMessage> GetShape(CancellationToken cancel);
}
