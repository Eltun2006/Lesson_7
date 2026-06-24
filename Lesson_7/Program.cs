namespace Lesson_7
{

    public class Vector
    {
        public double X, Y, Z;
        public Vector(double x, double y, double z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        public double Guc()
        {
            return (X * X) + (Y * Y) + (Z * Z);
        }

        public static Vector operator +(Vector a, Vector b)
        {
            return new Vector(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
        }

        public static Vector operator -(Vector a, Vector b)
        {
            return new Vector(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
        }

        public static Vector operator *(Vector a, double reqem)
        {
            return new Vector(a.X * reqem, a.Y * reqem, a.Z * reqem);
        }

        public static Vector operator /(Vector a, double reqem)
        {
            return new Vector(a.X / reqem, a.Y / reqem, a.Z / reqem);
        }

        public static bool operator ==(Vector a, Vector b)
        {
            return a.X == b.X && a.Y == b.Y && a.Z == b.Z;
        }

        public static bool operator !=(Vector a, Vector b)
        {
            return !(a == b);  
        }


        public static bool operator >(Vector a, Vector b)
        {
            return a.Guc() > b.Guc();
        }

        public static bool operator <(Vector a, Vector b)
        {
            return a.Guc() < b.Guc();
        }

        public static bool operator >=(Vector a, Vector b)
        {
            return a.Guc() >= b.Guc();
        }

        public static bool operator <=(Vector a, Vector b)
        {
            return a.Guc() <= b.Guc();
        }

        public override string ToString()
        {
            return $"X: {X}, Y: {Y}, Z: {Z}";
        }

        public override bool Equals(object obj)
        {
            Vector diger = (Vector)obj;
            return this == diger;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Vector v1 = new Vector(2, 4, 6);
            Vector v2 = new Vector(1, 2, 3);

            Vector toplanmis = v1 + v2;
            Console.WriteLine(toplanmis.ToString());  

            bool boyukdurmu = v1 > v2;
            Console.WriteLine($"v1 v2-dən böyükdür? : {boyukdurmu}");  
        }
    }
}
