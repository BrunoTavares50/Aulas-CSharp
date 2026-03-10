//! Variaveis
//! Tipos primitivos

//! Inteiros
// int idadeMinima = 10; //* 0 até 255
//* short (-32768 a 32767)
//* int (-2bi a 2bi)
//* long (> 2bi)
// Console.WriteLine(idadeMinima);

//! Reais
// float notaMedia = 7.5f;
// double temperatura = 22.37;
// decimal preco = 19.99m;
// Console.WriteLine($"Nota media: {notaMedia}");
// Console.WriteLine($"Temperatura: {temperatura}");
// Console.WriteLine($"Preço: {preco}");

//* ============================================================================================
//! Booleano
// bool maiorIdade = true; //*verdadeiro
// bool menorIdade = false; //*falso

//* ============================================================================================
//! Tipos para texto
// char letra = 'a'; //* para uma unica letra
// string mensagem = "Olá mundo!";
// Console.WriteLine($"{mensagem} / Hola mundo!");

//* ============================================================================================
//* Declaração e atribuição

// int ano; //* declaração de variável
// ano = 2026; //* inicialização de variável

// int pontos = 10;

// var cidade = "machu pichu";
// var media = 8.2;
// Console.WriteLine($"{media.GetType()}");

//* ============================================================================================
//* Constantes
// const double pi = 3.14159;
// pi = 5;

//* ============================================================================================
//* Parse => converter tipos de dados

// string entrada = "25";
// int idade = int.Parse(entrada);
// Console.WriteLine($"{idade}");
// Console.WriteLine($"{idade.GetType()}");

// double a = 9.7;
// int b = (int)a;
// Console.WriteLine($"{b}");

//* ============================================================================================
//* Entrada e saida de dados via console

// Console.WriteLine($"Digite seu nome: ");
// string nome = Console.ReadLine();
// string nome_maiusculo = nome.ToUpper();

// Console.WriteLine($"Digite sua idade: ");
// var textoIdade = Console.ReadLine()!; //* console.readLine sempre lê os valores como string

// Console.WriteLine($"O nome digitado foi: {nome_maiusculo}");
// Console.WriteLine($"A idade digitada foi: {textoIdade}");
// Console.WriteLine($"Idade é do tipo: {textoIdade.GetType()}");

//* ============================================================================================
//!Exercicio 1 - Crie um programa que peça ao usuário:
//! - o nome de um produto
//! - o preço do produto
//! - a quantidade do produto
//! Mostre uma mensagem com essas informações no console.

// Console.WriteLine($"Digite o nome de um produto: ");
// var nome_produto = Console.ReadLine()!;

// Console.WriteLine($"Digite o preço do produto: ");
// var preço_produto = Console.ReadLine()!;

// Console.WriteLine($"Digite a quantidade do produto: ");
// var quantidade_produto = Console.ReadLine()!;

// Console.WriteLine($"O nome do produto digitado é: {nome_produto}");
// Console.WriteLine($"O preço do produto digitado é: {preço_produto}");
// Console.WriteLine($"A quantidade do produto digitado é: {quantidade_produto}");

//!Exercicio 2
//! - Crie um programa que peça ao usuário:
//! - o nome da cidade
//! - a temperatura atual da cidade
//! - a umidade do ar (em porcentagem)
//! Depois, mostre uma mensagem no console com essas informações.

// Console.WriteLine($"Digite o nome de uma cidade: ");
// var nome_cidade = Console.ReadLine()!;

// Console.WriteLine($"Digite a temperatura atual da cidade: ");
// var temperatura_cidade = Console.ReadLine()!;

// Console.WriteLine($"Digite a umidade do ar (em porcentagem) da cidade: ");
// var umidade_cidade = Console.ReadLine()!;

// Console.WriteLine($"O nome da cidade digitada é: {nome_cidade}");
// Console.WriteLine($"A temperatura da cidade digitada é de: {temperatura_cidade}");
// Console.WriteLine($"A umidade do ar da cidade digitada é de: {umidade_cidade}");

