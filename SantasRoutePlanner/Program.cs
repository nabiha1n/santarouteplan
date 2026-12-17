namespace SantasRoutePlanner
{
    internal class Program
    {
        struct houseData
        {
            public int houseID;
            public int X;
            public int Y;
            public int weight;
            public string status;
            public houseData (string HouseID, int x, int y, int Weight, string Status)
            {
                houseID = HouseID

            }
        }
        // Create a structure to store the house data

        static void Main(string[] args)
        {
            StreamReader santa = new StreamReader("houseData.txt");

            // guidelines on how to get the data from the text file
            // you will need to replace this with your code for the task
            string line = santa.ReadLine();
            string[] lineDataSplit = line.Split(','); // creates an array by splitting the line by ,
            Console.WriteLine(lineDataSplit[0]); // oututs the first value of the line
            houseData[] niceHouses = new houseData[1000];
            int niceCount = 0;
            while (!santa.EndOfStream)
            {
                string line = santa.ReadLine();
                string[] lineDataSplit = line.Split(',');
                if (lineDataSplit[4] =="Nice")
                { 


                 
                    
                }

            }
        static int naughtyornice(string[] lineDataSplit )
        {
            
        }
    }
}
