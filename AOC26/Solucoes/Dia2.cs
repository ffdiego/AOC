using AOC.Core;

namespace AOC26;

public class Dia2 : ISolucionador
{
    class Robot
    {
        private int position = 0;
        private IEnumerable<char> Waypoints;

        public Robot(char startingColor = 'r')
        {
            this.Waypoints = WayPointsGenerator();

            GoToColor(startingColor);
        }

        public int RunProgram(string program)
        {
            foreach (char color in program)
            {
                GoToColor(color);
            }
            return position;
        }

        private IEnumerable<char> WayPointsGenerator()
        {
            List<char> items = [.. "roygbv"];

            while (true)
                foreach (var item in items)
                    yield return item;
        }

        private void GoToColor(char color)
        {
            while (Waypoints.Take(1).First() != color)
            {
                position++;
            }
        }
    }

    public string SolucaoParte1(string input)
    {
        Robot robot = new();

        return "";
    }
}
