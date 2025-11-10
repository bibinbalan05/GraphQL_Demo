using GraphQLDemo.API.DTOs;
using GraphQLDemo.API.Services;
using GraphQLDemo.API.Services.Courses;
using Microsoft.EntityFrameworkCore;

namespace GraphQLDemo.API.Schema.Queries
{
    [ExtendObjectType(typeof(Query))]
    public class CourseQuery
    {
        private readonly CoursesRepository _coursesRepository;

        public CourseQuery(CoursesRepository coursesRepository)
        {
            _coursesRepository = coursesRepository;
        }
        [UseDbContext(typeof(SchoolDbContext))]
        //[UsePaging(IncludeTotalCount = true, DefaultPageSize = 10)]
        public IQueryable<CourseType> GetCourses([ScopedService] SchoolDbContext context)
        {
            return context.Courses.Select(c => new CourseType()
            {
                Id = c.Id,
                Name = c.Name,
                Subject = c.Subject,
                InstructorId = c.InstructorId,
                //CreatorId = c.CreatorId
            });
        }

        [UseDbContext(typeof(SchoolDbContext))]
        public async Task<CourseType> GetCourseByIdAsync(Guid id)
        {
            CourseDTO courseDTO = await _coursesRepository.GetById(id);

            if(courseDTO == null)
            {
                return null;
            }

            return new CourseType()
            {
                Id = courseDTO.Id,
                Name = courseDTO.Name,
                Subject = courseDTO.Subject,
                InstructorId = courseDTO.InstructorId,
               // CreatorId = courseDTO.CreatorId
            };
        }
    }
}
