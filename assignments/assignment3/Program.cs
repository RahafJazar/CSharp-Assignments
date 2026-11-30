namespace assignment3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("\nQ1");
            #region Q01
            double[] prices = [25.0, 5, 40.0, 0, 33.75];
            Console.WriteLine($"Second  item is  : {prices[1]}");
            #endregion
            Console.WriteLine("\nQ2");
            #region Q02
            int[][] shelfCopies = [[3, 5], [1, 4]];
            Console.WriteLine($"copies is shelf1 , slot 0    : {shelfCopies[1][0]} ");
            #endregion
            Console.WriteLine("\nQ3");
            #region Q03
            printWelcomeMessage();
            #endregion
            Console.WriteLine("\nQ4");
            #region Q04
            printBookTitle("Clean Code");
            #endregion
            Console.WriteLine("\nQ5");
            #region Q05
            //passing by value with value type
            int pages = 40;
            Console.WriteLine("Pages Before method addBonusPages : "+pages);
            addBonusPages(pages);
            Console.WriteLine("Pages After method addBonusPages: " + pages);
            #endregion
            Console.WriteLine("\nQ6");
            #region Q06
            //passing by value with reference type
            Console.WriteLine("Prices[0] Before method applyDiscount : " + prices[0]);
            applyDiscount(prices);
            Console.WriteLine("Prices[0] After method applyDiscount : " + prices[0]);
            #endregion
            Console.WriteLine("\nQ7");
            #region Q07
            //passing by reference with value type
            Console.WriteLine("Pages Before method addBonusPagesByRef : " + pages);
            addBonusPagesByRef(ref pages);
            Console.WriteLine("Pages After method addBonusPagesByRef : " + pages);
            #endregion
            Console.WriteLine("\nQ8");
            #region Q08-(Extra)
            //passing by value(rereference)
            Console.WriteLine("Prices length Before method replaceArray : " + prices.Length);
            replaceArray(prices);
            Console.WriteLine("Prices length After method replaceArray : " + prices.Length);
            #endregion 
            #region Q08-(Origin)
            //passing by ref(rereference)
            Console.WriteLine("Prices length Before method replaceArrayRef : " + prices.Length);
            replaceArrayRef(ref prices);
            Console.WriteLine("Prices length After method replaceArrayRef : " + prices.Length);
            #endregion
            Console.WriteLine("\nQ9");
            #region Q09
            //try parse 
            bool isClean = tryGetPrice("Clean dode", out double price_);
            Console.WriteLine("IsClean : " + isClean);
            Console.WriteLine("TryParse : " + price_);
            #endregion
            Console.WriteLine("\nQ10");
            #region Q10
            //Optional Parameters 
            printBookInfo("Master Your Emotions");
            printBookInfo("Master Your Emotions", 230);
            #endregion
            Console.WriteLine("\nQ11");
            #region Q11
            //call parameters by names 
            printBookInfo( pages: 250 , title: "Master Your Emotions");
            #endregion
            Console.WriteLine("\nQ12");
            #region Q12
            //loop on string arr
            Console.WriteLine("Books Titles are :");
            printAllTitles(["Second Life","Under Story","ShatterMe"]);
            #endregion



            Console.ReadKey();
        }

       static  void printWelcomeMessage()
        {
            Console.WriteLine("Welcome to library!");
        }
       static  void printBookTitle(string  title)
        {
            Console.WriteLine("Book Title:" + title);
        }
        static void addBonusPages(int pages)
        {
            pages += 50;
        }
        static void applyDiscount( double[] prices)
        {
            prices[0] -= 5;
        }

        static void addBonusPagesByRef(ref int pages)
        {
            pages += 50;
        }
        static void replaceArrayRef(ref double[]prices)
        {
            prices = new double[] { 10.0, 12.5,15.0};

        }
        static void replaceArray( double[]prices)
        {
            prices = new double[] { 10.0, 12.5,15.0};

        }
        static bool tryGetPrice(string title,out double price)
        {
         if(title.Equals("Clean Code"))
            {
                price = 25.0;
                return true;
            }
            else
            {
                price = 0.0;
                return false;
            }

        

        }
        static void printBookInfo(string title , int pages = 300)
        {
            Console.WriteLine("Book title is: " + title + ", Pages are : "+ pages);
        }
        static void printAllTitles(string[] titles  )
        {
            foreach(var title in titles)
            {
                Console.WriteLine("*)"+title);
            }
        }
    }

    }

