using System;
using System.Collections.Generic;
using System.Text;
using FreeSql.DataAnnotations;

namespace Entity
{
    /// <summary>
    /// 产品/工件（tb_product）：焊接对象，配方按产品适配
    /// </summary>
    [Table(Name = "tb_product")]
    public class Product
    {
        [Column(Name = "id", IsPrimary = true, IsIdentity = true)]
        public int Id { get; set; }

        [Column(Name = "product_code", IsNullable = false, StringLength = 50)]
        public string ProductCode { get; set; }

        [Column(Name = "product_name", IsNullable = false, StringLength = 100)]
        public string ProductName { get; set; }

        [Column(Name = "spec", IsNullable = true, StringLength = 100)]
        public string Spec { get; set; }

        /// <summary>母材：Q235B / 304 / 6061 …</summary>
        [Column(Name = "material", IsNullable = true, StringLength = 50)]
        public string Material { get; set; }

        /// <summary>板厚 mm</summary>
        [Column(Name = "thickness", IsNullable = true)]
        public double Thickness { get; set; }

        /// <summary>焊缝总长 mm</summary>
        [Column(Name = "weld_length", IsNullable = true)]
        public double WeldLength { get; set; }

        [Column(Name = "drawing_no", IsNullable = true, StringLength = 50)]
        public string DrawingNo { get; set; }

        [Column(Name = "unit", IsNullable = true, StringLength = 10)]
        public string Unit { get; set; }

        [Column(Name = "remark", IsNullable = true, StringLength = 200)]
        public string Remark { get; set; }

        [Column(Name = "create_time", IsNullable = false, StringLength = 19)]
        public string CreateTime { get; set; }

        //[Navigate(nameof(Recipe.ProductId))]
        //public List<Recipe> Recipes { get; set; }
    }
}
