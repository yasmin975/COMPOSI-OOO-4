using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace COMPOSIÇÃOOO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Computador computador = new Computador();
            computador.ligarComputador();

            Casa casa = new Casa();
            casa.EntrarNaCasa();

            Carro carro = new Carro();
            carro.Dirigir();

            SalaDeAula salaDeAula = new SalaDeAula();
            salaDeAula.AbrirSala();

            Chip chip = new Chip();
            chip.Ativar();

            Pagina pagina = new Pagina();
            pagina.Ler();

            ControleRemoto controleRemoto = new ControleRemoto();
            controleRemoto.LigarTV();

            Cozinha cozinha = new Cozinha();
            cozinha.PrepararComida();

            PilotoAutomatico pilotoAutomatico = new PilotoAutomatico();
            pilotoAutomatico.Ativar();

            Cartucho cartucho = new Cartucho();
            cartucho.Usar();
        }
        public class Processador
        {
            public void Iniciar()
            {
                Console.WriteLine("Processador Iniciado!");
            }
        }
        public class Computador
        {
            private Processador processador;

            public Computador()
            {
                processador = new Processador();
            }
            public void ligarComputador()
            {
                processador.Iniciar();
            }
        }
        public class Porta
        {
            public void Abrir()
            {
                Console.WriteLine("A porta foi aberta!");
            }
        }
        public class Casa
        {
            private Porta porta;

            public Casa()
            {
                porta = new Porta();
            }
            public void EntrarNaCasa()
            {
                porta.Abrir();
            }
        }
        public class Motor
        {
            public void Ligar()
            {
                Console.WriteLine("Motor Ligado!");
            }
        }
        public class Carro
        {
            private Motor motor;

            public Carro()
            {
                motor = new Motor();
            }
            public void Dirigir()
            {
                motor.Ligar();
            }
        }
        public class SalaDeAula
        {
            public void AbrirSala()
            {
                Console.WriteLine("Sala de aula aberta!");
            }
        }
        public class Escola
        {
            private SalaDeAula salaDeAula;

            public void SalaDeAula()
            {
                salaDeAula = new SalaDeAula();
            }
            public void IniciarAula()
            {
                salaDeAula.AbrirSala();
            }
        }
        public class Chip
        {
            public void Ativar()
            {
                Console.WriteLine("Chip Ativado!");
            }
        }
        public class Telefone
        {
            private Chip chip;

            public void Chip()
            {
                chip = new Chip();
            }
            public void Ligar()
            {
                chip.Ativar();
            }
        }
        public class Pagina
        {
            public void Ler()
            {
                Console.WriteLine("Página sendo lida!");
            }
        }
        public class Livro
        {
            private Pagina pagina;

            public void Pagina()
            {
                pagina = new Pagina();
            }
            public void AbrirLivro()
            {
                pagina.Ler();
            }
        }
        public class ControleRemoto
        {
            public void LigarTV()
            {
                Console.WriteLine("A Tv foi ligada pelo Controle!");
            }
        }
        public class Televisao
        {
            private ControleRemoto controleRemoto;

            public void ControleRemoto()
            {
                controleRemoto = new ControleRemoto();
            }
            public void Assitir()
            {
                controleRemoto.LigarTV();
            }
        }
        public class Cozinha
        {
            public void PrepararComida()
            {
                Console.WriteLine("Comida sendo preparada!");
            }
        }
        public class Restaurante
        {
            private Cozinha cozinha;

            public void Cozinha()
            {
                cozinha = new Cozinha();
            }
            public void ServirCliente()
            {
                cozinha.PrepararComida();
            }
        }
        public class PilotoAutomatico
        {
            public void Ativar()
            {
                Console.WriteLine("Piloto autómático ativado!");
            }
        }
        public class Aviao
        {
            private PilotoAutomatico pilotoAutomatico;

            public void PilotoAutomatico()
            {
                pilotoAutomatico = new PilotoAutomatico();
            }
            public void Decolar()
            {
                pilotoAutomatico.Ativar();
            }
        }
        public class Cartucho
        {
            public void Usar()
            {
                Console.WriteLine("Cartucho em uso!");
            }
        }
        public class Impressora
        {
            private Cartucho cartucho;


            public void Cartucho()
            {
                cartucho = new Cartucho();
            }
            public void ImprimirDocumento()
            {
                cartucho.Usar();
            }
        }
    }
}

