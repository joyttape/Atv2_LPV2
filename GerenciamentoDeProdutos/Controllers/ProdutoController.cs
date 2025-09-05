using Microsoft.AspNetCore.Mvc;
using GerenciamentoDeProdutos.Models;
using System.Collections.Generic;
using System.Linq;
using System;
using System.Text;
using System.Text.Json;

namespace GerenciamentoDeProdutos.Controllers;

public class ProdutoController : Controller
{
    private static List<Produto> _produtos = new List<Produto>
    {
        new Produto { Id = 1, Nome = "Smartphone", Preco = 1500.00M, Categoria = "Eletrônicos", EmEstoque = true, DataCadastro = DateTime.Now.AddDays(-30) },
        new Produto { Id = 2, Nome = "Notebook Gamer", Preco = 5000.00M, Categoria = "Eletrônicos", EmEstoque = false, DataCadastro = DateTime.Now.AddDays(-60) },
        new Produto { Id = 3, Nome = "Camiseta Algodão", Preco = 50.00M, Categoria = "Roupas", EmEstoque = true, DataCadastro = DateTime.Now.AddDays(-10) },
        new Produto { Id = 4, Nome = "Calça Jeans", Preco = 120.00M, Categoria = "Roupas", EmEstoque = true, DataCadastro = DateTime.Now.AddDays(-5) },
        new Produto { Id = 5, Nome = "Livro: O Senhor dos Anéis", Preco = 80.00M, Categoria = "Livros", EmEstoque = true, DataCadastro = DateTime.Now.AddDays(-90) },
        new Produto { Id = 6, Nome = "Livro: Clean Code", Preco = 100.00M, Categoria = "Livros", EmEstoque = true, DataCadastro = DateTime.Now.AddDays(-15) }
    };
    
    public IActionResult Index()
    {
        return View(_produtos);
    }

    public IActionResult Detalhes(int id)
    {
        var produto = _produtos.FirstOrDefault(p => p.Id == id);
        if (produto == null)
        {
            return NotFound(); 
        }
        return View(produto);
    }

    public IActionResult Categoria(string categoria)
    {
        var produtosFiltrados = _produtos.Where(p => p.Categoria.Equals(categoria, StringComparison.OrdinalIgnoreCase)).ToList();
        ViewBag.CategoriaAtual = categoria; 
        return View(produtosFiltrados);
    }
    
     [HttpGet]
        public IActionResult ObterProdutosJson()
        {
            // Para formatar datas, você pode criar um objeto anônimo ou um DTO
            var produtosFormatados = _produtos.Select(p => new
            {
                p.Id,
                p.Nome,
                p.Preco,
                p.Categoria,
                p.EmEstoque,
                DataCadastro = p.DataCadastro.ToString("yyyy-MM-dd HH:mm:ss") // Formata a data
            }).ToList();

            return Json(new { sucesso = true, dados = produtosFormatados });
        }

        [HttpGet]
        public IActionResult BuscarProduto(int id)
        {
            var produto = _produtos.FirstOrDefault(p => p.Id == id);
            if (produto == null)
            {
                return Json(new { sucesso = false, mensagem = "Produto não encontrado." });
            }
            var produtoFormatado = new
            {
                produto.Id,
                produto.Nome,
                produto.Preco,
                produto.Categoria,
                produto.EmEstoque,
                DataCadastro = produto.DataCadastro.ToString("yyyy-MM-dd HH:mm:ss")
            };
            return Json(new { sucesso = true, dados = produtoFormatado });
        }

        [HttpGet]
        public IActionResult ProdutosPorCategoria(string categoria)
        {
            var produtosFiltrados = _produtos.Where(p => p.Categoria.Equals(categoria, StringComparison.OrdinalIgnoreCase)).ToList();
            if (!produtosFiltrados.Any())
            {
                return Json(new { sucesso = false, mensagem = "Nenhum produto encontrado para esta categoria." });
            }
            var produtosFormatados = produtosFiltrados.Select(p => new
            {
                p.Id,
                p.Nome,
                p.Preco,
                p.Categoria,
                p.EmEstoque,
                DataCadastro = p.DataCadastro.ToString("yyyy-MM-dd HH:mm:ss")
            }).ToList();
            return Json(new { sucesso = true, dados = produtosFormatados });
        }

        // C) FileResult Actions

        [HttpGet]
        public IActionResult ExportarCsv()
        {
            var sb = new System.Text.StringBuilder();
            sb.AppendLine("Id,Nome,Preco,Categoria,EmEstoque,DataCadastro");
            foreach (var produto in _produtos)
            {
                sb.AppendLine($"{produto.Id},{produto.Nome},{produto.Preco},{produto.Categoria},{produto.EmEstoque},{produto.DataCadastro:yyyy-MM-dd}");
            }
            return File(System.Text.Encoding.UTF8.GetBytes(sb.ToString()), "text/csv", "produtos.csv");
        }

        [HttpGet]
        public IActionResult RelatorioTxt()
        {
            var sb = new System.Text.StringBuilder();
            sb.AppendLine("Relatório de Produtos\n");
            sb.AppendLine($"Total de Produtos: {_produtos.Count}");
            sb.AppendLine($"Produtos em Estoque: {_produtos.Count(p => p.EmEstoque)}");
            sb.AppendLine($"Produtos Fora de Estoque: {_produtos.Count(p => !p.EmEstoque)}");
            sb.AppendLine("\nProdutos por Categoria:");

            var produtosPorCategoria = _produtos.GroupBy(p => p.Categoria)
                                                .Select(g => new { Categoria = g.Key, Count = g.Count() });

            foreach (var item in produtosPorCategoria)
            {
                sb.AppendLine($"- {item.Categoria}: {item.Count}");
            }

            return File(System.Text.Encoding.UTF8.GetBytes(sb.ToString()), "text/plain", "relatorio.txt");
        }

        [HttpGet]
        public IActionResult ExportarJson()
        {
            var jsonContent = System.Text.Json.JsonSerializer.Serialize(_produtos, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
            return File(System.Text.Encoding.UTF8.GetBytes(jsonContent), "application/json", "produtos.json");
        }
}