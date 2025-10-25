using System.ComponentModel.DataAnnotations.Schema;

namespace APITasksDapper.Data;


[Table("Tarefa")]
public record Tarefa(int Id, string Atividade, string Status);
