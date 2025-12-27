using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace TechShop_Website.Models.Entities
{
    public enum UserRole
    {
        Admin = 1,
        User = 2,
        Employee = 3
    }
    public class Role
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)] 
        public UserRole RoleId { get; set; }

        [Required]
        [StringLength(50)]
        public string RoleName { get; set; }

        public virtual ICollection<User> Users { get; set; }
    }
}