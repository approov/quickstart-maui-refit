using Refit;
using ShapesApp.Shapes;
// *** STEP 6: UNCOMMENT THE LINE BELOW TO SEND REQUESTS THROUGH APPROOV ***
//using Approov;

namespace ShapesApp;

public partial class MainPage : ContentPage
{
    // The Shapes server URL
    static string baseURL = "https://shapes.approov.io";
    // STEP 9: replace the API key with shapes_api_key_placeholder
    string shapes_api_key = "yXClypapWNHIifHUWmBIyPFAm";
    // Refit API interface
    private IApiInterface apiClient;
    private static HttpClient httpClient;

    public MainPage()
    {
        InitializeComponent();
        // *** STEP 6: COMMENT OUT THE LINE BELOW ***
        httpClient = new HttpClient();

        // *** STEP 6: UNCOMMENT THE LINE BELOW TO SEND REQUESTS THROUGH APPROOV ***
        //httpClient = new ApproovHttpClient();

        httpClient.BaseAddress = new Uri(baseURL);
        httpClient.DefaultRequestHeaders.Add("Api-Key", shapes_api_key);
        // Refit sends every request through this client
        apiClient = RestService.For<IApiInterface>(httpClient);
        // The screen and the request code are in the Shapes folder
        shapesView.Endpoints = new ShapesEndpoints(httpClient, apiClient.GetHello, apiClient.GetShape,
            ShapesEndpoints.UrlOf<IApiInterface>(httpClient, nameof(IApiInterface.GetHello)),
            ShapesEndpoints.UrlOf<IApiInterface>(httpClient, nameof(IApiInterface.GetShape)));
    }
}


// Sent on every request so the Shapes API can count each quickstart
[Headers("X-Approov-Quickstart: quickstart-maui-refit")]
public interface IApiInterface
{
    // Each method returns the HttpResponseMessage, so the app reads the body and headers whatever the status
    [Get("/hello")]
    Task<HttpResponseMessage> GetHello(CancellationToken cancel);
    // The Shapes endpoint: v1 checks the API key, v3 also the Approov token, v5 also the message signature.
    // STEP 7: change v1 to v3. STEP 8: change v3 to v5. STEP 9: change back to v1.
    [Get("/v1/shapes/")]
    Task<HttpResponseMessage> GetShape(CancellationToken cancel);
}
