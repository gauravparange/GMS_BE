using GMS.Application.DTOs.Members;
using GMS.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GMS.API.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class MembersController : ControllerBase
    {
        private readonly IMemberService _memberService;
        public MembersController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        [Route("GetMembers")]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var members = await _memberService.GetAllAsync();
            return Ok(members);
        }
        [Route("GetMembersById/{id}")]
        [HttpGet]
        public async Task<IActionResult> GetById(int id)
        {
            var member = await _memberService.GetByIdAsync(id);
            if (member == null) return NotFound();
            return Ok(member);
        }


        [Route("AddMember")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateMemberDto dto)
        {
            var created = await _memberService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.MemberId }, created);
        }

        [Route("UpdateMember")]
        [HttpPost]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateMemberDto dto)
        {
            var updated = await _memberService.UpdateAsync(id, dto);
            if (!updated) return NotFound();
            return NoContent();
        }
        [Route("DeleteMemberById")]
        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _memberService.DeleteAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }
    }
}
