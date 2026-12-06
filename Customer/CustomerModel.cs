using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_in_c_.Customer
{
    internal class CustomerModel
    {
        public string name {  get; set; }
        public int age {  get; set; }
        public string moviename {  get; set; }
        public string genre {  get; set; }
        public float price {  get; set; }
        public string hall { get; set; }
        public CustomerModel() { }
        public CustomerModel(string name, int age,string moviname,float price,string hall,string genre)
        {
            this.name = name;
            this.age = age;
            this.moviename = moviname;
            this.price = price;
            this.hall = hall;
            this.genre = genre;

        }
        public void SetName(string name)
        {
            this.name=name;
        }
        public string GetName()
        {
            return this.name;
        }
        public void SetAge(int age)
        {
          this.age=age;
        }
       public int getAge()
       { 
            return age; 
       }

    }
}
