namespace C__Bascis_Session05
{
    
    
    internal class Program
    {
       
        static void Main()
        {
            Book b = new Book();


            #region Question 1
            //Console.WriteLine(b.password);
            /* الكوود بيطلع ايرور عشان عاملين private هيشتغل جوا ال class book بس */
            #endregion

            #region Question 2
            // Console.WriteLine(b.copiesInStock);
            /* في حاله ال internal */
            /* بقدر اشغل عادي لو ال تو كلاس في نفس البروجكت */
            #endregion

            #region Question 3
            //b.Title = "shahd";
            //Console.WriteLine(b.Title);
            #endregion

            #region Question 4
            //b.Genre = Genre.Science;
            //Console.WriteLine(b.Genre);
            #endregion

            #region Question 5
            //Console.WriteLine((int)Genre.Fiction);
            //Console.WriteLine((int)Genre.NonFiction);
            //Console.WriteLine((int)Genre.Science);
            #endregion

            #region Question 6
            //int genreNumber = 1;
            //Genre genre = (Genre)genreNumber;
            //Console.WriteLine(genre);
            #endregion

            #region Question7
            //Genre genre1 = Genre.Fiction;
            //string result = genre1.ToString();
            //Console.WriteLine(result);
            #endregion

            #region Question 8 
            //string genreText = "Science";
            //Genre genre2 = Enum.Parse<Genre>(genreText);
            //Console.WriteLine(genre2);

            #endregion

            #region Question 9 
            //string genreText1 = "Mystery";
            //if (Enum.TryParse<Genre>(genreText1, out Genre genre))
            //{
            //    Console.WriteLine(genre);
            //}
            //else
            //{
            //    Console.WriteLine("Unkwon genre");
            //}
            #endregion
        }

    }
}
