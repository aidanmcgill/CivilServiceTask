﻿﻿using TaskManagerApi.Data;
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

        public Task<Assignment?> CreateAssignmentAsync(Assignment assignment)
        {
            throw new NotImplementedException();
        }

        public Task<Assignment?> DeleteAssignmentAsync(Guid assignmentId)
        {
            throw new NotImplementedException();
        }
        public Task<List<Assignment>> GetAllAssignmentsAsync()
        {
            throw new NotImplementedException();
        }

        public Task<Assignment?> GetAssignmentByIdAsync(Guid assignmentId)
        {
            throw new NotImplementedException();
        }

        public Task<Assignment?> UpdateAssignmentStatusAsync(Guid assignmentId, int assignmentStatus)
        {
            throw new NotImplementedException();
        }
    }
}
