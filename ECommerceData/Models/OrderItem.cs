using System.Text.Json.Serialization;

namespace ECommerceData.Models {
  public class OrderItem {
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
    public int ProductId {
      get;
      set;
    }
    [JsonIgnore]
    public Product Product {
      get;
      set;
    } = new Product();
    public int Quantity {
      get;
      set;
    }
  }
}