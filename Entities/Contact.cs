using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace TestTaskForBits.Entities
{
    public class Contact
    {
        [Key]
        public int Id { get; set; }


        [Required, MaxLength(200)]
        public string Name { get; set; }


        [Column(TypeName = "date")]
        public DateTime DateOfBirth { get; set; }


        public bool Married { get; set; }


        [MaxLength(50)]
        public string Phone { get; set; }


        [Column(TypeName = "decimal(18,2)")]
        public decimal Salary { get; set; }
    }
}