using Tfu5Api.Models.Enums;
namespace Tfu5Api.Models

public class Pago{

  public int Id { get; set; }
  public int PedidoId { get; private set}
  public MedioPago MedioPago { get; private set}  
}