using System;

namespace OOPLAST_ASSIGNMENT
{
    public class baseclass
    {
        public virtual void displaymessage()
        {
            Console.WriteLine("message from baseclass");
        }
    }
    public class derivedclass1 : baseclass 
    {
        public override void displaymessage() 
        { 
            Console.WriteLine("message from derivedclassone (override)"); 
        }
    }
    public class derivedclass2 : baseclass 
    {
        public new void displaymessage()
        {
            Console.WriteLine("message from derivedclasstwo (new)");
        }

    }
}
