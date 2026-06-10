namespace RestMembers.Models
{
    public class MembersRepositoryDatabase : IMembersRepository
    {
        // Reference til databasen, _context bruges til at kommunikere med databasen.
        private readonly MembersDbContext _context;

        // Constructoren bruges til Dependency Injection af MembersDbContext.
        //hvis constructoren ikke findes, Så får _context ingen værdi, og repository kan ikke arbejde med databasen.
        public MembersRepositoryDatabase(MembersDbContext context)
        {
            _context = context;
        }

        // Henter alle members fra databasen
        public IEnumerable<Member> GetAllMembers()
        {
            //ToList(); For at hente alle rækker fra tabellen som en liste.
            return _context.Members.ToList();
        }

        // Finder et mémber ud fra Id
        public Member? GetMemberById(int id)
        {
            //Find(); For at finde member med et bestemt Id.
            return _context.Members.Find(id);
        }

        // Tilføjer et nyt member til databasen
        public Member AddMember(Member member)
        {
            // Tjekker om member er null
            if (member == null)
                //For at sikre at member ikke er null.
                throw new ArgumentNullException(nameof(member)); 


            // Tilføjer medlemmet til databasen
            _context.Members.Add(member);

            // SaveChanges(); For at gemme ændringerne i databasen.
            _context.SaveChanges();

            return member;
        }

        // Opdaterer et eksisterende member
        public Member? UpdateMember(int id, Member updatedMember)
        {
            // Finder the member der skal opdateres
            var existingMember = GetMemberById(id);

            if (existingMember != null)
            {
                // Opdaterer værdierne
                existingMember.Name = updatedMember.Name;
                existingMember.Address = updatedMember.Address;
                existingMember.BirthYear = updatedMember.BirthYear;

                // Gemmer ændringerne i databasen
                _context.SaveChanges();

                return existingMember;
            }

            return null;
        }

        // Sletter et medlem fra databasen
        public Member? DeleteMember(int id)
        {
            // Finder medlemmet der skal slettes
            var memberToDelete = GetMemberById(id);

            if (memberToDelete != null)
            {
                // Fjerner medlemmet fra databasen
                _context.Members.Remove(memberToDelete);

                // Gemmer ændringerne i databasen
                _context.SaveChanges();

                return memberToDelete;
            }

            return null;
        }
    }
}