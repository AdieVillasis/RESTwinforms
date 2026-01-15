namespace ClassLibrary1
{
    public class EmpConnection
    {
        public class Rootobject
        {
            public string status { get; set; }
            public Datum[] data { get; set; }
            public string message { get; set; }
        }
        public class Datum
        {
            public int id { get; set; }
            public string employee_name { get; set; }
            public string employee_salary { get; set; }
            public string employee_age { get; set; }
            public string profile_image { get; set; }
        }

    }
}
