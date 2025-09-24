
class Program
{
    static void Main()
    {
        string[] opciones = { "piedra", "papel", "tijera" };
        Random random = new Random();
        bool jugarDeNuevo = true;

        while (jugarDeNuevo)
        {
            Console.WriteLine("\n¡Bienvenido a Piedra, Papel o Tijera!");
            Console.WriteLine("Elige tu jugada (escribe 'piedra', 'papel' o 'tijera'):");

            string? entrada = Console.ReadLine();
            string jugadaUsuario = entrada?.ToLower() ?? "piedra";

            // Validar la entrada del usuario
            while (!opciones.Contains(jugadaUsuario))
            {
                Console.WriteLine("Por favor, elige una opción válida (piedra, papel o tijera):");
                entrada = Console.ReadLine();
                jugadaUsuario = entrada?.ToLower() ?? "piedra";
            }

            // Generar jugada de la computadora
            string jugadaComputadora = opciones[random.Next(opciones.Length)];

            Console.WriteLine($"\nTu jugada: {jugadaUsuario}");
            Console.WriteLine($"Computadora: {jugadaComputadora}");

            // Determinar el ganador
            if (jugadaUsuario == jugadaComputadora)
            {
                Console.WriteLine("\n¡Empate!");
            }
            else if (
                (jugadaUsuario == "piedra" && jugadaComputadora == "tijera") ||
                (jugadaUsuario == "papel" && jugadaComputadora == "piedra") ||
                (jugadaUsuario == "tijera" && jugadaComputadora == "papel"))
            {
                Console.WriteLine("\n¡Ganaste!");
            }
            else
            {
                Console.WriteLine("\n¡La computadora gana!");
            }

            Console.WriteLine("\n¿Quieres jugar de nuevo? (s/n):");
            string? respuesta = Console.ReadLine();
            jugarDeNuevo = respuesta?.ToLower().StartsWith("s") ?? false;
        }

        Console.WriteLine("\n¡Gracias por jugar!");
    }
}
