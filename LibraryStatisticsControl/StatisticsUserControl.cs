using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SQLite;
using System.Windows.Forms.DataVisualization.Charting;


namespace LibraryStatisticsControl
{
    public partial class StatisticsUserControl : UserControl
    {
        public event EventHandler RequestClose;
        private const string ConnectionString = (@"Data Source=..\..\Files\LibraryLending.db");

        public StatisticsUserControl()
        {
            InitializeComponent();
            
        }

        private void DisplayStatistics(int borrowedCount, int returnedCount)
        {
            if (chart1.Series.IndexOf("Borrowed") != -1)
            {
                chart1.Series["Borrowed"].Points.Clear();
                chart1.Series["Borrowed"].Points.AddXY("Borrowed", borrowedCount);
  
                chart1.Series["Borrowed"].Color = Color.DarkSeaGreen;
                chart1.Series["Borrowed"].Label = borrowedCount.ToString();
            }
            else
            {
                Series borrowedSeries = new Series("Borrowed");
                borrowedSeries.ChartType = SeriesChartType.Column;
                chart1.Series.Add(borrowedSeries);

                chart1.Series["Borrowed"].Points.AddXY("Borrowed", borrowedCount);

                chart1.Series["Borrowed"].Color = Color.DarkSeaGreen;
                chart1.Series["Borrowed"].Label = borrowedCount.ToString();
            }

            
            if (chart1.Series.IndexOf("Returned") != -1)
            {
                chart1.Series["Returned"].Points.Clear();

                chart1.Series["Returned"].Points.AddXY("Returned", returnedCount);

                chart1.Series["Returned"].Color = Color.ForestGreen;
                chart1.Series["Returned"].Label = returnedCount.ToString();
            }
            else
            {
                Series returnedSeries = new Series("Returned");
                returnedSeries.ChartType = SeriesChartType.Column;
                chart1.Series.Add(returnedSeries);

                chart1.Series["Returned"].Points.AddXY("Returned", returnedCount);

                chart1.Series["Returned"].Color = Color.ForestGreen;
                chart1.Series["Returned"].Label = returnedCount.ToString();
            }
        }

        private int GetBookCount(long userId, string status)
        {
            int count = 0;

            using (SQLiteConnection connection = new SQLiteConnection(ConnectionString))
            {
                connection.Open();
                string query = "SELECT COUNT(*) FROM Lending WHERE ReaderID = @UserId AND Status = @Status";
                using (SQLiteCommand command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserId", userId);
                    command.Parameters.AddWithValue("@Status", status);
                    count = Convert.ToInt32(command.ExecuteScalar());
                }
            }

            return count;
        }

        public void LoadStatistics(long userId)
        {
            int borrowedCount = GetBookCount(userId, "Borrowed");
            int returnedCount = GetBookCount(userId, "Returned");

            DisplayStatistics(borrowedCount, returnedCount);
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            
        }

        private void StatisticsUserControl_KeyUp(object sender, KeyEventArgs e)
        {
          
        }

        private void StatisticsUserControl_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {

        }

        private void StatisticsUserControl_KeyDown(object sender, KeyEventArgs e)
        {
            
        }
    }
}
