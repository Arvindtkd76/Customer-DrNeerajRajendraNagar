using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

using System.Data.OleDb;
using System.Data;

namespace Progeny
{
    /// <summary>
    /// Interaction logic for MCity.xaml
    /// </summary>
    public partial class MCity : Window
    {
        public MCity()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {

        }

      

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, RoutedEventArgs e)
        {

        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {

        }

        private void cmdsave_Click(object sender, RoutedEventArgs e)
        {




            //string ConnStr = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=F:\Progeny\Progeny.accdb;";

           
            //OleDbConnection cn = new OleDbConnection(ConnStr);
            
            //OleDbCommand cmd = new OleDbCommand();
            //cmd = new OleDbCommand("insert into Table1 ([CityName1]) values('" + (txtcity.Text) + "')", cn);
            //cmd.CommandType = CommandType.Text;
            //cn.Open();
            //cmd.ExecuteNonQuery();
            //cn.Close();

        }

        private void txtcity_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
    }
}
 