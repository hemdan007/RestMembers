namespace RestMembers.Models
{
    public interface IMembersRepository
    {
        IEnumerable<Member> GetAllMembers();
        Member? GetMemberById(int id);
        Member AddMember(Member member);
        Member? UpdateMember(int id, Member updatedMember);
        Member? DeleteMember(int id);
    }
}
