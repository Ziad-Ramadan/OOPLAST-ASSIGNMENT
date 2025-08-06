using System;

namespace OOPLAST_ASSIGNMENT
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region partone q1
            //calculator summethod = new calculator();
            //int sumone = summethod.add(1, 2);
            //int sumtwo = summethod.add(1, 2, 3);
            //double sumthree = summethod.add(1.236, 2.02);
            //Console.WriteLine(sumone);
            //Console.WriteLine(sumtwo);
            //Console.WriteLine(sumthree);
            #endregion
            #region partone q2
            //rectangle rectangleone = new rectangle();
            //rectangle rectangletwo = new rectangle(10,20);
            //rectangle rectanglethree = new rectangle(7);
            #endregion
            #region part one q3
            //Complex numone = new Complex(1, 2);
            //Complex numtwo = new Complex(2, 3);
            //Complex sum;
            //sum = numone + numtwo;
            //Console.WriteLine(sum);
            //Complex sub;
            //sub = numone - numtwo;
            //Console.WriteLine(sub);
            #endregion
            #region part one q4
            //employee emp = new employee();
            //emp.Work();
            //manager mgr = new manager();
            //mgr.Work();
            #endregion
            #region part one q5
            //baseclass one = new derivedclass1();
            //one.displaymessage();
            //baseclass two = new derivedclass2();
            //two.displaymessage();
            #endregion
            #region part two three one 
            //duration D1 = new duration(1, 10, 15);
            //Console.WriteLine(D1.ToString());
            #endregion

            #region part two three two 
            duration D1 = new duration(3600);
            //Console.WriteLine(D1.ToString());
            #endregion
            #region part two three three 
            duration D2 = new duration(7800);
            //Console.WriteLine(D2.ToString());
            #endregion
            #region part two three four 
            duration D3 = new duration(666);
            //Console.WriteLine(D3.ToString());
            #endregion

            #region part two four one 
            D3 = D1 + D2;
            Console.WriteLine("d1 + d2 = " + D3);
            #endregion
            #region part two four two 
            D3 = D1 + 7800;
            Console.WriteLine("d1 + 7800 = " + D3);
            #endregion
            #region part two four three 
            D3 = 666 + D3;
            Console.WriteLine("666 + d3 = " + D3);
            #endregion
            #region part two four four 
            D3 = ++D1;
            Console.WriteLine("++d1 = " + D3);
            #endregion
            #region part two four five 
            D3 = --D2;
            Console.WriteLine("--d2 = " + D3);
            #endregion
            #region part two four six 
            D1 = D1 - D2;
            Console.WriteLine("d1 - d2 = " + D1);
            #endregion
            #region part two four seven 
            Console.WriteLine($"{D1 > D2}");
            #endregion
            #region part two four eight 
            Console.WriteLine($"{D1 <= D2}");
            #endregion
            #region part two four nine 
            if (D1)
                Console.WriteLine("d1 number not equal zero");
            #endregion
            #region part two four ten 
            DateTime dt = (DateTime)D1;
            Console.WriteLine($"{dt}");
            #endregion











        }
    }
}
