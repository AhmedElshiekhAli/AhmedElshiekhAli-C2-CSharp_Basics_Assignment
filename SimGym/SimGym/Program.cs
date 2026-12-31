namespace SimGym
{
    public enum PlanType
    {
        Monthly,
        Yearly,
        Vip
    }
    public enum MemberStatus
    {
        Active,
        Ended,
        None
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            DateOnly today=new DateOnly(2026,12,30);
            string[] name = new string[8];
            PlanType[]plan= new PlanType[8];
            DateOnly?[] dateEnd=new DateOnly?[8];
            
            name[0] = "Mona";
            plan[0] = PlanType.Monthly;
            dateEnd[0] = new DateOnly(2027, 1, 9);

            
            name[1] = "Omar";
            plan[1] = PlanType.Monthly;
            dateEnd[1] = null;

            
            name[2] = "Sara";
            plan[2] = PlanType.Vip;
            dateEnd[2] = new DateOnly(2027, 6, 28);

            
            name[3] = "Ali";
            plan[3] = PlanType.Monthly;
            dateEnd[3] = new DateOnly(2026, 12, 25);

            
            name[4] = "Huda";
            plan[4] = PlanType.Yearly;
            dateEnd[4] = new DateOnly(2026, 12, 30);

           
            name[5] = "Adel";
            plan[5] = PlanType.Yearly;
            dateEnd[5] = new DateOnly(2027, 3, 1);

            
            name[6] = "Salma";
            plan[6] = PlanType.Vip;
            dateEnd[6] = new DateOnly(2026, 11, 30);

            
            name[7] = "Hany";
            plan[7] = PlanType.Monthly;
            dateEnd[7] = null;
            //------------------------------
            Console.WriteLine("THE DOOR");
            int inside = 0;
            int entered = 0;
            int refused = 0;
            int capacity = 4;

            for (int j = 0; j < name.Length; j++)
            {
                if (inside == capacity)
                {
                    Console.WriteLine("The gym is full");
                    break;
                }

                int i = j;

                if (dateEnd[i] is null)
                {
                    Console.WriteLine($"{name[i]}: no subscription");
                    refused++;
                    continue;
                }

                int daysLeft = dateEnd[i]!.Value.DayNumber - today.DayNumber;

                if (daysLeft >= 0)
                {
                    Console.WriteLine($"{name[i]}: welcome, {daysLeft} days left");
                    inside++;
                    entered++;
                }
                else
                {
                    Console.WriteLine($"{name[i]}: ended {Math.Abs(daysLeft)} days ago");
                    refused++;
                }
            }

            int waiting = name.Length - entered - refused;

            Console.WriteLine($"Entered {entered}, refused {refused}, waiting {waiting}");
        }
        public static DateOnly GetToday()
        {
            DateOnly today = DateOnly.FromDateTime(DateTime.Today);
            return today;
        }
        public static int? GetDaysLeft(DateOnly? Date)
        {
            if (Date is null) return null;
            DateOnly today = GetToday();
            int daysLeft = Date.Value.Day-today.DayNumber;
            return daysLeft;
        }
        public static MemberStatus GetStatus(DateOnly? Date)
        {
            if (Date is null) return MemberStatus.None;
            DateOnly today = GetToday();
            if (today > Date) return MemberStatus.Ended;
            else return MemberStatus.Active;
        }
        public static int FindMember(string[]names,string name)
        {
            if (names is null) return -1;
            for(int i=0;i<names.Length;i++)
            {
                if(names[i] == name) return i;
            }
            return -1;
        }
        public static decimal GetPrice(PlanType Plan,int Months)
        {
            decimal Price=0m;
            if (Plan == PlanType.Monthly)Price = 500m;
            else if(Plan == PlanType.Yearly)Price = 400m;  
            else if(Plan==PlanType.Vip) Price = 900m;
            if (Months >= 6)Price = Price - Price * 0.1m;
            return Price;
        }
        public static DateOnly Renew (DateOnly? Date,int months, DateOnly today)
        {
            if (months < 1) throw new ArgumentException("");
            if (Date is null || today > Date)
                return today.AddMonths(months);
            return Date.Value.AddMonths(months);
        }
        public static DateTimeOffset ToCairo(DateTimeOffset utc)
        {
            TimeZoneInfo zone = TimeZoneInfo.FindSystemTimeZoneById("Africa/Cairo");
            DateTimeOffset Cairo = TimeZoneInfo.ConvertTime(utc, zone);
            return Cairo;
        }
        public static TimeSpan GetVisit(TimeOnly? TimeIN,TimeOnly? TimeOUT)
        {
            if(TimeIN is null|| TimeOUT is null) return TimeSpan.Zero;
            TimeSpan Dif = TimeOUT.Value - TimeIN.Value;
            return Dif;
        }
    }
}
