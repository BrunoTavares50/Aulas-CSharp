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