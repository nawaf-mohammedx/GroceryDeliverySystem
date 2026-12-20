using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace GroceryDeliverySystem
{
    internal class Customer
    {
        //        الخصائص:
        //- Id
        //- Name
        //- Phone
        //- Address
        //المطلوب:
        //- إنشاء عميل جديد.
        //- عرض بيانات العميل.
        //- منع إدخال اسم فارغ.
        private int _id;
        private string _name;
        private string _phone;
        private string _address;

        private void check(string propertyName, object value)
        {
            if (value == null || (value is string str && string.IsNullOrWhiteSpace(str)))
            {
                throw new ArgumentException($"{propertyName} cannot be empty or whitespace.");
            }
        }
        public int Id
        {
            get { return _id; }
            private set { _id = value; }
        }
        public string Name { 
            get { return _name; }
            set
            {
               check(nameof(Name), value);
                _name = value;
            }
        }
        public string Phone
        {
            get { return _phone; }
            set
            {
               check(nameof(Phone), value);
                _phone = value;
            }
        }
        public string Address
        {
            get { return _address; }
            set
            {
               check(nameof(Address), value);
                _address = value;
            }
        }
    }
}