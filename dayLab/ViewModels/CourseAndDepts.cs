using dayLab.Migrations;
using dayLab.Models;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace dayLab.ViewModels
{
    public class CourseAndDepts
    {
        public int Id { get; set; }


        [Unique]
        [MinLength(2)]
        public string Name { get; set; }


        [ThreeOurs]
        public int hours { get; set; }

        [Range(50, 100)]
        public int degree { get; set; }


        [Remote("Check","Course",AdditionalFields = "degree")]
       
        [underTheDegree]
        public int minDegree { get; set; }

         public int dept_id { get; set; }

        public List<Department>? Departments { get; set; }
    }
}
