using System.Text.Json.Serialization;

namespace ECommerceData.Models {
  public class Payment {
    public int Id {
      get;
      set;
    }
    public int OrderId {
      get;
      set;
    }
     [JsonIgnore]
    public Order Order {
      get;
      set;
    } = new Order();
    public decimal Amount {
      get;
      set;
    }
    public DateTime PaymentDate {
      get;
      set;
    } = DateTime.UtcNow;
    public string Status {
      get;
      set;
    } = string.Empty;
  }
}