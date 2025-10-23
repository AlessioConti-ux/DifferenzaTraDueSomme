namespace DifferenzaTraDueSomme
{
    internal class Program
    {

        static int Fattoriale(int n)
        {
            int f = 1;

            while (n > 1)
            {


                f = n * f;
                n = n - 1;


            }

            return f;
        }

        static bool VerificaPari(int n)
        {
            if (n % 2 == 0)
            {

                return true;

            }
            else
            {

                return false;

            }

        }

        static int SommaFattoriali()
        {

            int s = 0;

            for (int i = 1; i <= 10; i++)
            {

                if (VerificaPari(i) == true)
                {

                    s = s + Fattoriale(i);

                }

            }
            return s;

        }

        static int SommaQuad()
        {

            int sQ = 0;

            for (int i = 1; i <= 10; i++)
            {

                if (VerificaPari(i) == false)
                {

                    sQ = sQ + i * i;

                }

            }

            return sQ;

        }

        static int DiffSomme() {

            int d = 0;

            d = SommaFattoriali() - SommaQuad();

            return d;
        }

    static void Main(string[] args){

            int p = DiffSomme();

            Console.WriteLine( p );

        }

    }
}

    







