using System.Collections.Generic;
using System.Linq;
namespace RestMembers.Models
{
    public class MembersRepository : IMembersRepository
    {
        private readonly List<Member> members = new List<Member>();
        private int nextId = 1;

        public MembersRepository(bool includeData = false)
        {
            if (includeData)
            {
                AddMember(new Member {Name = "Anders Jensen", Address = "Maglegårdsvej 2, Roskilde", BirthYear = 1972});
                AddMember(new Member {Name = "John Thorup", Address = "Bøvlingvej 34, Snejbjerg", BirthYear = 1967});
                AddMember(new Member {Name = "Åse Iversen", Address = "Sneglevænget 2, Solbjerg", BirthYear = 1943});  
                AddMember(new Member {Name = "Bo Bai", Address = "Violvej 4, Ølgod", BirthYear = 1965});
            }
        }

        public IEnumerable<Member> GetAllMembers()
        {
            return members;
        }

        public Member? GetMemberById(int id)
        {
            return members.FirstOrDefault(m => m.Id == id);
        }

        public Member AddMember(Member member)
        {
            if (member is null)
            {
                throw new ArgumentNullException(nameof(member));
            }
            member.Id = nextId++;
            members.Add(member);
            return member;
        }

        public Member? DeleteMember(int id)
        {
            Member? member = GetMemberById(id);
            if (member != null)
            {
                members.Remove(member);
                return member;
            }
            return null;
        }

        public Member? UpdateMember(int id, Member updatedMember)
        {
            var member = GetMemberById(id);
            if (member != null)
            {
                member.Name = updatedMember.Name;
                member.Address = updatedMember.Address;
                member.BirthYear = updatedMember.BirthYear;
                return member;
            }
            return null;
        }
    }
}
