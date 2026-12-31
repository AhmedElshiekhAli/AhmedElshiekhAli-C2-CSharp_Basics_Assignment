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
