using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using TaskManagerApi.Model.Domain;
using TaskManagerApi.Model.Dtos;
using TaskManagerApi.Repositories;

namespace TaskManagerApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AssignmentController : ControllerBase
    {
        private readonly IAssignmentRepository assignmentRepository;
        private readonly IMapper mapper;

        public AssignmentController(IAssignmentRepository assignmentRepository, IMapper mapper)
        {
            this.assignmentRepository = assignmentRepository;
            this.mapper = mapper;
        }

        [HttpPost] 
        public async Task<IActionResult> Create([FromBody] CreateAssignmentDto createAssignmentDto)
        {
            Assignment assignment = mapper.Map<Assignment>(createAssignmentDto);

            Assignment? createdAssignment = await assignmentRepository.CreateAssignmentAsync(assignment);

            if (createdAssignment == null) { return StatusCode(500, "Failed to create assignment"); }
            ReturnAssignmentDto assignmentDto = mapper.Map<ReturnAssignmentDto>(createdAssignment);

            return CreatedAtAction(nameof(GetById), new { id = createdAssignment.Id }, assignmentDto);

        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            List<Assignment> assignments = await assignmentRepository.GetAllAssignmentsAsync();
            return Ok(mapper.Map<List<ReturnAssignmentDto>>(assignments));
        }

        [HttpGet]
        [Route("{id:Guid}")]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            Assignment? assignment = await assignmentRepository.GetAssignmentByIdAsync(id);
            if (assignment == null) { return NotFound(); } 
            
            return Ok(mapper.Map<ReturnAssignmentDto>(assignment));
        }

        [HttpPut]
        [Route("{id:Guid}")]
        public async Task<IActionResult> UpdateStatus([FromRoute] Guid id, [FromBody] int Status)
        {
            Assignment? updatedAssignment = await assignmentRepository.UpdateAssignmentStatusAsync(id, Status);
            if (updatedAssignment == null) { return NotFound(); }

            return Ok(mapper.Map<ReturnAssignmentDto>(updatedAssignment));
        }

        [HttpDelete]
        [Route("{id:Guid}")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            Assignment? assignment = await assignmentRepository.DeleteAssignmentAsync(id);
            if ( assignment == null ) { return NotFound(); }

            return Ok(mapper.Map<ReturnAssignmentDto>(assignment));
        }
    }
}
