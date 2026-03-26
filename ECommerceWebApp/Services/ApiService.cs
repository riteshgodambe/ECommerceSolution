using ECommerceData.Models;
using System.Net.Http.Json;
using Microsoft.Extensions.Logging;

namespace ECommerceWebApp.Services

{
  public class ApiService {
    private readonly HttpClient _http;
    private readonly ILogger<ApiService> _logger;

    //public ApiService(HttpClient http) =>_http = http;

    public ApiService(HttpClient http, ILogger<ApiService> logger)
    {
        _http = http;
        _logger = logger;
    }

    public async Task < ECommerceData.Models.User > Register(ECommerceData.Models.User user) 
    {
      var response = await _http.PostAsJsonAsync("api/auth/register", user);

      if (!response.IsSuccessStatusCode) {
        throw new Exception($"API Error: {response.StatusCode}");
      }

      var result = await response.Content.ReadFromJsonAsync < ECommerceData.Models.User > ();

      return result ??
      throw new Exception("Empty response from API");
    }

    public async Task < ECommerceData.Models.User ? >Login(ECommerceData.Models.User user) 
    {
      var response = await _http.PostAsJsonAsync("api/auth/login", user);

      if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized) {
        return null; // ❗ handle invalid login gracefully
      }

      if (!response.IsSuccessStatusCode) {
        throw new Exception($"API Error: {response.StatusCode}");
      }

      return await response.Content.ReadFromJsonAsync < ECommerceData.Models.User > ();
    }

    public async Task < Order > PlaceOrder(Order order) 
    {
      _logger.LogInformation("Placing order for UserId: {UserId}", order.UserId);

      var response = await _http.PostAsJsonAsync("api/orders/place", order);

      var content = await response.Content.ReadAsStringAsync();
      if (!response.IsSuccessStatusCode)
      {
          _logger.LogError("Order API failed. Status: {StatusCode}", response.StatusCode);
          throw new Exception($"API Error: {response.StatusCode}, Details: {content}");
      }

      // if (!response.IsSuccessStatusCode) {
      //    _logger.LogError("Order API failed. Status: {StatusCode}", response.StatusCode);
      //   throw new Exception($"API Error: {response.StatusCode}");
      // }

      var result = await response.Content.ReadFromJsonAsync < Order > ();

      _logger.LogInformation("Order created with ID: {OrderId}", result?.Id);

      return result ??
      throw new Exception("Empty response from API");
    }

    public async Task < Payment > MakePayment(Payment payment) 
    {
      var response = await _http.PostAsJsonAsync("api/payments", payment);
      
      var content = await response.Content.ReadAsStringAsync();

      if (!response.IsSuccessStatusCode)
      {
        throw new Exception($"API Error: {response.StatusCode}, Details: {content}");
      }

      // if (!response.IsSuccessStatusCode) {
      //   throw new Exception($"API Error: {response.StatusCode}");
      // }

      var result = await response.Content.ReadFromJsonAsync < Payment > ();

      return result ??
      throw new Exception("Empty response from API");
    }
  }

}