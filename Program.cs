//numeros
// textos

int VerificarInteiro()
{
    // Subescopo verificarInteiro
    string entrada;
    bool converteu;
    int numero;
    do
    {
        Console.WriteLine("Digite um número: ");
        entrada = Console.ReadLine();
        converteu = int.TryParse(entrada, out numero);
    } while (!converteu);
    return numero;
}

// Escopo global 
int valor1 = VerificarInteiro();
int valor2 = VerificarInteiro();
int resultado = valor1 + valor2;
Console.WriteLine($"o resultado é {resultado}");

// Criar um metodo chamado VerificaTexto()
// Retorna String
// Criar uma variavel bool estaVazia;
// Atribuir a variavel a string.IsNulloriwhiteSpace(Aqui dentro vai a entrada do usuario);
// Condição While -> estaVazia == true

string VerificaTexto()
{
    string entrada;
    bool estaVazia;
    do
    {
        Console.WriteLine("Digite um texto");
        entrada = Console.ReadLine();
        estaVazia = string.IsNullOrWhiteSpace(entrada);
    } while (estaVazia);
      return entrada;
}
string texto = VerificaTexto();
Console.WriteLine($"O texto digitado é \"{texto}\"");