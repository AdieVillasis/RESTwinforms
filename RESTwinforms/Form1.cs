using RestSharp;
using Newtonsoft;
using ClassLibrary1;
using Newtonsoft.Json;

namespace RESTwinforms

{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        //Global variable
        EmpConnection.Rootobject result;

        private void btnRead_Click(object sender, EventArgs e)
        {
            getData();
        }

        private void getData()
        {
            //call api
            //https://dummy.restapiexample.com/api/v1/employees
            var client = new RestClient("https://dummy.restapiexample.com/api/v1/");
            var request = new RestRequest("employees"); //last bit sa address basically iyang tablename
            var response = client.Execute(request); 

            if(response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                string rawResponse = response.Content;
                //convert raw data
                result = JsonConvert.DeserializeObject<EmpConnection.Rootobject>(rawResponse);

                if (result != null)
                {
                    foreach (var obj in result.data)
                    {
                        listBox1.Items.Add(obj.employee_name);
                    }
                }


            }
        }
    }
}
