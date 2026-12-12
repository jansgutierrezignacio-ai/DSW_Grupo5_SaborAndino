namespace Grupo5_SaborAndino.Models
{
    public class ItemCarrito
    {
        public Plato Plato { get; set; } = null!;
        public int Cantidad { get; set; }
        public decimal Subtotal => Plato.Precio * Cantidad;
    }
}
