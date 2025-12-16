using HRIS.Web.Models;

namespace HRIS.Web.Data
{
    public static class SeedData
    {
        public static void Initialize(AppDbContext context)
        {
            if (!context.Jobs.Any())
            {
                context.Jobs.AddRange(
                    new Job
                    {
                        Title = "Senior Python Developer",
                        Description = "We are looking for a Senior Python Developer with Django and AWS experience to join our team. You will be responsible for building scalable web applications and microservices.",
                        Department = "Engineering",
                        Location = "New York, NY",
                        EmploymentType = "Full-time",
                        SalaryRangeMin = 120000,
                        SalaryRangeMax = 160000,
                        RequiredSkills = "python,django,aws,docker,sql", // Changed to string
                        MinExperience = 5
                    },
                    new Job
                    {
                        Title = "Frontend Developer",
                        Description = "Join our frontend team to build amazing user experiences with React and TypeScript. You'll work on cutting-edge web applications.",
                        Department = "Engineering", 
                        Location = "Remote",
                        EmploymentType = "Full-time",
                        SalaryRangeMin = 90000,
                        SalaryRangeMax = 130000,
                        RequiredSkills = "javascript,react,typescript,css,html", // Changed to string
                        MinExperience = 3
                    },
                    new Job
                    {
                        Title = "Data Scientist",
                        Description = "We need a Data Scientist to help us build machine learning models and analyze complex datasets.",
                        Department = "Data Science",
                        Location = "San Francisco, CA",
                        EmploymentType = "Full-time",
                        SalaryRangeMin = 110000,
                        SalaryRangeMax = 150000,
                        RequiredSkills = "python,machine learning,sql,statistics", // Changed to string
                        MinExperience = 4
                    }
                );
                context.SaveChanges();
            }
        }
    }
}