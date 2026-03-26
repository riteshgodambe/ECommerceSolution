using System.Text.Json.Serialization;

namespace ECommerceData.Models {
  public class User {
    public int Id {
      get;
      set;
    }
    public string Username {
      get;
      set;
    } = string.Empty;
    public string Password {
      get;
      set;
    } = string.Empty;
    public string Email {
      get;
      set;
    } = string.Empty;
    
    [JsonIgnore]
    public ICollection < Order > Orders {
      get;
      set;
    } = new List<Order>();
  }
}