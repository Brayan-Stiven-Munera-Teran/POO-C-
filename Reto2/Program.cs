var r = new Rectangulo(3, 4);
Console.WriteLine(r.Area());       // 12
Console.WriteLine(r.Perimetro());  // 14

class Rectangulo(double ancho, double alto)
{
    public double Area() => ancho * alto;
    public double Perimetro() => 2 * (ancho + alto);
}