using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Configuration;
using System.Data.SqlClient;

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
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                string query = "SELECT ID, FirstName, LastName, Sex, Grade FROM Students WHERE Grade >= @Min AND Grade <= @Max";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Min", min);
                    cmd.Parameters.AddWithValue("@Max", max);

                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            students.Add(new Student
                            {
                                ID = reader.GetInt32(0),
                                FirstName = reader.GetString(1),
                                Surname = reader.GetString(2),
                                Sex = reader.GetString(3),
                                Grade = reader.GetInt32(4)
                            });
                        }
                    }
                }
            }
            return students;
        }


        public List<Student> getAllStudentsBySexAndMarkRange(String sex, int min, int max)
        {
            List<Student> students = new List<Student>();
            //TODO: get all students whose grade falls between min and max (inclusive) and whose recorded sex matches the method's first argument
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                string query = "SELECT ID, FirstName, LastName, Sex, Grade FROM Students WHERE Sex = @Sex AND Grade >= @Min AND Grade <= @Max";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Sex", sex);
                    cmd.Parameters.AddWithValue("@Min", min);
                    cmd.Parameters.AddWithValue("@Max", max);

                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            students.Add(new Student
                            {
                                ID = reader.GetInt32(0),
                                FirstName = reader.GetString(1),
                                Surname = reader.GetString(2),
                                Sex = reader.GetString(3),
                                Grade = reader.GetInt32(4)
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
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                string query = "SELECT StudentID, B64Image FROM Images";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            images.Add(new Image
                            {
                                StudentID = reader.GetInt32(0),
                                ImageRaw = reader.GetString(1)
                            });
                        }
                    }
                }
            }
            return images;
        }
    }
}