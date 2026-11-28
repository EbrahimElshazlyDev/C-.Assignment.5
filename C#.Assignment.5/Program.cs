namespace C_.Assignment._5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q.1
            // Q1
            //double[] prices = { 25.5, 40.0, 33.75 };
            //Console.WriteLine(prices[1]);
            
            #endregion

            #region Q.2
            //int[,] ShelfCopies = { {3,5 }, {1,4 } };
            //Console.WriteLine(ShelfCopies[1,0]);
            #endregion

            #region Q.3
            //PrintWelcomeMessage();
            #endregion

            #region Q.4
            // PrintBookTitle("Clean Code");
            #endregion

            #region Q.5
            //int originalpages = 400;
            //Console.WriteLine($"Befor change : {originalpages}");
            //AddBonusPages( originalpages );
            //Console.WriteLine($"After change : {originalpages}");

            //After AddBounus stay 400 Because Passing By Value type 
            #endregion

            #region Q.6
            //double[] originialprice = { 25.5, 40.0 };
            //ApplyDiscount(originialprice);
            //Console.WriteLine(originialprice[0]);
            #endregion

            #region Q.7
            //int originalpages = 400;
            //Console.WriteLine($"Befor change : {originalpages}");
            //AddBonusPagesByRef(ref originalpages );
            //Console.WriteLine($"After change : {originalpages}");
            //After AddBounsBy ref originialpages become 450 Becuse passing by refrence and originailpages refrence from heab or pionter in heab
            #endregion

            #region Q.8
            //double[] orprice = { 5.5, 6.8, 1.5 };
            //ReplaceArray(ref orprice);
            //Console.WriteLine(orprice.Length);
            #endregion

            #region Q.9
            //string newtitle = "Clean Code";
            //bool isfound = TryGetprice(newtitle, out double price);
            //Console.WriteLine($"Is {newtitle} found : {isfound} , price = {price} ");

            #endregion

            #region Q.10
            //PrintBookInfo("Clean Code ");
            //PrintBookInfo("Clean Code ", 450);

            #endregion

            #region Q.11
            // PrintBookInfo(pages: 450, title: "Clean Code");
            #endregion

            #region Q.12
            //string Book01 = "C#";
            //string Book02 = "Java";
            //string Book03 = "C++";
            // PrintAllTitles(Book01, Book02,Book03);
            #endregion

        }
        #region Q.3.method
        //public static void PrintWelcomeMessage()
        //{
        //    Console.WriteLine("Welcome to the Library!");
        //}
        #endregion

        #region Q.4
        //public static void PrintBookTitle(string title)
        //{ 
        //    Console.WriteLine($"Book title "+title);
        //}
        #endregion

        #region Q.5
        //public static void AddBonusPages(int pages)
        //{

        //    pages += 50;
        //}

        #endregion

        #region Q.6
        //public static void ApplyDiscount(double[] prices)
        //{
        //    prices[0] -= 5;

        //}
        #endregion

        #region Q.7
        //public static void AddBonusPagesByRef(ref int pages)
        //{

        //    pages += 50;
        //}

        #endregion

        #region Q.8
        //public static void ReplaceArray(ref double[] prices)
        //{
        //    prices = new double[] {10.0, 12.5 ,15.0 } ;
        //}

        #endregion

        #region Q.9
        //  static bool TryGetprice (string title , out double price)
        //{
        //    if(title=="Clean Code")
        //    {
        //        price =25.5;
        //        return true;
        //    }
        //    else
        //    {
        //        price = 0;
        //        return false;
        //    }
        //}
        #endregion

        #region Q.10 ,11
        //public static void PrintBookInfo(string title, int pages = 300)
        //{
        //    Console.WriteLine($"Book : {title} , pages: {pages}");
        //}
        #endregion

        #region Q.12
        //public static void PrintAllTitles(params string[] titles)
        //{
        //    foreach (string title in titles)
        //    {
        //        Console.WriteLine(title);
        //    }
        //}
        #endregion
    }
}
