using System;
using DatingApp.Entities;

namespace DatingApp.Interfaces;

public interface IMemberRepository
{
    
    void Update(Member member);

    Task<bool> SaveAllAsAsync();

    Task<IReadOnlyList<Member>> GetMembersAsync();

    Task<Member?> GetMemberByIdAsync(string id);

    Task<IReadOnlyList<Photo>> GetPhotosForMemberAsync(string memberId);

}
