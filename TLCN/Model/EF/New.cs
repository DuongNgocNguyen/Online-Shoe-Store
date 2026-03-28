namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("New")]
    public partial class New
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int NID { get; set; }

        [StringLength(20)]
        public string Tittle { get; set; }

        [StringLength(100)]
        public string Image { get; set; }

        [Column(TypeName = "date")]
        public DateTime? DateAdd { get; set; }
    }
}
