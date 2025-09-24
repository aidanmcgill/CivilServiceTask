﻿﻿using TaskManagerApi.Model.Domain;

namespace TaskManagerApi.Repositories
{
    public interface IAssignmentRepository    {
        /// <summary>
        /// Create Assignment
        /// </summary>
        /// <param name="assignment"></param>
        /// <returns>Assignment</returns>
        public Task<Assignment?> CreateAssignmentAsync(Assignment assignment);

        /// <summary>
        /// Update Status of Assignment
        /// </summary>
        /// <param name="assignmentId"></param>
        /// <param name="assignmentStatus"></param>
        /// <returns>Assignment</returns>
        public Task<Assignment?> UpdateAssignmentStatusAsync(Guid assignmentId, int assignmentStatus);

        /// <summary>
        /// Delete Assignment
        /// </summary>
        /// <param name="assignmentId"></param>
        /// <returns>Assignment</returns>
        public Task<Assignment?> DeleteAssignmentAsync(Guid assignmentId);
        /// <summary>
        /// Get Assignment By Id
        /// </summary>
        /// <param name="assignmentId"></param>
        /// <returns>Assignment</returns>
        public Task<Assignment?> GetAssignmentByIdAsync(Guid assignmentId);

        /// <summary>
        /// Get All Assignments
        /// </summary>
        /// <returns>list of Assignments</returns>
        public Task<List<Assignment>> GetAllAssignmentsAsync();
    }
}
