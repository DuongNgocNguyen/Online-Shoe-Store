namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("OrderDetail")]
    public partial class OrderDetail
    {
        [Key]
        public int ODID { get; set; }

        public int? OID { get; set; }

        public int? PID { get; set; }

        public int? Quantity { get; set; }

        public double? Price { get; set; }

        public int? Size { get; set; }

        [StringLength(50)]
        public string Color { get; set; }

        public virtual Order Order { get; set; }

        public virtual Product Product { get; set; }
    }
}
