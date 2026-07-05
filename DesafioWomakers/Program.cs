/*
Desafio 1: Temperatura do paciente
O usuário informa a temperatura do paciente (em °C) e o sistema classifica.
Regras:
temperatura > 38 → Febre
temperatura >= 35 e <= 38 → Temperatura normal
temperatura < 35 → Hipotermia
Exemplo de entrada e saída:
Digite a temperatura do paciente: 36.5
Resultado: Temperatura normal
Conceitos avaliados: Variáveis, double, if/else if/else (módulos 2, 4).
*/

/*Console.Write("Digite a temperatura do paciente: ");
double temperatura = Convert.ToDouble(Console.ReadLine());

if (temperatura > 38)
{
    Console.WriteLine("Resultado: Febre");
}
else if (temperatura >= 35 && temperatura <= 38)
{
    Console.WriteLine("Resultado: Temperatura normal");
}
else
{
    Console.WriteLine("Resultado: Hipotermia");
}*/

/*Desafio 2: Conversor de moedas (Real, Dólar, Euro)
Crie uma aplicação que converta valores entre Real (R), Dólar (D) e Euro (E). As cotações podem ficar fixas no código.
Cotações fixas:
1 Dólar = R$ 5,00
1 Euro = R$ 5,85
1 Euro = US$ 1,16
Regras:
O sistema deve pedir: o valor, a moeda de origem (R, D ou E) e a moeda de destino (R, D ou E).
Use switch para escolher a conversão correta.
A aplicação deve permitir todas as conversões: R↔D, R↔E, D↔E.
Exemplo de entrada e saída:
Digite o valor: 100
Moeda de origem (R, D, E): D
Moeda de destino (R, D, E): R
Resultado: US$ 100 = R$ 500,00
Conceitos avaliados: Variáveis, double, switch (módulos 2, 3, 6).

Console.Write("Digite o valor: ");
double valor = Convert.ToDouble(Console.ReadLine());

Console.Write("Moeda de origem (R, D, E): ");
string origem = Console.ReadLine();

Console.Write("Moeda de destino (R, D, E): ");
string destino = Console.ReadLine();

double resultado = 0;

double dolarParaReal = 5.00;
double euroParaReal = 5.85;
double euroParaDolar = 1.16;

string conversao = origem + destino;

switch (conversao)
{
    case "DR":
        resultado = valor * dolarParaReal;
        Console.WriteLine($"Resultado: US$ {valor} = R$ {resultado:F2}");
        break;

    case "RD":
        resultado = valor / dolarParaReal;
        Console.WriteLine($"Resultado: R$ {valor} = US$ {resultado:F2}");
        break;

    case "ER":
        resultado = valor * euroParaReal;
        Console.WriteLine($"Resultado: € {valor} = R$ {resultado:F2}");
        break;

    case "RE":
        resultado = valor / euroParaReal;
        Console.WriteLine($"Resultado: R$ {valor} = € {resultado:F2}");
        break;

    case "ED":
        resultado = valor * euroParaDolar;
        Console.WriteLine($"Resultado: € {valor} = US$ {resultado:F2}");
        break;

    case "DE":
        resultado = valor / euroParaDolar;
        Console.WriteLine($"Resultado: US$ {valor} = € {resultado:F2}");
        break;

    case "RR":
        Console.WriteLine($"Resultado: R$ {valor} = R$ {valor:F2}");
        break;

    case "DD":
        Console.WriteLine($"Resultado: US$ {valor} = US$ {valor:F2}");
        break;

    case "EE":
        Console.WriteLine($"Resultado: € {valor} = € {valor:F2}");
        break;

    default:
        Console.WriteLine("Conversão inválida.");
        break;
}*/

/* Desafio 3: Pares de 200 a 0
Crie um programa que conte de 200 até 0 (decrescente) e mostre apenas os números pares.
Exemplo de entrada e saída:
200 198 196 194 ... 2 0
Conceitos avaliados: Laço for decrescente + operador % (módulos 3 e 7).*/

