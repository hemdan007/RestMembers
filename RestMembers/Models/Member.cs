namespace RestMembers.Models
{
    public class Member
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public int BirthYear { get; set; }

        //public Member(int id, string name, string address, int birthYear)
        //{
        //    Id = id;
        //    Name = name;
        //    Address = address;
        //    BirthYear = birthYear;
        //}

        public override string ToString()
        {
            return $"Id: {Id}, Name: {Name}, Address: {Address}, BirthYear: {BirthYear}";
        }
    }
}
