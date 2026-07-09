using System;
using System.Collections.Generic;
using DTOs;
using DataAccess; 

namespace Business
{
    public class CustomerBusiness
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public int CustomerID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public DateTime CreatedAt { get; set; }

        public CustomerDTO CustomerDTO
        {
            get
            {
                return new CustomerDTO(this.CustomerID, this.FirstName, this.LastName, this.Email, this.Phone, this.CreatedAt);
            }
        }

        public CustomerBusiness()
        {
            this.CustomerID = -1;
            this.FirstName = string.Empty;
            this.LastName = string.Empty;
            this.Email = string.Empty;
            this.Phone = string.Empty;
            this.CreatedAt = DateTime.Now;
            Mode = enMode.AddNew;
        }

        private CustomerBusiness(CustomerDTO dto, enMode cMode = enMode.Update)
        {
            this.CustomerID = dto.CustomerID;
            this.FirstName = dto.FirstName;
            this.LastName = dto.LastName;
            this.Email = dto.Email;
            this.Phone = dto.Phone;
            this.CreatedAt = dto.CreatedAt;
            Mode = cMode;
        }

        public static CustomerBusiness Find(int customerID)
        {
            var dto = CustomerDataAccess.GetCustomerById(customerID);
            if (dto != null)
                return new CustomerBusiness(dto, enMode.Update);
            else
                return null;
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewCustomer())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    return false;

                case enMode.Update:
                    return _UpdateCustomer();
            }
            return false;
        }

        private bool _AddNewCustomer()
        {
            this.CustomerID = CustomerDataAccess.AddCustomer(this.CustomerDTO);
            return (this.CustomerID != -1);
        }

        private bool _UpdateCustomer()
        {
            return CustomerDataAccess.UpdateCustomer(this.CustomerDTO);
        }

        public static bool Delete(int customerID)
        {
            return CustomerDataAccess.DeleteCustomer(customerID);
        }

        public static List<CustomerDTO> GetAllCustomers()
        {
            return CustomerDataAccess.GetAllCustomers();
        }

        public static List<CustomerDTO> SearchCustomers(string searchKeyword)
        {
            return CustomerDataAccess.SearchCustomers(searchKeyword);
        }
    }
}