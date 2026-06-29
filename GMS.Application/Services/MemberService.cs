using GMS.Application.DTOs.Members;
using GMS.Application.Interfaces;
using GMS.Domain;
using GMS.Domain.Interfaces;

namespace GMS.Application.Services
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;

        public MemberService(IMemberRepository memberRepository)
        {
            _memberRepository = memberRepository;
        }

        public async Task<IEnumerable<MemberDto>> GetAllAsync()
        {
            var members = await _memberRepository.GetAllAsync();
            return members.Select(MapToDto);
        }

        public async Task<MemberDto?> GetByIdAsync(int id)
        {
            var member = await _memberRepository.GetByIdAsync(id);
            return member == null ? null : MapToDto(member);
        }

        public async Task<MemberDto> CreateAsync(CreateMemberDto dto)
        {
            var member = new Members
            {
                MemberCode = dto.MemberCode,
                FullName = dto.FullName,
                Mobile = dto.Mobile,
                Gender = dto.Gender,
                DateofBirth = dto.DateofBirth,
                Address = dto.Address,
                Height = dto.Height,
                Weight = dto.Weight,
                JoiningDate = dto.JoiningDate ?? DateTime.UtcNow,
                Status = dto.Status ?? "Active",
                IsActive = dto.IsActive ?? true
            };

            await _memberRepository.AddAsync(member);
            await _memberRepository.SaveChangesAsync();

            return MapToDto(member);
        }

        public async Task<bool> UpdateAsync(int id, UpdateMemberDto dto)
        {
            var member = await _memberRepository.GetByIdAsync(id);
            if (member == null) return false;

            member.FullName = dto.FullName ?? member.FullName;
            member.Mobile = dto.Mobile ?? member.Mobile;
            member.Gender = dto.Gender ?? member.Gender;
            member.DateofBirth = dto.DateofBirth ?? member.DateofBirth;
            member.Address = dto.Address ?? member.Address;
            member.Height = dto.Height ?? member.Height;
            member.Weight = dto.Weight ?? member.Weight;
            member.Status = dto.Status ?? member.Status;
            member.IsActive = dto.IsActive ?? member.IsActive;

            _memberRepository.Update(member);
            await _memberRepository.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var member = await _memberRepository.GetByIdAsync(id);
            if (member == null) return false;

            _memberRepository.Delete(member);
            await _memberRepository.SaveChangesAsync();
            return true;
        }

        private static MemberDto MapToDto(Members m) => new()
        {
            MemberId = m.MemberId,
            MemberCode = m.MemberCode,
            FullName = m.FullName,
            Mobile = m.Mobile,
            Gender = m.Gender,
            DateofBirth = m.DateofBirth,
            Address = m.Address,
            Height = m.Height,
            Weight = m.Weight,
            JoiningDate = m.JoiningDate,
            Status = m.Status,
            IsActive = m.IsActive
        };
    }
}