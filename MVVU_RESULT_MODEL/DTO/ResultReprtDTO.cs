using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;


namespace MVVU_RESULT_MODEL.DTO
{
    public class ResultReprtDTO
    {

        public string? Flag { get; set; }
        public string? CourseIDs { get; set; }
        public string? Sem { get; set; }
        public string? Session { get; set; }
        public bool AllCourses { get; set; }


    }

    public class SummaryCourseOptionDTO
    {
        public int CourseID { get; set; }
        public string CourseName { get; set; } = string.Empty;
    }


    public class PendingReprtDTO
    {

        public string? Flag { get; set; }
        public string? SessionP { get; set; }
        public string? CourseidsP { get; set; }
        public string? SemesterS { get; set; }
        public string? PaperType { get; set; }
        public bool IsCtypeU { get; set; }
        public bool IsCtypeP { get; set; }
        public bool IsCtypeA { get; set; }
        public bool IsCtypeS { get; set; }
        public bool IsPending { get; set; }
        public int? PendingStatus { get; set; }

    }

    public class PendingCourseOptionDTO
    {
        public string CourseCode { get; set; } = string.Empty;
        public string CourseName { get; set; } = string.Empty;
        public string CourseType { get; set; } = string.Empty;
    }

}