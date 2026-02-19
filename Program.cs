namespace IceTask1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter the students full name: ");
            var studentName = Console.ReadLine();
            Console.Write("Enter first score: ");
            var firstVal = int.Parse(Console.ReadLine());
            Console.Write("Enter second score: ");
            var secondVal = int.Parse(Console.ReadLine());
            Console.Write("Enter third score: ");
            var thirdVal = int.Parse(Console.ReadLine());
            var averageGrade = (firstVal + secondVal + thirdVal) / 3;
            string finalGrade;
            

            "hello".ToUpper();
            if(studentName!=null)
            Console.WriteLine("Student Name: " + (studentName.Substring(0,1).ToUpper()+studentName.Substring(1, studentName.Length-1))
                +"\nfirst score: "+firstVal+"%"
                +"\nsecond score: "+secondVal + "%"
                + "\nthird score: "+thirdVal + "%"
                +"\nAverage Score: "+averageGrade+"%"
                +"Final Result: ");

        }
    }
}
