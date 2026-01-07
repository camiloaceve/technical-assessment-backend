namespace UserAddressApi.Domain.Entities
{
    public class Municipality : BaseEntity
    {
        public int Id { get; private set; }
        public string Code { get; private set; }
        public string Name { get; private set; }
        public int DepartmentId { get; private set; }

        // Navigation properties
        public Department Department { get; private set; }

        private Municipality() { }

        public Municipality(string code, string name, int departmentId)
        {
            Code = code;
            Name = name;
            DepartmentId = departmentId;
        }

        public void Update(string code, string name, int departmentId)
        {
            Code = code;
            Name = name;
            DepartmentId = departmentId;
        }
    }
}