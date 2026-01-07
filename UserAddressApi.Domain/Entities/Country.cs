using System.Collections.Generic;

namespace UserAddressApi.Domain.Entities
{
    public class Country : BaseEntity
    {
        public int Id { get; private set; }
        public string Code { get; private set; }
        public string Name { get; private set; }

        // Navigation properties
        public ICollection<Department> Departments { get; private set; } = new List<Department>();

        private Country() { }

        public Country(string code, string name)
        {
            Code = code;
            Name = name;
        }

        public void Update(string code, string name)
        {
            Code = code;
            Name = name;
        }
    }
}