//!Exercicio 3
//! - Crie um programa que peça ao usuário:
//! - o nome de um filme
//! - o ano de lançamento do filme
//! - a duração do filme (em minutos)
//! Em seguida, mostre uma mensagem no console exibindo essas informações.

// Console.WriteLine($"Digite um nome de um filme: ");
// var nome_filme = Console.ReadLine()!;

// Console.WriteLine($"Digite o ano de lançamento desse filme: ");
// var ano_filme = Console.ReadLine()!;

// Console.WriteLine($"Digite a duração do filme(em minutos): ");
// var duracao_filme = Console.ReadLine()!;

// Console.WriteLine($"O nome do filme digitado é: {nome_filme}");
// Console.WriteLine($"O ano de lançamento do filme digitado é: {ano_filme}");
// Console.WriteLine($"A duração(em minutos) do filme digitado é: {duracao_filme} minutos");

//* ============================================================================================
//!Exercicios de operadores

//!Exercicio 1
//! Área do retângulo. Seu programa deve ler a largura e altura (double) de um retângulo e calcular a área: largura * altura.

// Console.WriteLine($"Digite a altura: ");
// var altura = Console.ReadLine()!;

// Console.WriteLine($"Digite a largura: ");
// var largura = Console.ReadLine()!;

// Console.WriteLine($"A área do retângulo é de: {double.Parse(altura) * double.Parse(largura)}");

//!Exercicio 2
//! Média simples. Leia 3 notas (float/double) e exiba a média com 2 casas decimais.

// Console.WriteLine($"Digite a 1ª nota: ");
// var nota1 = Console.ReadLine()!;

// Console.WriteLine($"Digite a 2ª nota: ");
// var nota2 = Console.ReadLine()!;

// Console.WriteLine($"Digite a 3ª nota: ");
// var nota3 = Console.ReadLine()!;

// double media = (double.Parse(nota1) + double.Parse(nota2) + double.Parse(nota3)) / 3;
// Console.WriteLine($"A média das notas é de: {media:F2}");

//!Exercicio 3
//! Conversor de tempo. O usuário deve informar uma quantidade de tempo em segundos (int) e seu programa deve converter para o total de horas, minutos e segundos equivalentes (ex.: hh:mm:ss).

// Console.WriteLine($"Insira a quantidade de tempo em segundos: ");
// var tempo = int.Parse(Console.ReadLine()!);

// int hora = tempo / 3600;
// int minuto = (tempo % 3600) / 60;
// int segundo = (minuto % 60);

// Console.WriteLine($"{hora:D2}:{minuto:D2}:{segundo:D2}");

//!Exercicio 4
//! IMC (Índice de Massa Corporal). Leia um valor para peso (kg, double) e outro para altura (m, double). Calcule IMC = peso/altura². Use double.TryParse e formate com 2 casas.

// Console.WriteLine($"Digite seu peso(em kg): ");
// var peso = double.Parse(Console.ReadLine()!);

// Console.WriteLine($"Digite sua altura(em m): ");
// var altura = double.Parse(Console.ReadLine()!);

// double imc = peso / (altura * altura);

// Console.WriteLine($"O IMC é: {imc:F2}");

//!Exercicio 5
//! Moedas Leia um valor em reais (R$) e exiba:
//! o valor total digitado pelo usuário, com 10% de desconto aplicado;
//! o valor total digitado pelo usuário, com 7% de acréscimo.

// Console.Write("Insira um valor em reais: R$ ");
// var valor = double.Parse(Console.ReadLine()!);

// double desconto = valor * 0.10;
// double total_desconto = valor - desconto;

// double acrescimo = valor * 0.07;
// double total_acrescimo = valor + acrescimo;

// Console.WriteLine($"O valor total com 10% de desconto aplicado é de: R${total_desconto}\ne o valor total com 7% de acréscimo é de: R${total_acrescimo}");
