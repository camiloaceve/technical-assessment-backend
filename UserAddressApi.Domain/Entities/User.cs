using System;

namespace UserAddressApi.Domain.Entities
{
    public class User : BaseEntity
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; }
        public string Phone { get; private set; }
        public string Address { get; private set; }
        public int CountryId { get; private set; }
        public int DepartmentId { get; private set; }
        public int MunicipalityId { get; private set; }

        // Navigation properties
        public Country Country { get; private set; }
        public Department Department { get; private set; }
        public Municipality Municipality { get; private set; }

        private User() { }

        public User(string name, string phone, string address,
                   int countryId, int departmentId, int municipalityId)
        {
            Id = Guid.NewGuid();
            Name = name;
            Phone = phone;
            Address = address;
            CountryId = countryId;
            DepartmentId = departmentId;
            MunicipalityId = municipalityId;
        }

        public void Update(string name, string phone, string address,
                         int countryId, int departmentId, int municipalityId)
        {
            Name = name;
            Phone = phone;
            Address = address;
            CountryId = countryId;
            DepartmentId = departmentId;
            MunicipalityId = municipalityId;
        }
    }
}