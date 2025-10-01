using CustomerApp.DAL.Common;
using Microsoft.Data.SqlClient;
using CustomerApp.Model;

namespace CustomerApp.DAL
{
    public class CustomerData : SQLHelper
    {
        public int AddCustomer(CustomerModel cust)
        {
            string sql = "INSERT INTO Customer (Name,Email,Age) VALUES (@Name,@Email,@Age);";
            Dictionary<string, string> parameters = new Dictionary<string, string>
            {
               { "@Name", cust.name },
               { "@Email", cust.email },
               { "@Age", cust.age.ToString()}
            };
            int value = ExcuteQuery(sql, parameters);
            return value;
        }
    }
    
    
    
       
    
    
       
    
}

    


