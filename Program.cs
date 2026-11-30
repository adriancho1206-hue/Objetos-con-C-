var gato = new Mascota("Misu", 3);
gato.Presentarse();

Console.writeLine(new Saludo().Decir("Ana"));
Punto1.Ejecutar();
Punto2.Ejecutar();
Punto3.Ejecutar();
class Mascota(string nombre, int edad)
{
    public void Presentarse() =>
        Console.WriteLine($"Soy {nombre} y tengo {edad} años.");
}