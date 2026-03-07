using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;

// Crie um dicionario de notas 
// chave string = nota do aluno
// vakir double = nota

//preencha o dicionario e armazene as notas digitadas
//calcule: média da turma, maior nota, menor nota
//qtd de alunos aprovados (nota += 7)
// qtd de alunos em reav entre 5 e 6.9
// qtd e alunos reprovado nota < 5
//exiba um relatorio final

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    [HttpGet]
    public IActionResult Notas()
    {
        // Dicionário: Nome(string) e Nota (double)
        Dictionary<string, double> notasAlunos = new()
        {
            { "Ana", 8.5 },
            { "Bruno", 6.2 },
            { "Carlos", 4.8 },
            { "Daniela", 7.0 },
            { "Eduarda", 9.1 }
        };

        double soma = 0;
        double maiorNota = double.MinValue;
        double menorNota = double.MaxValue;

        int aprovados = 0;
        int recuperacao = 0;
        int reprovados = 0;

        foreach (var aluno in notasAlunos)
        {
            double nota = aluno.Value;
            soma += nota;

            if (nota > maiorNota)
                maiorNota = nota;

            if (nota < menorNota)
                menorNota = nota;

            if (nota >= 7)
                aprovados++;
            else if (nota >= 5)
                recuperacao++;
            else
                reprovados++;
        }

        double media = soma / notasAlunos.Count;

        // Enviando tudo para a View
        ViewBag.Media = media;
        ViewBag.MaiorNota = maiorNota;
        ViewBag.MenorNota = menorNota;
        ViewBag.Aprovados = aprovados;
        ViewBag.Recuperacao = recuperacao;
        ViewBag.Reprovados = reprovados;

        return View("Notas", notasAlunos);
    }
}
