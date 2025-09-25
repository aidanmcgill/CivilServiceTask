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

        public Task<Assignment?> DeleteAssignmentAsync(Guid assignmentId)
        {
            throw new NotImplementedException();
        }
        public async Task<List<Assignment>> GetAllAssignmentsAsync()
        {
            return await dbContext.Assignments.ToListAsync();
        }

        public async Task<Assignment?> GetAssignmentByIdAsync(Guid assignmentId)
        {
            return await dbContext.Assignments.FirstOrDefaultAsync(x => x.Id == assignmentId);
        }

        public Task<Assignment?> UpdateAssignmentStatusAsync(Guid assignmentId, int assignmentStatus)
        {
            throw new NotImplementedException();
        }
    }
}
