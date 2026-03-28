namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Quantity")]
    public partial class Quantity
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int PID { get; set; }

        [Key]
        [Column(Order = 1)]
        public double size { get; set; }

        [Column("quantity")]
        public int? quantity1 { get; set; }

        public virtual Product Product { get; set; }
    }
}
