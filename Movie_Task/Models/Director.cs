using Movie_Task.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


namespace Movie_Task.Models
{
        public class Director
        {
            public int Id { get; set; }
            public string Name { get; set; }   // ✅ property
            public List<Movie> Movies { get; set; }
        }

    
}
