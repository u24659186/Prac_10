using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using DbImage = RandomCourseFBook.Models.Image;

namespace RandomCourseFBook.Models
{
    public class DefaultDataService
    {
        private String ConnectionString;
        public static List<MarkRange> markRanges = null;

        public DefaultDataService() {
            ConnectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

            markRanges = new List<MarkRange>();
            markRanges.Add(new MarkRange { Symbol = "F", MinOfRange = 0, MaxOfRange = 59 });
            markRanges.Add(new MarkRange { Symbol = "D", MinOfRange = 60, MaxOfRange = 64 });
            markRanges.Add(new MarkRange { Symbol = "D+", MinOfRange = 65, MaxOfRange = 69 });
            markRanges.Add(new MarkRange { Symbol = "C", MinOfRange = 70, MaxOfRange = 74 });
            markRanges.Add(new MarkRange { Symbol = "C+", MinOfRange = 75, MaxOfRange = 79 });
            markRanges.Add(new MarkRange { Symbol = "B", MinOfRange = 80, MaxOfRange = 84 });
            markRanges.Add(new MarkRange { Symbol = "B+", MinOfRange = 85, MaxOfRange = 89 });
            markRanges.Add(new MarkRange { Symbol = "A", MinOfRange = 90, MaxOfRange = 94 });
            markRanges.Add(new MarkRange { Symbol = "A+", MinOfRange = 95, MaxOfRange = 100 });
        }

        public List<Student> getAllStudentsByMarkRange(int min, int max)
        {
            List<Student> students = new List<Student>();
            //TODO: get all students whose grade falls between min and max (inclusive)
            string connStr = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

            using (var con = new SqlConnection(connStr))
            using (var cmd = new SqlCommand(@"
              SELECT ID, FirstName, LastName, Sex ,Grade
              FROM   Students
              WHERE  Grade BETWEEN @min AND @max
              ORDER BY Grade, LastName , FirstName ;", con))
            {
                cmd.Parameters.Add("@min", SqlDbType.Int).Value = min;
                cmd.Parameters.Add("@max", SqlDbType.Int).Value = max;

                con.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        students.Add(new Student
                        {
                           
                            ID = rdr.GetInt32(0),
                            FirstName = rdr.GetString(1),
                            Surname = rdr.GetString(2),
                            Sex = rdr.GetString(3),
                            Grade = rdr.GetInt32(4)

                        });
                    }
                }
            }

            return students;
        }


        public List<Student> getAllStudentsBySexAndMarkRange(String sex, int min, int max)
        {
            List<Student> students = new List<Student>();
            //TODO: get all students whose grade falls between min and max (inclusive) and whose recorded sex matches the method's first argument

            if (string.IsNullOrWhiteSpace(sex))
                throw new ArgumentException("sex must be provided", nameof(sex));
            if (min > max) { var t = min; min = max; max = t; }

            var cs = this.ConnectionString ??
                     ConfigurationManager.ConnectionStrings["myConnection"]?.ConnectionString;


            using (var con = new SqlConnection(cs))              
            {
                using (var cmd = new SqlCommand(@"
            SELECT ID, FirstName, LastName, Sex, Grade
            FROM   Students
            WHERE  Grade BETWEEN @min AND @max
              AND  LOWER(LTRIM(RTRIM(Sex))) = LOWER(@sex)
            ORDER BY Grade ASC, LastName ASC, FirstName ASC;", con))
                {
                    cmd.Parameters.Add("@min", SqlDbType.Int).Value = min;
                    cmd.Parameters.Add("@max", SqlDbType.Int).Value = max;
                    cmd.Parameters.Add("@sex", SqlDbType.NVarChar, 10).Value = sex.Trim();

                    con.Open();                                 

                    using (var rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            students.Add(new Student
                            {
                                ID = rdr.GetInt32(0),
                                FirstName = rdr.GetString(1),
                                Surname = rdr.GetString(2),
                                Sex = rdr.GetString(3),
                                Grade = rdr.GetInt32(4)
                            });
                        }
                    }
                }
            }                                                     

            return students;
        }
    
        






        public List<Image> getAllImages() {
            List<Image> images = new List<Image>();
            //TODO: Retrieve all the information associated with the images
            
            var cs = !string.IsNullOrWhiteSpace(this.ConnectionString)
                        ? this.ConnectionString
                        : ConfigurationManager.ConnectionStrings["myConnection"]?.ConnectionString;

            if (string.IsNullOrWhiteSpace(cs))
                throw new ConfigurationErrorsException("Missing connection string 'myConnection' in ROOT Web.config.");

            using (var con = new SqlConnection(cs))
            using (var cmd = new SqlCommand(@"
        SELECT 
            StudentID,
            B64Image AS ImageRaw
        FROM Images
        ORDER BY StudentID;", con))
            {
                con.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    // Use names to be resilient if you reorder columns later
                    int oStudentId = rdr.GetOrdinal("StudentID");
                    int oImageRaw = rdr.GetOrdinal("ImageRaw");

                    while (rdr.Read())
                    {
                        images.Add(new DbImage
                        {
                            StudentID = rdr.GetInt32(oStudentId),
                            ImageRaw = rdr.IsDBNull(oImageRaw) ? null : rdr.GetString(oImageRaw)
                        });
                    }
                }
            }

            return images;
        }
    }
}