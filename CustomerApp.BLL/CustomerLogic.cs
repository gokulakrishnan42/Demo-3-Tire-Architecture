using CustomerApp.Model;
using CustomerApp.DAL;
namespace CustomerApp.BLL
{
    public class CustomerLogic
    {
        public int AddCustomer(CustomerModel cust)
        {
            CustomerData data= new CustomerData();  
            int value = data.AddCustomer(cust);
            return value;
        }


    }
}