/*for (int numero = 200; numero >= 0; numero--)
{
    if (numero % 2 == 0)
    {
        Console.Write(numero + " ");
    }
}*/

/*Desafio 4: Sistema de cálculo de IMC
O usuário informa o peso e a altura. O sistema calcula o IMC e classifica.
Fórmula: IMC = peso / (altura × altura)
Regras:
IMC < 18.5 → Abaixo do peso
IMC >= 18.5 e < 25 → Peso normal
IMC >= 25 e < 30 → Sobrepeso
IMC >= 30 → Obesidade
Exemplo de entrada e saída:
Digite seu peso (kg): 65
Digite sua altura (m): 1.70
Seu IMC: 22,49 → Peso normal
Conceitos avaliados: Variáveis, double, if/else if/else (módulos 2, 3, 4).*/


/* Console.Write("Digite seu peso (kg): ");
double peso = Convert.ToDouble(Console.ReadLine());

Console.Write("Digite sua altura (m): ");
double altura = Convert.ToDouble(Console.ReadLine());

double imc = peso / (altura * altura);

if (imc < 18.5)
{
    Console.WriteLine($"Seu IMC: {imc:F2} → Abaixo do peso");
}
else if (imc >= 18.5 && imc < 25)
{
    Console.WriteLine($"Seu IMC: {imc:F2} → Peso normal");
}
else if (imc >= 25 && imc < 30)
{
    Console.WriteLine($"Seu IMC: {imc:F2} → Sobrepeso");
}
else
{
    Console.WriteLine($"Seu IMC: {imc:F2} → Obesidade");
}*/

/*Desafio 5: Controle de estoque
Crie um sistema para controlar o estoque de um produto. O estoque começa em 0.
Regras:
Menu: 1 - Mostrar estoque | 2 - Adicionar produtos | 3 - Remover produtos | 4 - Sair
Ao adicionar/remover, peça a quantidade.
Não permitir remover uma quantidade maior do que existe em estoque (mostrar mensagem de erro).
Após cada operação, mostrar o estoque atualizado e voltar ao menu.
Exemplo de entrada e saída:
Estoque atual: 0
Opção: 2
Quantos produtos adicionar? 50
Estoque atual: 50
Opção: 3
Quantos produtos remover? 80
Operação inválida! Estoque atual: 50.
Estoque atual: 50
Conceitos avaliados: while + switch + if (limite de remoção) (módulos 4, 6, 8).
*/

int estoque = 0;
int opcao = 0;
int quantidade = 0;

while (opcao != 4)
{
    Console.WriteLine("Menu:");
    Console.WriteLine("1 - Mostrar estoque");
    Console.WriteLine("2 - Adicionar produtos");
    Console.WriteLine("3 - Remover produtos");
    Console.WriteLine("4 - Sair");

    Console.Write("Opção: ");
    opcao = Convert.ToInt32(Console.ReadLine());

    switch (opcao)
    {
        case 1:
            Console.WriteLine("Estoque atual: " + estoque);
            break;

        case 2:
            Console.Write("Quantos produtos adicionar? ");
            quantidade = Convert.ToInt32(Console.ReadLine());

            estoque = estoque + quantidade;

            Console.WriteLine("Estoque atual: " + estoque);
            break;

        case 3:
            Console.Write("Quantos produtos remover? ");
            quantidade = Convert.ToInt32(Console.ReadLine());

            if (quantidade > estoque)
            {
                Console.WriteLine("Operação inválida! Estoque atual: " + estoque);
            }
            else
            {
                estoque = estoque - quantidade;
                Console.WriteLine("Estoque atual: " + estoque);
            }

            break;

        case 4:
            Console.WriteLine("Saindo...");
            break;

        default:
            Console.WriteLine("Opção inválida.");
            break;
    }

    Console.WriteLine();
}