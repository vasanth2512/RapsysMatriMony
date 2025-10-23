using System;
using System.Collections.Generic;
using System.Linq;
using System.Resources;
using System.Text;
using System.Threading.Tasks;

namespace RapsysApp.Pages
{
    public static class SuccessData
    {
        public static List<Success> GetSuccessList()
        {
            return new List<Success>
            {
                new Success
                {
                    SuccessId = 1,
                    SuccessName = "Aarav Kumar",
                    SuccessImage = "succuss.jpg",
                    profileimg = new List<string>
                    {
                         "succuss.jpg",
                          "marr.jpg",
                          "mar.jpg"
                        
                    },
                    Date = "2024-06-10",
                    Age = "28",
                    JobRole = "Software Engineer",
                    Desc = "A passionate developer who loves building innovative mobile apps.",
                    City = "Bengaluru",
                    State = "Karnataka"
                },
                new Success
                {
                    SuccessId = 2,
                    SuccessName = "Meera Nair",
                    SuccessImage = "succuss.jpg",
                    profileimg = new List<string>
                    {
                        "succuss.jpg",
                          "marr.jpg",
                          "mar.jpg"
                    },
                    Date = "2024-07-12",
                    Age = "25",
                    JobRole = "UI/UX Designer",
                    Desc = "Creative designer focused on crafting smooth user experiences.",
                    City = "Chennai",
                    State = "Tamil Nadu"
                },
                new Success
                {
                    SuccessId = 3,
                    SuccessName = "Rajesh Gupta",
                    SuccessImage = "succuss.jpg",
                    profileimg = new List<string>
                    {
                         "succuss.jpg",
                          "marr.jpg",
                          "mar.jpg"
                    },
                    Date = "2024-03-15",
                    Age = "32",
                    JobRole = "Project Manager",
                    Desc = "Experienced project manager handling enterprise-scale applications.",
                    City = "Pune",
                    State = "Maharashtra"
                },
                new Success
                {
                    SuccessId = 4,
                    SuccessName = "Divya Sharma",
                    SuccessImage = "succuss.jpg",
                    profileimg = new List<string>
                    {
                       "succuss.jpg",
                          "marr.jpg",
                          "mar.jpg"
                    },
                    Date = "2024-09-22",
                    Age = "26",
                    JobRole = "Data Analyst",
                    Desc = "Data enthusiast with strong analytical and visualization skills.",
                    City = "Delhi",
                    State = "Delhi"
                },
                new Success
                {
                    SuccessId = 5,
                    SuccessName = "Karan Patel",
                    SuccessImage = "succuss.jpg",
                    profileimg = new List<string>
                    {
                       "succuss.jpg",
                          "marr.jpg",
                          "mar.jpg"
                    },
                    Date = "2024-08-03",
                    Age = "29",
                    JobRole = "QA Engineer",
                    Desc = "Ensures product quality through detailed testing and automation.",
                    City = "Ahmedabad",
                    State = "Gujarat"
                },
                new Success
                {
                    SuccessId = 6,
                    SuccessName = "Ananya Singh",
                    SuccessImage = "succuss.jpg",
                    profileimg = new List<string>
                    {
                      "succuss.jpg",
                          "marr.jpg",
                          "mar.jpg"
                    },
                    Date = "2024-02-05",
                    Age = "24",
                    JobRole = "Marketing Specialist",
                    Desc = "Creative marketing mind with strong social media expertise.",
                    City = "Lucknow",
                    State = "Uttar Pradesh"
                },
                new Success
                {
                    SuccessId = 7,
                    SuccessName = "Vikram Reddy",
                    SuccessImage = "succuss.jpg",
                    profileimg = new List<string>
                    {
                        "succuss.jpg",
                          "marr.jpg",
                          "mar.jpg"
                    },
                    Date = "2024-04-18",
                    Age = "31",
                    JobRole = "DevOps Engineer",
                    Desc = "Automating deployments and improving CI/CD pipelines.",
                    City = "Hyderabad",
                    State = "Telangana"
                },
                new Success
                {
                    SuccessId = 8,
                    SuccessName = "Sneha Iyer",
                    SuccessImage = "succuss.jpg",
                    profileimg = new List<string>
                    {
                        "succuss.jpg",
                          "marr.jpg",
                          "mar.jpg"
                    },
                    Date = "2024-05-09",
                    Age = "27",
                    JobRole = "Content Writer",
                    Desc = "Writes engaging blogs and web content for startups.",
                    City = "Mumbai",
                    State = "Maharashtra"
                },
                new Success
                {
                    SuccessId = 9,
                    SuccessName = "Rohit Das",
                    SuccessImage = "succuss.jpg",
                    profileimg = new List<string>
                    {
                       "succuss.jpg",
                          "marr.jpg",
                          "mar.jpg"
                    },
                    Date = "2024-10-01",
                    Age = "30",
                    JobRole = "AI Researcher",
                    Desc = "Exploring the latest advancements in artificial intelligence.",
                    City = "Kolkata",
                    State = "West Bengal"
                },
                new Success
                {
                    SuccessId = 10,
                    SuccessName = "Priya Menon",
                    SuccessImage = "succuss.jpg",
                    profileimg = new List<string>
                    {
                        "succuss.jpg",
                          "marr.jpg",
                          "mar.jpg"
                    },
                    Date = "2024-11-15",
                    Age = "26",
                    JobRole = "Product Designer",
                    Desc = "Designs intuitive products blending creativity and usability.",
                    City = "Cochin",
                    State = "Kerala"
                }
            };
        }
    }
}
