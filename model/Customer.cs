using SiemensTakeHome.model.exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace SiemensTakeHome.model
{
    public class Customer
    {
        private int customerId;
        private string firstName;
        private string lastName;
        private CustomerEmail email;

        public Customer(int customerId, string firstName, string lastName, string email)
        {
            this.customerId = customerId;
            this.firstName = firstName;
            this.lastName = lastName;
            this.email = new CustomerEmail(email);
        }

        public int CutomerId
        {
            get { return customerId; }
        }

        public string FirstName
        {   
            get { return firstName; }
        }

        public string LastName
        {
            get { return lastName; }
        }

        public CustomerEmail Email
        {
            get { return email; }
        }
    }

    public class CustomerEmail
    {
        private string emailBase;
        private string emailDomain;

        public CustomerEmail(string email)
        {
            processEmail(email);
        }

        private void processEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new InvalidArgumentException("Email cannot be empty.");

            try
            {
                MailAddress mailAddress = new MailAddress(email);

                
                int atIndex = email.LastIndexOf('@');

                emailBase = email.Substring(0, atIndex);
                emailDomain = email.Substring(atIndex + 1);                
            }
            catch (FormatException)
            {
                throw new InvalidArgumentException($"The string '{email}' is not a valid email format.");
            }
        }


        public string Email
        {
            get { return emailBase + "@" + emailDomain; }
            set { processEmail(value); }
        }

        public string EmailBase
        {
            get { return emailBase; }
        }

        public string EmailDomain
        {
            get { return emailDomain; }
        }
       
    }
}
