using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace C__Advanced.Reflection
{
    public class UseReflection
    {
        public void Type()
        {
            Type type = typeof(Customer);
            Customer customer = new Customer();

            var members = type.GetMembers(
                BindingFlags.Public |
                BindingFlags.NonPublic |
                BindingFlags.Instance |
                BindingFlags.Static
            );

            foreach (var member in members)
            {
                Console.WriteLine($"{member.MemberType} - {member.Name}");
            }
            var properties = type.GetProperties();
            foreach (var property in properties)
            {
                Console.WriteLine($"property {property.Name} has value {property.GetValue(customer)}");
            }
        }
    }
}
