using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VelvetBrew.UI
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // Attach the click event handler to the button
            this.button1.Click += new System.EventHandler(this.btnLoad_Click);
        }

        private async void btnLoad_Click(object sender, EventArgs e)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    // API Endpoint URL
                    string url = "https://localhost:7122/api/Products";

                    // Fetch data from API
                    var response = await client.GetStringAsync(url);

                    // Deserialize JSON response into a List
                    var products = JsonConvert.DeserializeObject<List<dynamic>>(response);

                    // Disable automatic column generation so that 
                    // only your custom-designed columns are displayed
                    dataGridView1.AutoGenerateColumns = false;

                    // Bind the data to the DataGridView
                    dataGridView1.DataSource = products;
                }
            }
            catch (Exception ex)
            {
                // Display error message if something goes wrong
                MessageBox.Show("An error occurred: " + ex.Message);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}