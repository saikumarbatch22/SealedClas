using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SealedClas
{
    /*
     * SealedClass: While defininf a class if we have used sealed keyword
     * which is called as sealed class.
     * Sealed class cannot be inherited.
     * We can create an object for sealed class
     * 
     * Example for sealed class: Thread.
     * 
     * When can we go for sealed class?
     * whenever a class required the static and non static members
     * and cannot be inherited , then we will go for sealed class.
     * 
     * 
     */
   sealed class Branch
    {
        int branchid;
        string branchname;
        public Branch(int  branchid, string branchname)
        {
            this.branchid = branchid;
            this.branchname = branchname;

        }
        internal void DisplayBranch()
        {
            Console.WriteLine("Branch id is " + branchid);
            Console.WriteLine("Branch name is "+branchname);
        }
    }
    class Employee:Branch
    {
         int eid;
         string ename;
        double esal;
        internal Employee(int  eid, string ename, double esal):base(101,"Hyderabad")
        {
            this.eid = eid;
            this.ename = ename;
            this.esal = esal;
        }
        internal void DisplayEmployee()
        {
            Console.WriteLine("Employee id is " + eid);
            Console.WriteLine("Employee name is " + ename);
            Console.WriteLine("Employee sal is " + esal);
            base.DisplayBranch();
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {

            Employee emp = new Employee(100, "Raj", 25000);
            emp.DisplayEmployee();
        }
    }
}
