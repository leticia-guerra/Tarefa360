using System.ComponentModel.DataAnnotations.Schema;

namespace Projeto360.Dominio.Entidades
{
    public class Tarefa
    {
        public int ID { get; set; }
        public string Nome { get; set; }
        public bool Concluida { get; set; }

        public Tarefa()
        {
            Concluida = false;
        }
    }
}