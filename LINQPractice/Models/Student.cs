using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQPractice.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string Faculty { get; set; }
        public double Marks { get; set; }
        public bool IsActive { get; set; }
        public DateTime? EnrolledDate { get; set; }
    }

}
