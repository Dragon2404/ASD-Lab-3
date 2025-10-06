class MyQueue
{
    int maxSize;
    string[] Q;
    int F = 1, R = 0;
    public MyQueue(int max_Size)
    {
        maxSize = max_Size;
        Q = new string[maxSize];
    }
    public void Insert(string x)
    {
        Q[++R] = x;
    }
    public string Remove()
    {
        return Q[F++];
    }
    public bool Empty()
    {
        return (F > R);
    }
}
class QueueDemo
{
    static void Main(string[] args)
    {
        string[] strs = { "  Петров   мяч жезл  ", "  Вася", "обруч   Москва", " паспорт" };
        
        
        MyQueue main_words = new MyQueue(30);

        string str;
        //do
        //{
        //    Console.Write("Input string: ");
        //    str = Console.ReadLine();

        //    if (str != "end")
        //        main_words.Insert(str);
        //}
        //while (str != "end");


        int main_words_count = 0;

        for (int i = 0; i <strs.Length; i++)
        {
            string str1 = strs[i];
            string[] word = str1.Split(' ');
            for (int j = 0; j < word.Length; j++)
            {
                string word1 = word[j];
                if (word1.Length>0 && char.IsUpper(word1[0]))
                {
                    main_words_count++;
                    main_words.Insert(word1);
                }
            }
        }


        Console.WriteLine("Слова собственные:");
        while (!main_words.Empty())
        {
            str = main_words.Remove();
            Console.Write(str + " ");
        }
        Console.WriteLine();

        Console.WriteLine("В очереди всего слов: " + main_words_count);
    }
    
}