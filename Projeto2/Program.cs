//Criando objetos a partir
//da classe aluno

using Projeto2;

Aluno aluno1 = new Aluno();
aluno1.ra = 201333;
aluno1.nome = "Lucas";
aluno1.curso = "ADS";
aluno1.idade = 32;

Aluno aluno2 = new Aluno();
aluno2.ra = 22365;
aluno2.nome = "Aisha";
aluno2.curso = "Letras";
aluno2.idade = 21;
aluno2.email = "aisha@gmail.com";

Console.WriteLine("Dados do Aluno");
Console.WriteLine("=====================");
Console.WriteLine("Aluno 1");
Console.WriteLine("Nome: "+ aluno1.nome);
Console.WriteLine("Idade: " + aluno1.idade);
Console.WriteLine("RA" + aluno1.ra);
Console.WriteLine("Curso: " + aluno1.curso);


Console.WriteLine("*****************");
Console.WriteLine("Aluno 2");
Console.WriteLine("Nome: " + aluno2.nome);
Console.WriteLine("Email: " + aluno2.email);
Console.WriteLine("Idade: " + aluno2.idade);
Console.WriteLine("RA" + aluno2.ra);
Console.WriteLine("Curso: " + aluno2.curso);

Console.WriteLine("Status do Aluno 1:");
aluno1.estagiar();

Console.WriteLine("Status do Aluno 2:");
aluno2.fazerProva();