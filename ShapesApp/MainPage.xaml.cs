using Refit;
using ShapesApp.Shapes;
/* COMMENT out the line to use Approov SDK */
using System.Net.Http;
/* UNCOMMENT the line below to use Approov SDK */
//using Approov;
namespace ShapesApp;

public partial class MainPage : ContentPage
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
        /* UNCOMMENT the lines below to use Approov SDK */
        //ApproovService.Initialize("<enter-your-config-string-here>");
        //httpClient = new ApproovHttpClient();
        // The service layer signs each request by default (checked by v5). UNCOMMENT to turn message signing off
        //ApproovService.SetServiceMutator(ApproovServiceMutatorDefault.Shared);
        // Add substitution header: Uncomment if using SECRETS-PROTECTION
        //ApproovService.AddSubstitutionHeader("Api-Key", null);
        httpClient.BaseAddress = new Uri(baseURL);
        httpClient.DefaultRequestHeaders.Add("Api-Key", shapes_api_key);
        apiClient = RestService.For<IApiInterface>(httpClient);
        // The screen and the request code are in the Shapes folder
        shapesView.Endpoints = new ShapesEndpoints(httpClient, apiClient.GetHello, apiClient.GetShape,
            ShapesEndpoints.UrlOf<IApiInterface>(httpClient, nameof(IApiInterface.GetHello)),
            ShapesEndpoints.UrlOf<IApiInterface>(httpClient, nameof(IApiInterface.GetShape)));
    }
}


/* Sent on every request so the Shapes API can count each quickstart */
[Headers("X-Approov-Quickstart: quickstart-maui-refit")]
public interface IApiInterface
{
    // Each method returns the HttpResponseMessage, so the app reads the body and headers whatever the status
    [Get("/hello")]
    Task<HttpResponseMessage> GetHello(CancellationToken cancel);
    /* The shapes endpoint: v1 for the API key only, v3 for Approov API protection and v5 for Approov API protection with message signing */
    [Get("/v1/shapes/")]
    Task<HttpResponseMessage> GetShape(CancellationToken cancel);
}
