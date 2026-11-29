using C__Advanced.Reflection.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Advanced.Reflection
{
    public class Customer : BaseEntity
    {
        [Required]  //add Attributes
        public string Name { get; set; }
        [IsRequired] ///add Custom Attributes
        public string Email { get; set; }
        [InRange(20,50)] //add Custom Attributes
        public int Age { get; set; }
        public decimal CreditLimit { get; set; }
        public bool IsVerified { get; set; }

        public Customer()
        {
        }

        public Customer(string name, string email)
        {
            Name = name;
            Email = email;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Customer Name: {Name}");
            Console.WriteLine($"Email: {Email}");
        }

        public void SendEmail(string message)
        {
            Console.WriteLine($"Sending to {Email}: {message}");
        }

        public string GetCustomerCategory()
        {
            return Age >= 18 ? "Adult" : "Minor";
        }

        [Obsolete] //Attributes
        private void ValidateEmail()
        {
            Console.WriteLine("Validating email...");
        }
    }
}
