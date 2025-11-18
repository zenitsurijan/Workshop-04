using System;

namespace Week_4
{
    // Correct Enum Declaration
    public enum DaytimeEnum
    {
        Weekday,
        Weekend
    }

    // Record Declaration
    public record Book(string title, string author, double price);
}