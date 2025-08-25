namespace EF009.ExcludeEntities.Entities
{

    public class OrderDetail
    {
        //public int Id { get; set; } // Will not work as PK
       
        public int OrderId { get; set; } // part of composite PK
        public int ProductId { get; set; } // part of composite PK
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public Order Order { get; set; }
        public Product Product { get; set; }

    }
}
