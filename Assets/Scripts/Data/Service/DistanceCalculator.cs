using System.Collections.Generic;

public class DistanceCalculator
{
    private static Dictionary<string, int> sizeToValue = new Dictionary<string, int>()
    {
        {"huge", 10},
        {"big", 8},
        {"medium", 6},
        {"small", 4},
        {"tiny", 2}
    };
    /*
    public static int GetNumberOfScreens(Country destination, Country starting)
    {
        int destinationValue = sizeToValue[destination.size];
        int startingValue = sizeToValue[starting.size];
        int screen = (destinationValue + startingValue) / 2;
        return screen;
    }
    */
}

