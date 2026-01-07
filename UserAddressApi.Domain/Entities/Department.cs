using System.Collections.Generic;

namespace UserAddressApi.Domain.Entities
{
    public class Department : BaseEntity
    {
        public int Id { get; private set; }
        public string Code { get; private set; }
        public string Name { get; private set; }
        public int CountryId { get; private set; }

        // Navigation properties
        public Country Country { get; private set; }
        public ICollection<Municipality> Municipalities { get; private set; } = new List<Municipality>();

        private Department() { }

        public Department(string code, string name, int countryId)
        {
            Code = code;
            Name = name;
            CountryId = countryId;
        }

        public void Update(string code, string name, int countryId)
        {
            Code = code;
            Name = name;
            CountryId = countryId;
        }
    }
}