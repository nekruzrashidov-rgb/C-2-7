using Main;

public class Date
{
    public int day { get; set; }
    public int month { get; set; }
    public int year { get; set; }

    public Date()
    {
        day = 1;
        month = 1;
        year = 2000;
    }

    public Date(int day)
    {
        this.day = day;
        this.month = 1;
        this.year = 2000;
    }

    public Date(int day, int month)
    {
        this.day = day;
        this.month = month;
        this.year = 2000;
    }

    public Date(int day, int month, int year)
    {
        this.day = day;
        this.month = month;
        this.year = year;
    }

    public void SetDate(int day, int month, int year)
    {
        this.day = day;
        this.month = month;
        this.year = year;
    }

    public int GetDay()   { return day; }
    public int GetMonth() { return month; }
    public int GetYear()  { return year; }

    public override string ToString()
    {
        return $"{day:D2}/{month:D2}/{year}";
    }
}