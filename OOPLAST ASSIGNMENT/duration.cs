using System;

namespace OOPLAST_ASSIGNMENT
{
    public class duration
    {
        public int hour { get; set; }
        public int minutes { get; set; }
        public int seconds { get; set; }

        public duration(int hour, int minutes, int seconds)
        {
            this.hour = hour;
            this.minutes = minutes;
            this.seconds = seconds;
        }

        public duration(int thenoofseconds)
        {
            hour = thenoofseconds / 3600;
            minutes = (thenoofseconds % 3600) / 60;
            seconds = thenoofseconds % 60;
        }


        public override string ToString()
        {
            return $"hour : {hour}, minutes: {minutes}, seconds: {seconds}";
        }
        public override bool Equals(object obj)
        {
            if (obj == null || !(obj is duration Other))
            {
                return false;
            }

            return hour == Other.hour && minutes == Other.minutes && seconds == Other.seconds;
        }

        public override int GetHashCode()
        {
            return (hour, minutes, seconds).GetHashCode();
        }

        public static duration operator +(duration d1, duration d2)
        {
            return new duration(d1.hour + d2.hour,
                    d1.minutes + d2.minutes,
                    d1.seconds + d2.seconds);
        }

        public static duration operator -(duration d1, duration d2)
        {
            return new duration(d1.hour - d2.hour,
                    d1.minutes - d2.minutes,
                    d1.seconds - d2.seconds);
        }

        public static duration operator +(duration d1, int seconds)
        {
            int totalseconds = d1.noofseconds() + seconds;
            return new duration(totalseconds);
        }

        public static duration operator +(int seconds, duration d1)
        {
            return d1 + seconds;
        }


        public static duration operator ++(duration d)
        {
            return new duration(d.noofseconds() + 60);
        }

        public static duration operator --(duration d)
        {
            int total = d.noofseconds() - 60;
            return new duration(Math.Max(0, total));
        }

        public static bool operator >(duration d1, duration d2)
        {
            return d1.noofseconds() > d2.noofseconds();
        }
        public static bool operator <(duration d1, duration d2)
        {
            return d1.noofseconds() < d2.noofseconds();
        }
        public static bool operator >=(duration d1, duration d2)
        {
            return d1.noofseconds() >= d2.noofseconds();
        }
        public static bool operator <=(duration d1, duration d2)
        {
            return d1.noofseconds() <= d2.noofseconds();
        }


        public static implicit operator bool(duration d)
        {
            return d.noofseconds() > 0;
        }

        public static implicit operator DateTime(duration d)
        {
            return DateTime.Now.AddSeconds(d.noofseconds());
        }



        private int noofseconds()
        {
            return hour * 3600 + minutes * 60 + seconds;
        }
    }
}
