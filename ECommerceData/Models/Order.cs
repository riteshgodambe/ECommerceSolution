using System.Text.Json.Serialization;

namespace ECommerceData.Models {
  public class Order {
    public int Id {
      get;
      set;
    }
    public int UserId {
      get;
      set;
    }
    [JsonIgnore]
    public User User {
      get;
      set;
    } = new User();

    [JsonIgnore]
    public ICollection < OrderItem > OrderItems {
      get;
      set; 
    } = new List<OrderItem>();
    public DateTime OrderDate {
      get;
      set;
    } = DateTime.UtcNow;
    public bool IsPaid {
      get;
      set;
    }
  }
}