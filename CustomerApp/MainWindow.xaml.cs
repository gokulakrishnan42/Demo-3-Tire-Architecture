using CustomerApp.BLL;
using CustomerApp.Model;
using System.Windows;


namespace CustomerApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
      

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            CustomerLogic logic= new CustomerLogic();
            CustomerModel model = new CustomerModel()
            {
                name = txtname.Text,
                age = Convert.ToInt32(txtage.Text),
                email = txtemail.Text
               

            };
            int value = logic.AddCustomer(model);
            if(value>0)
            {
                MessageBox.Show("Customer Added Successfully");

            }
            else
            {
                MessageBox.Show("Failed to add customer");
            }
        }
    }
}