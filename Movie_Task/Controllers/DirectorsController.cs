using Movie_Task.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Movie_Task.Controllers
{
    public class DirectorsController : Controller
    {
       // In-memory data (for demo)
        private static List<Director> directors = new List<Director>
        {
            new Director
            {
                Id = 1,
                Name = "S. S. Rajamouli",
                Movies = new List<Movie>
                {
                    new Movie { Title = "Baahubali: The Beginning", Hero = "Prabhas", Heroine = "Anushka Shetty / Tamannaah" },
                    new Movie { Title = "Baahubali 2: The Conclusion", Hero = "Prabhas", Heroine = "Anushka Shetty / Tamannaah" },
                    new Movie { Title = "RRR", Hero = "NTR, Ram Charan", Heroine = "Alia Bhatt" },
                    new Movie { Title = "Magadheera", Hero = "Ram Charan", Heroine = "Kajal Aggarwal" },
                    new Movie { Title = "Eega", Hero = "Nani", Heroine = "Samantha" }
                }
            },
            new Director
            {
                Id = 2,
                Name = "Anil Ravipudi",
                Movies = new List<Movie>
                {
                    new Movie { Title = "F2", Hero = "Venkatesh, Varun Tej", Heroine = "Tamannaah, Mehreen" },
                    new Movie { Title = "F3", Hero = "Venkatesh, Varun Tej", Heroine = "Tamannaah, Mehreen" },
                    new Movie { Title = "Sarileru Neekevvaru", Hero = "Mahesh Babu", Heroine = "Rashmika Mandanna" },
                    new Movie { Title = "Raja The Great", Hero = "Ravi Teja", Heroine = "Mehreen" },
                    new Movie { Title = "Supreme", Hero = "Sai Dharam Tej", Heroine = "Rashi Khanna" }
                }
            },
            new Director
            {
                Id = 3,
                Name = "Puri Jagannadh",
                Movies = new List<Movie>
                {
                    new Movie { Title = "Pokiri", Hero = "Mahesh Babu", Heroine = "Ileana" },
                    new Movie { Title = "Businessman", Hero = "Mahesh Babu", Heroine = "Kajal Aggarwal" },
                    new Movie { Title = "Temper", Hero = "NTR", Heroine = "Kajal Aggarwal" },
                    new Movie { Title = "iSmart Shankar", Hero = "Ram Pothineni", Heroine = "Nabha Natesh / Nidhi Agerwal" },
                    new Movie { Title = "Badri", Hero = "Pawan Kalyan", Heroine = "Amisha Patel / Renu Desai" }
                }
            },
            new Director
            {
                Id = 4,
                Name = "Trivikram Srinivas",
                Movies = new List<Movie>
                {
                    new Movie { Title = "Ala Vaikunthapurramuloo", Hero = "Allu Arjun", Heroine = "Pooja Hegde" },
                    new Movie { Title = "Aravinda Sametha", Hero = "NTR", Heroine = "Pooja Hegde" },
                    new Movie { Title = "Attarintiki Daredi", Hero = "Pawan Kalyan", Heroine = "Samantha" },
                    new Movie { Title = "Julayi", Hero = "Allu Arjun", Heroine = "Ileana" },
                    new Movie { Title = "S/O Satyamurthy", Hero = "Allu Arjun", Heroine = "Samantha / Nithya Menen" }
                }
            },
            new Director
            {
                Id = 5,
                Name = "Vetrimaaran",
                Movies = new List<Movie>
                {
                    new Movie { Title = "Asuran", Hero = "Dhanush", Heroine = "Manju Warrier" },
                    new Movie { Title = "Vada Chennai", Hero = "Dhanush", Heroine = "Aishwarya Rajesh" },
                    new Movie { Title = "Aadukalam", Hero = "Dhanush", Heroine = "Taapsee Pannu" },
                    new Movie { Title = "Visaranai", Hero = "Dinesh", Heroine = "Anandhi" },
                    new Movie { Title = "Polladhavan", Hero = "Dhanush", Heroine = "Divya Spandana" }
                }
            }
        };

        // GET: /Directors
        public ActionResult Index()
        {
            return View(directors);
        }

        // GET: /Directors/Details/1
        public ActionResult Details(int id)
        {
            var director = directors.FirstOrDefault(d => d.Id == id);
            if (director == null)
                return HttpNotFound();

            return View(director);
        }
    }
}
