using Microsoft.EntityFrameworkCore;
using TaskManagerApi.Data;
using TaskManagerApi.Model.Domain;

namespace TaskManagerApi.Repositories
{
    public class SQLAssignmentRepository : IAssignmentRepository
    {
        private readonly TaskManagerDbContext dbContext;

        public SQLAssignmentRepository(TaskManagerDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<Assignment?> CreateAssignmentAsync(Assignment assignment)
        {
            try
            {
                assignment.Created = DateTime.UtcNow;
                await dbContext.AddAsync(assignment);
                await dbContext.SaveChangesAsync();
                return assignment;
            }
            catch (Exception ex)
            {
                //TODO log exeption
                return null;
            }
        }

        public async Task<Assignment?> DeleteAssignmentAsync(Guid assignmentId)
        {
            Assignment? assignment = await dbContext.Assignments.FirstOrDefaultAsync(x => x.Id == assignmentId);
            if (assignment == null) { return null; }

            dbContext.Assignments.Remove(assignment);
            await dbContext.SaveChangesAsync();
            return assignment;

        }
        public async Task<List<Assignment>> GetAllAssignmentsAsync()
        {
            return await dbContext.Assignments.ToListAsync();
        }

        public async Task<Assignment?> GetAssignmentByIdAsync(Guid assignmentId)
        {
            return await dbContext.Assignments.FirstOrDefaultAsync(x => x.Id == assignmentId);
        }

        public async Task<Assignment?> UpdateAssignmentStatusAsync(Guid assignmentId, int assignmentStatus)
        {
            Assignment? assignment = await dbContext.Assignments.FirstOrDefaultAsync(x => x.Id == assignmentId);
            if (assignment == null) {  return null; }

            assignment.Status = assignmentStatus;
            await dbContext.SaveChangesAsync();
            
            return assignment;
        }
    }
}
