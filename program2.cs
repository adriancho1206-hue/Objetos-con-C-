Console.WriteLine(new Saludo().Decir("Ana"));

class Saludo
{
    public string Decir(string nombre) => $"Hola, {nombre}";
}