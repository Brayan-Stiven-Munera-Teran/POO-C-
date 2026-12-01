var gato = new Mascota("firu", 3);
gato.Presentarme();

class Mascota(string nombre, int edad)

{
    public void Presentarme() =>
        Console.WriteLine($"Soy {nombre} y tengo {edad} años");
}