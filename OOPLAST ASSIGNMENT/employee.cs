using System;


namespace OOPLAST_ASSIGNMENT
{
    public class employee
    {
        public virtual void Work()
        {
            Console.WriteLine("employee is Working");
        }
    }
    public class manager:employee 
    {
        public override void Work() 
        {
            base.Work();
            Console.WriteLine("manager is managing");
        }
    }

}
