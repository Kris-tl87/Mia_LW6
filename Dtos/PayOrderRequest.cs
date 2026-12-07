namespace завдання2.Dtos
{
    // Тіло запиту POST /api/orders/{id}/pay
    public class PayOrderRequest
    {
        public string? PromoCode { get; set; }
    }
}
